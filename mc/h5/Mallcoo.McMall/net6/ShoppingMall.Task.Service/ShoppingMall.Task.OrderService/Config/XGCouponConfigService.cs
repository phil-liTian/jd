using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.Config;

namespace ShoppingMall.Task.OrderService.Config
{
    /// <summary>
    /// 西瓜券配置
    /// </summary>
    public class XGCouponConfigService
    {
        #region GetInstance
        private static Lazy<XGCouponConfigService> _lazy = new Lazy<XGCouponConfigService>(() => { return new XGCouponConfigService(); });
        public static XGCouponConfigService GetInstance => _lazy.Value;
        private XGCouponConfigService() { }
        #endregion

        #region 仓储
        private XGCouponConfigRepository xGCouponConfigRep=> RepositoryContainer.Resolve<XGCouponConfigRepository>();
        #endregion

        /// <summary>
        /// 获取西瓜券配置
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public List<XiGuaCouponConfig> GetConfigByMallIds(List<long> mallIds) {
            var filter = XGCouponConfigRepository.Filter.Where(x => mallIds.Contains(x.MallID) && x.Status == Status.Normal);
            var project = XGCouponConfigRepository.Projection
                .Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdatorID).Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.Status);
            return xGCouponConfigRep.GetList(filter, project);
        }
    }
}
