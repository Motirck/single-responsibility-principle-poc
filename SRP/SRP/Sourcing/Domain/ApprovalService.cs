using SRP.Sourcing.Abstraction;

namespace SRP.Sourcing.Domain
{

    /// <summary>
    /// Service responsible for handling approval processes. This class adheres to the Single Responsibility Principle by focusing solely on approval-related functionalities. All methods related to approval requests are encapsulated within this class. 
    ///Dependencies count: 0
    ///Responsibility - clearly defined - approval process management
    /// </summary>
    public class ApprovalServiceGoodOne: IApprovalService, IApprovalEvents
    {        
        Dictionary<int, ApprovalRequest> approvalRequests = [];
        public event Action<ApprovalRequest>? ApprovalRequestChanged;

        public void CreateApprovalRequest(ApprovalRequest request)
        {
            // Store request
            approvalRequests[request.Id] = request;

            // Notify subscribers
            OnApprovalRequestChanged(request);
        }

        public void ApproveRequest(int requestId)
        {
            var request = approvalRequests[requestId];
            request.Status = "Approved";
            OnApprovalRequestChanged(request);
        }

        public void RejectRequest(int requestId)
        {
            var request = approvalRequests[requestId];
            request.Status = "Rejected";
            OnApprovalRequestChanged(request);
        }

        public void OnApprovalRequestChanged(ApprovalRequest updatedRequest)
        {
            ApprovalRequestChanged?.Invoke(updatedRequest);
        }
    }
}
