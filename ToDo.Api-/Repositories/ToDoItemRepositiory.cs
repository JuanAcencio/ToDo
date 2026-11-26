using Microsoft.EntityFrameworkCore;
using ToDo.Api_.Data;
using ToDo.Api_.Models;

namespace ToDo.Api_.Repositories
{
    public class ToDoItemRepositiory : IRepository<ToDoItem>
    {

        private readonly AppDbContext _dbContext;

        public ToDoItemRepositiory(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task add(ToDoItem item)
        {
          await _dbContext.ToDoItems.AddAsync(item);
        }

        public  Task  delete(ToDoItem item)
        {
           _dbContext.ToDoItems.Remove(item);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<ToDoItem>> GetAll()
        {
            return await _dbContext.ToDoItems.AsNoTracking().ToListAsync();
        }

        public async Task<ToDoItem?> GetById(int id)
        {
            return await _dbContext.ToDoItems.AsNoTracking().FirstOrDefaultAsync(i => id == i.Id);
        }

        public  async Task save()
        {
            await _dbContext.SaveChangesAsync();
            
        }

        public async Task update(ToDoItem toDoItem)
        {
            var item= await _dbContext.ToDoItems.FirstOrDefaultAsync(i => i.Id == toDoItem.Id);


            if (item != null) 
            {
                item.Name=toDoItem.Name;
                item.IsCompleted=toDoItem.IsCompleted;
                
            }
        }
    }
}
