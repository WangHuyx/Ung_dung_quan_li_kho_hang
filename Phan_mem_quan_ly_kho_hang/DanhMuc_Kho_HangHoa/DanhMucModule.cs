using System.Windows;

namespace Phan_mem_quan_ly_kho_hang.DanhMuc_Kho_HangHoa
{
    public class DanhMucModule : IModule
    {
        public string TenChucNang => "Kho và hàng hóa";

        public UIElement Update() => new DanhMucView();
    }
}
