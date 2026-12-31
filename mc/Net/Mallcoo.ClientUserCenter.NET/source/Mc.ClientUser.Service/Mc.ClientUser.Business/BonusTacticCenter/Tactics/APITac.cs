
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Util;
using Newtonsoft.Json.Linq;
using Mc.ClientUser.Code;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// 项目版本加积分接口
    /// </summary>
    public class APITac : BonusTacticSuper
    {
        string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["API"];
        public override async Task<BonusPostResponse> Handling(long mallID, long shopID, long userID, BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCkeck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
            , string remark1 = ""
            , string remark2 = ""
            , string remark3 = ""
            , string remark4 = ""
            , string other = ""
            , string appchannelID = ""
            , string appchannelName = ""
             , Mc.ClientUser.Enum.PayType paytype = 0, int BusinessSourceID = 0,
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
            int? notBonus = null)
        {
            try
            {
                string requesturl = "/v3/mallcard/ModifyVipBonus";
                string postUrl = ApiUrl + requesturl;
                string postparam = "";
                int act = 0;
                int rig = 0;
                //if (bac == BonusAction.Game)
                //{
                //    rig = 3;
                //    postparam = "mid=" + mallID + "&m=" + userID + "&p=" + bonus + "&r=" + "&rig=" + rig;
                //}
                //else 
                if (bac == BonusAction.ParkFee_Redu)
                {
                    rig = 9;
                    postparam = "mid=" + mallID + "&m=" + userID + "&p=" + bonus + "&r=积分抵停车费" + "&rig=" + rig;
                }
                else if (bac == BonusAction.Lottery)
                {
                    act = 23;
                    postparam = "mid=" + mallID + "&m=" + userID + "&p=" + bonus + "&r=" + "&act=" + act;
                }
                else
                {
                    return new BonusPostResponse() { Code = BonusCodeEnum.Fail.GetValue(), Message = BonusCodeEnum.Fail.GetDesc() };
                }

                string result = Common.GetReponseByURL(postUrl, postparam);
                JObject jodetail = JObject.Parse(result);
                if (!string.IsNullOrEmpty(jodetail["m"].ToString()))
                {
                    if (jodetail["m"].ToString() == "1")//成功
                    {
                        return new BonusPostResponse();
                    }
                    else
                    {
                        return new BonusPostResponse() { Code = (int)jodetail["m"], Message = (string)jodetail["_e"] };
                    }
                }
                else
                {
                    return new BonusPostResponse() { Code = BonusCodeEnum.Fail.GetValue(), Message = BonusCodeEnum.Fail.GetDesc() };
                }

            }
            catch (Exception ex)
            {
                return new BonusPostResponse() { Code = BonusCodeEnum.Fail.GetValue(), Message = ex.Message };
            }

        }
    }

}
