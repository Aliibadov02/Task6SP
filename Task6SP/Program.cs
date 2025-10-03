using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskExamples.Models;

class Program
{
    static async Task Main(string[] args)
    {
        // Task 1: Cut/tek yoxlama
        await CheckOddAsync();

        // Task 2: Polindrom yoxlama
        await CheckPalindromeAsync();

        // Task 3: Library DB-den Authorlari geri qaytar
        await GetAuthorsAsync();

        // Task 4: Author Firstname-i deyis
        await UpdateAuthorFirstNameAsync();

        // Task 5: Authorlar + Category
        await GetAuthorsWithCategoryAsync();

        // Task 6: Books + Category
        await GetBooksWithCategoryAsync();
    }

    // Task 1
    static async Task CheckOddAsync()
    {
        bool run = true;
        while (run)
        {
            Console.Write("Eded daxil et: ");
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                Console.WriteLine("Reqem daxil edin!");
                continue;
            }

            Console.WriteLine(number % 2 == 0 ? "Eded cutdur" : "Eded tekdir");

            Console.Write("Dayandirmaq ucun 'x', davam ucun enter: ");
            string input = Console.ReadLine();
            if (input.ToLower() == "x") run = false;
        }
        await Task.CompletedTask;
    }

    // Task 2
    static async Task CheckPalindromeAsync()
    {
        Console.Write("Eded daxil et: ");
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Reqem daxil edin!");
            return;
        }

        int original = number;
        int reversed = 0;

        while (number > 0)
        {
            int digit = number % 10;
            reversed = reversed * 10 + digit;
            number /= 10;
        }

        Console.WriteLine(original == reversed ? "Polindromdur!" : "Polindrom deyil");
        await Task.CompletedTask;
    }

    // Task 3
    static async Task GetAuthorsAsync()
    {
        using var context = new LibraryContext();
        var authors = await context.Authors
                                   .Select(a => a.FirstName + " " + a.LastName)
                                   .ToListAsync();
        Console.WriteLine("\nAuthors:");
        authors.ForEach(Console.WriteLine);
    }

    // Task 4
    static async Task UpdateAuthorFirstNameAsync()
    {
        using var context = new LibraryContext();
        var authors = await context.Authors.ToListAsync();

        Console.WriteLine("\nAuthors:");
        for (int i = 0; i < authors.Count; i++)
            Console.WriteLine($"{i + 1}. {authors[i].FirstName} {authors[i].LastName}");

        Console.Write("Enter the number of the Author to change FirstName: ");
        if (!int.TryParse(Console.ReadLine(), out int selection) ||
            selection < 1 || selection > authors.Count)
        {
            Console.WriteLine("Error: selection invalid!");
            return;
        }

        var selectedAuthor = authors[selection - 1];
        Console.Write("Enter new FirstName: ");
        string newFirstName = Console.ReadLine();

        selectedAuthor.FirstName = newFirstName;
        await context.SaveChangesAsync();

        Console.WriteLine($"Author '{selectedAuthor.LastName}' FirstName changed to '{newFirstName}'!");
    }

    // Task 5
    static async Task GetAuthorsWithCategoryAsync()
    {
        using var context = new LibraryContext();
        var authors = await context.Authors
                                   .Include(a => a.Category)
                                   .ToListAsync();

        Console.WriteLine("\nAuthors with Category:");
        foreach (var a in authors)
            Console.WriteLine($"{a.FirstName} {a.LastName} - {a.Category.Name}");
    }

    // Task 6
    static async Task GetBooksWithCategoryAsync()
    {
        using var context = new LibraryContext();
        var books = await context.Books
                                 .Include(b => b.Category)
                                 .ToListAsync();

        Console.WriteLine("\nBooks with Category:");
        foreach (var b in books)
            Console.WriteLine($"{b.Id} - {b.Name} - {b.Pages} pages - {b.Category.Name}");
    }
}
