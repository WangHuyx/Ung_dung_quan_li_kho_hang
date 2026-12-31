using System.Windows;

namespace Phan_mem_quan_ly_kho_hang
{
    // Mỗi thư mục chức năng có một lớp cài đặt interface này.
    public interface IModule
    {
        // Tên hiện trên nút menu.
        string TenChucNang { get; }

        // Trả về màn hình của chức năng để MainWindow hiển thị.
        UIElement Update();
    }
}
