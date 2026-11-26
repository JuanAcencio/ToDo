
using Microsoft.EntityFrameworkCore.Diagnostics;
using ToDo.Api_.DTOs;
using ToDo.Api_.Models;
using ToDo.Api_.Repositories;

namespace ToDo.Api_.Services
{
    public class ToDoItemsService : IToDoItemsService
    {

        private readonly IRepository<ToDoItem> _repository;

        public ToDoItemsService(IRepository<ToDoItem> repository)
        {
            _repository = repository;
        }

        public async Task<ToDoItemDto?> AddAsync(CreateToDoItemDto createToDoItemDto)
        {
            var toDoItem = new ToDoItem
            {
                Name = createToDoItemDto.Name,
                IsCompleted = false
            };

            await _repository.add(toDoItem);
            await _repository.save();

            var toDoitemDto = new ToDoItemDto
            {
                Id = toDoItem.Id,
                Name = toDoItem.Name,
                IsCompleted = toDoItem.IsCompleted,
            };

            return toDoitemDto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var toDoItem = await _repository.GetById(id);
            if (toDoItem == null)
            {
                return false;
            }

            await _repository.delete(toDoItem);
            await _repository.save();
            return true;
        }

        public async Task<IEnumerable<ToDoItemDto>> GetAllAsync()
        {
            var toDoItems = await _repository.GetAll();
            return toDoItems.Select(i => new ToDoItemDto
            {
                Id = i.Id,
                Name = i.Name,
                IsCompleted = i.IsCompleted,
            });
        }

        public async Task<ToDoItemDto?> GetByIdAsync(int id)
        {
            var toDoItem = await _repository.GetById(id);
            if (toDoItem == null)
            {
                return null;
            }
            return new ToDoItemDto
            {
                Id = toDoItem.Id,
                Name = toDoItem.Name,
                IsCompleted = toDoItem.IsCompleted
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateToDoItemDto updateToDoItemDto)
        {

            var toDoItem = await _repository.GetById(id);
            if (toDoItem == null)
            {
                return false;
            }
            toDoItem.Name = updateToDoItemDto.Name;
            toDoItem.IsCompleted = updateToDoItemDto.IsCompleted;
            await _repository.update(toDoItem);
            await _repository.save();
            return true;
        }
    }
}
