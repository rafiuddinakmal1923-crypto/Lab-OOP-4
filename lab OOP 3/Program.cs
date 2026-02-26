using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_OOP_3
{
    class Member
    {

        private int memberId;
        private string name;

        public int MemberId
        {
            get { return memberId; }
            set { memberId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Member(int memberId, string name)
        {
            this.memberId = memberId;
            this.name = name;
        }

        public void DisplayMember()
        {
            Console.WriteLine($"Member ID: {memberId}, Name: {name}");
        }


    }
    class Book
    {
        private string title;
        private string author;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        public Book(string title, string author)
        {
            this.title = title;
            this.author = author;
        }

        public void DisplayBook()
        {
            Console.WriteLine($"Title: {title}, Author: {author}");
        }
    }
    class Library
    {

        private List<Book> books = new List<Book>();
        private List<Member> members = new List<Member>();

        public List<Book> Books
        {
            get { return books; }
        }

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine($"Book '{book.Title}' added to library.");
        }

        

        public void DisplayBooks()
        {
            Console.WriteLine("\nLibrary Book List:");
            foreach (Book book in books)
            {
                book.DisplayBook();
            }
        }

        public void RegisterMember(Member member)
        {
            members.Add(member);
            Console.WriteLine($"Member '{member.Name}' registered.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Library library = new Library();

            Book book1 = new Book("C# Basics", "John Smith");
            Book book2 = new Book("OOP Concepts", "Jane Doe");

            library.AddBook(book1);
            library.AddBook(book2);

            Member member1 = new Member(1, "Ali");

            library.RegisterMember(member1);
            member1.DisplayMember();
            library.DisplayBooks();

            Console.ReadLine();
        }

    }
}

