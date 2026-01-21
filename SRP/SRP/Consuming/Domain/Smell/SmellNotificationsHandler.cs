using SRP.Consuming.Abstraction.Smell;
using SRP.Sourcing.Domain;

namespace SRP.Consuming.Domain.Smell
{
    internal class SmellNotificationsHandler : IApprovalNotificationsHandler
    {
        public void OnApproved(ApprovalRequest request)
        {
            Console.WriteLine($"Email sent:Approval Request {request.Id} has been approved.");
        }

        public void OnCreated(ApprovalRequest request)
        {
            Console.WriteLine($"Email sent:Approval Request {request.Id} has been created.");
        }

        public void OnRejected(ApprovalRequest request)
        {
            Console.WriteLine($"Email sent:Approval Request {request.Id} has been rejected.");
        }
    }
}
