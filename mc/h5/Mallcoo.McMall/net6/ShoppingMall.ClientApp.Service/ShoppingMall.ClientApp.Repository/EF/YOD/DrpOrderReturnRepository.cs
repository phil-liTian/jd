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
    /// 分销退单关联表
    /// </summary>
    public class DrpOrderReturnRepository : EFRepository<DrpOrderReturn, long>
    {
        public DrpOrderReturnRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        { }
    }
}
