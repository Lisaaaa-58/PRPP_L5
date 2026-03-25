// Book.cs
public class Book
{
    public string title = "Неизвестно";
    public int pages;

    public void GetInfo()
    {
        Console.WriteLine($"Книга: {title}, страниц: {pages}");
    }
}

// Student.cs
public class Student
{
    public string name;
    public int age;

    public Student()  // Без параметров
    {
        name = "Иван";
        age = 18;
    }

    public Student(string name) : this(name, 18)  // Один параметр, вызывает третий конструктор
    {
    }

    public Student(string name, int age)  // Два параметра
    {
        this.name = name;
        this.age = age;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {name}, Возраст: {age}");
    }
}

// Car.cs
public class Car
{
    public string brand = "Unknown";
    public string model = "Unknown";
    public int year = 2000;

    public Car() { }  // Пустой конструктор
}

// Triangle.cs
public class Triangle
{
    public double a, b, c;

    public Triangle(double a, double b, double c)
    {
        this.a = a;  // this разрешает конфликт имен
        this.b = b;
        this.c = c;
    }

    public bool IsValid()
    {
        return (a + b > c) && (a + c > b) && (b + c > a);
    }

    public void PrintSides()
    {
        Console.WriteLine($"Стороны: a = {a}, b = {b}, c = {c}");
    }
}

// Point.cs
public class Point
{
    public int X = 0;
    public int Y = 0;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Deconstruct(out int x, out int y)
    {
        x = X;
        y = Y;
    }
}

// Program.cs - единственный файл с точкой входа
class Program
{
    static void Main(string[] args)
    {
        // === Book ===
        Book book1 = new Book();
        book1.title = "Война и мир";
        book1.pages = 1200;

        Book book2 = new Book();
        book2.title = "1984";
        book2.pages = 300;

        Book book3 = new Book();
        book3.pages = 500;  // title остается "Неизвестно"

        book1.GetInfo();
        book2.GetInfo();
        book3.GetInfo();

        Console.WriteLine();

        // === Student ===
        Student s1 = new Student();
        s1.PrintInfo();

        Student s2 = new Student("Петр");
        s2.PrintInfo();

        Student s3 = new Student("Мария", 20);
        s3.PrintInfo();

        Console.WriteLine();

        // === Car ===
        Car car1 = new Car { brand = "Toyota", model = "Camry", year = 2020 };
        Car car2 = new Car { brand = "BMW", model = "X5", year = 2022 };
        Car car3 = new Car { brand = "Lada", model = "Vesta" };  // year = 2000 по умолчанию

        Console.WriteLine($"Car1: {car1.brand} {car1.model}, {car1.year}");
        Console.WriteLine($"Car2: {car2.brand} {car2.model}, {car2.year}");
        Console.WriteLine($"Car3: {car3.brand} {car3.model}, {car3.year}");

        Console.WriteLine();

        // === Triangle ===
        Triangle triangle = new Triangle(3, 4, 5);
        triangle.PrintSides();
        Console.WriteLine($"Треугольник валиден: {triangle.IsValid()}");

        Console.WriteLine();

        // === Point ===
        Point point1 = new Point(10, 20);
        (int x, int y) = point1;           // Получаем обе координаты
        Console.WriteLine($"X: {x}, Y: {y}");

        Point point2 = new Point(5, 7);
        (_, int yOnly) = point2;           // Игнорируем X, получаем только Y
        Console.WriteLine($"Y только: {yOnly}");
    }
}