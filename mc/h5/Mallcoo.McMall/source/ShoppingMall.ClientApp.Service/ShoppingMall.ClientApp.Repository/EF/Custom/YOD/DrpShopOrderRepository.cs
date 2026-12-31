using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System.Collections.Generic;
using System.Data.Entity;

namespace ShoppingMall.ClientApp.Repository.EF.YOD
{
    /// <summary>
    /// 电商订单与分销单的关系
    /// </summary>
    public class DrpShopOrderRepository : EFRepository<DrpShopOrder, long>
    {
        public DrpShopOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }
    }
}
