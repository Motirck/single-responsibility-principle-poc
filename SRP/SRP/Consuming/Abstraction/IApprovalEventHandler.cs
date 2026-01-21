using SRP.Sourcing.Domain;

namespace SRP.Consuming.Abstraction
{
    public interface IApprovalEventHandler
    {
        void OnApprovalRequestChanged(ApprovalRequest updatedRequest);
        void Unsubscribe();
    }
}