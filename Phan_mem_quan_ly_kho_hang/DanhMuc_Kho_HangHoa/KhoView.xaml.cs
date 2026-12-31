using System.Windows.Controls;

namespace Phan_mem_quan_ly_kho_hang.DanhMuc_Kho_HangHoa
{
    public partial class KhoView : UserControl
    {
        public KhoView()
        {
            InitializeComponent();
            DataContext = new KhoViewModel(KetNoiCSDL.DichVu.DanhMuc);
        }
    }
}
