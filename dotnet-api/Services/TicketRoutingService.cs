namespace DotnetApi.Services;

public sealed class TicketRoutingService
{
    public string GetAssignedTeam(string category) => category switch
    {
        "Refund" => "Billing Team",
        "Complaint" => "Customer Success Team",
        "Technical Issue" => "Technical Support Team",
        "Inquiry" => "General Support Team",
        _ => "General Support Team"
    };
}
