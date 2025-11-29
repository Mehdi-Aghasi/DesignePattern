namespace Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Singleton singleton1 = Singleton.GetSingleton();
            Singleton singleton2 = Singleton.GetSingleton();

            Console.WriteLine(singleton1==singleton2);
            Console.WriteLine(singleton1.GetHashCode());
            Console.WriteLine(singleton2.GetHashCode());
        }
    }
}
