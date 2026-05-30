using AutoMapper;
using ToDo.Core.Entities;
using ToDo.Core.DTOs;

namespace ToDo.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Из сущности БД в красивый ответ для фронтенда
            CreateMap<TaskItem, TaskResponseDto>()
                .ForMember(dest => dest.CategoryName,
                           opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));

            // Из входящего DTO в сущность для базы данных
            CreateMap<CreateTaskDto, TaskItem>();

            CreateMap<Category, CategoryResponseDto>();
            CreateMap<CreateCategoryDto, Category>();

            CreateMap<UpdateTaskDto, TaskItem>();
        }
    }
}