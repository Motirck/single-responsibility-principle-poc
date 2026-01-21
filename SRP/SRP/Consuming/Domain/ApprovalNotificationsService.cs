using SRP.Consuming.Abstraction;
using SRP.Sourcing.Abstraction;
using SRP.Sourcing.Domain;

namespace SRP.Consuming.Domain
{
    /// <summary>
    /// Provides functionality for managing and sending notifications within the application.
    /// </summary>
    public class ApprovalNotificationsService: IApprovalEventHandler
    {
        private readonly IApprovalEvents approvalEventsSource;

        public ApprovalNotificationsService(IApprovalEvents approvalEventsSource)
        {
            this.approvalEventsSource = approvalEventsSource;
            this.approvalEventsSource.ApprovalRequestChanged += OnApprovalRequestChanged;
        }

        public void OnApprovalRequestChanged(ApprovalRequest updatedRequest)
        {
            if (updatedRequest != null)
            {
                if(updatedRequest.Status == "Approved" || updatedRequest.Status == "Rejected")
                    Console.WriteLine($"[Notification] Approval Request Updated: ID={updatedRequest.Id}, Requester={updatedRequest.Requester}, Status={updatedRequest.Status}");
                else
                    Console.WriteLine($"[Notification] Approval Request is still pending: ID={updatedRequest.Id}, Requester={updatedRequest.Requester}");
            }
        }

        public void Unsubscribe()
        {
            this.approvalEventsSource.ApprovalRequestChanged -= OnApprovalRequestChanged;
        }
    }

    public class CWRSync : IApprovalEventHandler
    {
        private readonly IApprovalEvents approvalEventsSource;
        public CWRSync(IApprovalEvents approvalEventsSource)
        {
            this.approvalEventsSource = approvalEventsSource;
            this.approvalEventsSource.ApprovalRequestChanged += OnApprovalRequestChanged;
        }
        public void OnApprovalRequestChanged(ApprovalRequest updatedRequest)
        {
            if (updatedRequest != null)
            {
                if (updatedRequest.Status == "Approved")
                    Console.WriteLine($"CWR SYNC PROCESS");
            }
        }
        public void Unsubscribe()
        {
            this.approvalEventsSource.ApprovalRequestChanged -= OnApprovalRequestChanged;
        }
    }
}
