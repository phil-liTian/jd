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
    /// 分销订单 渠道
    /// </summary>
    public class DrpOrderChannelRepository : EFRepository<DrpOrderChannel, long>
    {
        public DrpOrderChannelRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
    : base(context, readOnlyContextList)
        { }
    }
}
