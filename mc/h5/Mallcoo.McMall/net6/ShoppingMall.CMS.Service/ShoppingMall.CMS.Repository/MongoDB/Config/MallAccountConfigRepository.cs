using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.CMS.Repository.MongoDB.Config
{
    /// <summary>
    /// 商场账号权限管理
    /// </summary>
    public class MallAccountConfigRepository : ShoppingMallBaseRepository_Mongo<MallAccountConfig, long>
    {
    }
}
