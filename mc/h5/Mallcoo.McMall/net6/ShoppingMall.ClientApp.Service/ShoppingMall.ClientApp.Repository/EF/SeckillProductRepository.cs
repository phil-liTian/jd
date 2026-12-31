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
    /// 秒杀商品关系表
    /// </summary>
    public class SeckillProductRepository : EFRepository<SeckillProduct, long>
    {
        public SeckillProductRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
          : base(context, readOnlyContextList)
        {

        }
    }
}
