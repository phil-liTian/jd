using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 经销商优惠返点任务
    /// </summary>
    public class DrpOrderRebateRepository : EFRepository<DrpOrderRebate, long>
    {
        public DrpOrderRebateRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
      : base(context, readOnlyContextList)
        { }
    }
}
