//using System;
//using System.Collections.Generic;
//using System.Data.Entity;
//using System.Linq;
//using System.Linq.Expressions;
//using System.Threading;
//using System.Threading.Tasks;
//using Autofac;
//using Mc.PayCenter.Config;
//using Mc.PayCenter.Entity;
//using Mc.PayCenter.Util;

//namespace Mc.PayCenter.BaseRepository.EntityFramework
//{
//    public class EfRepositoryBase<TEntity>
//        where TEntity : class
//    {
        
      

//        /// <summary>
//        /// 插入数据
//        /// 如果是事务性提交，最后一步要SaveChanges()
//        /// </summary>
//        /// <param name="entity">需要插入的实体</param>
//        /// <param name="save">是否立即保存，默认true,当事务性提交时，传入false</param>
//        /// <returns></returns>
//        public async  Task<bool> InsertAsync(TEntity entity,bool save=true)
//        {
//            var context = GetContext();
//            context.Entry(entity).State=EntityState.Added;
//            if (save)
//                return await context.SaveChangesAsync() > 0;
//            return true;
//        }
//        /// <summary>
//        /// 更新数据
//        /// 如果是事务性提交，最后一步要SaveChanges()
//        /// </summary>
//        /// <param name="entity">需要更新的实体</param>
//        /// <param name="save">是否立即保存，默认true,当事务性提交时，传入false</param>
//        /// <returns></returns>
//        public async Task<bool> UpdateAsync(TEntity entity, bool save = true)
//        {
//            var context = GetContext();
//            context.Entry(entity).State = EntityState.Modified;
//            if (save)
//                return await context.SaveChangesAsync() > 0;
//            return true;
//        }

//        public async Task<long> CountAsync(Expression<Func<TEntity, bool>> filterExp)
//        {
//            var context = GetContext();
//            return await context.Set<TEntity>().Where(filterExp).AsNoTracking().CountAsync();
//        }

//        public async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate)
//        {
//            var context = GetContext();
//            return await context.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(predicate);
//        }

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="predicate"></param>
//        /// <param name="sort"></param>
//        /// <param name="isPage"></param>
//        /// <param name="pageIndex">从0开始</param>
//        /// <param name="pageSize"></param>
//        /// <returns></returns>
//        public List<TEntity> GetList_Sync(Expression<Func<TEntity, bool>> predicate, Func<TEntity, object> sort, bool isPage = false, int pageIndex = 0, int pageSize = 20)
//        {
//            var context = GetContext();
//            if (isPage)
//            {
//                return context.Set<TEntity>().Where(predicate).OrderByDescending(sort).Skip(pageSize * (pageIndex)).Take(pageSize).AsQueryable().ToList();
//            }
//            return context.Set<TEntity>().Where(predicate).AsNoTracking().ToList();
//        }

//        public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate, Func<TEntity, object> sort = null,
//            bool isPage = false,
//            int pageIndex = 1, int pageSize = 20)
//        {
//            var context = GetContext();
//            if (isPage)
//                return await context.Set<TEntity>().AsNoTracking().Where(predicate).OrderBy(sort).Skip(pageSize*(pageIndex - 1)).Take(pageSize).AsQueryable().ToListAsync();
//            return await context.Set<TEntity>().Where(predicate).AsNoTracking().ToListAsync();
//        }

//        public  int SaveChanges()
//        {
//            var context = GetContext();
//            UpdateVersion();
//            return context.SaveChanges();
//        }

//        public async Task<int> SaveChangesAsync()
//        {
//            var context = GetContext();
//            UpdateVersion();
//            return await context.SaveChangesAsync();
//        }

//        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
//        {
//            var context = GetContext();
//            UpdateVersion();
//            return await context.SaveChangesAsync(cancellationToken);
//        }

//        void UpdateVersion()
//        {
//            var context = GetContext();
//            var entries = context.ChangeTracker.Entries<TEntity>();
//            var modifiedEntries = entries?.Where(e => e.State == EntityState.Modified);
//            if (modifiedEntries == null)
//                return;
//            foreach (var modifiedEntity in modifiedEntries)
//            {
//                IVersion versionObject = modifiedEntity.Entity as IVersion;
//                if (versionObject == null)
//                    continue;
//                versionObject.Version++;
//            }
//        }

//        EfContext GetContext()
//        {
//            return new EfContext();
//        }
//    }
    
//}
