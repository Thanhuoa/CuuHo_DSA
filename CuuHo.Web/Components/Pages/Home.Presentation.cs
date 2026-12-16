using Microsoft.AspNetCore.Components.Web;

namespace CuuHo.Web.Components.Pages;

public partial class Home
{
    // Các nhóm chỉ sắp xếp điều hướng, không đổi ID của các trang hiện hữu.
    private readonly (string Name, int[] Pages)[] navGroups =
    [
        ("TRUNG TÂM CHỈ HUY", [0, 1, 2, 13]),
        ("BẢN ĐỒ & MÔI TRƯỜNG", [3, 4, 7, 11]),
        ("HẬU CẦN & PHƯƠNG TIỆN", [5, 10, 12]),
        ("NGHIÊN CỨU & GIẢNG DẠY", [6, 8, 9, 14, 15, 16])
    ];
    private readonly bool[] groupOpen = [true, true, true, true];
    private bool darkTheme, compactNavigation, presentationMode, demoConfirm, defenseDemo;
    private DateTime demoStartedAt;

    private void ToggleGroup(int group) => groupOpen[group] = !groupOpen[group];
    private void ToggleTheme() => darkTheme = !darkTheme;
    private void ToggleNavigation() => compactNavigation = !compactNavigation;
    private void TogglePresentation() => presentationMode = !presentationMode;
    private void SelectMapNode(KeyboardEventArgs args, int id)
    {
        if (args.Key is "Enter" or " ") selectedNode = id;
    }

    // Dùng mẫu lũ động thật và đồng hồ hiện có; không giả lập một bản chạy riêng.
    private void StartDefenseDemo() => Act(() =>
    {
        sampleChoice = "dynamic";
        LoadSample();
        resetConfirm = false;
        Navigate(0);
        presentationMode = true;
        wideMap = true;
        mapZoom = 100;
        terrain = true;
        showNames = showBoats = showRoutes = showHazards = true;
        autoDispatch = autoComplete = true;
        speed = 3;
        ConfigureFleet();
        demoStartedAt = D.Now;
        fleet.Dispatch(true);
        fleet.Advance(0, autoComplete);
        defenseDemo = true;
        running = true;
    }, "Đã nạp và bắt đầu demo lũ biến động.");

    // Chỉ mô tả mốc sự kiện đã lập lịch, không khẳng định kết quả cứu hộ.
    private string DemoStage
    {
        get
        {
            double elapsed = (D.Now - demoStartedAt).TotalMinutes;
            return elapsed switch
            {
                < 12 => "0–12p: tiếp cận và phân công theo ưu tiên",
                < 21 => "12–21p: xử lý tin cầu cứu mới",
                < 28 => "21–28p: theo dõi sự kiện nước rút trên đường về",
                < 38 => "28–38p: kiểm tra đường được phục hồi",
                < 50 => "38–50p: cập nhật độ sâu và điều phối tiếp",
                _ => "Từ 50p: xem kết quả thực tế và các hồ sơ còn chờ"
            };
        }
    }
}
