using System.Windows;
using System.Windows.Controls;
using Phan_mem_quan_ly_kho_hang.DanhMuc_Kho_HangHoa;
using Phan_mem_quan_ly_kho_hang.NhapKho;

namespace Phan_mem_quan_ly_kho_hang
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Nơi ghép nối module. Cách thêm module mới: xem README.md.
            IModule[] modules =
            {
                new DanhMucModule(),
                new NhapKhoModule(),
            };

            foreach (IModule module in modules)
            {
                var nut = new Button { Content = module.TenChucNang, Margin = new Thickness(8, 8, 8, 0), Padding = new Thickness(8) };
                nut.Click += (_, _) => Update(module);
                Menu.Children.Add(nut);
            }

            Update(modules[0]);
        }

        // Hàm duy nhất chuyển màn hình.
        private void Update(IModule module)
        {
            NoiDung.Content = module.Update();
        }
    }
}
