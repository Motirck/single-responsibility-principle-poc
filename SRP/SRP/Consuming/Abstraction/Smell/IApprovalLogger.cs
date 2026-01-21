using SRP.Sourcing.Domain;

namespace SRP.Consuming.Abstraction.Smell
{
    public interface IApprovalLogger
    {
        void LogApprovalAction(int requestId, string action);
    }
}