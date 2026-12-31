using Newtonsoft.Json;
using ShoppingMall.Entity.Other;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK
{
    public static class SendMessageHelper<T> where T : RequestBase
    {
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="param"></param>
        public static string Send(T param, string authApplyId = "")
        {
            var messageRequest = GetParameters(param);
            string msg = "";
            try
            {
                var res = Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.Send(messageRequest);
                msg = JsonConvert.SerializeObject(res);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"msg 消息推送出错：{ex.Message}");
                msg = ex.Message;//如果失败不再重试
            }
            try
            {
                SendV2(param, authApplyId);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"msg2 消息推送出错：{ex.Message}");
            }



            return msg;
        }

        /// <summary>
        /// 消息中心2.0接入
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="parameters"></param>
        /// <param name="_event"></param>
        /// <param name="module"></param>
        /// <param name="businessId"></param>
        public static void SendV2(T param, string authApplyId = "")
        {
            //authApplyId 不做判断 为空也推送

            string tracnId = Loger.GetInstance.GetTraceId();
            var request = new Mc.MessageCenter2.Client.Std.contract.SendMessageRequest
            {
                Module = param.BusinessModuleId,
                Event = param.BusinessNodeId,
                MallId = param.MallId,
                Order = new Mc.MessageCenter2.Client.Std.contract.OrderCollection
                {
                    AuthApplyId = authApplyId
                },
                Parameters = GetParameters2(param),

                UserAuth = new Mc.MessageCenter2.Client.Std.contract.UserAuth
                {
                    UserId = param.UserId,
                    UserType = 1
                },
            };
            //Loger.GetInstance.LogInfo($"msg2 消息开始推送：mallId-{ param.MallId},接口数据：{JsonConvert.SerializeObject(request)}", tracnId);
            try
            {
                var res = Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(request);

                //Loger.GetInstance.LogInfo($"msg2 消息结束推送：mallId-{ param.MallId},结果:{JsonConvert.SerializeObject(res)}", tracnId);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"msg2 消息推送:mallId-{ param.MallId},错信息：{ex.Message}", tracnId);
            }

        }

        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static Mc.MessageCenter.Protocol.Std.TemplateMessage GetParameters(T request)
        {
            if (request == null)
            {
                return null;
            }
            var dic = new Dictionary<string, string>();
            System.Reflection.PropertyInfo[] properties = request.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            List<string> list = new List<string> {
            nameof(RequestBase.MallId),
            nameof(RequestBase.UserId),
            nameof(RequestBase.BusinessModuleId),
            nameof(RequestBase.BusinessNodeId),
            nameof(RequestBase.Parameters),
            };
            foreach (var item in properties)
            {
                if (list.Contains(item.Name))
                {
                    continue;
                }

                var value = item.GetValue(request);

                dic.Add(item.Name, value == null ? string.Empty : value.ToString());

            }
            return new Mc.MessageCenter.Protocol.Std.TemplateMessage()
            {
                BusinessModuleId = request.BusinessModuleId,
                BusinessNodeId = request.BusinessNodeId,
                MallId = (int)request.MallId,
                UserId = request.UserId,
                Parameters = dic,
            };
        }

        /// <summary>
        /// model转成字典
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetParameters2(T m)
        {
            if (m == null)
            {
                return new Dictionary<string, string>();
            }
            var dict = new Dictionary<string, string>();
            System.Reflection.PropertyInfo[] properties = m.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly);
            foreach (var item in properties)
            {
                var value = item.GetValue(m);
                dict.Add(item.Name, value == null ? string.Empty : value.ToString());
            }

            return dict;
        }

    }

    public static class SendMessageHelper
    {
        /// <summary>
        /// 消息推送模板配置——到期前【PushHours】小时开始推送
        /// </summary>
        public static string PushHours = "PushHours";
        /// <summary>
        /// 消息推送模板配置——提前【PushDays】天
        /// </summary>
        public static string PushDays = "PushDays";
        /// <summary>
        /// 消息推送模板配置——于【PushTime】开始推送
        /// </summary>
        public static string PushTime = "PushTime";
        /// <summary>
        /// 消息推送模板配置——于【PushMins】开始推送
        /// </summary>
        public static string PushMins = "PushMins";

        /// <summary>
        /// 获取消息中心 消息模板 推送时间配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="businessModuleId"></param>
        /// <param name="businessNodeId"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetMessageTemplate(long mallId, string businessModuleId, string businessNodeId)
        {
            var dict = new Dictionary<string, string>();

            var res = System.Threading.Tasks.Task.Run(async () =>
            {
                return await Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.GetSendConfig(new Mc.MessageCenter.Protocol.Std.SendConfigRequest
                {
                    MallId = mallId,
                    ModelId = businessModuleId,
                    NodeId = businessNodeId
                });
            }).Result;

            //如没有开启也不推送
            if (res.Success && res.Data != null && res.Data.Enabled)
            {

                //到期前【PushHours】小时开始推送
                if (res.Data.Options[PushHours] != null)
                {
                    dict.Add(PushHours, res.Data.Options[PushHours].ToString());
                }

                //提前【PushDays】天，于【PushTime】开始推送
                if (res.Data.Options[PushDays] != null)
                {
                    dict.Add(PushDays, res.Data.Options[PushDays].ToString());
                }
                if (res.Data.Options[PushTime] != null)
                {
                    dict.Add(PushTime, res.Data.Options[PushTime].ToString());
                }
                if (res.Data.Options[PushMins] != null)
                {
                    dict.Add(PushMins, res.Data.Options[PushMins].ToString());
                }
            }
            return dict;
        }


        /// <summary>
        /// 获取定时任务的执行时间
        /// </summary>
        /// <param name="configDict"></param>
        /// <param name="PickUpExpire"></param>
        /// <returns></returns>
        public static DateTime? GetExecuteTime(Dictionary<string, string> configDict, DateTime startTime)
        {
            if (configDict.ContainsKey(SDK.SendMessageHelper.PushHours))
            {
                return startTime.AddHours(-Convert.ToInt32(configDict[SDK.SendMessageHelper.PushHours]));
            }
            else if (configDict.ContainsKey(SDK.SendMessageHelper.PushDays))
            {
                var timeStr = startTime.AddDays(-Convert.ToInt32(configDict[SDK.SendMessageHelper.PushDays])).ToString("yyyy-MM-dd " + configDict[SDK.SendMessageHelper.PushTime]);
                return Convert.ToDateTime(timeStr);
            }
            else if (configDict.ContainsKey(SDK.SendMessageHelper.PushMins))
            {
                return startTime.AddMinutes(-Convert.ToInt32(configDict[SDK.SendMessageHelper.PushMins]));
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 计算定时任务的执行时间
        /// </summary>
        /// <param name="item"></param>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public static DateTime? GetExecuteTime(MessageConfigItem item, DateTime startTime)
        {
            try
            {
                if (item == null)
                {
                    return null;
                }
                if (item.PushType == 1 && item.Days >= 0 && !string.IsNullOrWhiteSpace(item.Time))
                {
                    var timeStr = startTime.AddDays(-item.Days).ToString("yyyy-MM-dd " + item.Time);
                    return Convert.ToDateTime(timeStr);
                }
                else if (item.PushType == 2 && item.Hours >= 0 && item.MessageType == Enum.ClientMessageType.ProductOnSale) {
                    return startTime.AddMinutes(-item.Hours);
                }
                else if (item.PushType == 2 && item.Hours >= 0)
                {
                    return startTime.AddHours(-item.Hours);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {

                return null;
            }
          
        }
    }
}
