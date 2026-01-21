using SRP.Sourcing.Domain;

namespace SRP.Sourcing.Abstraction
{
    public interface IApprovalService
    {
        void CreateApprovalRequest(ApprovalRequest request);
        void ApproveRequest(int requestId);
        void RejectRequest(int requestId);
    }
}