using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 商户信息
    /// </summary>
    public class ShopService
    {
        #region 业务
        // <summary>
        /// Type
        /// </summary>
        private readonly ShopPromotionRepo shopPRepo;
        private readonly PromotionRepo promotionRepo;
        private readonly ShopActivityRepo shopActivityRepo;
        private readonly ShopGrouponRepo shopGRepo;
        private readonly TuanOfferRepo tuanOfferRepo;

        public ShopService(ShopPromotionRepo shopPRepo, PromotionRepo promotionRepo, ShopActivityRepo shopActivityRepo,
            ShopGrouponRepo shopGRepo, TuanOfferRepo tuanOfferRepo)
        {
            this.shopPRepo = shopPRepo;
            this.promotionRepo = promotionRepo;
            this.shopActivityRepo = shopActivityRepo;
            this.shopGRepo = shopGRepo;
            this.tuanOfferRepo = tuanOfferRepo;
        }
        #endregion

        #region 商户详情展示最新的团购和优惠

        /// <summary>
        /// 商户详情展示最新的团购和优惠
        /// </summary>
        /// <param name="shopRequest"></param>
        /// <returns></returns>
        public async Task<PGResponse> GetPG_ByShop(GetShopRequest shopRequest)
        {
            PGResponse response = new PGResponse();
            response.Data = new PGModelIndex();
            #region 获取该商户对应的所有优惠信息（即将开始和正在进行中的）
            var pIDList = await shopPRepo.GetShopPIDList(shopRequest.MallID, shopRequest.ID);
            if (pIDList != null && pIDList.Count > 0)
            {
                var promoList = await promotionRepo.GetPromotionList(shopRequest.MallID, pIDList.ToList(), PromotionUsedForType.Promotion);
                if (promoList != null && promoList.Count > 0)
                {
                    response.Data.PModelList = new List<PModel>();
                    foreach (var promo in promoList)
                    {
                        response.Data.PModelList.Add(new PModel()
                        {
                            ID = promo.ID,
                            Photo = !string.IsNullOrWhiteSpace(promo.PhotoForList) ? promo.PhotoForList : promo.Photo,
                            Name = promo.Name,
                            StartTime = promo.StartTime,
                            EndTime = promo.EndTime,
                            TimeShow = string.Format("{0}-{1}", promo.StartTime.ToString("yyyy.MM.dd"), promo.EndTime.ToString("yyyy.MM.dd"))
                        });
                    }
                }
            }
            #endregion
            #region 获取该商户对应的所有活动信息（即将开始和正在进行中的）
            var aIDList = await shopActivityRepo.GetActivityIDList(shopRequest.MallID, shopRequest.ID);
            if (aIDList != null && aIDList.Count > 0)
            {
                var aList = await promotionRepo.GetPromotionList(shopRequest.MallID, aIDList.ToList(), PromotionUsedForType.Activity);
                if (aList != null && aList.Count > 0)
                {
                    response.Data.AModelList = new List<PModel>();
                    foreach (var acti in aList)
                    {
                        response.Data.AModelList.Add(new PModel()
                        {
                            ID = acti.ID,
                            Photo = !string.IsNullOrWhiteSpace(acti.PhotoForList) ? acti.PhotoForList : acti.Photo,
                            Name = acti.Name,
                            StartTime = acti.StartTime,
                            EndTime = acti.EndTime,
                            TimeShow = string.Format("{0}-{1}", acti.StartTime.ToString("yyyy.MM.dd"), acti.EndTime.ToString("yyyy.MM.dd")),
                            #region 新天地小程序开发时添加的字段
                            Status = acti.StartTime > DateTime.Now ? 2 : 1,//2即将开始  1进行中 （由于查寻时已排除过期的，故不考虑过期的情况）
                            CategoryID = acti.CategoryID.HasValue ? acti.CategoryID.Value : 0,
                            CategoryName = acti.CategoryName,
                            SubCategoryID = acti.SubCategoryID.HasValue ? acti.SubCategoryID.Value : 0,
                            SubCategoryName = acti.SubCategoryName
                            #endregion
                        });
                    }
                }
            }
            #endregion
            #region 获取该商户对应的所有团购信息（即将开始和正在进行中的）
            var gIDList = await shopGRepo.GetShopGIDList(shopRequest.MallID, shopRequest.ID);
            if (gIDList != null && gIDList.Count > 0)
            {
                var tuanOfferList = await tuanOfferRepo.GetTuanOfferList(shopRequest.MallID, gIDList.ToList());

                if (tuanOfferList != null && tuanOfferList.Count > 0)
                {
                    response.Data.GModelList = new List<GModel>();
                    foreach (var tuan in tuanOfferList)
                    {
                        response.Data.GModelList.Add(new GModel()
                        {
                            ID = tuan.ID,
                            Photo = !string.IsNullOrEmpty(tuan.SmallImage) ? tuan.SmallImage : tuan.BigImage,
                            Name = tuan.Name,
                            MarketPrice = tuan.MarketPrice,
                            Price = tuan.Price
                        });
                    }
                }
            }
            #endregion

            return response;
        }

        #endregion
    }
}
