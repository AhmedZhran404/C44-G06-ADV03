namespace Assignment.PartOne
{    
    internal class LibraryEngine
    {
        public static void ProcessBooks(List<Book> Blist, Func<Book, string> func)
        {

            if (Blist is not null && Blist.Count > 0 && func is not null)
            {
                foreach (Book B in Blist)
                {
                    Console.WriteLine(func.Invoke(B));
                }
            }
            else
            {
                Console.WriteLine("Invalid Input");
                return;
            }
        }
    }
}
