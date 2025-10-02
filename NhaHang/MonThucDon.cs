using System.Security.Principal;

namespace OOP_withDotnet.NhaHang
{
    public abstract class MonThucDon
    {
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
        public override void InThongTin()
        {
            //throw new NotImplementedException();
        }
        public int PhanTramGiamGia { get; set; }
        public Decimal TinhGiaSauGiam()
        {
            Decimal thanhTien = base.GiaTien- (base.GiaTien * PhanTramGiamGia);
            return thanhTien;
        }
    }
}