class Streams
{
    public static void Main(string[] args)
    {
        for (int i = 0; i < 10; i++)
        {
            Thread thread = new Thread(InfoThread);
            thread.Start(i);
        }
        Console.WriteLine("");
    }
    
    public static void InfoThread(object num)
    {
        int i = (int)num;
        Console.WriteLine($"{i} поток начал свою работу");
        Thread.Sleep(3000);
        Console.WriteLine($"{i} поток завершил работу");
    }
}
