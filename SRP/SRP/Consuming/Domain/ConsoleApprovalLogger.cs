using SRP.Consuming.Abstraction;
using SRP.Sourcing.Abstraction;
using SRP.Sourcing.Domain;

namespace SRP.Consuming.Domain
{
    /// <summary>
    /// Provides functionality for managing and sending notifications within the application.
    /// </summary>
    public class ConsoleApprovalLogger : IApprovalEventHandler
    {
        private readonly IApprovalEvents approvalEventsSource;

        public ConsoleApprovalLogger(IApprovalEvents approvalEventsSource)
        {
            this.approvalEventsSource = approvalEventsSource;
            this.approvalEventsSource.ApprovalRequestChanged += OnApprovalRequestChanged;
        }

        public void OnApprovalRequestChanged(ApprovalRequest updatedRequest)
        {
            if (updatedRequest != null)
            {
                var consoleColor = GetFontColorDependingOnStatus(updatedRequest.Status);
                Console.ForegroundColor = consoleColor;
                Console.WriteLine($"Approval Request Updated: ID={updatedRequest.Id}, Requester={updatedRequest.Requester}, Status={updatedRequest.Status}, SubmittedAt={updatedRequest.SubmittedAt}, Details={updatedRequest.Details}");
                Console.ResetColor();
            }
        }

        public void Unsubscribe()
        {
            this.approvalEventsSource.ApprovalRequestChanged -= OnApprovalRequestChanged;
        }

        private ConsoleColor GetFontColorDependingOnStatus(string status)
        {
            return status switch
            {
                "Approved" => ConsoleColor.Green,
                "Rejected" => ConsoleColor.Red,
                "Pending" => ConsoleColor.Yellow,
                _ => ConsoleColor.White,
            };
        }
    }
}
