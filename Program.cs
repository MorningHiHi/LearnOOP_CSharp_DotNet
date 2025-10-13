
using OOP_withDotnet.NhaHang;

namespace OOP_withDotnet
{
    internal class Program
    {
        static void Main(String[] args)
        {
            // //hai cách viết khác nhau nhưng đều tạo ra được đối tượng 
            // Car audi = new Car("A8", "audi");
            // Car toyota = new("Vios", "toyota");
            // Console.WriteLine("Hello world !");

            // NhanVien sang = new NhanVienThoiVu("sang", 30000, 10); //tính đa hình
            // Console.WriteLine($"{sang.TinhLuong()}, {sang}");

            // List<NhanVien> nhanViens = new List<NhanVien>();
            // Console.Write("nhập vào dộ dài danh sách");
            // int n = int.Parse(Console.ReadLine()!);
            // for (int i = 0; i < n; i++)
            // {
            //     String ten = Console.ReadLine()!;
            //     NhanVien newBie = new NhanVienChinhThuc(ten, int.Parse(Console.ReadLine()!));
            //     nhanViens.Add(newBie);
            // }
            // //nhanViens.ToString();
            // foreach (var item in nhanViens)
            // {
            //     Console.WriteLine($"{item.hoTen} , {item.TinhLuong()} VND");
            // }


            // GioHang gioHang = new GioHang();
            // MonAn myTom = new MonAn("my tom", 100,["tinh bột ", "màu thực phẩm"] );
            // myTom.gia(200);
            // MonThucDon cafe = new DoUong();
            // MonThucDon pho = new MonAn();
            // DoUong redBull = new DoUong();//tại sao khai báo redbull là MonThucDon lại không thể dùng PhanTramGiamGia
            // redBull.PhanTramGiamGia = 20;
            // gioHang.ThemMon(myTom);
            // gioHang.ThemMon(cafe);
            // gioHang.ThemMon(pho);
            // gioHang.ThemMon(redBull);
            // Console.WriteLine($"gia tien la : {gioHang.TinhTongTien()}");


            // //
            // EmailNotifier emailNotifier = new EmailNotifier();
            // SmsNotifier smsNotifier = new SmsNotifier();
            // PushNotifier pushNotifier = new PushNotifier();

            // List<INotifier> notifiers = new List<INotifier> { emailNotifier, smsNotifier, pushNotifier };
            // var notificationService = new NotificationService(notifiers);

            // notificationService.SendNotificationToAll("Your order has been shipped!");

            ////
            BookList books = new BookList();
            books.InputDefault();
            //books.InputList();
            //books.SortListByTitile();
            books.SortMultilple();
            books.ShowList2();
            //books.ShowList();
            Console.ReadLine();

        }
    }
    

}