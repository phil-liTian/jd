using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ProductPropertyValueRepository : EFRepository<ProductPropertyValue, long>
    {
        public ProductPropertyValueRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
         : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        public void InsertBatch(List<ProductPropertyValue> entityList)
        {
            foreach (var entity in entityList)
            {
                Insert(entity);
            }
        }
    }
}
