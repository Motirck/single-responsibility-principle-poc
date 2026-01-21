using SRP.Consuming.Abstraction;
using SRP.Consuming.Domain;
using SRP.Consuming.Domain.Smell;
using SRP.Sourcing.Abstraction;
using SRP.Sourcing.Domain;

// smell case:




// use the approval service
var requestDoesNotSmell = new ApprovalRequest
{
    Id = 10,
    Requester = "John Doe",
    Status = "Pending",
    SubmittedAt = DateTime.Now,
    Details = "Requesting approval for budget increase."
};
var approvalServiceActuallySmells = new ApprovalServiceSmellOne(new SmellNotificationsHandler(), new SmellLogger()
    , new SmellSmsSender()
    );
approvalServiceActuallySmells.CreateApprovalRequest(requestDoesNotSmell);
approvalServiceActuallySmells.ApproveRequest(10);
approvalServiceActuallySmells.RejectRequest(10);

Console.WriteLine("\n\n------------------\n\n");







/// good case:

/// IoC
IApprovalService approvalService = new ApprovalServiceGoodOne();

IApprovalEvents approvalEventsSource = (IApprovalEvents)approvalService;


IApprovalEventHandler consoleLogger = new ConsoleApprovalLogger(approvalEventsSource);
IApprovalEventHandler notificationsService = new ApprovalNotificationsService(approvalEventsSource);
IApprovalEventHandler smsNotificationsService = new ApprovalSmsNotificationsService(approvalEventsSource);
;
IApprovalEventHandler cwrService = new CWRSync(approvalEventsSource);
// use the approval service
var request = new ApprovalRequest
{
    Id = 1,
    Requester = "John Doe",
    Status = "Pending",
    SubmittedAt = DateTime.Now,
    Details = "Requesting approval for budget increase."
};

approvalService.CreateApprovalRequest(request);
approvalService.ApproveRequest(1);
approvalService.RejectRequest(1);


consoleLogger.Unsubscribe();
notificationsService.Unsubscribe();
smsNotificationsService.Unsubscribe();
cwrService.Unsubscribe();

// how to send sms to the requester when approved/rejected?