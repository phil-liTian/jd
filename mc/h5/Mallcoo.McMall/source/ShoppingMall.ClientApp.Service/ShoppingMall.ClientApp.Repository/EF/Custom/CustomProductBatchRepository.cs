using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.EF.Custom
{
    /// <summary>
    /// 商品批次信息
    /// </summary>
    public class CustomProductBatchRepository : EFRepository<CustomProductBatch, long>
    {
        public CustomProductBatchRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
          : base(context, readOnlyContextList)
        { }
    }
}
