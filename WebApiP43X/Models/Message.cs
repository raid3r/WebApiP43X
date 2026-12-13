using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebApiP43X.Models;

public class Message
{
    public int Id { get; set; }
    public Client From { get; set; }
    public Client To { get; set; }
    public string Text { get; set; }
    public DateTime DateTime { get; set; } = DateTime.Now;
}
