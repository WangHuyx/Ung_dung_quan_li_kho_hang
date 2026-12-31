using System.Windows.Controls;

namespace Phan_mem_quan_ly_kho_hang.DanhMuc_Kho_HangHoa
{
    public partial class HangHoaView : UserControl
    {
        public HangHoaView()
        {
            InitializeComponent();
            DataContext = new HangHoaViewModel(KetNoiCSDL.DichVu.DanhMuc, KetNoiCSDL.DichVu.TonKho);
        }
    }
}
