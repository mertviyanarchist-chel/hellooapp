namespace hellooapp_black;

class Program
{
    static void Main(string[] args)
    {
        SayHello();
        greetWhite();  // теперь вызываем
        greetBlack();  // теперь вызываем
    }

    static void SayHello()
    {
        Console.WriteLine("hello everyone");
    }

    static void greetWhite()
    {
        Console.WriteLine("hello white");
    }

    static void greetBlack()
    {
        Console.WriteLine("hello black");
    }
}