using ShoppingMall.Entity;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 评论统计仓储
    /// </summary>
    public class ShopAddressRepository : ShoppingMallBaseRepository_Mongo<ShopAddress, long>
    {
    }
}
