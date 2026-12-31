using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制购物车
    /// </summary>
   public  class DShoppingCartRepository : ShoppingMallCustomBaseRep_Mongo<DShoppingCart, long>
    {
    }
}
