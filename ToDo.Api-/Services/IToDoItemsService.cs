
using ToDo.Api_.DTOs;

namespace ToDo.Api_.Services
{
    public interface IToDoItemsService
    {
        Task<IEnumerable<ToDoItemDto>> GetAllAsync();

        Task<ToDoItemDto?> GetByIdAsync(int id);

        Task<ToDoItemDto?> AddAsync(CreateToDoItemDto createToDoItemDto);

        Task<bool> DeleteAsync(int id);

        Task<bool> UpdateAsync(int id, UpdateToDoItemDto updateToDoItemDto);
    }
}
