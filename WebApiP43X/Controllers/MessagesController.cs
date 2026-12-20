using Microsoft.AspNetCore.Mvc;
using WebApiP43X.Models.Filters;
using WebApiP43X.Models;
using WebApiP43X.Models.Dto;
using System.ComponentModel;
using WebApiP43X.Models.Mapping;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace WebApiP43X.Controllers;

[ApiController]
[Route("api/[controller]")] // api/messages   WWW.EXAMPLE.COM/api/messages = www.example.com/API/MESSAGES
public class MessagesController(
    ApiDbContext dbContext,
    IMapper mapper
    ) : ControllerBase
{
    /// <summary>
    /// Отримати всі повідомлення
    /// </summary>
    /// <returns>Масив повідомлень</returns>
    [ProducesResponseType(typeof(IEnumerable<MessageViewDto>), StatusCodes.Status200OK, Description = "Масив повідомлень")]
    [HttpGet]
    public async Task<IActionResult> GetAllMessages()
    {
        // Отримати всі повідомлення з бази даних разом з інформацією про відправника та отримувача
        var messages = await dbContext.Messages
            .Include(m => m.From)
            .Include(m => m.To)
            .ToListAsync();

        // Використовуємо AutoMapper для перетворення моделей Message у DTO MessageViewDto
        var messagesViewDto = messages.Select(m => mapper.Map<MessageViewDto>(m)).ToList();

        // Повертаємо масив DTO повідомлень у відповіді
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
        // Отримати повідомлення з бази даних за ідентифікатором разом з інформацією про відправника та отримувача
        var message = await dbContext.Messages
            .Include(m => m.From)
            .Include(m => m.To)
            .FirstOrDefaultAsync(m => m.Id == id);

        // Якщо повідомлення не знайдено, повертаємо 404 Not Found
        if (message == null)
        {
            return NotFound();
        }
        // Використовуємо AutoMapper для перетворення моделі Message у DTO MessageViewDto
        var messageViewDto = mapper.Map<MessageViewDto>(message);

        // Повертаємо DTO повідомлення у відповіді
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
        // Отримати повідомлення з бази даних, де адреса відправника відповідає вказаній адресі
        // SELECT * FROM Messages WHERE From.Email = @from
        var filteredMessages = await dbContext.Messages
            .Include(m => m.From)
            .Include(m => m.To)
            .Where(m => m.From.Email.Equals(from))
            .ToListAsync();

        // Використовуємо AutoMapper для перетворення моделей Message у DTO MessageViewDto
        var filteredMessagesViewDto = filteredMessages.Select(m => mapper.Map<MessageViewDto>(m)).ToList();

        // Повертаємо масив DTO повідомлень у відповіді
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
        // встановлюємо дату та час створення повідомлення  
        message.DateTime = DateTime.Now;

        // додати повідомлення у контекст бази даних
        await dbContext.Messages.AddAsync(message);
        // зберігаємо зміни у базі даних
        await dbContext.SaveChangesAsync();

        // перетворюємо модель повідомлення у DTO для відповіді
        var messageViewDto = mapper.Map<MessageViewDto>(message);

        // повертаємо відповідь з кодом 201 Created та DTO повідомлення
        return Created($"/api/messages/{message.Id}", messageViewDto);
    }

    [HttpDelete("{id:int}")]// /api/messages/1
    public async Task<IActionResult> DeleteMessage([FromRoute] int id)
    {
        // Отримати повідомлення з бази даних за ідентифікатором
        var message = await dbContext.Messages.FindAsync(id);

        // Якщо повідомлення не знайдено, повертаємо 404 Not Found
        if (message == null)
        {
            return NotFound(); // 404
        }

        // Видалити повідомлення з контексту бази даних
        dbContext.Messages.Remove(message);
        // Зберегти зміни у базі даних
        await dbContext.SaveChangesAsync();

        // Повертаємо відповідь з кодом 204 No Content, що означає успішне видалення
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
        // Створимо об'єкт IQueryable (для налаштування фільтра)
        var query = dbContext.Messages
            .Include(m => m.From)
            .Include(m => m.To)
            .AsQueryable();

        // Налаштовуємо фільтр відповідно до параметрів, що передані у запиті

        if (!string.IsNullOrEmpty(filter.From))
        {
            query = query.Where(m => m.From.Email.Equals(filter.From));
        }

        if (!string.IsNullOrEmpty(filter.To))
        {
            query = query.Where(m => m.To.Email.Equals(filter.To));
        }

        if (filter.Date.HasValue)
        {
            query = query.Where(m => m.DateTime.Date == filter.Date.Value.Date);
        }

        if (!string.IsNullOrEmpty(filter.Text))
        {
            query = query.Where(m => m.Text.Contains(filter.Text));
        }

        // Виконуємо запит до бази даних та отримуємо відфільтровані повідомлення
        var filteredMessages = await query.ToListAsync();

        // Використовуємо AutoMapper для перетворення моделей Message у DTO MessageViewDto
        var filteredMessagesViewDto = filteredMessages.Select(m => mapper.Map<MessageViewDto>(m)).ToList();

        // Повертаємо масив DTO повідомлень у відповіді
        return Ok(filteredMessagesViewDto);
    
    }

}

 