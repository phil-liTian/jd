using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 积分抵现活动
    /// </summary>
    public class PointsCashActivityBusiness
    {
        #region GetInstance

        private static Lazy<PointsCashActivityBusiness> _instance = new Lazy<PointsCashActivityBusiness>(() => new PointsCashActivityBusiness());

        public static PointsCashActivityBusiness Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private PointsCashActivityBusiness() { }

        #endregion

        #region 仓储
        private PointsCashActivityRepository pointsCashActivityRepo => RepositoryContainer.Resolve<PointsCashActivityRepository>();
        #endregion

        /// <summary>
        /// 获取积分抵现活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<PointsCashActivity> GetListByShopIds(long mallId, List<long> shopIds)
        {
            return pointsCashActivityRepo.GetList(o => o.MallID == mallId && o.IsOnline && (o.JoinType == PointsCashJoinType.AllShop || (o.ShopIDList != null && o.ShopIDList.Any(t => shopIds.Contains(t))))
            && o.Status == Mc.Mall.Enum.Status.Normal && o.StartTime <= DateTime.Now && o.EndTime >= DateTime.Now && (!o.OpenBudget || (o.OpenBudget && o.RemainBudget > 0)));
        }

        /// <summary>
        /// 根据活动ID 获取
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refId"></param>
        /// <returns></returns>
        public PointsCashActivity GetById(long mallID, long refId)
        {
            return pointsCashActivityRepo.Get(x=>x.MallID==mallID&& x.ID==refId &&x.Status==Mc.Mall.Enum.Status.Normal);
        }
    }
}
