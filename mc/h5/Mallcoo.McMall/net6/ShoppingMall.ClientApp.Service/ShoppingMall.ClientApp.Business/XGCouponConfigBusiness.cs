using MongoDB.Driver;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 西瓜券配置
    /// </summary>
    public class XGCouponConfigBusiness
    {
        #region GetInstance

        private static Lazy<XGCouponConfigBusiness> _instance = new Lazy<XGCouponConfigBusiness>(() => new XGCouponConfigBusiness());
        public static XGCouponConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private XGCouponConfigBusiness() { }
        #endregion

        #region 仓储
        private XGCouponConfigRepository xGCouponConfigRep => RepositoryContainer.Resolve<XGCouponConfigRepository>();
        #endregion

        /// <summary>
        /// 获取西瓜券配置
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public XiGuaCouponConfig GetConfigByMid(long mallId)
        {
            var filter = XGCouponConfigRepository.Filter.Where(x => mallId == x.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
            var project = XGCouponConfigRepository.Projection
                .Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdatorID).Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.Status);
            return xGCouponConfigRep.Get(filter, project);
        }
    }
}
