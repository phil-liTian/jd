using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EntityFramework.Repository;
using Repository.IEntity;
using System.Data.Entity;

namespace ShoppingMall.Repository.EF
{
    public abstract class ShoppingMallBaseRepository_EF<TEntity, TKey> : EFRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="context"></param>
        public ShoppingMallBaseRepository_EF(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {
        }


    }
}
