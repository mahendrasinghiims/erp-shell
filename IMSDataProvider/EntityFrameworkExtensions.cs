using System;
using System.Data.Entity;

namespace IMSDataProvider
{
    /// <summary>
    /// EF5 ObjectContext API compatibility for code generated against DbContext.
    /// Date comparisons in LINQ queries must use System.Data.Entity.DbFunctions.TruncateTime (EF6),
    /// not System.Data.Objects.EntityFunctions.TruncateTime (EF5).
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

    /// <summary>
    /// EF6 save pattern: after parent SaveChanges(), sync model ID from entity identity
    /// and set child FK columns explicitly (do not rely on navigation property assignment).
    /// </summary>
    internal static class Ef6RelationshipHelper
    {
        internal static void SyncParentId<TModel>(TModel model, decimal entityId, Action<TModel, decimal> setModelId)
        {
            setModelId(model, entityId);
        }
    }
}
