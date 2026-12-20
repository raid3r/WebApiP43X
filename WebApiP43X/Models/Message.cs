using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiP43X.Models;

public class Message
{
    public int Id { get; set; }

    public int FromId { get; set; }
    [ForeignKey("FromId")]
    public virtual Client From { get; set; }
    public int ToId { get; set; }
    [ForeignKey("ToId")]    
    public virtual Client To { get; set; }
    public string Text { get; set; }
    public DateTime DateTime { get; set; } = DateTime.Now;
}
