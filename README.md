# Ứng dụng quản lý kho hàng

Bài tập lớn xây dựng ứng dụng desktop quản lý kho hàng bằng **C# và WPF** trên nền .NET.

Ứng dụng thay cho việc theo dõi kho bằng sổ sách hoặc Excel: kiểm soát hàng tồn và sức chứa của kho, biết ai đã thao tác và lập báo cáo nhanh. Ứng dụng phục vụ nhiều tổ chức, mỗi tổ chức có cơ sở dữ liệu riêng.

## Chức năng dự kiến

| Phân hệ                 | Nội dung                                                                    |
|-------------------------|----------------------------------                                           |
| Đăng nhập và phân quyền | Đăng nhập, đăng xuất, quản lý tài khoản, phân quyền theo vai trò            |
| Nhập kho                | Lập, xem, sửa, hủy phiếu nhập; chặn nhập vượt sức chứa của kho              |
| Xuất kho                | Lập, xem, sửa, hủy phiếu xuất; chặn xuất vượt tồn kho; cảnh báo tồn thấp    |
| Dashboard và báo cáo    | Số liệu tổng quan, biểu đồ, báo cáo nhập – xuất – tồn, xuất Excel/PDF       |
| Danh mục kho và hàng hóa| Quản lý kho, sức chứa (tính theo pallet) và mặt hàng                        |

## Cấu trúc thư mục

```text
.
├── Phan_mem_quan_ly_kho_hang.sln
└── Phan_mem_quan_ly_kho_hang/        # Project WPF
    ├── DangNhap_PhanQuyen/           # Đăng nhập và phân quyền
    ├── NhapKho/                      # Nhập kho, kiểm soát đầy kho
    ├── XuatKho/                      # Xuất kho, kiểm soát tồn kho
    ├── Dashboard_BaoCao/             # Dashboard, báo cáo thống kê
    ├── DanhMuc_Kho_HangHoa/          # CRUD dùng chung: kho và hàng hóa
    ├── KetNoiCSDL/                   # Kết nối cơ sở dữ liệu
    ├── App.xaml
    └── MainWindow.xaml
```

## Chạy dự án

Yêu cầu: Windows, Visual Studio 2022 có workload **.NET desktop development**, và .NET 8 trở lên.

```bash
git clone https://github.com/WangHuyx/Ung_dung_quan_li_kho_hang.git
cd Ung_dung_quan_li_kho_hang
```

Lần đầu trên máy mới, chạy `setup.bat` để cài .NET nếu thiếu và tải thư viện. Sau đó mở `Phan_mem_quan_ly_kho_hang.sln` bằng Visual Studio rồi nhấn **F5**.

## Quy ước làm việc nhóm

- Mỗi chức năng làm trên một nhánh riêng, ví dụ `feature/nhap-kho`, rồi ghép vào `main` qua Pull Request.
- Lấy code mới nhất (`git pull`) trước khi bắt đầu làm.
- Không đưa mật khẩu hoặc chuỗi kết nối lên Git. Cấu hình cục bộ để trong `appsettings.Local.json`.

## Thêm module vào MainWindow

Mỗi nhóm chức năng nối vào ứng dụng qua một lớp cài đặt `IModule`. Ví dụ với phân hệ **Xuất kho**.

**Bước 1.** Tạo file `XuatKho/XuatKhoModule.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace Phan_mem_quan_ly_kho_hang.XuatKho
{
    public class XuatKhoModule : IModule
    {
        // Tên hiện trên nút menu
        public string TenChucNang => "Xuất kho";

        // Trả về màn hình của module
        public UIElement Update()
        {
            // Khi đã có giao diện, đổi thành: return new XuatKhoView();
            return new TextBlock { Text = "Xuất kho: đang phát triển" };
        }
    }
}
```

**Bước 2.** Trong `MainWindow.xaml.cs`, thêm một dòng `using` và một dòng đăng ký:

```csharp
using Phan_mem_quan_ly_kho_hang.XuatKho;      // thêm

IModule[] modules =
{
    new DanhMucModule(),
    new NhapKhoModule(),
    new XuatKhoModule(),                      // thêm
};
```

Nút menu được tạo tự động, không cần sửa `MainWindow.xaml`.

**Lưu ý:**

- Giao diện (`UserControl`) và xử lý đặt trong thư mục của module.
- Lấy dữ liệu qua `DichVu.DanhMuc` và `DichVu.TonKho` trong `KetNoiCSDL`, hiện đang là dữ liệu giả.
- Mỗi lần bấm menu, `Update()` được gọi lại, nên đừng giữ dữ liệu cần lưu trong giao diện.
