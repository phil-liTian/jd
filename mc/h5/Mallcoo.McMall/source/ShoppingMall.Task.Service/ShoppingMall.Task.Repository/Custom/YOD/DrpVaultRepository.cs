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
    /// 钱包 
    /// </summary>
    public class DrpVaultRepository : EFRepository<DrpVault, long>
    {
        public DrpVaultRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
      : base(context, readOnlyContextList)
        { }
    }
}
