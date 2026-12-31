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
    /// 分销订单记录表
    /// </summary>
    public class DrpActivityRepository : EFRepository<DrpActivity, long>
    {
        public DrpActivityRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        { }
    }
}
