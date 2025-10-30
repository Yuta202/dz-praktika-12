using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_praktika_12
{
    internal class Book
    {
        private string title;
        private string name;
        private readonly int isbn;
        public string Title
        {
            get; set;
        }
        public string Name 
        {
            get;
            set;
        }
        public int ISBN
        {
            get { return isbn; }
        }

        public Book(int isbn,string title, string name)
        {
            this.isbn = isbn;
            Title = title;
            Name = name;
        }
       

        public  void Info()
        {
            Console.WriteLine($"Номер ISBN: {ISBN}");
            Console.WriteLine($"Автор: {Name}");
            Console.WriteLine($"Название книги: {Title}");
        }
    }
}
