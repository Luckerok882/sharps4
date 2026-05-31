using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KontolnaRObota
{
    internal class FileLogger
    {
        private const string resultPath = "resultPD2X.txt";
        public void Subscribe(MessagePublisher publisher)
        {
            publisher.MessageSended += LogMessage;
        }

        public void LogMessage(string input)
        {
            using (StreamWriter sr = new StreamWriter(resultPath, true))
            {
                sr.WriteLine($"[{DateTime.Now.ToString("HH:mm")}]: {input}");
                sr.WriteLine("----");
            }
        }
    }
}
