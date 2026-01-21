using SRP.Consuming.Abstraction.Smell;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP.Consuming.Domain.Smell
{
    internal class SmellLogger:IApprovalLogger
    {
        public void LogApprovalAction(int requestId, string action)
        {
            Console.WriteLine($"Approval Request {requestId} has been {action}.");
        }
    }

    internal class SmellSmsSender : ISmsSender
    {
        public void SendSms(string recipient, string message)
        {
            Console.WriteLine($"Sending SMS to {recipient}: {message}");
        }
    }
}
