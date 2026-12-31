using EntityFramework.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.BatchCustom
{
    /// <summary>
    /// 批量定制单
    /// </summary>
    public class BatchCustomOrderRepository : EFRepository<BatchCustomOrder, long>
    {
        public BatchCustomOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        {

        }
    }
}
