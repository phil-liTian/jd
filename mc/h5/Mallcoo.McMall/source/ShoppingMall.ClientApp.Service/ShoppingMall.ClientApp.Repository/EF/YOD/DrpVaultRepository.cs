using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System.Collections.Generic;
using System.Data.Entity;

namespace ShoppingMall.ClientApp.Repository.EF.YOD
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
