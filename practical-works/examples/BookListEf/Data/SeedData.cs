using BookListEf.Models;

namespace BookListEf.Data;

public static class SeedData
{
    public static void Init(AppDbContext context)
    {
        if (context.Books.Any())
        {
            return;
        }

        context.Books.AddRange(
            new Book { Title = "Война и мир", Author = "Лев Толстой", Year = 1869, Genre = "Классика" },
            new Book { Title = "Преступление и наказание", Author = "Фёдор Достоевский", Year = 1866, Genre = "Классика" },
            new Book { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Genre = "Классика" },
            new Book { Title = "Идиот", Author = "Фёдор Достоевский", Year = 1869, Genre = "Классика" },
            new Book { Title = "Анна Каренина", Author = "Лев Толстой", Year = 1877, Genre = "Классика" },
            new Book { Title = "1984", Author = "Джордж Оруэлл", Year = 1949, Genre = "Антиутопия" },
            new Book { Title = "Маленький принц", Author = "Антуан де Сент-Экзюпери", Year = 1943, Genre = "Проза" },
            new Book { Title = "Хоббит", Author = "Джон Ролд Толкин", Year = 1937, Genre = "Фэнтези" });

        context.SaveChanges();
    }
}
