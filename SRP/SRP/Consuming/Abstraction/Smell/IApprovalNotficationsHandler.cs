using SRP.Sourcing.Domain;

namespace SRP.Consuming.Abstraction.Smell
{
    public interface IApprovalNotificationsHandler
    {
        void OnCreated(ApprovalRequest request);
        void OnApproved(ApprovalRequest request);
        void OnRejected(ApprovalRequest request);
    }

    public interface ISmsSender
    {
        void SendSms(string recipient, string message);
    }
}