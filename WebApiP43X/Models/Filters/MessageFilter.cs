namespace WebApiP43X.Models.Filters;


public class MessageFilter
{
    /// <summary>
    /// Фільтр по адресі відправника (часткове входження)
    /// </summary>
    public string? From { get; set; }
    /// <summary>
    /// Фільтр по адресі отримувача (часткове входження)
    /// </summary>
    public string? To { get; set; }

    /// <summary>
    /// Фільтр по Даті відправлення повідомлення (лише повідомлення відправлені у цю дату)
    /// </summary>
    public DateTime? Date { get; set; }
    /// <summary>
    /// Фільтр по тексту повідомлення (часткове входження тексту)
    /// </summary>
    public string? Text { get; set; }
}
