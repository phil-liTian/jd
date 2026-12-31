using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 库存配置仓储
    /// </summary>
    public class InventoryConfigRepository : ShoppingMallBaseRepository_Mongo<InventoryConfig, long>
    {
    }
}
