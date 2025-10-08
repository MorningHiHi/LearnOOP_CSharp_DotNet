using System.Security.Principal;

namespace OOP_withDotnet.NhaHang
{
    public abstract class MonThucDon
    {
        public MonThucDon(String ten, Decimal gia)
        {
            this.TenMon = ten;
            this.GiaTien = gia;
        }
        private int _id;
        public int Id
        {
            get => _id;
            init 
            {
                _id = GenerateID.GenerateId();
            }
        }

        private String? _tenMon;
        public String TenMon
        {
            get
            {
                return _tenMon!;
            }
            set
            {
                _tenMon = value;
            }
        }

        private decimal _giaTien;
        public decimal GiaTien
        {
            get
            {
                return _giaTien;
            }
            protected set
            {
                _giaTien = value;
            }
        }

        public abstract void InThongTin();
    }


    public interface IKhuyenMai
    {
        public int PhanTramGiamGia { get; set; }
        public decimal TinhGiaSauGiam();

    }


    internal class MonAn : MonThucDon
    {
        public MonAn(String ten,decimal gia,List<String> NguyenLieuChinh): base(ten,gia)
        {
            this.NguyenLieuChinh = NguyenLieuChinh;
        }
        public decimal gia
        {
            get
            {
                return base.GiaTien;
            }
            set
            {
                this.GiaTien=value;
            }

        }
        public List<String> NguyenLieuChinh { get; set; }
        public override void InThongTin()
        {
            foreach (var item in NguyenLieuChinh)
            {
                Console.WriteLine($"Món: {base.TenMon}, Giá thành: {base.GiaTien},");
            }

        }
    }


    internal class DoUong : MonThucDon, IKhuyenMai
    {
        public DoUong(String ten, Decimal gia, int dungtich, int phanTramGiamGia) : base(ten, gia)
        {
            this._dungTichML = dungtich;
            this._phanTramGiamGia = phanTramGiamGia;
        }
        private int _dungTichML;
        public int DungTichML { get => _dungTichML; set { _dungTichML = value; } }

        public override void InThongTin()
        {
            Console.WriteLine($"{base.TenMon}, {base.GiaTien}, {DungTichML}");
            if (PhanTramGiamGia != 0)
            {
                Console.WriteLine(PhanTramGiamGia + $"{TinhGiaSauGiam()}");
            }

        }
        private int? _phanTramGiamGia = 0;
        public int PhanTramGiamGia { get; set; }
        public Decimal TinhGiaSauGiam()
        {
            Decimal thanhTien = base.GiaTien - (base.GiaTien * PhanTramGiamGia!) / 100;
            return thanhTien;
        }
    }

    public class GioHang
    {
        private List<MonThucDon> _menuNhaHang = new List<MonThucDon>();
        public void ThemMon(MonThucDon mon)
        {
            _menuNhaHang.Add(mon);
        }
        public decimal TinhTongTien()
        {
            decimal TongTien = 0;
            foreach (var item in _menuNhaHang)
            {
                if (item is IKhuyenMai)
                {
                    IKhuyenMai monKhuyenMai = (IKhuyenMai)item;
                    TongTien += monKhuyenMai.TinhGiaSauGiam();
                }
                else
                {
                    TongTien += item.GiaTien;
                }
            }
            return TongTien;
        }
    }
}