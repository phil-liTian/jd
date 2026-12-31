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
    public class DrpShopOrderRepository : EFRepository<DrpShopOrder, long>
    {

        public DrpShopOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
     : base(context, readOnlyContextList)
        { }
    }
}
