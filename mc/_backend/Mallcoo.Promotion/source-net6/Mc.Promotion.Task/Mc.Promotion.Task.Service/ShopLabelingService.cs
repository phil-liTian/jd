using Mc.Mall.Entity;
using Mc.Mall.Service.ContractModel;
using Mc.Promotion.TaskCore.Repository;
using Mc.Tuan.API.ContractModel.TuanList;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 商户打标签
    /// </summary>
    public class ShopLabelingService
    {
        #region 构造
        private ShopPromotionRepo shopPromotionRepo;
        private ShopActivityRepo shopActivityRepo;
        private ShopGrouponRepo shopGrouponRepo;
        private ShopRepo shopRepo;
        private PromotionRepo promotionRepo;
        public ShopLabelingService(ShopPromotionRepo shopPromotionRepo, ShopActivityRepo shopActivityRepo, ShopGrouponRepo shopGrouponRepo,
            ShopRepo shopRepo, PromotionRepo promotionRepo)
        {
            this.shopPromotionRepo = shopPromotionRepo;
            this.shopActivityRepo = shopActivityRepo;
            this.shopGrouponRepo = shopGrouponRepo;
            this.shopRepo = shopRepo;
            this.promotionRepo = promotionRepo;
        }
        #endregion

        #region 执行
        public async Task Execute()
        {
            try
            {
                //await shopRepo.ModfiyResetShopLabel();
                await shopRepo.BatchModfiyResetShopLabel();
            }
            catch
            {

            }
            var mallList = new List<AllMallListModel>();
            try
            {
                var mallResultList = await Mall.Client.APIClient.GetInstance.GetAllMallListAsync(new Mall.Service.ContractModel.GetAllMallListRequest()
                {
                    GetMallType = 1 //非删除的
                });
                if(mallResultList.Code == 1 && mallResultList.Data != null && mallResultList.Data.Count > 0)
                {
                    mallList = mallResultList.Data;
                }
            }
            catch
            {

            }
            if (mallList != null && mallList.Count > 0)
            {
                var mallIdList = mallList.Select(o => o.MallID).ToList();
                int batchSize = 20;
                
                List<List<long>> batchIdList = new List<List<long>>();

                for (int i = 0; i < mallIdList.Count; i += batchSize)
                {
                    // 取一批
                    List<long> batch = mallIdList.GetRange(i, Math.Min(batchSize, mallIdList.Count - i));
                    batchIdList.Add(batch);
                }

                await Execute(batchIdList);
            }
            else
            {
                await ExecuteShopActivity(null);
                await ExecuteShopPromotion(null);
                await ExecuteShopGroup(null);
            }
        }
        #endregion

        private async Task Execute(List<List<long>> batchMallList)
        {
            foreach(var mallIdList in batchMallList)
            {
                await ExecuteShopActivity(mallIdList);
                await ExecuteShopPromotion(mallIdList);
                await ExecuteShopGroup(mallIdList);
            }
        }

        #region 商户优惠
        private async Task ExecuteShopPromotion(List<long> mallIdList)
        {
            List<ShopPromotion> shopPlist = new List<ShopPromotion>();
            if (mallIdList != null && mallIdList.Count > 0)
            {
                shopPlist = await shopPromotionRepo.GetSPListByMallIdList(mallIdList);
            }
            else
            {
                shopPlist = await shopPromotionRepo.GetSPList();
            }
            if (shopPlist == null || shopPlist.Count < 1)
            {
                // 没有商户存在优惠
              //  await shopRepo.UpdatePHas(null);
                return;
            }
            var pidList = shopPlist.Select(x => x.PromotionID).Distinct().ToList();
            var promotionList = await promotionRepo.GetPromotions(ids: pidList, promotionUsedForType: Mall.Enum.PromotionUsedForType.Promotion);
            var shopPresult = shopPlist.FindAll(x => promotionList.Exists(y => y.MallID == x.MallID && y.ID == x.PromotionID));
            if(shopPresult != null && shopPresult.Count > 0)
            {
                await PromotionGroupByMallExecute(shopPresult);
            }
           /* var shopIDPList = shopPresult.Select(x => x.ShopID).Distinct().ToList();
            await shopRepo.UpdatePHas(shopIDPList);*/
        }
        #endregion

        #region 商户活动
        private async Task ExecuteShopActivity(List<long> mallIdList)
        {
            var shopAlist = new List<ShopActivity>();
            if (mallIdList != null && mallIdList.Count > 0)
            {
                shopAlist = await shopActivityRepo.GetSAListByMallIdList(mallIdList);
            }
            else
            {
                shopAlist = await shopActivityRepo.GetSAList();
            }

            
            if (shopAlist == null || shopAlist.Count < 1)
            {
                // 没有商户存在活动 
              //  await shopRepo.UpdateShopHasActivity(null);
                return;
            }
            var pidList = shopAlist.Select(x => x.ActivityID).Distinct().ToList();
            var activityList = await promotionRepo.GetPromotions(ids: pidList, promotionUsedForType: Mall.Enum.PromotionUsedForType.Activity);
            var shopAResult = shopAlist.FindAll(x => activityList.Exists(y => y.MallID == x.MallID && y.ID == x.ActivityID));
            if (shopAResult != null && shopAResult.Count > 0)
            {
                await ActivityGroupByMallExecute(shopAResult);
            }
           /* var shopIDAList = shopAResult.Select(x => x.ShopID).Distinct().ToList();
            await shopRepo.UpdateShopHasActivity(shopIDAList);*/
        }
        #endregion

        #region 商户团购
        private async Task ExecuteShopGroup(List<long> mallIdList)
        {
            var shopGlist = new List<ShopGroupon>();

            if (mallIdList != null && mallIdList.Count > 0)
            {
                shopGlist = await shopGrouponRepo.GetSGListByMallIdList(mallIdList);
            }
            else
            {
                shopGlist = await shopGrouponRepo.GetSGList();
            }
                
            if (shopGlist == null || shopGlist.Count < 1)
            {
                // 没有商户存在团购
               // await shopRepo.UpdateGHas(null);
                return;
            }
            var tuanModelList = new List<TuanResultModel>();
            var groupIDList = shopGlist.Select(x => x.GrouponID).Distinct().ToList();
            int pageSize = 99;
            if(groupIDList.Count > 99)
            {
                int searchCount = (groupIDList.Count - 1) / pageSize + 1;
                for(int i =0;i< searchCount; i++)
                {
                    var count = (groupIDList.Count - (i * pageSize)) > 99 ? 99 : (groupIDList.Count - (i * pageSize));
                    var idList = groupIDList.GetRange(i * pageSize, count);
                    tuanModelList = await GetTuanListModels(tuanModelList, idList);
                }
            }
            else
            {
                tuanModelList = await GetTuanListModels(tuanModelList, groupIDList);
            }
            var shopGResult = shopGlist.FindAll(x => tuanModelList.Exists(y => y.MallId == x.MallID && y.ID == x.GrouponID));
            if (shopGResult != null && shopGResult.Count > 0)
            {
                await GroupByMallExecute(shopGResult);
            }
            //var shopIDGList = shopGResult.Select(x => x.ShopID).Distinct().ToList();
            // await shopRepo.UpdateGHas(shopIDGList);
        }


        /// <summary>
        /// 查询团购接口 返回有效的团购
        /// </summary>
        /// <param name="models"></param>
        /// <param name="groupIDList"></param>
        /// <returns></returns>
        private async Task<List<TuanResultModel>> GetTuanListModels(List<TuanResultModel> models,List<long> groupIDList)
        {
            try
            {
                var tuanResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetTuanListByIdsAsync(new GetTuanListByIdsRequest()
                {
                    TuanIDList = groupIDList,
                    IsNotShow = false,
                    ShelfStatusType = Tuan.Enum.ShelfStatusType.ShelfOn,
                    Status = Mall.Enum.Status.Normal
                });
                if(tuanResult.Code == 1 && tuanResult.Data !=null && tuanResult.Data.Count>0)
                {
                    foreach(var item in tuanResult.Data.Tuans)
                    {
                        if(item.ShowEndTime>DateTime.Now && item .ShowBeginTime < DateTime.Now)
                        {
                            models.Add(item);
                        }
                    }
                }
            }
            catch
            {

            }
            return models;
        }

        #endregion


        #region 商场活动
        /// <summary>
        /// 商户活动打标签 -- 是否有活动
        /// </summary>
        /// <param name="shopActivityList"></param>
        /// <returns></returns>
        private async Task ActivityGroupByMallExecute(List<ShopActivity> shopActivityList)
        {
            // 按商场ID分组，执行数据
            var mallActivityGroup = shopActivityList.GroupBy(x => x.MallID);
            foreach (var mallActivity in mallActivityGroup)
            {
                var mallID = mallActivity.Key;
                // 商场下商户有活动标签的改为false
                await shopRepo.ModifyHasActivity(mallID);
                if (mallActivity.Count() > 0)
                {
                    var activityShopList = mallActivity.ToList();
                    var shopIDAList = activityShopList.Select(x => x.ShopID).Distinct().ToList();
                    await shopRepo.ModifyHasActivity(mallID: mallID, shopIDList: shopIDAList);
                }
            }
        }
        #endregion

        #region 商场优惠
        /// <summary>
        /// 商户优惠打标签 -- 是否有优惠
        /// </summary>
        /// <param name="shopPromotionList"></param>
        /// <returns></returns>
        private async Task PromotionGroupByMallExecute(List<ShopPromotion> shopPromotionList)
        {
            // 按商场ID分组，执行数据
            var mallPromotionGroup = shopPromotionList.GroupBy(x => x.MallID);
            foreach (var mallPromotion in mallPromotionGroup)
            {
                var mallID = mallPromotion.Key;
                // 商场下商户有活动标签的改为false
                await shopRepo.ModifyHasPromotion(mallID);
                if (mallPromotion.Count() > 0)
                {
                    var promotionShopList = mallPromotion.ToList();
                    var shopIDAList = promotionShopList.Select(x => x.ShopID).Distinct().ToList();
                    await shopRepo.ModifyHasPromotion(mallID: mallID, shopIDList: shopIDAList);
                }
            }
        }
        #endregion

        #region 商场团购
        /// <summary>
        /// 商户团购打标签 -- 是否有团购
        /// </summary>
        /// <param name="shopActivityList"></param>
        /// <returns></returns>
        private async Task GroupByMallExecute(List<ShopGroupon> shopGroupList)
        {
            // 按商场ID分组，执行数据
            var mallTuanGroup = shopGroupList.GroupBy(x => x.MallID);
            foreach (var mallTuan in mallTuanGroup)
            {
                var mallID = mallTuan.Key;
                // 商场下商户有团购标签的改为false
                //await shopRepo.ModifyHasTuan(mallID); //最开始已经把所有商户都改为false了 所以无须处理
                if (mallTuan.Count() > 0)
                {
                    var tuanShopList = mallTuan.ToList();
                    var shopIDAList = tuanShopList.Select(x => x.ShopID).Distinct().ToList();
                    await shopRepo.ModifyHasTuan(mallID: mallID, shopIDList: shopIDAList);
                }
            }
        }
        #endregion

    }
}
