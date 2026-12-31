using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Code;
using MongoDB.Repository;

namespace Mc.ClientUser.Business.BonusTacticCenter.Tactics
{
    public class RollBackTac : BonusTacticSuper
    {
        private static BonusHistoryUserRepo bonushistoryuserrepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        public override async Task<BonusPostResponse> Handling(long mallID, long shopID, long userID, BonusAction bac, string refid, string r, double? bonus, double? cost, string tradeSerialNo, DateTime? BonusTime, long creatorID, string Creator, bool isOnlyCheck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = "", string remark1 = "", string remark2 = "", string remark3 = "", string remark4 = "", string other = "", string appchannelID = "", string appchannelName = "", PayType paytype = 0, int BusinessSourceID = 0, string BusinessSourceData = "", double totalAmount = 0, double promotionAmount = 0, List<ConsumePromotion> consumePromotionList = null, List<ConsumePay> consumePayList = null, List<ConsumeSku> consumeSkuList = null, bool isBatch = false, bool isAsynchronous = false, string rollBackRefID = "", List<string> consumePhotoList = null, string tradeNo = "", DateTime? bonusClearTime = null, DateTime? submitTime = null, string kfDesc = "",Currency? currency = null , double currencyAmount = 0, decimal exchangeRate = 1, List<ExchangeRateItem> exchangeRateItems = null,
            double? multiplier = null,
            int? notBonus = null)
        {
            BonusPostResponse res = new BonusPostResponse();
            var userContext = await ThirdPartContext.GetUserHelper(mallID);
            var tacres = await userContext.ModifyVipBonusRevoke(new ModifyVipBonusRevokeRequest()
            {
                MallID = mallID,
                BonusAction = bac,
                AppChannelID = appchannelID,
                AppChannelName = appchannelName,
                BusinessSourceID = BusinessSourceID,
                BusinessSourceData = BusinessSourceData,
                RefID = refid,
                RollBackRefID = rollBackRefID,
                UserID = userID,
                Bonus = bonus.HasValue ? bonus.Value : 0,
                Reason = r,
                Other = other
            });
            if (tacres != null && tacres.Code == 1)
            {
                var desc = !string.IsNullOrEmpty(r) ? r : bac.GetDesc();
                var model = new BonusHistoryUser();
                model.MallID = mallID;

                model.UserID = userID;
                model.RefID = rollBackRefID;
                if (tacres.Data.RollBackBonusAction.HasValue)
                {
                    model.BonusAction = tacres.Data.RollBackBonusAction.Value;// bac;
                }

                model.ActionName = tacres.Data.RollBackBonusAction.GetDesc();
                model.Bonus = tacres.Data.GetBonus;

                model.BonusTime = BonusTime.HasValue ? BonusTime.Value : DateTime.Now;
                model.UpdateTime = DateTime.Now;
                model.CreatorID = creatorID;
                model.Creator = Creator;
                model.UpdatorID = creatorID;
                model.Updator = Creator;
                model.CalculateTime = BonusTime.HasValue ? BonusTime.Value : model.UpdateTime;
                model.AppchannelID = appchannelID;
                model.AppchannelName = appchannelName;
                model.RealBonus = tacres.Data.GetBonus;
                model.DesiredBonus = tacres.Data.GetBonus;
                model.Desc = desc;
                model.Remark1 = remark1;
                model.Remark2 = remark2;
                model.Remark3 = remark3;
                model.Remark4 = remark4;
                model.Other = other;
                model.BusinessSourceID = BusinessSourceID;
                model.BusinessSourceData = BusinessSourceData;
                //会员积分历史
                model.UsableBonus = tacres.Data.Bonus;
                model.MallCardID = tacres.Data.MallCardID;
                model.CardNo = tacres.Data.CardNo;
                model.OpenCardNo = tacres.Data.MallCardRefID;
                model.Mobile = tacres.Data.Mobile;
                model.CardTypeID = tacres.Data.CardTypeID;

                await bonushistoryuserrepo.InsertAsync(model);

                res.Data = new BonusPostCModel()
                {
                    Bonus = tacres.Data.GetBonus,
                    GetBonus = tacres.Data.Bonus,
                    CardTypeID = tacres.Data.CardTypeID
                };
            }
            else
            {
                res.Code = tacres.Code;
                res.Message = tacres.Message;
            }

            return res;
        }
    }
}
