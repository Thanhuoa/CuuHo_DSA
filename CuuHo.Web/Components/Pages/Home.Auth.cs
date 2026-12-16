using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CuuHo.Web.Auth;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace CuuHo.Web.Components.Pages;

// Phân quyền: Admin thấy toàn bộ; Client (người dân) chỉ thấy các trang trong ClientPages
// và không có nút điều phối, chạy mô phỏng, nạp/sinh kịch bản.
public partial class Home
{
    [CascadingParameter] private Task<AuthenticationState>? AuthState { get; set; }

    // 0 = Tổng quan, 1 = Tin cầu cứu, 4 = Cô lập & tìm gần
    private static readonly int[] ClientPages = [0, 1, 4];

    private bool isAdmin;
    private string displayName = "", userName = "";

    private async Task LoadUserAsync()
    {
        if (AuthState is null) return;
        var user = (await AuthState).User;
        userName = user.Identity?.Name ?? "";
        displayName = user.FindFirst(ClaimTypes.GivenName)?.Value ?? userName;
        isAdmin = user.IsInRole(Roles.Admin);
    }

    private string RoleLabel => isAdmin ? "Quản trị viên" : "Người dân";

    private bool CanView(int index) => isAdmin || Array.IndexOf(ClientPages, index) >= 0;

    private int[] VisiblePages(int[] group) => group.Where(CanView).ToArray();

    /// <summary>Người dân chỉ thấy 4 số cuối của SĐT người khác.</summary>
    private string Phone(string? phone)
    {
        if (isAdmin || string.IsNullOrEmpty(phone)) return phone ?? "";
        return phone.Length <= 4 ? new string('•', phone.Length) : new string('•', phone.Length - 4) + phone[^4..];
    }
}
