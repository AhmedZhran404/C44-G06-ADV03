using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.PartOne
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate,  decimal _Price)
        {
            this.ISBN = _ISBN;
            this.Title = _Title;
            this.Authors = _Authors;
            this.PublicationDate = _PublicationDate;
            this.Price = _Price;
        }

        public override string ToString()
        {
            return $"ISBN: {ISBN} , Title: {Title} \n, Authors: [{string.Join(",", Authors)}] , PublicationDate: {PublicationDate} , Price: {Price}";
        }

    }

    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.Title;
        }

        public static string GetAuthors(Book B)
        {
           return $"Authors: [{string.Join("," , B.Authors)}]";
        }

        public static string GetPrice(Book B)
        {
            return $"Price: {B.Price}";
        }
    }


}
