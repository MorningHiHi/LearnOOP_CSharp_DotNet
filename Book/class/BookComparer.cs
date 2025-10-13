class BookComparer : IComparer<Book>
{
    public int Compare(Book x, Book y)
    {
        int result = x.Titile.CompareTo(y.Titile);
        if (result == 0)
        {
            result = x.Author.CompareTo(y.Author);

        }
        if (result == 0)
        {
            result = x.Year.CompareTo(y.Year);
        }
        return result;
    }
} 