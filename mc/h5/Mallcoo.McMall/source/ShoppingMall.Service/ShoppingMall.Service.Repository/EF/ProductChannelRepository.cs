using EntityFramework.Repository;
using MongoDB.Driver.Builders;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 商品渠道
    /// </summary>
    public class ProductChannelRepository : EFRepository<ProductChannel, long>
    {
        public ProductChannelRepository(DbContext context)
            : base(context)
        {

        }
    }
}
