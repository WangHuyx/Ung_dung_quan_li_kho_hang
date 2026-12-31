using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Phan_mem_quan_ly_kho_hang.KetNoiCSDL;

namespace Phan_mem_quan_ly_kho_hang.DanhMuc_Kho_HangHoa
{
    public record HangDong(HangHoa Hang, string TenLoai, string TenDVT, int TongTon);

    public partial class HangHoaViewModel : ObservableObject
    {
        private readonly IDanhMucService _dichVu;
        private readonly ITonKhoService _tonKho;
        private List<HangDong> _tatCa = new();

        [ObservableProperty] private HangDong? dongChon;
        [ObservableProperty] private HangHoa dangSua = new();
        [ObservableProperty] private string tuKhoa = "";
        [ObservableProperty] private string thongBao = "";

        public ObservableCollection<HangDong> DanhSach { get; } = new();
        public ObservableCollection<LoaiHang> DsLoai { get; } = new();
        public ObservableCollection<DonViTinh> DsDonVi { get; } = new();

        public HangHoaViewModel(IDanhMucService dichVu, ITonKhoService tonKho)
        {
            _dichVu = dichVu;
            _tonKho = tonKho;
            _ = KhoiTaoAsync();
        }

        partial void OnTuKhoaChanged(string value) => Loc();

        partial void OnDongChonChanged(HangDong? value)
        {
            if (value is null) return;
            DangSua = value.Hang.BanSao();
            ThongBao = "";
        }

        [RelayCommand]
        private void ThemMoi()
        {
            DongChon = null;
            DangSua = new HangHoa();
            ThongBao = "";
        }

        [RelayCommand]
        private async Task LuuAsync()
        {
            var kq = await _dichVu.LuuHangAsync(DangSua);
            if (kq.ThanhCong)
            {
                await TaiAsync();
                DongChon = DanhSach.FirstOrDefault(d => d.Hang.MaHang == DangSua.MaHang);
            }
            ThongBao = kq.ThongBao;
        }

        [RelayCommand]
        private async Task XoaAsync()
        {
            if (DongChon is null) { ThongBao = "Chọn hàng cần xóa."; return; }
            var hoi = MessageBox.Show($"Xóa hàng \"{DongChon.Hang.TenHang}\"?", "Xác nhận",
                                      MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (hoi != MessageBoxResult.Yes) return;

            var kq = await _dichVu.XoaHangAsync(DongChon.Hang.MaHang);
            ThemMoi();
            await TaiAsync();
            ThongBao = kq.ThongBao;
        }

        private async Task KhoiTaoAsync()
        {
            foreach (var l in await _dichVu.LayLoaiAsync()) DsLoai.Add(l);
            foreach (var d in await _dichVu.LayDonViAsync()) DsDonVi.Add(d);
            await TaiAsync();
        }

        private async Task TaiAsync()
        {
            var kho = await _dichVu.LayKhoAsync();
            var ds = new List<HangDong>();
            foreach (var h in await _dichVu.LayHangAsync())
            {
                int tong = 0;
                foreach (var k in kho) tong += await _tonKho.LayTonAsync(k.MaKho, h.MaHang);
                ds.Add(new HangDong(h,
                    DsLoai.FirstOrDefault(l => l.MaLoai == h.MaLoai)?.TenLoai ?? "",
                    DsDonVi.FirstOrDefault(d => d.MaDVT == h.MaDVT)?.TenDVT ?? "",
                    tong));
            }
            _tatCa = ds;
            Loc();
        }

        private void Loc()
        {
            var khoa = TuKhoa.Trim();
            DanhSach.Clear();
            foreach (var d in _tatCa.Where(d => d.Hang.MaCode.Contains(khoa, StringComparison.OrdinalIgnoreCase)
                                             || d.Hang.TenHang.Contains(khoa, StringComparison.OrdinalIgnoreCase)))
                DanhSach.Add(d);
        }
    }
}
