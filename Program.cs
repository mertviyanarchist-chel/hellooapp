namespace hellooapp_black;

class Program
{
    static void Main(string[] args)
    {
        SayHello();
        // greetWhite(); - пока не вызываем
    }

    static void SayHello()
    {
        Console.WriteLine("hello everyone");  // было "hello"
    }

    // Новая функция для White
    static void greetWhite()
    {
        Console.WriteLine("hello white");
    }
}