using System.ComponentModel.DataAnnotations;

namespace WebApiP43X.Models.Dto;

public class ClientCreateDto
{
    [Required(ErrorMessage = "Поле 'FirstName' є обов'язковим.")]
    [MaxLength(100, ErrorMessage = "Поле 'FirstName' не може перевищувати 100 символів.")]
    public string FirstName { get; set; }
    [Required(ErrorMessage = "Поле 'LastName' є обов'язковим.")]
    [MaxLength(100, ErrorMessage = "Поле 'LastName' не може перевищувати 100 символів.")]
    public string LastName { get; set; }
    [Required(ErrorMessage = "Поле 'Email' є обов'язковим.")]
    [EmailAddress(ErrorMessage = "Поле 'Email' повинно бути дійсною email адресою.")]
    public string Email { get; set; }
}
