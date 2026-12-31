using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 公共库商品价格变更任务
    /// </summary>
    public class PCLProductPriceChangeTaskRepository : ShoppingMallBaseRepository_Mongo<PCLProductPriceChangeTask, long>
    {
    }
}
