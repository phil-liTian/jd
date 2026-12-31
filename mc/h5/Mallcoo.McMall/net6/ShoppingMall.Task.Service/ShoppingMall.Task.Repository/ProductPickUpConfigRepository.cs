using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    public class ProductPickUpConfigRepository : ShoppingMallBaseRepository_Mongo<ProductPickUpConfig, long>
    {
        /// <summary>
        /// 根据商品ID集合获取商品的自提配置
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductPickUpConfig> GetList(IEnumerable<long> productIds)
        {
            return base.GetList(o => productIds.Contains(o.ProductID) && o.Status == Status.Normal);
        }
    }
}
