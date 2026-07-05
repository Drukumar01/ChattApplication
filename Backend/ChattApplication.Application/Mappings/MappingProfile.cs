using AutoMapper;
using ChattApplication.Application.DTOs;
using ChattApplication.Domain.Entities;



namespace ChattApplication.Application.Mappings;


public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));


    // Chat mappings
    CreateMap<Chat, ChatDto>();
    CreateMap<ChatMember, UserDto>()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.User.Id))
        .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
        .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
        .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
        .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName))
        .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User.FullName))
        .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.User.AvatarUrl))
        .ForMember(dest => dest.Bio, opt => opt.MapFrom(src => src.User.Bio))
        .ForMember(dest => dest.IsOnline, opt => opt.MapFrom(src => src.User.IsOnline))
        .ForMember(dest => dest.LastSeen, opt => opt.MapFrom(src => src.User.LastSeen));

    // Message mappings
    CreateMap<Message, MessageDto>()
        .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Sender != null ? src.Sender.FullName : string.Empty))
        .ForMember(dest => dest.SenderAvatarUrl, opt => opt.MapFrom(src => src.Sender != null ? src.Sender.AvatarUrl : null))
        .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
        .ForMember(dest => dest.ReplyToContent, opt => opt.MapFrom(src => src.ReplyTo != null ? src.ReplyTo.Content : null))
        .ForMember(dest => dest.ReplyToSenderName, opt => opt.MapFrom(src => src.ReplyTo != null && src.ReplyTo.Sender != null ? src.ReplyTo.Sender.FullName : null));

    // MessageStatus mapping
    CreateMap<MessageStatus, MessageStatusDto>()
        .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
        .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
}

}