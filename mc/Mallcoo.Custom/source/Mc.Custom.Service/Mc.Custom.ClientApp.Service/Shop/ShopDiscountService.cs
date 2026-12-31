using Mc.Custom.ClientApp.Repository.Shop;
using Mc.Custom.ClientApp.Service.ContractModel.Shop;
using Mc.Custom.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Shop
{
    /// <summary>
    /// 商户折扣
    /// </summary>
    public class ShopDiscountService
    {
        static ShopDiscountConfigRepo shopDiscountConfigRepo => RepositoryContainer.Resolve<ShopDiscountConfigRepo>();

        /// <summary>
        /// 获取折扣信息 - 按会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetShopDiscountByMallCardTypeIDResponse> GetDiscountByMalCardTypeIDAsync(GetShopDiscountByMallCardTypeIDRequest request)
        {
            var result = new GetShopDiscountByMallCardTypeIDResponse() { Code = 0, Message = "无生效规则" };
            var activeConfigList = await shopDiscountConfigRepo.GetActiveListAsync(request.MallID);
            if (activeConfigList == null || activeConfigList.Count == 0)
            {
                return result;
            }
            result.Data = new ShopDiscountInfo() { };
            foreach (var config in activeConfigList)
            {
                if (config.ShopIDs.Contains(request.ShopID))
                {
                    foreach (var item in config.MallCardTypeDiscountList)
                    {
                        if (item.MallCardTypeID == request.MallCardTypeID)
                        {
                            result.Code = 1;
                            result.Message = "";
                            result.Data.Discount = item.Discount;
                            result.Data.RuleId = config.ID;
                            result.Data.RuleName = config.RuleName;
                            result.Data.StartTime = config.StartTime.ToDateTimeString();
                            result.Data.EndTime = config.EndTime.ToDateTimeString();
                            //result.Data.Status = (int)config.Status;
                            return result;
                        }
                    }
                }
            }
            return result;
        }
        /// <summary>
        /// 获取折扣信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetShopDiscountsResponse> GetDiscountsAsync(GetShopDiscountsRequest request)
        {
            var result = new GetShopDiscountsResponse() { Code = 0, Message = "无生效规则" };
            var activeConfigList = await shopDiscountConfigRepo.GetActiveListAsync(request.MallID);
            if (activeConfigList == null || activeConfigList.Count == 0)
            {
                return result;
            }
            var mallcardTypes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = request.MallID
            });
            if (mallcardTypes.Code != 1)
            {
                return result;
            }
            var activeList = from config in activeConfigList
                             where config.ShopIDs.Contains(request.ShopID)
                             from disItem in config.MallCardTypeDiscountList
                             select new ShopDiscountInfoWithMallCardType
                             {
                                 Discount = disItem.Discount,
                                 RuleId = config.ID,
                                 RuleName = config.RuleName,
                                 StartTime = config.StartTime.ToDateTimeString(),
                                 EndTime = config.EndTime.ToDateTimeString(),
                                 MallcardTypeID = disItem.MallCardTypeID,
                                 MallcardTitle = mallcardTypes.Data.First(o => o.ID == disItem.MallCardTypeID)?.Title
                             };
            if (activeList != null && activeList.Count() > 0)
            {
                result.Code = 1;
                result.Data = activeList.ToList();
                result.Message = "";
            }
            return result;
        }

    }
}
