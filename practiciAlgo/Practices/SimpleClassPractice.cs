using System.IO;

namespace practiciAlgo.Practices
{
    class SimpleClassPractice() : BasePractice("Разработка простого класса")
    {
        void Показать_Результат()
        {
            var author = new Author("Лев Толстой", 82);
            var reader = new Reader("Анна Каренина", 25);
            var librarian = new Librarian("Мария Ивановна", 50);

            var warAndPeace = new Book(author, "Война и мир");
            var annaKarenina = new Book(author, "Анна Каренина");

            author.AddBook(warAndPeace);
            author.AddBook(annaKarenina);

            reader.BorrowBook(warAndPeace);
            reader.BorrowBook(annaKarenina);

            var library = new Library("Городская библиотека");
            library.AddPerson(author);
            library.AddPerson(reader);
            library.AddPerson(librarian);
            library.AddBook(warAndPeace);
            library.AddBook(annaKarenina);

            Console.WriteLine("=== Приветствия ===");
            author.Greeting();
            reader.Greeting();
            librarian.Greeting();

            Console.WriteLine("\n=== Информация о книгах ===");
            Console.WriteLine($"Книга: {warAndPeace.Title}, Автор: {warAndPeace.Author.Name}");
            Console.WriteLine($"Читатели книги '{warAndPeace.Title}': {string.Join(", ", warAndPeace.Readers.Select(r => r.Name))}");

            Console.WriteLine($"\nБиблиотека '{library.Name}' содержит {library.Books.Count} книг(и).");
        }
    }

    class Person(string name, int age)
    {
        private string _name { get; } = name;
        private int _age { get; } = age;

        public string Name => _name;
        public int Age => _age;

        public virtual void Greeting()
        {
            Console.WriteLine($"Привет, я {_name} и мне {_age} лет.");
        }
    }

    class Author(string name, int age) : Person(name, age)
    {
        private readonly List<Book> _books = new();

        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();

        public void AddBook(Book book)
        {
            if (book != null && !_books.Contains(book))
                _books.Add(book);
        }

        public void RemoveBook(Book book) => _books.Remove(book);

        public override void Greeting()
        {
            base.Greeting();
            if (_books.Count == 0)
            {
                Console.WriteLine("Я автор, но пока не написал ни одной книги.\n");
            }
            else
            {
                Console.WriteLine($"Я автор следующих книг: {string.Join(", ", _books.Select(b => b.Title))}\n");
            }
        }
    }

    class Reader(string name, int age) : Person(name, age)
    {
        private readonly List<Book> _borrowedBooks = new();

        public IReadOnlyCollection<Book> BorrowedBooks => _borrowedBooks.AsReadOnly();

        public void BorrowBook(Book book)
        {
            if (!_borrowedBooks.Contains(book))
            {
                _borrowedBooks.Add(book);
                book.AddReader(this);
            }
        }

        public void ReturnBook(Book book)
        {
            _borrowedBooks.Remove(book);
            book.RemoveReader(this);
        }

        public override void Greeting()
        {
            base.Greeting();
            if (_borrowedBooks.Count == 0)
            {
                Console.WriteLine("Я ещё не взял ни одной книги в библиотеке.\n");
            }
            else
            {
                Console.WriteLine($"Я сейчас читаю: {string.Join(", ", _borrowedBooks.Select(b => b.Title))}\n");
            }
        }
    }

    class Librarian(string name, int age) : Person(name, age)
    {
        public override void Greeting()
        {
            base.Greeting();
            Console.WriteLine("Я работаю библиотекарем и помогаю находить книги.\n");
        }
    }

    class Book(Author author, string title)
    {
        private Author _author { get; } = author;
        private string _title { get; } = title;
        private readonly List<Reader> _readers = new();

        public Author Author => _author;
        public string Title => _title;
        public IReadOnlyCollection<Reader> Readers => _readers.AsReadOnly();

        public void AddReader(Reader reader)
        {
            if (!_readers.Contains(reader))
                _readers.Add(reader);
        }

        public void RemoveReader(Reader reader) => _readers.Remove(reader);

        public override string ToString() => $"{Title} (автор: {Author.Name})";
    }

    class Library(string name)
    {
        private string _name { get; } = name;
        private readonly List<Person> _persons = new();
        private readonly List<Book> _books = new();

        public string Name => _name;
        public IReadOnlyCollection<Person> Persons => _persons.AsReadOnly();
        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();

        public void AddPerson(Person person)
        {
            if (!_persons.Contains(person))
                _persons.Add(person);
        }

        public void AddBook(Book book)
        {
            if (!_books.Contains(book))
                _books.Add(book);
        }

        public void RemoveBook(Book book) => _books.Remove(book);
    }
}