using SRP.Sourcing.Domain;

namespace SRP.Sourcing.Abstraction
{
    public interface IApprovalEvents
    {       
        event Action<ApprovalRequest> ApprovalRequestChanged;
    }
}