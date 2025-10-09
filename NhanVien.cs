using System.Security.Cryptography.X509Certificates;

abstract class NhanVien
{
    public NhanVien(String hoten)
    {
        this.hoTen = hoten;
    }
    private String? _hoTen;
    public String hoTen
    {
        set
        {
            _hoTen = value;
        }
        get
        {
            return _hoTen!;
        }
    }
    public abstract int TinhLuong();
}

class NhanVienThoiVu : NhanVien
{

    private int _mucLuong;
    public NhanVienThoiVu(String hoten, int Luong, int soGioLam) : base(hoten)
    {
        _mucLuong = Luong;
        _soGioLam = soGioLam;
    }
    public int mucLuong
    {
        get
        {
            return _mucLuong;
        }
        set
        {
            _mucLuong = value;
        }
    }
    private int _soGioLam { get; set; }
    public override int TinhLuong()
    {
        //throw new NotImplementedException();
        return _mucLuong * _soGioLam;
    }
    public String LayHoTen()
    {
        return base.hoTen!;
    }

}
class NhanVienChinhThuc : NhanVien
{
    public NhanVienChinhThuc(String hoten, int luong) : base(hoten)
    {
        this._luong = luong;
    }
    private int _luong;
    public override int TinhLuong()
    {
        //throw new NotImplementedException();
        return _luong;
    }
}