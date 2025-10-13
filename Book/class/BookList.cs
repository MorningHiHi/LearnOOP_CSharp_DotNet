using System.Collections;

class BookList
{
    //private ArrayList _list = new ArrayList();       //danh sách các cuốn sách 
    private List<Book> _list;// = new List<Book>();

    public void AddBook()
    {
        Book a = new Book();
        a.Input(); // nhập thông tin sách
        _list.Add(a);//thêm book vào danh sách
    }
    public void ShowList()
    {
        foreach (Book book in _list)
        {
            Console.WriteLine();
            book.Show();
        }
    }

    public void ShowList2()
    {
        _list.ForEach(item => { item.Show(); });
    }

    public void InputList()
    {
        int n;
        Console.WriteLine("nhập số lượng sách: ");
        n = int.Parse(Console.ReadLine()!);
        while (n > 0)
        {
            AddBook();
            n--;
        }
    }

    public void InputDefault()
    {
        _list = new List<Book>()
        {
            new Book(){Titile="Kỷ luật và chăm chỉ đi",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000000",Year=2004},
            new Book(){Titile="Nghiêm túc kỷ luật và chăm chỉ đi",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000001",Year=2009},
            new Book(){Titile="Coi trọng bản thân",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000002",Year=2010},
            new Book(){Titile="Tu dưỡng nhân tâm",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000003",Year=2013},
            new Book(){Titile="Đọc đọc và học",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000004",Year=2016},
            new Book(){Titile="kỷ luật và chăm chỉ đi",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000005",Year=2019},
            new Book(){Titile="kỷ luật và chăm chỉ đi",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000006",Year=2022},
            new Book(){Titile="kỷ luật và chăm chỉ đi",Author="Nguyễn Thạc Sáng",Publisher= "Gia Tộc Nguyễn Thạc",ISBN= "000007",Year=2025},
        };
    }

    public void SortListByTitile()
    {
        _list.Sort();
        ShowList();
    }

    public void SortMultilple()
    {
        _list.Sort(new BookComparer());
    }
}