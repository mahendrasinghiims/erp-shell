using System.Data.Entity;

namespace IMSDataProvider
{
    /// <summary>
    /// EF5 ObjectContext API compatibility for code generated against DbContext.
    /// </summary>
    public static class EntityFrameworkExtensions
    {
        public static void AddObject<TEntity>(this DbSet<TEntity> set, TEntity entity) where TEntity : class
        {
            set.Add(entity);
        }

        public static void DeleteObject<TEntity>(this DbSet<TEntity> set, TEntity entity) where TEntity : class
        {
            set.Remove(entity);
        }
    }
}
