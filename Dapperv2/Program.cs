using Dapper;
using Microsoft.Data.SqlClient;
using System;
using Dapperv2.Entities;

class Program
{
    private const string _connectionString = "Data Source=VICTUS_LAPTOP\\MSQLSERVER;Initial Catalog=dapperdb;Integrated Security=True;TrustServerCertificate=True;";
    private static void InitBooksTable(SqlConnection con)
    {
        string query = @"
        IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
        BEGIN
            CREATE TABLE Books (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Title NVARCHAR(MAX) NOT NULL,
                Author NVARCHAR(MAX) NOT NULL
            );
        END
    ";
        con.Execute(query);
    }
    private static List<Book> FindBookByAuthor(SqlConnection con, string Author)
    {
        string query = @"
        SELECT Id, Title, Author FROM Books
        WHERE Author = @Author;
    ";
        return con.Query<Book>(query).ToList();
    }
    private static List<Book> FindBookByTitle(SqlConnection con, string Title)
    {
        string query = @"
        SELECT Id, Title, Author FROM Books
        WHERE Title = @Title;
    ";
        return con.Query<Book>(query).ToList();
    }
    private static List<Book> FindBookById(SqlConnection con, int id)
    {
        string query = @"
        SELECT Id, Title, Author FROM Books
        WHERE Id = @id;
    ";
        return con.Query<Book>(query).ToList();
    }
    private static List<Book> ReadAllBooks(SqlConnection con)
    {
        string query = @"
        SELECT Id, Title, Author FROM Books
    ";
        return con.Query<Book>(query).ToList();
    }
    private static void AddBook(SqlConnection con, Book book)
    {
        string query = @"
        INSERT INTO Books(Title, Author)
        VALUES(@Title, @Author);
    ";
    }
    private static void UpdateBook(SqlConnection con, Book book)
    {
        string query = @"
        UPDATE Books
        SET Title = @Title,
            Author = @Author
        WHERE Id = @Id;
    ";
    }
    private static void DeleteBook(SqlConnection con, int id)
    {
        string query = @"
        DELETE FROM Books
        WHERE Id = @Id;
    ";
    }
    static void Main(string[] args)
    {
        using SqlConnection con = new SqlConnection(_connectionString);
        con.Open();
        InitBooksTable(con);
        while (true) {
            Console.Write("1 to add; 2 to read; 3 to update; 4 to delete books: ");
            int ch1 = int.Parse(Console.ReadLine());
            if (ch1 == 1)
            {
                Book x = new Book();
                Console.Write("Input book title: ");
                x.Title = Console.ReadLine();
                Console.Write("Input book author: ");
                x.Author = Console.ReadLine();
                AddBook(con, x);
            }
            if (ch1 == 2)
            {
                Console.Write("1 to read all; 2 by id; 3 by title; 4 by author: ");
                int choice = int.Parse(Console.ReadLine());

                List<Book> books = new();

                if (choice == 1)
                    books = ReadAllBooks(con);

                else if (choice == 2)
                {
                    Console.Write("Id: ");
                    int id = int.Parse(Console.ReadLine());
                    books = FindBookById(con, id);
                }

                else if (choice == 3)
                {
                    Console.Write("Title: ");
                    string title = Console.ReadLine();
                    books = FindBookByTitle(con, title);
                }

                else if (choice == 4)
                {
                    Console.Write("Author: ");
                    string author = Console.ReadLine();
                    books = FindBookByAuthor(con, author);
                }

                foreach (var book in books)
                    Console.WriteLine($"{book.Id} | {book.Title} | {book.Author}");
            }
            if (ch1 == 3)
            {
                Book book = new Book();

                Console.Write("Book Id: ");
                book.Id = int.Parse(Console.ReadLine());

                Console.Write("New Title: ");
                book.Title = Console.ReadLine();

                Console.Write("New Author: ");
                book.Author = Console.ReadLine();

                UpdateBook(con, book);
            }
            if (ch1 == 4)
            {
                {
                    Console.Write("Book Id to delete: ");
                    int id = int.Parse(Console.ReadLine());

                    DeleteBook(con, id);
                }
            }
        }
    }
}