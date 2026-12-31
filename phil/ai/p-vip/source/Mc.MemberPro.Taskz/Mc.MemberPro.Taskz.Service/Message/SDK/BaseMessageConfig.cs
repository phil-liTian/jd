using Mc.MemberPro.Code;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service.Message.SDK
{
    /// <summary>
    /// 消息发送配置基类
    /// </summary>
    public abstract class BaseMessageConfig
    {
        /// <summary>
        /// 购买/续费/激活 发送配置
        /// </summary>
        private static List<MessageCenter.Protocol.Std.SendConfig> sendConfigs = null;

        /// <summary>
        /// 发送配置上次更新时间
        /// </summary>
        private DateTime updateTime;

        /// <summary>
        /// 发送配置更新间隔（单位：分钟）
        /// </summary>
        private const int SENDCONFIG_INVERTAL_MINUTES = 10;

        /// <summary>
        /// 定时更新发放配置实体
        /// </summary>
        /// <param name="businessModuleId"></param>
        /// <param name="businessNodeId"></param>
        /// <returns></returns>
        protected virtual async Task<List<MessageCenter.Protocol.Std.SendConfig>> GetConfig(string businessModuleId, string businessNodeId)
        {
            //if (sendConfigs == null || sendConfigs.Count == 0 || updateTime <= DateTime.Now.AddMinutes(-SENDCONFIG_INVERTAL_MINUTES))
            //{
            //    try
            //    {
            //        var sendConfigResponse =await Mc.MessageCenter.Client.TemplateMessageService.Instance.GetSendConfigsAsync(businessModuleId, businessNodeId);

            //        sendConfigs = sendConfigResponse.Data;

            //        updateTime = DateTime.Now;
            //    }
            //    catch (Exception ex)
            //    {
            //        LogUtil.GetInstance.LogError("付费会员消息推送，定时更新发放配置实体报错",ex);
            //    }

            //    return sendConfigs;
            //}

            var sendConfigResponse = await Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.GetSendConfigsAsync(businessModuleId, businessNodeId);
            sendConfigs = sendConfigResponse.Data;
            return sendConfigs;
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="messageTask">待执行任务实体</param>
        /// <param name="msgAuthList">用户订阅授权记录</param>
        /// <param name="businessModuleId">消息模板ID</param>
        /// <param name="businessNodeId">消息节点ID</param>
        /// <param name="paramDic">模板对应参数</param>
        /// <param name="sendAt">消息定时发放时间</param>
        /// <returns></returns>
        protected virtual async Task SendMessage(MemberPlusMessageTask messageTask, List<MsgAuthRecord> msgAuthList, string businessModuleId, string businessNodeId
            , Dictionary<string, string> paramDic, DateTime? sendAt = null)
        {
            #region 发放配置获取及检查
            await GetConfig(businessModuleId, businessNodeId);
            var sendConfig = sendConfigs?.FirstOrDefault(x => x.Enabled && x.MallBizNode.MallId == messageTask.MallID);
            if (sendConfigs == null || sendConfigs.Count == 0 || sendConfig == null)
            {
                messageTask.IsSuccess = true;
                messageTask.Response = "未找到发送配置，直接将任务置为完成";
                return;
            }
            if (!sendConfig.Enabled)
            {
                messageTask.IsSuccess = true;
                messageTask.Response = "发送配置未启用，直接将任务置为完成";
                return;
            }
            #endregion

            #region 调用消息中心接口发送消息
            //1.0
            SendV1(messageTask, businessModuleId, businessNodeId, paramDic, sendAt);
            //2.0
            SendV2(messageTask, msgAuthList, businessModuleId, businessNodeId, paramDic);
            #endregion
        }

        #region 调用消息中心接口1.0发送消息
        /// <summary>
        /// 调用消息中心接口1.0发送消息
        /// </summary>
        /// <param name="messageTask">待执行任务实体</param>
        /// <param name="businessModuleId">消息模板ID</param>
        /// <param name="businessNodeId">消息节点ID</param>
        /// <param name="paramDic">模板对应参数</param>
        /// <param name="sendAt">消息定时发放时间</param>
        private void SendV1(MemberPlusMessageTask messageTask, string businessModuleId, string businessNodeId, Dictionary<string, string> paramDic, DateTime? sendAt)
        {
            var messageRequest = new MessageCenter.Protocol.Std.TemplateMessage()
            {
                BusinessModuleId = businessModuleId,
                BusinessNodeId = businessNodeId,
                MallId = (int)messageTask.MallID,
                UserId = messageTask.UserID,
                Parameters = paramDic
            };
            try
            {

                var messageResponse = Send(messageRequest, sendAt);
                messageTask.IsSuccess = messageResponse.Success;
                messageTask.Response = Newtonsoft.Json.JsonConvert.SerializeObject(messageResponse);
            }
            catch (Exception ex)
            {
                messageTask.Response = ex.ToString();
            }
        }

        /// <summary>
        /// 调用发送消息接口
        /// </summary>
        /// <param name="messageRequest">发送消息入参DTO</param>
        /// <param name="sendAt">定时发送时间</param>
        /// <returns></returns>
        private Mc.MessageCenter.Protocol.Std.Response Send(MessageCenter.Protocol.Std.TemplateMessage messageRequest, DateTime? sendAt)
        {
            if (sendAt.HasValue)
            {
                return Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.SendAt(sendAt.Value, messageRequest);
            }
            else
            {
                return Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.Send(messageRequest);
            }
        }
        #endregion

        #region 调用消息中心接口2.0发送消息
        /// <summary>
        /// 调用消息中心接口1.0发送消息
        /// </summary>
        /// <param name="messageTask">待执行任务实体</param>
        /// <param name="msgAuthList">用户订阅授权记录</param>
        /// <param name="businessModuleId">消息模板ID</param>
        /// <param name="businessNodeId">消息节点ID</param>
        /// <param name="paramDic">模板对应参数</param>
        private void SendV2(MemberPlusMessageTask messageTask, List<MsgAuthRecord> msgAuthList, string businessModuleId, string businessNodeId
            , Dictionary<string, string> paramDic)
        {
            var request = GetSendV2Request(messageTask, msgAuthList, businessModuleId, businessNodeId, paramDic);
            try
            {
                var response = Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(request);
                messageTask.IsSuccess = response.Code == (int)CodeEnum.Success;
                messageTask.Response = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            }
            catch (Exception ex)
            {
                messageTask.Response = ex.ToString();
            }
        }

        /// <summary>
        /// 获取2.0的接口入参
        /// </summary>
        /// <param name="messageTask">待执行任务实体</param>
        /// <param name="msgAuthList">用户订阅授权记录</param>
        /// <param name="businessModuleId">消息模板ID</param>
        /// <param name="businessNodeId">消息节点ID</param>
        /// <param name="paramDic">模板对应参数</param>
        /// <returns></returns>
        private MessageCenter2.Client.Std.contract.SendMessageRequest GetSendV2Request(MemberPlusMessageTask messageTask, List<MsgAuthRecord> msgAuthList
            , string businessModuleId, string businessNodeId, Dictionary<string, string> paramDic)
        {
            MsgAuthRecord msgAuth = msgAuthList.FirstOrDefault(x => x.RefID == messageTask.OrderID.ToString());

            var request = new MessageCenter2.Client.Std.contract.SendMessageRequest()
            {
                Module = businessModuleId,
                Event = businessNodeId,
                MallId = messageTask.MallID,
                Parameters = paramDic
            };
            request.Order = new MessageCenter2.Client.Std.contract.OrderCollection()
            {
                AuthApplyId = msgAuth?.AuthID,
                BusinessId = messageTask.ID,
                RelationId = messageTask.OrderID.ToString()
            };
            request.UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
            {
                UserId = messageTask.UserID,
                UserType = 1 //1：顾客
            };

            return request;
        }
        #endregion
    }
}
