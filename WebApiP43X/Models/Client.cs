namespace WebApiP43X.Models;

public class Client
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public virtual ICollection<Message> MessagesFrom { get; set; } = new List<Message>();
    public virtual ICollection<Message> MessagesTo { get; set; } = new List<Message>();
}

/*
         Message * - 1 Client (відправник)

         Message * - 1 Client (отримувач)
 */ 