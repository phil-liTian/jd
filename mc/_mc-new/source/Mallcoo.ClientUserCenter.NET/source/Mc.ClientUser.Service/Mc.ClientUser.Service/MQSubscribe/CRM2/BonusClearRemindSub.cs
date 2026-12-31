using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
{
    /// <summary>
    /// 积分清零预提醒发布订阅
    /// </summary>
    public class BonusClearRemindSub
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
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_BonusClearRemind>("crm2.bonusclearremid.usercenter", "crm2", "crm2.bonusclearremid", BonusClearRemind);
        }
        private static bool BonusClearRemind(MQ_Sub_BonusClearRemind sub_bonusclearremind)
        {
            var task = new CRMEventBusTask()
            {
                MallID = sub_bonusclearremind.MallID,
                CrmUserID = sub_bonusclearremind.UserID.ToString(),
                Mobile = sub_bonusclearremind.Mobile,
                BusData = sub_bonusclearremind.ToBsonDocument(),
                CRMType = 1,
                BusinessType = 1,
                IsLocked = true
            };

            crmEventBusTaskRepo.InsertAsync(task, writeConcern: WriteConcern.W1).Wait();

            var request = new StagingRequestInt64
            {
                Data = task.ID,
                Suffix = "CRMEventBusTask_BonusClearRemind",
                MallID = task.MallID,
                RouteUrl = "/BonusClearRemind/Dequeue"//_defaultRouteUrl
            };

            var result = StagingServiceFactory.Instance.SendAsync(request).Result;
            if (result.IsFailed())
            {
                crmEventBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
                System.Threading.Thread.Sleep(1000);
                return false;
            }

            return true;
            //var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_bonusclearremind.MallID && t.RefID == sub_bonusclearremind.UserID.ToString() && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true).Result;
            //if (mallcard != null)
            //{
            //    #region 消息中心推送1.0
            //    try
            //    {
            //        //消息推送参数
            //        Dictionary<string, string> parameters = new Dictionary<string, string>();
            //        parameters.Add("ExpireTime", sub_bonusclearremind.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss"));
            //        parameters.Add("ExpirePoint", sub_bonusclearremind.CurExpireScore.ToString());
            //        parameters.Add("ExpirePointTotal", sub_bonusclearremind.TotalExpireScore.ToString());
            //        parameters.Add("curScore", sub_bonusclearremind.MallCardBonus.ToString());
            //        TemplateMessage templateMessage = new TemplateMessage()
            //        {
            //            BusinessModuleId = "point",
            //            BusinessNodeId = "PointExpireRemind",
            //            MallId = (int)sub_bonusclearremind.MallID,
            //            Parameters = parameters,
            //            UserId = mallcard.UID
            //        };
            //        //推送消息
            //        if (sub_bonusclearremind.SendTime.HasValue)
            //        {
            //            if (sub_bonusclearremind.SendTime.Value.AddMinutes(1) <= DateTime.Now)
            //            {
            //                var aa = TemplateMessageService.Instance.Send(templateMessage);
            //            }
            //            else
            //            {
            //                var aa = TemplateMessageService.Instance.SendAt(sub_bonusclearremind.SendTime.Value, templateMessage);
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
            //        parameters.Add("ExpireTime", sub_bonusclearremind.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss"));
            //        parameters.Add("ExpirePoint", sub_bonusclearremind.CurExpireScore.ToString());
            //        parameters.Add("ExpirePointTotal", sub_bonusclearremind.TotalExpireScore.ToString());
            //        parameters.Add("curScore", sub_bonusclearremind.MallCardBonus.ToString());
            //        MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
            //        {
            //            Module = "point",
            //            Event = "PointExpireRemind",
            //            MallId = mallcard.MallID,
            //            Parameters = parameters,
            //            UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
            //        };
            //        //消息发送时间处理
            //        if (sub_bonusclearremind.SendTime.HasValue && sub_bonusclearremind.SendTime.Value.AddMinutes(1) > DateTime.Now)
            //        {
            //            msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = sub_bonusclearremind.SendTime.Value };
            //        }
            //        Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //    #endregion

            //}
            //return true;
        }
    }
}
