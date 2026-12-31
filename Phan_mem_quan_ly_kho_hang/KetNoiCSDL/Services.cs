namespace Phan_mem_quan_ly_kho_hang.KetNoiCSDL
{
    // Hợp đồng giữa giao diện và database. Đổi ở đây thì báo cả nhóm.
    public interface IDanhMucService
    {
        Task<List<Kho>> LayKhoAsync();
        Task<List<HangHoa>> LayHangAsync();
        Task<List<LoaiHang>> LayLoaiAsync();
        Task<List<DonViTinh>> LayDonViAsync();
        Task<int> PalletDaDungAsync(int maKho);
        Task<KetQua> LuuKhoAsync(Kho kho);          // MaKho = 0: thêm mới
        Task<KetQua> LuuHangAsync(HangHoa hang);    // MaHang = 0: thêm mới
        Task<KetQua> XoaHangAsync(int maHang);
    }

    // Nơi duy nhất được thay đổi tồn kho (nhập, xuất đều gọi qua đây).
    public interface ITonKhoService
    {
        Task<int> LayTonAsync(int maKho, int maHang);
        Task<KetQua> NhapAsync(int maKho, int maHang, int soLuong);
        Task<KetQua> XuatAsync(int maKho, int maHang, int soLuong);
    }

    // Khi có bản thật, chỉ đổi hai dòng ở đây.
    public static class DichVu
    {
        private static readonly DuLieuGia Gia = new();
        public static IDanhMucService DanhMuc => Gia;
        public static ITonKhoService TonKho => Gia;
    }
}
