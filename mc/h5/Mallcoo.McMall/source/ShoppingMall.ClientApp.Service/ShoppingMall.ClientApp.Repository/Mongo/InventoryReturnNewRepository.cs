using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 退还库存任务（积分商城）
    /// </summary>
    public class InventoryReturnNewRepository : ShoppingMallBaseRepository_Mongo<InventoryReturnNew, long>
    {
    }
}
