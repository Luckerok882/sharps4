namespace KontolnaRObota
{
    internal class Program
    {
        static void Main(string[] args)
        {

            File.WriteAllText("resultPD2X.txt", "");

            TextClass.ProcessFile(TextClass.FileToUpperCase);
            TextClass.ProcessFile(TextClass.CharCount);
            TextClass.ProcessFile(TextClass.WordsCount);



            MessagePublisher messagePublisher = new MessagePublisher();
            FileLogger logger = new FileLogger();
            logger.Subscribe(messagePublisher);


            for (int i = 0; i < 4; i++)
            {
                Console.Write("Введіть текст: ");
                string input = Console.ReadLine();

                messagePublisher.Send(input);

            }
        }
    }
}
