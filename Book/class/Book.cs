using System.Collections;

class Book : IBook,IComparable<Book>
{
    #region định nghĩa data
    private string _titile;
    private string _publisher;
    private string _author;
    private string _isbn;
    private int _year;
    private ArrayList _chapter = new ArrayList();
    #endregion

    #region thực thi lớp giao tác IBook
    public string this[int index]
    {
        get
        {
            if (index >= 0 && index < _chapter.Count)
            {
                return (string)_chapter[index];
            }
            else
            {
                throw new IndexOutOfRangeException();
            }
        }
        set
        {
            if (index >= 0 && index < _chapter.Count)
            {
                _chapter[index] = value; //cập nhật lại chương
            }
            else if (index == _chapter.Count)
            {
                _chapter.Add(value); //thêm chương mới
            }
            else
            {
                throw new IndexOutOfRangeException(); //phát sinh ngoại lệ
            }

        }
    }

    public string Titile { get => _titile; set { _titile = value; } }
    public string Author { get => _author; set { _author = value; } }
    public string Publisher { get => _publisher; set { _publisher = value; } }
    public string ISBN { get => _isbn; set { _isbn = value; } }
    public int Year { get => _year; set { _year = value; } }
    public void Show()
    {
        Console.WriteLine($"Tiêu đề sách: {_titile}, \nTên tác giả: {_author},\nNhà phát hành: {_publisher},\nSố hiệu: {_isbn},Năm phát hành: {_year}.");
        for (int i = 0; i < _chapter.Count; i++)
        {
            Console.WriteLine("{0}: {1}", i + 1, _chapter[i]);
        }
        Console.WriteLine();
    }
    public void Input()
    {
        Console.WriteLine("Nhập vào tiêu đề: ");
        _titile = Console.ReadLine()!;
        Console.WriteLine("Nhập tên tác giả: ");
        _author = Console.ReadLine()!;
        Console.WriteLine("Nhập nhà phát hành: ");
        _publisher = Console.ReadLine()!;
        Console.WriteLine("Nhập số hiệu: ");
        _isbn = Console.ReadLine()!;
        Console.WriteLine("Nhập năm phát hành: ");
        _year = int.Parse(Console.ReadLine()!);
        string str;
        Console.WriteLine("nhập vào các chương sách: ");
        do  //nhập vào các chương sách
        {
            str = Console.ReadLine()!;
            if (str.Length > 0)
            {
                _chapter.Add(str);
            }
        } while (str.Length > 0); //kết thúc khi chuỗi rỗng
    }

    public int CompareTo(Book a)
    {
        return this._titile.CompareTo(a._titile);
    }

    #endregion
}