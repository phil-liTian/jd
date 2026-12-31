using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.Mall.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.ThirdPartAgent;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    /// <summary>
    /// 免密支付
    /// </summary>
    public class ParkFeeMianmiTac : BonusTacticSuper
    {
        private MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }


        public override async Task<BonusPostResponse> Handling(long mallID, long shopID, long userID, BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCheck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = "", string remark1 = "", string remark2 = "", string remark3 = "", string remark4 = "", string other = "", string appchannelID = "", string appchannelName = "", Mc.ClientUser.Enum.PayType paytype = 0, int BusinessSourceID = 0,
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
            BonusPostResponse res = new BonusPostResponse();
            var userContext = await ThirdPartContext.GetUserHelper(mallID);
            var mallcard = await userContext.GetMallCard(mallID, userID: userID);
            //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var desc = !string.IsNullOrEmpty(r) ? r : ((MVip.Code.Enum.BonusAction)Mc.ClientUser.ThirdPartAgent.Base.UserBase.ThirdCRMBonusAction(bac)).GetDesc();

            var result = MallCardHelper.MallCardOutSideHelper.BonusDeductCash(new MVip.Contract.Param.BonusDeductCashParam()
            {
                MallID = mallID,
                Amount = cost.HasValue ? cost.Value : 0,
                BonusAction = (MVip.Code.Enum.BonusAction)Mc.ClientUser.ThirdPartAgent.Base.UserBase.ThirdCRMBonusAction(bac),
                Bonus = bonus.HasValue ? bonus.Value : 0,
                QueryType = Mc.MVip.Code.Enum.QueryType.CardNo,
                Query = mallcard.RefID,
                Reason = desc,
                TradeSerialNo = refid,
                Other = other,
            });
            if (result != null)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                if (result.Code == 1 && result.Data != null)
                {
                    res.Data = new BonusPostCModel()
                    {
                        Park_Amount = result.Data.Amount,
                        Park_Bonus = result.Data.Bonus,
                        Park_CurrentBonus = result.Data.CurrentBonus,
                        Park_SurplusAmount = result.Data.SurplusAmount,
                        CardTypeID = mallcard.CardTypeID ?? 0
                    };
                    
                    //记录积分变更日志
                    //会员积分历史

                    var model = new BonusHistoryUser();
                    model.MallID = mallID;

                    model.UserID = userID;
                    model.RefID = refid;
                    model.BonusAction = bac;
                    model.ActionName = bac.GetDesc();
                    model.Bonus = bonus.Value;
                    model.UsableBonus = result.Data.CurrentBonus;
                    model.RealBonus = bonus.Value;
                    model.DesiredBonus = bonus.Value;
                    model.Desc = desc;
                    model.MallCardID = mallcard.ID;
                    model.CardNo = mallcard.CardNo;
                    model.OpenCardNo = mallcard.RefID;
                    model.Mobile = mallcard.Mobile;
                    model.BonusTime = BonusTime.HasValue ? BonusTime.Value : DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    model.CreatorID = creatorID;
                    model.Creator = Creator;
                    model.UpdatorID = creatorID;
                    model.Updator = Creator;
                    model.CalculateTime = BonusTime.HasValue ? BonusTime.Value : model.UpdateTime;
                    model.AppchannelID = appchannelID;
                    model.AppchannelName = appchannelName;
                    model.Remark1 = remark1;
                    model.Remark2 = remark2;
                    model.Remark3 = remark3;
                    model.Remark4 = remark4;
                    model.Other = other;
                    model.BusinessSourceID = BusinessSourceID;
                    model.BusinessSourceData = BusinessSourceData;
                    model.CardTypeID = mallcard.CardTypeID ?? 0;
                    await bonushistoryuserrep.InsertAsync(model);
                    //积分上限历史
                    await BasicTac.UpdateBonusHistoryLimit(mallID, userID, bac, bonus.Value, BonusTime.Value, shopID);
                }
            }
            else
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = CodeEnum.Error.GetDesc();
            }
            return res;
        }
    }
}
