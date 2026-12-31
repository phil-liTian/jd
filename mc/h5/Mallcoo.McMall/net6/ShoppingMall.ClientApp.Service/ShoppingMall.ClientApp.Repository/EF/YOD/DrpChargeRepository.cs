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
    /// 费用记录
    /// </summary>
    public class DrpChargeRepository : EFRepository<DrpCharge, long>
    {
        public DrpChargeRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
      : base(context, readOnlyContextList)
        { }
    }
}
