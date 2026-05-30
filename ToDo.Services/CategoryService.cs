using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ToDo.Core.DTOs;
using ToDo.Core.Entities;
using ToDo.Core.Exceptions;
using ToDo.Core.Interfaces;
using ToDo.Data;

namespace ToDo.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryResponseDto>> GetCategoriesAsync(int userId)
        {
            var categories = await _context.Categories
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CategoryResponseDto>>(categories);
        }

        public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto, int userId)
        {
            var category = _mapper.Map<Category>(dto);
            category.UserId = userId;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task<CategoryResponseDto> UpdateCategoryAsync(int id, CreateCategoryDto dto, int userId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null)
            {
                throw new NotFoundException($"Category with ID {id} was not found or does not belong to you.");
            }

            category.Name = dto.Name;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task DeleteCategoryAsync(int id, int userId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null)
            {
                throw new NotFoundException($"Category with ID {id} was not found or does not belong to you.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}