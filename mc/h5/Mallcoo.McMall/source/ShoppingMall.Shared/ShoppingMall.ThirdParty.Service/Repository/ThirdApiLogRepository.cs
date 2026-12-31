using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.ThirdParty.Service.Repository
{
    /// <summary>
    /// 新 第三方接口日志表
    /// </summary>
    public class ThirdApiLogRepository : ShoppingMallBaseRepository_Mongo<ThirdApiLog, string>
    {
    }
}
