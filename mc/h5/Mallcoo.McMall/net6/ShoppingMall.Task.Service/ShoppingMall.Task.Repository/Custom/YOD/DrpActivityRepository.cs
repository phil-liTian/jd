using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System.Collections.Generic;
using System.Data.Entity;

namespace ShoppingMall.Task.Repository.Custom.YOD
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
