using Mc.Coupon.API.ClientCode;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XC;
using Mc.Custom.Service.HostWins.Model;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job.Service
{
    public class WYGroupMarketingProductRelatedCouponService
    {
       public static MLong_CustomRepostory<MarketingProductRelatedCoupon> marketingProductRelatedCouponRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<MarketingProductRelatedCoupon>>();
        public static MLong_CustomRepostory<UserCoupon> userCouponRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<UserCoupon>>();
        public static MLong_CustomRepostory<UserCouponSyncLog> userCouponSyncLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<UserCouponSyncLog>>();

        public static ConcurrentDictionary<long, MainDataModel> mallRelateMainData = new ConcurrentDictionary<long, MainDataModel>();
        public static ConcurrentDictionary<long, MainDataModel> shopRelateMainData = new ConcurrentDictionary<long, MainDataModel>();

        /// <summary>
        /// 通过绑定的营销活动重新同步券信息
        /// </summary>
        /// <returns></returns>
        public static async Task ReSyncCouponListByMPRC(MarketingProductRelatedCoupon releate)
        {
            long pageId = 0;
            // 首先设置为删除态
            await userCouponRepostory.UpdateManyAsync(e => e.MallID == releate.MallID && e.RuleNo == releate.RuleNo,
                        Builders<UserCoupon>.Update.Set(e => e.IsDel, true));
        RefreshCouponList:
            var couponList = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByRule(new Coupon.API.ContractModel.DTO.V1.Custom.GetCouponListByRuleRequest
            {
                MallID = releate.MallID,
                PageID = pageId,
                PageSize = 100,
                RuleNo = releate.RuleNo,
                UseState = CouponCenter.Enum.UseCouponState.Used
            });
            
            if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Success && couponList.Data != null && couponList.Data.CouponList != null)
            {
                foreach (var coupon in couponList.Data.CouponList)
                {
                    var exist_coupon = await userCouponRepostory.GetAsync(e=>e.MallID == releate.MallID && e.CouponID == coupon.CouponID);
                    if (exist_coupon == null)
                    {
                        exist_coupon = new UserCoupon
                        {
                            CardNo = coupon.CardNo,
                            CouponID = coupon.CouponID,
                            CVRID = coupon.RuleID,
                            MallID = releate.MallID,
                            Mobile = coupon.Mobile,
                            Name = coupon.Name,
                            PlatformType = 1,
                            ReceiveState = 1,
                            State = 1,
                            UserId = coupon.UserID
                        };
                    }

                    exist_coupon.SendTime = coupon.SendTime;
                    exist_coupon.UpdateTime = DateTime.Now;
                    exist_coupon.VCode = coupon.VCode;
                    exist_coupon.OperatorShopID = coupon.OperatorShopID;
                    exist_coupon.OperatorShopName = coupon.OperatorShopName;
                    exist_coupon.OperatorMallID = coupon.OperatorMallID;
                    exist_coupon.OperatorMallName = coupon.OperatorMallName;
                    exist_coupon.OperatorTime = coupon.OperatorTime;
                    exist_coupon.OperatorName = coupon.OperatorName;
                    exist_coupon.Verification = (int)coupon.Verification;
                    exist_coupon.VerificationSource = (int)coupon.VerificationSource;
                    exist_coupon.Type = (int)coupon.Type;
                    exist_coupon.MarketingProductID = releate.ProductID;
                    exist_coupon.RelatedCouponID = releate.ID;
                    exist_coupon.RuleNo = coupon.RuleNo;
                    exist_coupon.IsDel = false;
                    exist_coupon.SendChannel = (int)coupon.SendChannel;
                    exist_coupon.SendChannelName = coupon.SendChannel.GetDesc();
                    exist_coupon.ThirdPartyID = coupon.ThirdPartyID;
                    exist_coupon.ThirdPartyName = coupon.ThirdPartyName;

                    var releate_mall = GetMallMainID(exist_coupon.MallID);
                    if (!string.IsNullOrEmpty(releate_mall.MainID))
                    {
                        exist_coupon.MainPrjID = releate_mall.MainID;
                    }
                    if (exist_coupon.OperatorShopID>0)
                    {
                        var releate_shop = GetShopMainID(exist_coupon.MallID, exist_coupon.OperatorShopID);
                        if (!string.IsNullOrEmpty(releate_shop.MainID))
                        {
                            exist_coupon.OperatorMainShopID = releate_shop.MainID;
                        }
                    }
                    await userCouponRepostory.FindOneAndUpdateAsync(e => e.MallID == exist_coupon.MallID  && e.CouponID == coupon.CouponID, exist_coupon, isUpsert: true);
                }
                if (couponList.Data.CouponList.Count >= 100)
                {
                    pageId = couponList.Data.PageID;
                    goto RefreshCouponList;
                }
            }
        }

        /// <summary>
        /// 查询商户主数据ID
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public static MainDataModel GetMallMainID(long mid)
        {
            MainDataModel result;
            if (mallRelateMainData.TryGetValue(mid, out result))
            {
                if(result.Expired <= DateTime.Now)
                    return result;
                mallRelateMainData.TryRemove(mid, out result);
            }

            return mallRelateMainData.GetOrAdd(mid, k =>
            {
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                { MallID = k });
                return new MainDataModel
                {
                    ID = k,
                    MainID = mall.Data?.MainID,
                    Expired = DateTime.Now.AddMinutes(30)
                };
            });
        }

        public static MainDataModel GetShopMainID(long mid,long sid)
        {
            MainDataModel result;
            if (shopRelateMainData.TryGetValue(sid, out result))
            {
                if (result.Expired <= DateTime.Now)
                    return result;
                shopRelateMainData.TryRemove(mid, out result);
            }
            shopRelateMainData.TryRemove(sid, out result);

            return shopRelateMainData.GetOrAdd(sid, k =>
            {
                var shop = Mc.Mall.Client.APIClient.GetInstance.GetShopInfo(new Mall.Service.ContractModel.GetShopInfoRequest
                {
                    MallID = mid,
                    ShopID = sid,
                    IsIgoredStatus = true
                });
                return new MainDataModel
                {
                    ID = k,
                    MainID = shop.Data?.MainID,
                    Expired = DateTime.Now.AddMinutes(30)
                };
            });
        }
    }
}
