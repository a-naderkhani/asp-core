namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("please select sms,mail or call");
            string ss=Console.ReadLine();

            Imassage ffffffff = AGMSG.servicefinal(ss);
            ffffffff.massage();
        }
    }
}
