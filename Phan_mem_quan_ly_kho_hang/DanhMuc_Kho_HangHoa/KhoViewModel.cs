using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Phan_mem_quan_ly_kho_hang.KetNoiCSDL;

namespace Phan_mem_quan_ly_kho_hang.DanhMuc_Kho_HangHoa
{
    public record KhoDong(Kho Kho, int PalletDaDung)
    {
        public string SucChua => $"{PalletDaDung} / {Kho.SucChuaPallet}";
    }

    public partial class KhoViewModel : ObservableObject
    {
        private readonly IDanhMucService _dichVu;

        [ObservableProperty] private KhoDong? dongChon;
        [ObservableProperty] private Kho dangSua = new();
        [ObservableProperty] private string thongBao = "";

        public ObservableCollection<KhoDong> DanhSach { get; } = new();

        public KhoViewModel(IDanhMucService dichVu)
        {
            _dichVu = dichVu;
            _ = TaiAsync();
        }

        // Sửa trên bản sao, chỉ ghi khi bấm Lưu.
        partial void OnDongChonChanged(KhoDong? value)
        {
            if (value is null) return;
            DangSua = value.Kho.BanSao();
            ThongBao = "";
        }

        [RelayCommand]
        private void ThemMoi()
        {
            DongChon = null;
            DangSua = new Kho();
            ThongBao = "";
        }

        [RelayCommand]
        private async Task LuuAsync()
        {
            var kq = await _dichVu.LuuKhoAsync(DangSua);
            if (kq.ThanhCong)
            {
                await TaiAsync();
                DongChon = DanhSach.FirstOrDefault(d => d.Kho.MaKho == DangSua.MaKho);
            }
            ThongBao = kq.ThongBao;
        }

        private async Task TaiAsync()
        {
            var ds = await _dichVu.LayKhoAsync();
            DanhSach.Clear();
            foreach (var kho in ds)
                DanhSach.Add(new KhoDong(kho, await _dichVu.PalletDaDungAsync(kho.MaKho)));
        }
    }
}
