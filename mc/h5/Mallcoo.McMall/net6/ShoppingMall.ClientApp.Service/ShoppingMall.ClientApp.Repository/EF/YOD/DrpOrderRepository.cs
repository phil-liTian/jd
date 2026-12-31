using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.EF.YOD
{
    /// <summary>
    /// 分销订单
    /// </summary>
    public class DrpOrderRepository : EFRepository<DrpOrder, long>
    {
        public DrpOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }

    }
}
