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
    /// 退库存任务
    /// </summary>
    public class InventoryReturnRepository : ShoppingMallBaseRepository_Mongo<InventoryReturn, long>
    {
        
    }
}
