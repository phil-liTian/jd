using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 定制购物车
    /// </summary>
    public class DShoppingCartRepository : ShoppingMallCustomBaseRep_Mongo<DShoppingCart, long>
    {
    }
}
