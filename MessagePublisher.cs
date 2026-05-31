using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KontolnaRObota
{
    internal class MessagePublisher
    {
        public delegate void MessageHandler(string input);
        public event MessageHandler MessageSended;

        public void Send(string input)
        {
            MessageSended?.Invoke(input);
        }
    }
}
