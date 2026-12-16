using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace CuuHo.Web.Auth;

/// <summary>Hai vai trò của hệ thống.</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Client = "Client";
}

public sealed record AppUser(string UserName, string DisplayName, string Role);

/// <summary>
/// Kho tài khoản trong bộ nhớ. Mật khẩu chỉ lưu dạng băm PBKDF2-SHA256 có salt,
/// so sánh bằng FixedTimeEquals để tránh lộ thông tin qua thời gian phản hồi.
/// </summary>
public sealed class UserStore
{
    private const int Iterations = 100_000, SaltSize = 16, HashSize = 32;

    private sealed record Account(AppUser User, byte[] Salt, byte[] Hash);

    // Khóa tra cứu không phân biệt hoa/thường: "Admin" và "admin" là một tài khoản.
    private readonly Dictionary<string, Account> accounts = new(StringComparer.OrdinalIgnoreCase);

    public UserStore()
    {
        // Tài khoản mẫu cho bài tập lớn – đổi mật khẩu trước khi demo.
        Add("admin", "admin123", "Quản trị viên", Roles.Admin);
        Add("client", "client123", "Người dân", Roles.Client);
    }

    public void Add(string userName, string password, string displayName, string role)
    {
        if (string.IsNullOrWhiteSpace(userName)) throw new ArgumentException("Tên đăng nhập trống.");
        if (string.IsNullOrEmpty(password)) throw new ArgumentException("Mật khẩu trống.");
        if (role != Roles.Admin && role != Roles.Client) throw new ArgumentException("Vai trò không hợp lệ.");
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        accounts[userName.Trim()] = new Account(new AppUser(userName.Trim(), displayName, role), salt, HashPassword(password, salt));
    }

    /// <summary>Trả về người dùng nếu đúng tên và mật khẩu, ngược lại null.</summary>
    public AppUser? Validate(string? userName, string? password)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password)) return null;
        if (!accounts.TryGetValue(userName.Trim(), out var account)) return null;
        var hash = HashPassword(password, account.Salt);
        return CryptographicOperations.FixedTimeEquals(hash, account.Hash) ? account.User : null;
    }

    private static byte[] HashPassword(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, Iterations, HashAlgorithmName.SHA256, HashSize);
}
