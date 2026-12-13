using Microsoft.AspNetCore.Mvc;
using WebApiP43X.Models.Filters;
using WebApiP43X.Models;
using WebApiP43X.Models.Dto;
using System.ComponentModel;
using WebApiP43X.Models.Mapping;
using AutoMapper;

namespace WebApiP43X.Controllers;

[ApiController]
[Route("api/[controller]")] // api/messages   WWW.EXAMPLE.COM/api/messages = www.example.com/API/MESSAGES
public class MessagesController(IMapper mapper) : ControllerBase
{
    private static List<Message> messages = new List<Message>();

    /// <summary>
    /// Отримати всі повідомлення
    /// </summary>
    /// <returns>Масив повідомлень</returns>
    [ProducesResponseType(typeof(IEnumerable<MessageViewDto>), StatusCodes.Status200OK, Description = "Масив повідомлень")]
    [HttpGet]
    public async Task<IActionResult> GetAllMessages()
    {
        var messagesViewDto = messages.Select(m => mapper.Map<MessageViewDto>(m)).ToList();

        return Ok(messagesViewDto);
    }

    /// <summary>
    /// Отримати повідомлення за ідентифікатором
    /// </summary>
    /// <param name="id">Ідентифікатор повідомлення</param>
    /// <returns>Повідомлення або 404, якщо не знайдено</returns>
    [ProducesResponseType(typeof(MessageViewDto), StatusCodes.Status200OK, Description = "Повідомлення знайдено")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Повідомлення не знайдено")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMessageById([FromRoute] int id)
    {
        var message = messages.FirstOrDefault(m => m.Id == id);
        if (message == null)
        {
            return NotFound();
        }
        
        var messageViewDto = mapper.Map<MessageViewDto>(message);
        return Ok(messageViewDto);
    }

    /// <summary>
    /// Отримати повідомлення відправлені від адреси
    /// </summary>
    /// <param name="from">Адреса відправника</param>
    /// <returns>Масив повідомлень відправлених від вказаної адреси</returns>
    [HttpGet("from/{from}")]
    [ProducesResponseType(typeof(IEnumerable<MessageViewDto>), StatusCodes.Status200OK, Description = "Масив повідомлень відправлених від вказаної адреси")]
    public async Task<IActionResult> GetMessagesByFrom([FromRoute] string from)
    {
        var filteredMessages = messages.Where(m => m.From.Email.Equals(from, StringComparison.OrdinalIgnoreCase)).ToList();

        var filteredMessagesViewDto = filteredMessages.Select(m => mapper.Map<MessageViewDto>(m)).ToList();

        return Ok(filteredMessagesViewDto);
    }

    /// <summary>
    /// Створити нове повідомлення
    /// </summary>
    /// <param name="messageCreateDto">DTO модель для створення повідомлення</param>
    /// <returns></returns>
    [ProducesResponseType(typeof(MessageViewDto), StatusCodes.Status201Created, Description = "Повідомлення створено")]
    //BadRequest - 400
    [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Невірний запит")]
    [HttpPost]
    public async Task<IActionResult> CreateMessage([FromBody] MessageCreateDto messageCreateDto)
    {
        // mapping DTO (вхідну) to model
        var message = mapper.Map<Message>(messageCreateDto);

        // Додати повідомлення до списку та встановити унікальний ідентифікатор
        message.Id = messages.Count > 0 ? messages.Max(m => m.Id) + 1 : 1;
        message.DateTime = DateTime.Now;
        messages.Add(message);

        // mapping model to DTO (вихідну)
        var messageViewDto = mapper.Map<MessageViewDto>(message);
            
        return Created($"/api/messages/{message.Id}", messageViewDto);
    }

    [HttpDelete("{id:int}")]// /api/messages/1
    public async Task<IActionResult> DeleteMessage([FromRoute] int id)
    {
        var message = messages.FirstOrDefault(m => m.Id == id);
        if (message == null)
        {
            return NotFound(); // 404
        }
        messages.Remove(message);
        return NoContent(); // 204
    }

    /// <summary>
    /// Отримати повідомлення відфільтровані відповідно до фільтра
    /// </summary>
    /// <param name="filter">Фільтр</param>
    /// <returns>Масив повідомлень, що відповідають фільтру</returns>
    [ProducesResponseType(typeof(IEnumerable<MessageViewDto>), StatusCodes.Status200OK, Description = "Масив повідомлень, що відповідають фільтру")]
    [HttpGet("filter")]
    public async Task<IActionResult> FilterMessages([FromQuery] MessageFilter filter)
    {
        var filteredMessages = messages.AsQueryable();

        if (!string.IsNullOrEmpty(filter.From))
        {
            filteredMessages = filteredMessages.Where(m => m.From.Email.Equals(filter.From, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.Date.HasValue)
        {
            filteredMessages = filteredMessages.Where(m => m.DateTime.Date == filter.Date.Value.Date);
        }

        if (!string.IsNullOrEmpty(filter.Text))
        {
            filteredMessages = filteredMessages.Where(m => m.Text.Contains(filter.Text, StringComparison.OrdinalIgnoreCase));
        }

        return Ok(filteredMessages.Select(m => mapper.Map<MessageViewDto>(m)).ToList());
    
    }

}

 