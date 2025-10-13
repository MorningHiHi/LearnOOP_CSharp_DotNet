public interface IBook
{
    string this[int index]      //mô tả indexer 
    {
        get;
        set;
    }
    string Titile { get; set; }
    string Author { get; set; }
    string Publisher { get; set; }
    int Year { get; set; }
    string ISBN { get; set; }
    void Show();
}