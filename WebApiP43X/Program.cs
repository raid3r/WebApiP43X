using WebApiP43X.Models;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(o => { }, typeof(Program));


builder.Services.AddControllers();
// сервер сам собі документує /openapi/v1.json
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapControllers();

app.MapOpenApi();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/openapi/v1.json", "WebApiP43X API V1");
    o.RoutePrefix = ""; // https://localhost:7109
});


/*
GET /api/messages      - перегляд усіх
GET /api/messages/{id:int} - перегляд одного
GET /api/messages/from/{from} - перегляд повідомлень від одного відправника
GET /api/messages/filter?from={from}&date={date} - фільтрація повідомлень за відправником та датою
POST /api/messages - додавання
DELETE /api/messages/{id:int} - видалення одного
  
 * 
 */



app.Run();


/*
 

Створити проєкт веб-апі

Для відравки та перегляду повідомлень

повдомлення (модель)
- ід
- від кого (адреса)
- текст повідомлення
- дата час


реалізувати методи отримання усіх повідомлень, отримання одного повідомлення, повідомленнь від одного відправника (параметр адреса)
видалення повідомленян по ід

стоврити http файл з тестами методів щоб продемонтрувати як вони працюють

GET /api/messages      - перегляд усіх
GET /api/messages/{id:int} - перегляд одного
POST /api/messages - додавання
DELETE /api/messages/{id:int} - видалення одного
GET /api/messages/from/{from} - перегляд повідомлень від одного відправника
  
MVC - Model View Controller

---

DTO (Data transfer object)


клас Message


Сценарії використання:


модель для таблці бази даних (збереження даних) ++
- 

отримання даних від користувача (вхід) +
 - DTO вхідний

відповідь користувачу (вихід) +
- DTO вихідний


DTO вхідний -> модель бази даних -> DTO вихідний
           mapping              mapping

                id                  message_id
- author        from                
- recipient ->  to            ->    to_email
- content       text                message_text
                dateTime            accepted_date
                					accepted_time
                ....                ...

 */