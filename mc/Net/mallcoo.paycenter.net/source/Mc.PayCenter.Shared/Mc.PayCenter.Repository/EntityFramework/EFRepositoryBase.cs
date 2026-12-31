using Mc.PayCenter.Entity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Mc.PayCenter.Repository.EntityFramework
{
    public class EFRepositoryBase<TEntity> where TEntity : class
    {


        public EFContext<TEntity> CreateContext()
        {
            return new EFContext<TEntity>();
        }

        public async Task<bool> InsertAsync(TEntity entity)
        {
            using (var context = new EFCommonContext())
            {
                context.Set<TEntity>().Add(entity);
                return await SaveChangesAsync(context) > 0;
            }
        }

        public bool Insert(TEntity entity)
        {
            using (var context = new EFCommonContext())
            {
                context.Set<TEntity>().Add(entity);
                return context.SaveChanges() > 0;
            }
        }

        public bool Update(TEntity entity)
        {
            using (var context = new EFCommonContext())
            {
                context.Entry(entity).State = EntityState.Modified;
                UpdateVersion(context);
                return context.SaveChanges() > 0;
            }
        }

        public async Task<bool> InsertManyAsync(IEnumerable<TEntity> list)
        {
            using (var context = new EFCommonContext())
            {
                foreach (var item in list)
                {
                    context.Set<TEntity>().Add(item);
                }
                return await SaveChangesAsync(context) > 0;
            }
        }

        public bool InsertMany(IEnumerable<TEntity> list)
        {
            using (var context = new EFCommonContext())
            {
                foreach (var item in list)
                {
                    context.Set<TEntity>().Add(item);
                }
                UpdateVersion(context);
                return context.SaveChanges() > 0;
            }
        }
        public async Task<bool> UpdateAsync(TEntity entity)
        {
            using (var context = new EFCommonContext())
            {
                context.Entry(entity).State = EntityState.Modified;
                return await SaveChangesAsync(context) > 0;
            }
        }

        public async Task<bool> UpdateManyAsync(IEnumerable<TEntity> list)
        {
            using (var context = new EFCommonContext())
            {
                foreach (var item in list)
                {
                    context.Entry(item).State = EntityState.Modified;
                }
                return await SaveChangesAsync(context) > 0;
            }
        }

        public async Task<long> CountAsync(Expression<Func<TEntity, bool>> predicate)
        {
            using (var context = new EFCommonContext())
            {
                return  context.Set<TEntity>().Where(predicate).AsNoTracking().Count();
            }
        }

        public long Count_Sync(Expression<Func<TEntity, bool>> predicate)
        {
            using (var context = new EFCommonContext())
            {
                return context.Set<TEntity>().Where(predicate).AsNoTracking().Count();
            }
        }

        public async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate)
        {
            using (var context = new EFCommonContext())
            {
                return context.Set<TEntity>().AsNoTracking().FirstOrDefault(predicate);
            }
        }

        public TEntity Get_Sync(Expression<Func<TEntity, bool>> predicate)
        {
            using (var context = new EFCommonContext())
            {
                return context.Set<TEntity>().AsNoTracking().FirstOrDefault(predicate);
            }
        }
        ///// <summary>
        ///// 根据条件查询
        ///// </summary>
        ///// <param name="predicate"></param>
        ///// <param name="orderby"></param>
        ///// <param name="isPage"></param>
        ///// <param name="pageIndex"></param>
        ///// <param name="pageSize"></param>
        ///// <returns></returns>
        //public List<TEntity> GetList_Sync(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby, bool isPage = false, int pageIndex = 1, int pageSize = 20)
        //{
        //    using (var context = new EFContext())
        //    {
        //        if (isPage)
        //        {
        //            //Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby = x => x.OrderByDescending();
        //            //IQueryable<TEntity> datas = context.Set<TEntity>().AsNoTracking().Where(predicate);
        //            //return ((IQueryable<TEntity>)datas).OrderBy<TEntity, object>(sort).Skip(pageSize * (pageIndex - 1)).Take(pageSize).AsQueryable().ToListAsync();
        //            var temp =
        //                orderby(context.Set<TEntity>().Where(predicate))
        //                    .Skip(pageSize * (pageIndex - 1))
        //                    .Take(pageSize);
        //            return temp.AsQueryable().AsNoTracking().ToList();
        //        }
        //        return context.Set<TEntity>().Where(predicate).AsNoTracking().ToList();
        //    }

        //}

        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <param name="isPage"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<TEntity> GetList_Sync(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby, bool isPage = false, int pageIndex = 1, int pageSize = 20)
        {
            using (var context = new EFCommonContext())
            {
                if (isPage)
                {
                    var temp =
                        orderby(context.Set<TEntity>().Where(predicate))
                            .Skip(pageSize * (pageIndex - 1))
                            .Take(pageSize);
                    return temp.AsNoTracking().ToList();
                }
                return context.Set<TEntity>().Where(predicate).AsNoTracking().ToList();
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <param name="isPage"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderby,
            bool isPage = false,
            int pageIndex = 1, int pageSize = 20)
        {
            using (var context = new EFCommonContext())
            {
                if (isPage)
                {
                    var datas = orderby(context.Set<TEntity>().Where(predicate))
                               .Skip(pageSize * (pageIndex - 1))
                               .Take(pageSize).AsNoTracking();
                    return datas.ToList();
                }
                return  context.Set<TEntity>().Where(predicate).AsNoTracking().ToList();
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate)
        {
            using (var context = new EFCommonContext())
            {
                return context.Set<TEntity>().Where(predicate).AsNoTracking().ToList();
            }

        }


        public IQueryable<TEntity> GetQueryable(Expression<Func<TEntity, bool>> predicate)
        {
            using (var context = new EFCommonContext())
            {
                return context.Set<TEntity>().Where(predicate).AsNoTracking();
            }
        }

        public int SaveChanges()
        {
            using (var context = new EFCommonContext())
            {
                UpdateVersion(context);
                return context.SaveChanges();
            }
        }

        public async Task<int> SaveChangesAsync(EFCommonContext context)
        {
            UpdateVersion(context);
            return  context.SaveChanges();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            using (var context = new EFCommonContext())
            {
                UpdateVersion(context);
                return await context.SaveChangesAsync(cancellationToken);
            }
        }

        void UpdateVersion(EFCommonContext context)
        {
            var entries = context.ChangeTracker.Entries<TEntity>();
            var modifiedEntries = entries?.Where(e => e.State == EntityState.Modified);
            if (modifiedEntries == null)
                return;
            foreach (var modifiedEntity in modifiedEntries)
            {
                IVersion versionObject = modifiedEntity.Entity as IVersion;
                if (versionObject == null)
                    continue;
                versionObject.Version++;
            }
        }



    }
}
