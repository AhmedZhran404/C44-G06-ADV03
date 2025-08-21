using Assignment.PartOne;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region PartOne
            List<Book> books = new List<Book>()
            {
                new Book(
                    "978-0131101630",
                    "The C Programming Language",
                    new string[] { "Brian W. Kernighan", "Dennis M. Ritchie" },
                    new DateTime(1988, 4, 1),
                    45.99m
                ),
                new Book(
                    "978-0201616224",
                    "The Pragmatic Programmer",
                    new string[] { "Andrew Hunt", "David Thomas" },
                    new DateTime(1999, 10, 30),
                    55.50m
                ),
                new Book(
                    "978-0262033848",
                    "Introduction to Algorithms",
                    new string[] { "Thomas H. Cormen", "Charles E. Leiserson", "Ronald L. Rivest", "Clifford Stein" },
                    new DateTime(2009, 7, 31),
                    89.75m
                ),
                new Book(
                    "978-0132350884",
                    "Clean Code",
                    new string[] { "Robert C. Martin" },
                    new DateTime(2008, 8, 1),
                    50.00m
                )
            };

            foreach ( Book book in books )
            {
                Console.WriteLine(book.ToString());
                Console.WriteLine("---------------");
            }


            Console.WriteLine("==============================================");

            LibraryEngine.ProcessBooks(books , BookFunctions.GetTitle);
            Console.WriteLine("=================================");
            LibraryEngine.ProcessBooks(books , BookFunctions.GetPrice);  
            Console.WriteLine("=================================");
            LibraryEngine.ProcessBooks(books , BookFunctions.GetAuthors);  
            Console.WriteLine("=================================");
             



            #endregion



        }
    }
}
