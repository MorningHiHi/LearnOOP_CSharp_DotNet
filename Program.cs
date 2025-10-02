
namespace OOP_withDotnet
{
    internal class Program
    {
        static void Main(String[] args)
        {
            //hai cách viết khác nhau nhưng đều tạo ra được đối tượng 
            // Car audi = new Car("A8", "audi");
            // Car toyota = new("Vios", "toyota");
            // Console.WriteLine("Hello world !");

            NhanVien sang = new NhanVienThoiVu("sang", 30000, 10); //tính đa hình
            Console.WriteLine($"{sang.TinhLuong()}, {sang}");

            List<NhanVien> nhanViens = new List<NhanVien>();
            Console.Write("nhập vào dộ dài danh sách");
            int n = int.Parse(Console.ReadLine()!);
            for (int i = 0; i < n; i++)
            {
                String ten = Console.ReadLine()!;
                NhanVien newBie = new NhanVienChinhThuc(ten, int.Parse(Console.ReadLine()!));
                nhanViens.Add(newBie);
            }
            //nhanViens.ToString();
            foreach (var item in nhanViens)
            {
                Console.WriteLine($"{item.hoTen} , {item.TinhLuong()} VND");
            }
        }
    }
    

}