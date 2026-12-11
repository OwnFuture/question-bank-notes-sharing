using AutoMapper;
using QuestionBank.Api.Domain.Entities;

namespace QuestionBank.Api.Features.Notifications;

public sealed class NotificationMapping : Profile
{
    public NotificationMapping()
    {
        CreateMap<Notification, NotificationDto>();
    }
}
