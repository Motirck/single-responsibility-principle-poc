using SRP.Consuming.Abstraction.Smell;
using SRP.Sourcing.Abstraction;

namespace SRP.Sourcing.Domain
{
    public class ApprovalServiceSmellOne : IApprovalService
    {
        /// <summary>
        /// Injecting dependencies one-by-one leads to high coupling and violates the Single Responsibility Principle.
        /// </summary>
        /// <param name="notificationsHandler"></param>
        /// <param name="logger"></param>
        public ApprovalServiceSmellOne(IApprovalNotificationsHandler notificationsHandler, IApprovalLogger logger
            , ISmsSender smsSender
            )
        {
            NotificationsHandler = notificationsHandler;
            Logger = logger;
            this.smsSender = smsSender;
        }

        Dictionary<int, ApprovalRequest> approvalRequests = [];

        public IApprovalNotificationsHandler NotificationsHandler { get; }
        public IApprovalLogger Logger { get; }

        public ISmsSender smsSender { get; }

        // Create approval process
        public void CreateApprovalRequest(ApprovalRequest request)
        {
            // Store request
            approvalRequests[request.Id] = request;

            // Log creation !!             
            Logger.LogApprovalAction(request.Id, "Created");
            // Notify creation
            NotificationsHandler.OnCreated(request);


        }
        // Approve request
        public void ApproveRequest(int requestId)
        {
            var request = approvalRequests[requestId];
            request.Status = "Approved";

            Logger.LogApprovalAction(request.Id, "Approved");
            NotificationsHandler.OnApproved(request);

            // add cwr sync 
            // sms notification
             smsSender.SendSms(request.Requester, "THIS IS SMS!!! Your request has been approved.");
        }
        // Reject request
        public void RejectRequest(int requestId)
        {
            var request = approvalRequests[requestId];
            request.Status = "Rejected";

            Logger.LogApprovalAction(request.Id, "Rejected");
            NotificationsHandler.OnRejected(request);

            // sms notification
            // smsSender.SendSms(request.Requester, "Your request has been rejected.");
        }
    }
}
