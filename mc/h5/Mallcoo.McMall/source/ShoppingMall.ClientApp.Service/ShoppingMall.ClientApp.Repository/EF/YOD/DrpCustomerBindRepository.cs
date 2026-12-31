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
    /// 客户绑定信息
    /// </summary>
    public class DrpCustomerBindRepository : EFRepository<DrpCustomerBind, long>
    {
        public DrpCustomerBindRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
      : base(context, readOnlyContextList)
        { }

    }
}
