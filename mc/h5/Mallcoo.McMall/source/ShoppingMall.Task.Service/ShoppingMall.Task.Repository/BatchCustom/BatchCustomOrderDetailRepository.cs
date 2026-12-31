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
    /// 批量定制单 明细
    /// </summary>
    public class BatchCustomOrderDetailRepository : EFRepository<BatchCustomOrderDetail, long>
    {
        public BatchCustomOrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        {

        }
    }
}
