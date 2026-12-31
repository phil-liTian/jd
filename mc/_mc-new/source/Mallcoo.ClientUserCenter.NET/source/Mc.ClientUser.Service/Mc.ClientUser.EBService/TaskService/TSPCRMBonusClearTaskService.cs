using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Protocol.Std;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.EBService
{
    /// <summary>
    /// 
    /// </summary>
    public class TSPCRMBonusClearTaskService
    {
        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly CRMEventBusTaskRepo crmEventBusTaskRepo = RepositoryContainer.Resolve<CRMEventBusTaskRepo>();
        private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();

        /// <summary>
        /// TSP单任务回调
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DequeueAsync(long id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await crmEventBusTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"CRMEventBusTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"CRMEventBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await crmEventBusTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.CRMEventBusTask task)
        {
            var response = new ResponseModel();

            //TODO 执行
            if (task.CRMType == 1)
            {
                response = await ExecuteTaskByCRM2(task);
            }
            else
            {
                response = await ExecuteTaskByCRM3(task);
            }

            if (response.Code == CodeEnum.Success.GetValue())
            {
                await crmEventBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
            }
            //接口超时
            else if (response.Code == CodeEnum.TimeOut.GetValue())
            {
                await crmEventBusTaskRepo.UnDequeueAsync(task.ID);
            }
            else
            {
                //失败
                // 结束状态返回给TSP相当于成功
                response.Code = CodeEnum.Success.GetValue();
                await crmEventBusTaskRepo.DequeueFailedAsync(task.ID, response.Message);
            }

            return response;
        }

        private static async Task<ResponseModel> ExecuteTaskByCRM2(Entity.Task.CRMEventBusTask item)
        {
            var response = new ResponseModel();

            var sub_BonusClearInform = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.MQ.Model.SubModel.MQ_Sub_BonusClearInform>(item.BusData.ToBsonDocument());
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == sub_BonusClearInform.MallID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal && t.RefID == sub_BonusClearInform.UserID.ToString());
            if (mallCard != null)
            {
                #region 触发积分变更推送
                #region 消息中心推送1.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (sub_BonusClearInform.CurScore).ToString());
                    parameters.Add("changeScore", sub_BonusClearInform.ChangeScore.ToString());
                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("scoreType", BonusAction.BonusClear_Redu.GetDesc());
                    parameters.Add("changeRemark", BonusAction.BonusClear_Redu.GetDesc());
                    TemplateMessage templateMessage = new TemplateMessage()
                    {
                        BusinessModuleId = "point",
                        BusinessNodeId = "pointchange",
                        MallId = (int)sub_BonusClearInform.MallID,
                        Parameters = parameters,
                        UserId = mallCard.UID
                    };
                    //推送消息
                    //推送消息
                    if (sub_BonusClearInform.SendTime.HasValue)
                    {
                        if (sub_BonusClearInform.SendTime.Value.AddMinutes(1) <= DateTime.Now)
                        {
                            var aa = TemplateMessageService.Instance.Send(templateMessage);
                        }
                        else
                        {
                            var aa = TemplateMessageService.Instance.SendAt(sub_BonusClearInform.SendTime.Value, templateMessage);
                        }
                    }
                    else
                    {
                        var aa = TemplateMessageService.Instance.Send(templateMessage);
                    }
                }
                catch (Exception ex)
                {

                }
                #endregion
                #region 消息中心推送2.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (sub_BonusClearInform.CurScore).ToString());
                    parameters.Add("changeScore", sub_BonusClearInform.ChangeScore.ToString());
                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("scoreType", BonusAction.BonusClear_Redu.GetDesc());
                    parameters.Add("changeRemark", BonusAction.BonusClear_Redu.GetDesc());
                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "point",
                        Event = "pointchange",
                        MallId = mallCard.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCard.UID }
                    };
                    //消息发送时间处理
                    if (sub_BonusClearInform.SendTime.HasValue && sub_BonusClearInform.SendTime.Value.AddMinutes(1) > DateTime.Now)
                    {
                        var sendTime = sub_BonusClearInform.SendTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = Convert.ToDateTime(sendTime) };
                    }
                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {

                }
                #endregion
                #endregion
            }

            return response;
        }

        private static async Task<ResponseModel> ExecuteTaskByCRM3(Entity.Task.CRMEventBusTask item)
        {
            var response = new ResponseModel();

            var sub_BonusClearInform = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.MQ.Model.SubModel.MQ_SubCRM3_BonusClearInform>(item.BusData.ToBsonDocument());
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == sub_BonusClearInform.projectId && t.RefID == sub_BonusClearInform.userRefId && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallCard != null)
            {
                #region 触发积分变更推送
                #region 消息中心推送1.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (sub_BonusClearInform.currentBonus).ToString());
                    parameters.Add("changeScore", sub_BonusClearInform.changeBonus.ToString());
                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("scoreType", BonusAction.BonusClear_Redu.GetDesc());
                    parameters.Add("changeRemark", BonusAction.BonusClear_Redu.GetDesc());
                    TemplateMessage templateMessage = new TemplateMessage()
                    {
                        BusinessModuleId = "point",
                        BusinessNodeId = "pointchange",
                        MallId = (int)mallCard.MallID,
                        Parameters = parameters,
                        UserId = mallCard.UID
                    };
                    //消息发送时间处理
                    if (sub_BonusClearInform.sendTime.HasValue && sub_BonusClearInform.sendTime.Value.AddMinutes(1) > DateTime.Now)
                    {
                        MessageCenter.Client.Std.TemplateMessageService.Instance.SendAt(sub_BonusClearInform.sendTime.Value, templateMessage);
                    }
                    else
                    {
                        MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                    }
                }
                catch (Exception ex)
                {

                }
                #endregion
                #region 消息中心推送2.0
                try
                {
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (sub_BonusClearInform.currentBonus).ToString());
                    parameters.Add("changeScore", sub_BonusClearInform.changeBonus.ToString());
                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("scoreType", BonusAction.BonusClear_Redu.GetDesc());
                    parameters.Add("changeRemark", BonusAction.BonusClear_Redu.GetDesc());
                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "point",
                        Event = "pointchange",
                        MallId = mallCard.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCard.UID }
                    };
                    //消息发送时间处理
                    if (sub_BonusClearInform.sendTime.HasValue && sub_BonusClearInform.sendTime.Value.AddMinutes(1) > DateTime.Now)
                    {
                        var sendTime = sub_BonusClearInform.sendTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        msgRequest.ExtConfig = new MessageCenter2.Client.Std.contract.ExtConfig() { SendTime = Convert.ToDateTime(sendTime) };
                    }
                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {

                }
                #endregion
                #endregion
            }

            return response;
        }
    }
}
