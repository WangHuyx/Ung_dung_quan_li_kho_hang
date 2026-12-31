namespace Phan_mem_quan_ly_kho_hang.KetNoiCSDL
{
    // Dữ liệu giả lưu trong bộ nhớ, tắt ứng dụng là mất. Thay bằng service database sau.
    public class DuLieuGia : IDanhMucService, ITonKhoService
    {
        private readonly List<LoaiHang> _loai = new()
        {
            new() { MaLoai = 1, TenLoai = "Thực phẩm" },
            new() { MaLoai = 2, TenLoai = "Vật liệu xây dựng" },
            new() { MaLoai = 3, TenLoai = "Điện máy" },
        };

        private readonly List<DonViTinh> _donVi = new()
        {
            new() { MaDVT = 1, TenDVT = "Thùng" },
            new() { MaDVT = 2, TenDVT = "Bao" },
            new() { MaDVT = 3, TenDVT = "Cái" },
        };

        private readonly List<Kho> _kho = new()
        {
            new() { MaKho = 1, MaCode = "KHO01", TenKho = "Kho Hà Đông", DiaChi = "Hà Đông, Hà Nội", SucChuaPallet = 100 },
            new() { MaKho = 2, MaCode = "KHO02", TenKho = "Kho Gia Lâm", DiaChi = "Gia Lâm, Hà Nội", SucChuaPallet = 50 },
        };

        private readonly List<HangHoa> _hang = new()
        {
            new() { MaHang = 1, MaCode = "MI001", TenHang = "Mì gói (thùng)", MaLoai = 1, MaDVT = 1, SoLuongMoiPallet = 40, TonToiThieu = 100 },
            new() { MaHang = 2, MaCode = "XM001", TenHang = "Xi măng", MaLoai = 2, MaDVT = 2, SoLuongMoiPallet = 30, TonToiThieu = 60 },
            new() { MaHang = 3, MaCode = "TL001", TenHang = "Tủ lạnh", MaLoai = 3, MaDVT = 3, SoLuongMoiPallet = 2, TonToiThieu = 5 },
        };

        private readonly List<TonKho> _ton = new()
        {
            new() { MaKho = 1, MaHang = 1, SoLuong = 850 },
            new() { MaKho = 1, MaHang = 2, SoLuong = 300 },
            new() { MaKho = 2, MaHang = 3, SoLuong = 24 },
        };

        // Trả về bản sao để giao diện không sửa thẳng vào dữ liệu gốc.
        public Task<List<Kho>> LayKhoAsync() => Task.FromResult(_kho.Select(k => k.BanSao()).ToList());
        public Task<List<HangHoa>> LayHangAsync() => Task.FromResult(_hang.Select(h => h.BanSao()).ToList());
        public Task<List<LoaiHang>> LayLoaiAsync() => Task.FromResult(_loai.ToList());
        public Task<List<DonViTinh>> LayDonViAsync() => Task.FromResult(_donVi.ToList());
        public Task<int> PalletDaDungAsync(int maKho) => Task.FromResult(PalletDaDung(maKho));

        public Task<int> LayTonAsync(int maKho, int maHang) =>
            Task.FromResult(_ton.Where(t => t.MaKho == maKho && t.MaHang == maHang).Sum(t => t.SoLuong));

        public Task<KetQua> LuuKhoAsync(Kho kho) => Task.FromResult(LuuKho(kho));
        public Task<KetQua> LuuHangAsync(HangHoa hang) => Task.FromResult(LuuHang(hang));
        public Task<KetQua> XoaHangAsync(int maHang) => Task.FromResult(XoaHang(maHang));
        public Task<KetQua> NhapAsync(int maKho, int maHang, int soLuong) => Task.FromResult(Nhap(maKho, maHang, soLuong));
        public Task<KetQua> XuatAsync(int maKho, int maHang, int soLuong) => Task.FromResult(Xuat(maKho, maHang, soLuong));

        // Mỗi pallet một loại hàng: làm tròn lên từng mặt hàng rồi cộng.
        private int PalletDaDung(int maKho) =>
            _ton.Where(t => t.MaKho == maKho)
                .Sum(t => SoPallet(t.SoLuong, _hang.First(h => h.MaHang == t.MaHang).SoLuongMoiPallet));

        private static int SoPallet(int soLuong, int moiPallet) => (soLuong + moiPallet - 1) / moiPallet;

        private KetQua LuuKho(Kho kho)
        {
            kho.MaCode = kho.MaCode.Trim();
            kho.TenKho = kho.TenKho.Trim();
            if (kho.MaCode == "" || kho.TenKho == "") return Loi("Nhập đủ mã kho và tên kho.");
            if (kho.SucChuaPallet <= 0) return Loi("Sức chứa phải lớn hơn 0.");
            if (_kho.Any(k => k.MaKho != kho.MaKho && k.MaCode.Equals(kho.MaCode, StringComparison.OrdinalIgnoreCase)))
                return Loi("Mã kho đã tồn tại.");

            int daDung = PalletDaDung(kho.MaKho);
            if (kho.SucChuaPallet < daDung) return Loi($"Kho đang dùng {daDung} pallet, không thể đặt sức chứa thấp hơn.");

            if (kho.MaKho == 0)
            {
                kho.MaKho = _kho.Count == 0 ? 1 : _kho.Max(k => k.MaKho) + 1;
                _kho.Add(kho.BanSao());
            }
            else _kho[_kho.FindIndex(k => k.MaKho == kho.MaKho)] = kho.BanSao();

            return new(true, "Đã lưu kho.");
        }

        private KetQua LuuHang(HangHoa hang)
        {
            hang.MaCode = hang.MaCode.Trim();
            hang.TenHang = hang.TenHang.Trim();
            if (hang.MaCode == "" || hang.TenHang == "") return Loi("Nhập đủ mã hàng và tên hàng.");
            if (hang.MaLoai == 0 || hang.MaDVT == 0) return Loi("Chọn loại hàng và đơn vị tính.");
            if (hang.SoLuongMoiPallet <= 0) return Loi("Số lượng mỗi pallet phải lớn hơn 0.");
            if (hang.TonToiThieu < 0) return Loi("Tồn tối thiểu không được âm.");
            if (_hang.Any(h => h.MaHang != hang.MaHang && h.MaCode.Equals(hang.MaCode, StringComparison.OrdinalIgnoreCase)))
                return Loi("Mã hàng đã tồn tại.");

            // Đổi quy cách pallet không được làm kho nào bị vượt sức chứa.
            foreach (var kho in _kho)
            {
                var ton = _ton.FirstOrDefault(t => t.MaKho == kho.MaKho && t.MaHang == hang.MaHang);
                if (ton is null) continue;
                int cu = _hang.First(h => h.MaHang == hang.MaHang).SoLuongMoiPallet;
                int moi = PalletDaDung(kho.MaKho) - SoPallet(ton.SoLuong, cu) + SoPallet(ton.SoLuong, hang.SoLuongMoiPallet);
                if (moi > kho.SucChuaPallet) return Loi($"Quy cách mới làm {kho.TenKho} vượt sức chứa.");
            }

            if (hang.MaHang == 0)
            {
                hang.MaHang = _hang.Count == 0 ? 1 : _hang.Max(h => h.MaHang) + 1;
                _hang.Add(hang.BanSao());
            }
            else _hang[_hang.FindIndex(h => h.MaHang == hang.MaHang)] = hang.BanSao();

            return new(true, "Đã lưu hàng hóa.");
        }

        private KetQua XoaHang(int maHang)
        {
            var hang = _hang.FirstOrDefault(h => h.MaHang == maHang);
            if (hang is null) return Loi("Chọn hàng cần xóa.");

            // Hàng đã phát sinh tồn kho thì chỉ ngừng sử dụng, không xóa.
            if (_ton.Any(t => t.MaHang == maHang))
            {
                hang.TrangThai = false;
                return new(true, "Hàng đã phát sinh nhập xuất nên được chuyển sang ngừng sử dụng.");
            }

            _hang.Remove(hang);
            return new(true, "Đã xóa hàng hóa.");
        }

        private KetQua Nhap(int maKho, int maHang, int soLuong)
        {
            var kho = _kho.FirstOrDefault(k => k.MaKho == maKho && k.TrangThai);
            var hang = _hang.FirstOrDefault(h => h.MaHang == maHang && h.TrangThai);
            if (kho is null || hang is null) return Loi("Kho hoặc hàng không tồn tại hay đã ngừng dùng.");
            if (soLuong <= 0) return Loi("Số lượng phải lớn hơn 0.");

            var ton = _ton.FirstOrDefault(t => t.MaKho == maKho && t.MaHang == maHang);
            int cu = ton?.SoLuong ?? 0;
            int trongCho = kho.SucChuaPallet - PalletDaDung(maKho) + SoPallet(cu, hang.SoLuongMoiPallet);
            int toiDa = trongCho * hang.SoLuongMoiPallet - cu;
            if (soLuong > toiDa) return Loi($"Vượt sức chứa. Còn nhập được tối đa {toiDa}.");

            if (ton is null) _ton.Add(new() { MaKho = maKho, MaHang = maHang, SoLuong = soLuong });
            else ton.SoLuong += soLuong;
            return new(true, "Đã nhập kho.");
        }

        private KetQua Xuat(int maKho, int maHang, int soLuong)
        {
            if (soLuong <= 0) return Loi("Số lượng phải lớn hơn 0.");
            var ton = _ton.FirstOrDefault(t => t.MaKho == maKho && t.MaHang == maHang);
            if (ton is null || ton.SoLuong < soLuong) return Loi($"Không đủ tồn. Hiện còn {ton?.SoLuong ?? 0}.");

            ton.SoLuong -= soLuong;
            return new(true, "Đã xuất kho.");
        }

        private static KetQua Loi(string thongBao) => new(false, thongBao);
    }
}
