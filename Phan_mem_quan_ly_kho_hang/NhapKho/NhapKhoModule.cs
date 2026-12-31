using System.Windows;
using System.Windows.Controls;

namespace Phan_mem_quan_ly_kho_hang.NhapKho
{
    public class NhapKhoModule : IModule
    {
        public string TenChucNang => "Nhập kho";

        public UIElement Update()
        {
            // TODO: trả về UserControl của nhóm chức năng này.
            return new TextBlock { Text = TenChucNang + ": đang phát triển" };
        }
    }
}
