using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.HF.Staging;
using Mc.HF.Staging.Client;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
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
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_BonusClearInform>("crm2.bonusclearInform.usercenter", "crm2", "crm2.bonusclearInform", UpdateBonusHistoryUser);
        }

        private static bool UpdateBonusHistoryUser(MQ_Sub_BonusClearInform sub_BonusClearInform)
        {
            var task = new CRMEventBusTask()
            {
                MallID = sub_BonusClearInform.MallID,
                CrmUserID = sub_BonusClearInform.UserID.ToString(),
                BusData = sub_BonusClearInform.ToBsonDocument(),
                CRMType = 1,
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
            //var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_BonusClearInform.MallID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal && t.RefID == sub_BonusClearInform.UserID.ToString()).Result;
            //if (mallcard != null)
            //{
            //    #region 触发积分变更推送
            //    #region 消息中心推送1.0
            //    try
            //    {
            //        //消息推送参数
            //        Dictionary<string, string> parameters = new Dictionary<string, string>();
            //        parameters.Add("curScore", (sub_BonusClearInform.CurScore).ToString());
            //        parameters.Add("changeScore", sub_BonusClearInform.ChangeScore.ToString());
            //        parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
            //        parameters.Add("scoreType", BonusAction.BonusClear_Redu.GetDesc());
            //        parameters.Add("changeRemark", BonusAction.BonusClear_Redu.GetDesc());
            //        TemplateMessage templateMessage = new TemplateMessage()
            //        {
            //            BusinessModuleId = "point",
            //            BusinessNodeId = "pointchange",
            //            MallId = (int)sub_BonusClearInform.MallID,
            //            Parameters = parameters,
            //            UserId = mallcard.UID
            //        };
            //        //推送消息
            //        //推送消息
            //        if (sub_BonusClearInform.SendTime.HasValue)
            //        {
            //            if (sub_BonusClearInform.SendTime.Value.AddMinutes(1) <= DateTime.Now)
            //            {
            //                var aa = TemplateMessageService.Instance.Send(templateMessage);
            //            }
            //            else
            //            {
            //                var aa = TemplateMessageService.Instance.SendAt(sub_BonusClearInform.SendTime.Value, templateMessage);
            //            }
            //        }
            //        else
            //        {
            //            var aa = TemplateMessageService.Instance.Send(templateMessage);
            //        }
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //    #endregion
            //    #region 消息中心推送2.0
            //    try
            //    {
            //        //消息推送参数
            //        Dictionary<string, string> parameters = new Dictionary<string, string>();
            //        parameters.Add("curScore", (sub_BonusClearInform.CurScore).ToString());
            //        parameters.Add("changeScore", sub_BonusClearInform.ChangeScore.ToString());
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
            //        if (sub_BonusClearInform.SendTime.HasValue && sub_BonusClearInform.SendTime.Value.AddMinutes(1) > DateTime.Now)
            //        {
            //            msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sub_BonusClearInform.SendTime.Value };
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
