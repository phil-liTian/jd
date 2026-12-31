using Mc.Mall.Enum;
using Mc.Mall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.ShopPGTask
{
    class ShopPGTaskService
    {
        #region 仓储

        private static ShopPromotionRepo shopPromotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ShopPromotionRepo>();
            }
        }

        private static ShopActivityRepo shopActivityRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ShopActivityRepo>();
            }
        }

        private static ShopGrouponRepo shopGrouponRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ShopGrouponRepo>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        private static TuanOfferRepo tuanOfferRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<TuanOfferRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 执行job
        /// </summary>
        /// <returns></returns>
        public static async Task shopPGJob()
        {
            await ShopPGStart();
        }

        /// <summary>
        /// 刷新商户上的是否有优惠和是否有团购的标识
        /// </summary>
        /// <returns></returns>
        public static async Task ShopPGStart()
        {
            #region 优惠
            var shopPlist = await shopPromotionRepo.GetSPList();
            List<long> shopIDPList = null;
            if (shopPlist == null)
            {
                shopIDPList = new List<long>();
            }
            else
            {
                //看商户对应的优惠中，还有多少是可用的（即将开始或进行中）
                var pidList = await promotionRepo.GetPIDList(shopPlist.Select(x => x.PromotionID).ToList(), PromotionUsedForType.Promotion);
                var shopPresult = shopPlist.Where(x => pidList.Contains(x.PromotionID));

                shopIDPList = shopPresult.Select(x => x.ShopID).Distinct().ToList();
            }
            //将所有对应关系的商户的是否有优惠全部更新掉
            await shopRepo.UpdatePHas(shopIDPList);
            #endregion

            #region 活动
            var shopAlist = await shopActivityRepo.GetSAList();
            List<long> shopIDAList = null;
            if (shopAlist == null)
            {
                shopIDAList = new List<long>();
            }
            else
            {
                //看商户对应的活动中，还有多少是可用的（即将开始或进行中）
                var aidList = await promotionRepo.GetPIDList(shopAlist.Select(x => x.ActivityID).ToList(), PromotionUsedForType.Activity);
                var shopAResult = shopAlist.Where(x => aidList.Contains(x.ActivityID));
                shopIDAList = shopAResult.Select(x => x.ShopID).Distinct().ToList();
            }
            //将所有对应关系的商户的“是否有活动”全部更新掉
            await shopRepo.UpdateShopHasActivity(shopIDAList);
            #endregion

            #region 团购
            var shopGlist = await shopGrouponRepo.GetSGList();
            List<long> shopIDGList = null;
            if (shopGlist == null)
            {
                shopIDGList = new List<long>();
            }
            else
            {
                //看商户对应的团购中，还有多少是可用的（即将开始或进行中）
                var gidList = await tuanOfferRepo.GetGIDList(shopGlist.Select(x => x.GrouponID).ToList());
                var shopGresult = shopGlist.Where(x => gidList.Contains(x.GrouponID));

                shopIDGList = shopGresult.Select(x => x.ShopID).Distinct().ToList();
            }
            //将所有对应关系的商户的是否有团购全部更新掉
            await shopRepo.UpdateGHas(shopIDGList);
            #endregion
        }
    }
}
