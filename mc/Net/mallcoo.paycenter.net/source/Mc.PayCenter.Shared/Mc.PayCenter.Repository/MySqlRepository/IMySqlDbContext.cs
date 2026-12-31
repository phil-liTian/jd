using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.MySqlRepository
{
    public interface IMySqlDbContext : IDisposable
    {
        DbSet<T> Set<T>() where T : class;
        int SaveChanges();
        Task<int> SaveChangesAsync();
        Task<int> SaveChangesAsync(CancellationToken token);
        DbEntityEntry<T> Entry<T>(T t) where T : class;
        DbChangeTracker ChangeTracker { get; }
    }
}
