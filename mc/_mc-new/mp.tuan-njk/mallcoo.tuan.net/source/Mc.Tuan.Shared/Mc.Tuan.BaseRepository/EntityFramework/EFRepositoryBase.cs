using Microsoft.EntityFrameworkCore;
using System.Data.Entity.ModelConfiguration;

namespace Mc.Tuan.BaseRepository.EntityFramework
{
    public class EFRepositoryBase<TEntity, TEntityConfig> : EFContext<TEntity, TEntityConfig> 
        where TEntity : class
        where TEntityConfig :class, IEntityTypeConfiguration<TEntity>,new()
    {
        public EFContext<TEntity, TEntityConfig> CreateContext() 
        {
            return new EFContext<TEntity, TEntityConfig>();
        }
    }
}
