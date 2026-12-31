using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.EF
{
    /// <summary>
    /// 分类
    /// </summary>
    public class CategoryRepository : EFRepository<Category, long>
    {
        public CategoryRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
       : base(context, readOnlyContextList)
        {

        }
    }
}
