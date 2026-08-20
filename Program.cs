namespace hellooapp_black;

class Program
{
    static void Main(string[] args)
    {
        SayHello();
        // greetWhite(); - пока не вызываем
        // greetBlack(); - пока не вызываем
    }

    static void SayHello()
    {
        Console.WriteLine("hello everyone");
    }

    static void greetWhite()
    {
        Console.WriteLine("hello white");
    }

    // Новая функция для Black
    static void greetBlack()
    {
        Console.WriteLine("hello black");
    }
}