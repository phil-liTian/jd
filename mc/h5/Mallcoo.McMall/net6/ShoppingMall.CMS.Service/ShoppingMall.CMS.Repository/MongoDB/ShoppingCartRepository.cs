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
    /// 购物车
    /// </summary>
    public class ShoppingCartRepository : ShoppingMallBaseRepository_Mongo<ShoppingCart, long>
    {
    }
}
