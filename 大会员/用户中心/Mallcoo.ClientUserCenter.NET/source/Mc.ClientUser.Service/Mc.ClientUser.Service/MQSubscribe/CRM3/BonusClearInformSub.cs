using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.AliPay;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    /// 积分清零执行提醒
    /// </summary>
    public class BonusClearInformSub
    {
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static CRMEventBusTaskRepo crmEventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CRMEventBusTaskRepo>();
            }
        }

        private static AliPayBonusClearSendMeassgeTaskRepo aliPayBonusClearSendMeassgeTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayBonusClearSendMeassgeTaskRepo>();
            }
        }
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_BonusClearInform>("crm3.bonusclearInform.usercenter", "crm3.biz", "crm3.bonuschange", BonusClearInform);
        }

        private static bool BonusClearInform(MQ_SubCRM3_BonusClearInform sub_BonusClearInform)
        {
            //添加支付宝发送清零通知task
            try
            {
                if (sub_BonusClearInform.bonusEvent == BonusAction.BonusClear_Redu.GetValue())
                {
                    var aiTask = new AliPayBonusClearSendMeassgeTask()
                    {
                        GroupID = sub_BonusClearInform.groupID,
                        MallID = sub_BonusClearInform.projectId,
                        UID = 0,
                        UserRefId = sub_BonusClearInform.userRefId,
                        Mobile = sub_BonusClearInform.mobile,
                        CardNo = sub_BonusClearInform.cardNo,
                        CurrentBonus = sub_BonusClearInform.currentBonus,
                        ChangeBonus = sub_BonusClearInform.changeBonus,
                        ChangeTime = sub_BonusClearInform.changeTime,
                        BonusEvent = BonusAction.BonusClear_Redu.GetValue(),
                        SendTime = sub_BonusClearInform.sendTime,
                        Remark = sub_BonusClearInform.remark,
                    };
                    aliPayBonusClearSendMeassgeTaskRepo.InsertAsync(aiTask, writeConcern: WriteConcern.W1).Wait();
                }
            }
            catch
            { }

            var task = new CRMEventBusTask()
            {
                MallID = sub_BonusClearInform.projectId,
                CrmUserID = sub_BonusClearInform.userRefId,
                Mobile = sub_BonusClearInform.mobile,
                BusData = sub_BonusClearInform.ToBsonDocument(),
                CRMType = 2,
                BusinessType = 2,
                IsLocked = true
            };

            crmEventBusTaskRepo.InsertAsync(task, writeConcern: WriteConcern.W1).Wait();

            
            var request = new StagingRequestInt64
            {
                Data = task.ID,
                Suffix = "CRMEventBusTask_BonusClearInform",
                MallID = task.MallID,
                RouteUrl = "/BonusClear/Dequeue"//_defaultRouteUrl
            };
             
            var result = StagingServiceFactory.Instance.SendAsync(request).Result;
            if (result.IsFailed())
            {
                crmEventBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
                System.Threading.Thread.Sleep(1000);
                return false;
            }

            return true;
            //var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_BonusClearInform.projectId && t.RefID == sub_BonusClearInform.userId.ToString() && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal).Result;
            //if (mallcard != null)
            //{
            //    #region 触发积分变更推送
            //    #region 消息中心推送2.0
            //    try
            //    {
            //        //消息推送参数
            //        Dictionary<string, string> parameters = new Dictionary<string, string>();
            //        parameters.Add("curScore", (sub_BonusClearInform.currentBonus).ToString());
            //        parameters.Add("changeScore", sub_BonusClearInform.changeBonus.ToString());
            //        parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
            //        parameters.Add("scoreType", BonusAction.BonusClear_Redu.GetDesc());
            //        parameters.Add("changeRemark", BonusAction.BonusClear_Redu.GetDesc());
            //        MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
            //        {
            //            Module = "point",
            //            Event = "pointchange",
            //            MallId = mallcard.MallID,
            //            Parameters = parameters,
            //            UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
            //        };
            //        //消息发送时间处理
            //        if (sub_BonusClearInform.sendTime.HasValue && sub_BonusClearInform.sendTime.Value.AddMinutes(1) > DateTime.Now)
            //        {
            //            msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sub_BonusClearInform.sendTime.Value };
            //        }
            //        Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //    #endregion
            //    #endregion
            //}
            //return true;
        }
    }
}
