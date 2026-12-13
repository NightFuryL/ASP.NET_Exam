using Amtlis.DTOs;
using Amtlis.Models;
using AutoMapper;

namespace Amtlis.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Channel, ChannelSummaryDto>();

        CreateMap<Channel, ChannelProfileDto>()
            .ForMember(dest => dest.VideosCount, opt => opt.MapFrom(src => src.Videos.Count))
            .ForMember(dest => dest.IsSubscribed, opt => opt.Ignore())
            .ForMember(dest => dest.IsOwner, opt => opt.Ignore());

        CreateMap<Video, VideoCardDto>()
            .ForMember(dest => dest.ChannelName, opt => opt.MapFrom(src => src.Channel.Name))
            .ForMember(dest => dest.ChannelHandle, opt => opt.MapFrom(src => src.Channel.Handle))
            .ForMember(dest => dest.ChannelAvatarUrl, opt => opt.MapFrom(src => src.Channel.AvatarUrl));

        CreateMap<Video, VideoDetailsDto>()
            .ForMember(dest => dest.ChannelName, opt => opt.MapFrom(src => src.Channel.Name))
            .ForMember(dest => dest.ChannelHandle, opt => opt.MapFrom(src => src.Channel.Handle))
            .ForMember(dest => dest.ChannelAvatarUrl, opt => opt.MapFrom(src => src.Channel.AvatarUrl))
            .ForMember(dest => dest.ChannelSubscribersCount, opt => opt.MapFrom(src => src.Channel.SubscribersCount))
            .ForMember(dest => dest.IsSubscribed, opt => opt.Ignore());

        CreateMap<CreateVideoDto, Video>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.Trim()))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.Description) ? null : src.Description.Trim()))
            .ForMember(dest => dest.VideoUrl, opt => opt.MapFrom(src => src.VideoUrl.Trim()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(_ => false))
            .ForMember(dest => dest.ThumbnailUrl, opt => opt.Ignore());
    }
}
