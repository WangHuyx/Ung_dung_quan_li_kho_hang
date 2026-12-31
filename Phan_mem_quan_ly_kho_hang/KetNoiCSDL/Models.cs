namespace Phan_mem_quan_ly_kho_hang.KetNoiCSDL
{
    public class Kho
    {
        public int MaKho { get; set; }
        public string MaCode { get; set; } = "";
        public string TenKho { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public int SucChuaPallet { get; set; }
        public bool TrangThai { get; set; } = true;   // true: đang dùng
        public DateTime NgayTao { get; set; } = DateTime.Now;

        public Kho BanSao() => (Kho)MemberwiseClone();
    }

    public class HangHoa
    {
        public int MaHang { get; set; }
        public string MaCode { get; set; } = "";
        public string TenHang { get; set; } = "";
        public int MaLoai { get; set; }
        public int MaDVT { get; set; }
        public int SoLuongMoiPallet { get; set; } = 1;
        public int TonToiThieu { get; set; }
        public string MoTa { get; set; } = "";
        public bool TrangThai { get; set; } = true;   // false: ngừng sử dụng

        public HangHoa BanSao() => (HangHoa)MemberwiseClone();
    }

    public class LoaiHang
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; } = "";
    }

    public class DonViTinh
    {
        public int MaDVT { get; set; }
        public string TenDVT { get; set; } = "";
    }

    public class TonKho
    {
        public int MaKho { get; set; }
        public int MaHang { get; set; }
        public int SoLuong { get; set; }
    }

    public record KetQua(bool ThanhCong, string ThongBao);
}
