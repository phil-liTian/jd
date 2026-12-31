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
    /// 分销用户
    /// </summary>
    public class DrpUserRepository : EFRepository<DrpUser, long>
    {
        public DrpUserRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
               : base(context, readOnlyContextList)
        { }
    }
}
