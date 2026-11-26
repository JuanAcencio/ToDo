namespace ToDo.Api_.Repositories
{
    public interface IRepository<TEntity>
    {
        Task<IEnumerable<TEntity>> GetAll();
        Task<TEntity?> GetById(int id);
        Task add(TEntity entity);

        Task update (TEntity entity);
        Task delete(TEntity entity);

        Task save();
    }
}
