using System;
using System.Collections.Generic;
using System.Text;

namespace SMT_Lab16_DependencyInjectionDP_061
{
        public class SmsSender : IMessageSender
        {
            public void SendMessage(string message)
            {
                Console.WriteLine("SMS: " + message);
            }
        }
    
}
