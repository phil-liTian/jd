using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF
{

    public class OrderPromotionTypeRepository : EFRepository<OrderPromotionType, long>
    {
        public OrderPromotionTypeRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }
    }
}
