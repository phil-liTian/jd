using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQSubscribe
{
    public class ModifyVipBonusSub
    {
        #region
        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        #endregion
        public static async Task<BaseModel> Sub(ModifyVipBonusModel request)
        {
            BaseModel res = new BaseModel();
            var mallcard = await mallcardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.CardRefID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.DStatus = -1;
                res.Message = "线上会员不存在";
                return res;
            }
            //积分清零需要单独处理一下
            if (request.BonusAction == Enum.BonusAction.BonusClear_Redu)
            {
                #region 生成积分清零类型积分变更记录
                var model = new BonusHistoryUser();
                model.MallID = request.MallID;
                model.UserID = mallcard.UID;
                model.RefID = request.RefID;
                model.BonusAction = request.BonusAction;
                model.ActionName = request.BonusAction.GetDesc();
                model.Bonus = request.GetBonus;
                model.BonusTime = request.CreateTime;
                model.UpdateTime = DateTime.Now;
                model.CalculateTime = request.CreateTime;
                model.RealBonus = request.GetBonus;
                model.Desc = request.BonusAction.GetDesc();
                model.UsableBonus = request.AfterBonus;
                model.MallCardID = mallcard.ID;
                model.CardNo = mallcard.CardNo;
                model.Mobile = mallcard.Mobile;
                model.OpenCardNo = mallcard.RefID;
                await bonushistoryuserrep.InsertAsync(model);
                #endregion
            }
            ///当获得积分大于或者小于0时触发积分推送
            if (request.GetBonus != 0 && request.BonusAction != Enum.BonusAction.BonusClear_Redu)
            {
                #region 消息中心推送1.0
                try
                {

                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (request.AfterBonus).ToString());
                    parameters.Add("changeScore", request.GetBonus.ToString());
                    parameters.Add("changeTime", request.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("scoreType", request.BonusAction.GetDesc());
                    parameters.Add("changeRemark", string.IsNullOrEmpty(request.Desc) ? request.BonusAction.GetDesc() : request.Desc);
                    MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                    {
                        BusinessModuleId = "point",
                        BusinessNodeId = "pointchange",
                        MallId = (int)request.MallID,
                        Parameters = parameters,
                        UserId = mallcard.UID
                    };
                    //推送消息
                    MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                }
                catch (Exception)
                {

                }
                #endregion

                #region 消息中心推送2.0
                try
                {
                    //触发积分变更推送
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (request.AfterBonus).ToString());
                    parameters.Add("changeScore", request.GetBonus.ToString());
                    parameters.Add("changeTime", request.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("scoreType", request.BonusAction.GetDesc());
                    parameters.Add("changeRemark", string.IsNullOrEmpty(request.Desc) ? request.BonusAction.GetDesc() : request.Desc);

                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "point",
                        Event = "pointchange",
                        MallId = request.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                    };
                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {

                }
                #endregion
            }

            if (request.GetBonus != 0)
            {
                #region 触发通知第三方平台积分变更
                await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mallcard.UID, MallID = request.MallID, Bonus = request.GetBonus, RefID = request.RefID });
                #endregion
            }

            #region 积分变更事件埋点

            ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
            {
                EventID = string.Format("{0}{1}{2}", request.MallID, request.BonusAction, request.RefID),
                MallID = request.MallID,
                UserID = mallcard.UID,
                CardNo = mallcard.CardNo,
                GetBonus = request.GetBonus,
                AfterBonus = request.AfterBonus,
                BonusAction = request.BonusAction,
                Desc = request.Desc,
                RefID = request.RefID,
                CreateTime = request.CreateTime,
                //BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData
            };
            int businessSourceID = 0;
            if(int.TryParse(request.BusinessSourceID,out businessSourceID))
            {
                mqBonusChange.BusinessSourceID = businessSourceID;
            }
            long cardTypeID = 0;
            //获取返回的积分前会员等级
            if (!string.IsNullOrEmpty(request.CardTypeID))
            {
                var memecc =await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Code == request.CardTypeID && t.Status == Mall.Enum.Status.Normal);
                if (memecc != null)
                {
                    cardTypeID = memecc.ID;
                }
            }
            mqBonusChange.CardTypeID = cardTypeID;
            BonusChangePub.Pub(mqBonusChange);

            #endregion
            return res;
        }
    }
}
