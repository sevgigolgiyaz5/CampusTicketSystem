using AutoMapper;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;

namespace CampusTicketSystem.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Ticket mappings
            CreateMap<Ticket, TicketDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : ""))
                .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.FullName : ""))
                .ForMember(dest => dest.AssignedToUserName, opt => opt.MapFrom(src => src.AssignedToUser != null ? src.AssignedToUser.FullName : ""))
                .ForMember(dest => dest.CommentCount, opt => opt.MapFrom(src => src.Comments != null ? src.Comments.Count : 0));

            CreateMap<CreateTicketDto, Ticket>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => 
                    string.IsNullOrWhiteSpace(src.Title) 
                        ? (src.Description.Length > 50 ? src.Description.Substring(0, 50) + "..." : src.Description)
                        : src.Title))
                .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId ?? 1))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority ?? TicketPriority.Medium));
            CreateMap<UpdateTicketDto, Ticket>();

            // Comment mappings
            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.FullName : ""));

            CreateMap<CreateCommentDto, Comment>();
            CreateMap<UpdateCommentDto, Comment>();

            // Department mappings
            CreateMap<Department, DepartmentDto>();
            CreateMap<CreateDepartmentDto, Department>();
            CreateMap<UpdateDepartmentDto, Department>();
        }
    }
}
