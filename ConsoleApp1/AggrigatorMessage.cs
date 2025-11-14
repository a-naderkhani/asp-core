using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class AggrigatorMessage
    {
        private readonly Imassage _msg;
        public AggrigatorMessage(Imassage msg)
        {
            _msg = msg;
        }
        public void ShowMessage()
        {
            _msg.massage();
        }
    }
}
