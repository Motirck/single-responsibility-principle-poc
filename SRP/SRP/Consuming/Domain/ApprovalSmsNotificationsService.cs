using SRP.Consuming.Abstraction;
using SRP.Consuming.Abstraction.Smell;
using SRP.Sourcing.Abstraction;
using SRP.Sourcing.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP.Consuming.Domain
{
    internal class ApprovalSmsNotificationsService : IApprovalEventHandler
    {
        private readonly IApprovalEvents approvalEventsSource;
        public ApprovalSmsNotificationsService(IApprovalEvents approvalEventsSource)
        {
            this.approvalEventsSource = approvalEventsSource;
            this.approvalEventsSource.ApprovalRequestChanged += OnApprovalRequestChanged;
        }
        public void OnApprovalRequestChanged(ApprovalRequest updatedRequest)
        {
            if(updatedRequest != null)
            {
                switch (updatedRequest.Status)
                {
                    case "Approved":
                        SendSms($"SMS sent: Approval Request {updatedRequest.Id} has been approved.");
                        break;
                    case "Rejected":
                        SendSms($"SMS sent: Approval Request {updatedRequest.Id} has been rejected.");
                        break;                    
                }
            }
        }

        public void Unsubscribe()
        {
            this.approvalEventsSource.ApprovalRequestChanged += OnApprovalRequestChanged;
        }

        private void SendSms(string message)
        {
            Console.WriteLine(message);
        }
    }
}
