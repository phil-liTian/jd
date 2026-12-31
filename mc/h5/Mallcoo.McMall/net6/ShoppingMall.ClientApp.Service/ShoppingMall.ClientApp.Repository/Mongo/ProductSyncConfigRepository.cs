using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 商品同步配置
    /// </summary>
    public class ProductSyncConfigRepository : ShoppingMallBaseRepository_Mongo<ProductSyncConfig, long>
    {
    }
}
