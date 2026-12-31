using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository.Config
{
    /// <summary>
    /// 通联储值卡配置
    /// </summary>
    public class AllinPayConfigRepository : ShoppingMallBaseRepository_Mongo<AllinPayConfig, long>
    {
        
        /// <summary>
        /// 根据商场ID获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public AllinPayConfig GetByMallID(long mallId) {
            return Get(x => x.MallID == mallId && x.Status == Status.Normal);
        }
    }
}
