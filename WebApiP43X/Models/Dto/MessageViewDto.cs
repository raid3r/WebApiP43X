namespace WebApiP43X.Models.Dto;

public class MessageViewDto
{
    public int MessageId { get; set; }

    public string MessageText { get; set; }

    public DateOnly AcceptedDate { get; set; }

    public TimeOnly AcceptedTime { get; set; }

    public ClientViewDto Sender { get; set; }

    public ClientViewDto Recipient { get; set; }
}
