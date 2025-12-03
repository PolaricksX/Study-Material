using OrderingSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderingSystem.Models
{
    internal class SMSService : INotify
    {
        public int PhoneNumnber { get; set; }
        public bool SendNotification()
        {
            Console.WriteLine($"SMS Sent to {PhoneNumnber}");
            return true;
        }
    }
}
