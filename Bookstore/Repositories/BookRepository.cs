using Bookstore.Models.Entities;
using System.Text.Json;

namespace Bookstore.Repositories;

public class BookRepository
{
    private readonly string _filePath;

    public BookRepository()
    {
        var reposPath = Path.Combine(Directory.GetCurrentDirectory(), "Repositories");
        if (!Directory.Exists(reposPath))
            Directory.CreateDirectory(reposPath);

        _filePath = Path.Combine(reposPath, "books.json");
    }

    public List<Book> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<Book>();

        var json = File.ReadAllText(_filePath);
        return string.IsNullOrWhiteSpace(json)
            ? new List<Book>()
            : JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
    }

    public void Add(Book book)
    {
        var books = GetAll();
        books.Add(book);

        var json = JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public void Update(Book updatedBook)
    {
        var books = GetAll();

        // Localiza o índice do livro pelo Id
        var index = books.FindIndex(b => b.Id == updatedBook.Id);

        if (index == -1)
        {
            throw new Exception($"Livro com ID {updatedBook.Id} não encontrado.");
        }

        // Atualiza os dados
        books[index] = updatedBook;

        // Serializa novamente e salva no arquivo
        var json = JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public void Delete(Guid id)
    {
        var books = GetAll();

        // Localiza o livro pelo Id
        var book = books.FirstOrDefault(b => b.Id == id);

        if (book == null)
        {
            throw new Exception($"Livro com ID {id} não encontrado.");
        }

        // Remove da lista
        books.Remove(book);

        // Serializa novamente e salva no arquivo
        var json = JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }


}

