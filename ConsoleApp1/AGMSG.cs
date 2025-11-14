using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public static class AGMSG
    {
        public static Imassage servicefinal(string s)
        {
            return s switch
            {
                "sms" => new SmsMessage(),
                "email" => new EmailMessage(),
                "call" => new CallMessage(),
                _ => throw new Exception("errrrrrrrror"),
            };
        }
    }
}
