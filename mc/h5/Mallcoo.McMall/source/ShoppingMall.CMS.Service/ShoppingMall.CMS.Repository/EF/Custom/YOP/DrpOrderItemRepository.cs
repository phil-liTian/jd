using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF.Custom.YOP
{
    /// <summary>
    /// 分销单明细
    /// </summary>
    public class DrpOrderItemRepository : EFRepository<DrpOrderItem, long>
    {
        public DrpOrderItemRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
       : base(context, readOnlyContextList)
        { }
    }
}
