using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace WebApiP43X.Models.Dto;

/// <summary>
/// Вхідна DTO модель для даних для метотоду створення повідомлення контролера 
/// </summary>
public class MessageCreateDto
{
    [Required(ErrorMessage = "Поле 'From' є обов'язковим.")]
    public ClientCreateDto From { get; set; }

    [Required(ErrorMessage = "Поле 'To' є обов'язковим.")]
    public ClientCreateDto To { get; set; }

    /// <summary>
    /// Текст повідомлення
    /// </summary>
    [Required(ErrorMessage = "Поле 'Text' є обов'язковим.")]
    [MaxLength(1000, ErrorMessage = "Поле 'Text' не може перевищувати 1000 символів.")]
    public string Text { get; set; }
}
