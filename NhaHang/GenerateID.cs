namespace OOP_withDotnet.NhaHang
{
    internal class GenerateID
    {
        public static int lastID = 0;
        public static int GenerateId()
        {
            return lastID + 1;
        }
    }
}