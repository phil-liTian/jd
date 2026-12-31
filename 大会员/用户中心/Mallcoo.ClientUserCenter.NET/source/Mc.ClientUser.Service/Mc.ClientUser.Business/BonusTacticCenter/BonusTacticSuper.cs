
using Mc.ClientUser.Business.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.MVip.Contract.Model;
using Mc.MVip.Contract.Param;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.BonusTacticCenter
{
    public abstract class BonusTacticSuper
    {
        /// <summary>
        /// CRM1.0
        /// </summary>
        private const int CrmOneType = 1;
        /// <summary>
        /// 是否异步积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="getBonus"></param>
        /// <param name="iUser"></param>
        /// <returns></returns>
        protected async Task<bool> IsBonusAsync(long mallID, double getBonus, ThirdPartAgent.Interface.IUser iUser)
        {
            var crmType = await iUser.CRMType(mallID);
            //获得积分大于等于0 && 不等于CRM1.0
            return (getBonus >= 0&& crmType != CrmOneType);
        }

        private static string ims_Service = System.Configuration.ConfigurationManager.AppSettings["ims_Service"];
        public abstract Task<BonusPostResponse> Handling(long mallID, long shopID, long userID, BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCheck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
            , string remark1 = ""
            , string remark2 = ""
            , string remark3 = ""
            , string remark4 = ""
            , string other = ""
            , string appchannelID = ""
            , string appchannelName = "", Mc.ClientUser.Enum.PayType paytype = 0, int BusinessSourceID = 0,
            string BusinessSourceData = ""
            , double totalAmount = 0
            , double promotionAmount = 0
            , List<ConsumePromotion> consumePromotionList = null
            , List<ConsumePay> consumePayList = null
            , List<ConsumeSku> consumeSkuList = null
            , bool isBatch = false
            , bool isAsynchronous = false
            , string rollBackRefID = ""
            , List<string> consumePhotoList = null
            , string tradeNo = ""
            , DateTime? bonusClearTime = null
            , DateTime? submitTime = null
            , string kfDesc = ""
            , Currency? currency = null
            , double currencyAmount = 0
            , decimal exchangeRate = 1
            , List<ExchangeRateItem> exchangeRateItems = null,
            double? multiplier = null,
            int? notBonus = null
            );

        public virtual async Task<List<string>> GetExternalTags(long mallID, long shopID, long userID, MallCard mallcard, double? cost, DateTime? bonusTime, string shopCode, string other, int channelID, string refid,int businessSourceID,string BusinessSourceData)
        {
            var externalTags = new List<string>();
            var _BonusConditionRequest = new ComsmeActivityBonusConditionParam
            {
                ShopID = shopID,
                MallID = mallID,
                QueryMode = new QueryMode() { CardNo = mallcard.RefID },
                CardNo = mallcard.RefID,
                Amount = cost.Value,
                TradeTime = bonusTime.Value,
                ShopCode = shopCode,
                Other = other
            };
            var resBonusCondition = new ApiResult<ComsmeActivityBonusConditionModel>();
            try
            {
                resBonusCondition = await MallCardHelper.MallCardOutSideHelper.ComsmeActivityBonusConditionAsync(_BonusConditionRequest);
                var planIds = new List<long>();
                var tempIds = new List<string>();

                if (resBonusCondition.Code == 1 && resBonusCondition.Data != null)
                {
                    var plans = resBonusCondition.Data.ComsmeActivityBonusConditions.Where(x => x.ExternalSystemType == MVip.Code.Enum.ExternalSystemEnum.ExternalIMS).Select(s => s.ExternalTag).ToList();
                    plans.ForEach(x => tempIds.AddRange(x));
                    foreach (var id in tempIds)
                    {
                        long tempid;
                        if (long.TryParse(id, out tempid))
                            planIds.Add(tempid);
                    }
                    if (planIds.Any())
                    {
                        //ims获取积分规则
                        var imsReq = new ConsumeBonusPreverityRequest
                        {
                            MallID = mallID,
                            UserID = userID,
                            TradeTime = bonusTime.Value,
                            ShopID = shopID,
                            ShopCode = shopCode,
                            ConsBonusOrigin = channelID,
                            Amount = cost.Value,
                            TradeID = refid,
                            Plans = planIds.ToArray(),
                            BusinessSourceID=businessSourceID,
                            BusinessSourceData=BusinessSourceData
                        };
                        var imsResult = new MarketingPreverifyResult();
                        try
                        {
                            Raven.Rpc.HttpProtocol.RpcHttpClient rpcclient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ims_Service, timeout: 2000);
                            imsResult = await rpcclient.PostAsync<ConsumeBonusPreverityRequest, MarketingPreverifyResult>(url: "api/IMSQuery/ConsumeBonusPreverity", data: imsReq, timeout: 2000);
                            if (imsResult.Code == 1 && imsResult.Results != null)
                            {
                                externalTags = imsResult.Results.Where(x => x.IsSuccess).Select(s => s.PlanID.ToString()).ToList();
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return externalTags;
        }
    }
}
