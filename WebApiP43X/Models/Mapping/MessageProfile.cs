using AutoMapper;
using WebApiP43X.Models;
using WebApiP43X.Models.Dto;

namespace WebApiP43X.Models.Mapping;

public class ClientProfile : Profile
{
    public ClientProfile()
    {
        CreateMap<Client, ClientViewDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

        CreateMap<ClientCreateDto, Client>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

    }
}
public class MessageProfile : Profile
{
    public MessageProfile()
    {
        /*
             * dest - MessageViewDto - об'єкт призначення в який ми перетворюємо дані
             * src - Message - об'єкт джерела з якого ми беремо дані
             * 
             * Перший параметр ForMember - це властивість об'єкта призначення (MessageViewDto)
             * Другий параметр MapFrom - це властивість об'єкта джерела (Message)
             */
        CreateMap<Message, MessageViewDto>()
            .ForMember(dest => dest.MessageId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Sender, opt => opt.MapFrom(src => src.From))
            .ForMember(dest => dest.Recipient, opt => opt.MapFrom(src => src.To))
            .ForMember(dest => dest.MessageText, opt => opt.MapFrom(src => src.Text))
            .ForMember(dest => dest.AcceptedDate, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateTime)))
            .ForMember(dest => dest.AcceptedTime, opt => opt.MapFrom(src => TimeOnly.FromDateTime(src.DateTime)));

        /*
         * dest - Message - об'єкт призначення в який ми перетворюємо дані
         * src - MessageCreateDto - об'єкт джерела з якого ми беремо дані
         * 
         * Перший параметр ForMember - це властивість об'єкта призначення (Message)
         * Другий параметр MapFrom - це властивість об'єкта джерела (MessageCreateDto)
         */
        CreateMap<MessageCreateDto, Message>()
            .ForMember(dest => dest.From, opt => opt.MapFrom(src => src.From))
            .ForMember(dest => dest.To, opt => opt.MapFrom(src => src.To))
            .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Text))
            .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => DateTime.Now));

    }
}