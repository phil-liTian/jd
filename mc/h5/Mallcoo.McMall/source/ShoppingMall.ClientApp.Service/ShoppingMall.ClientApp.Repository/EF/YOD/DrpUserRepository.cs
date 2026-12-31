using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System.Collections.Generic;
using System.Data.Entity;

namespace ShoppingMall.ClientApp.Repository.EF.YOD
{
    /// <summary>
    /// 分销用户
    /// </summary>
    public class DrpUserRepository : EFRepository<DrpUser, long>
    {
        public DrpUserRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
               : base(context, readOnlyContextList)
        { }
    }
}
