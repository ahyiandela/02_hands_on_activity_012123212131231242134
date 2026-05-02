using System;


namespace LibraryCatalog.Models
{
    public class Book
    {
        
        private string isbn;
        private string title;
        private string author;
        private int year;
        private int copies;

        public string ISBN { get => isbn; set => isbn = value; }
        public string Title { get => title; set => title = value; }
        public string Author { get => author; set => author = value; }

        public int Year
        {
            get => year;
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < 1450 || value > currentYear)
                    year = 1450;
                else
                    year = value;
            }
        }

        public int Copies
        {
            get => copies;
            set => copies = (value < 0) ? 0 : value;
        }

       
        public Book()
        {
            ISBN = "000-0000000000";
            Title = "Untitled";
            Author = "Unknown";
            Year = 1450;
            Copies = 0;
        }

        public Book(string isbn, string title, string author)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = 1450;
            Copies = 0;
        }

        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;
            Copies = copies;
        }

       
        public string GetDetails()
        {
            return $"ISBN: {ISBN}\r\nTitle: {Title}\r\nAuthor: {Author}\r\nYear: {Year}\r\nCopies: {Copies}";
        }

        public bool BorrowCopy()
        {
            if (Copies > 0)
            {
                Copies--;
                return true;
            }
            return false;
        }

        public bool ReturnCopy()
        {
            Copies++;
            return true;
        }
    }
}