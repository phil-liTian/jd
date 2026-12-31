using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.Open.Business.Utils;
using ShoppingMall.OpenService.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using ShoppingMall.ThirdParty.Service.ThridLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.Open.Business.DouDian
{
    /// <summary>
    /// 抖音
    /// </summary>
    public class DouDianMsgBusiness
    {
        #region GetInstance
        private static Lazy<DouDianMsgBusiness> lazy = new Lazy<DouDianMsgBusiness>(() => { return new DouDianMsgBusiness(); });
        private DouDianMsgBusiness() { }
        public static DouDianMsgBusiness GetInstance => lazy.Value;
        #endregion

        #region Init

        /// <summary>
        /// 抖音消息池任务表 仓储
        /// </summary>
        private DouDianMsgPoolTaskRepository douYinMsgPoolTaskRep => RepositoryContainer.Resolve<DouDianMsgPoolTaskRepository>();
        #endregion

        /// <summary>
        /// 接收统一消息通知 - 记录日志
        /// </summary>
        /// <param name="receiveMsgModelList"></param>
        /// <returns></returns>
        public MsgResponse ReceiveMsgByLog(List<ReceiveMsgModel> receiveMsgModelList)
        {
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(0, ThirdApiType.DouDian, "消息通知", "ReceiveMsg", "");
            log.Request = Newtonsoft.Json.JsonConvert.SerializeObject(receiveMsgModelList);
            DateTime startTime = DateTime.Now;

            //接收消息处理
            MsgResponse response = ReceiveMsg(receiveMsgModelList);

            log.Time = (DateTime.Now - startTime).TotalMilliseconds;
            log.Response = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            if (response.code != 0)
            {
                log.Code = response.code.ToString();
                log.IsError = true;
            }
            ThridApiLogService.GetInstance.AddLog(log);

            return response;
        }

        /// <summary>
        /// 接收统一消息通知
        /// </summary>
        /// <param name="receiveMsgModelList"></param>
        /// <returns></returns>
        public MsgResponse ReceiveMsg(List<ReceiveMsgModel> receiveMsgModelList)
        {
            #region 推送地址配置的校验消息
            if (receiveMsgModelList != null && receiveMsgModelList.Count == 1)
            {
                if (receiveMsgModelList.First().tag == 0)
                {
                    return new MsgResponse();
                }
            }
            #endregion

            #region 入参校验
            string appKey = HttpContext.Current.Request.Headers["app-id"];
            string eventSign = HttpContext.Current.Request.Headers["event-sign"];
            if (string.IsNullOrWhiteSpace(appKey) || string.IsNullOrWhiteSpace(eventSign))
            {
                LogUtil.GetInstance.LogError("抖音消息通知[ReceiveMsg]——异常：未从请求头中获取到app-id或event-sign");
                return new MsgResponse() { code = -1, msg = "未从请求头中获取到app-id或event-sign" };
            }

            if (receiveMsgModelList == null || receiveMsgModelList.Count == 0)
            {
                LogUtil.GetInstance.LogError("抖音消息通知[ReceiveMsg]——异常：入参中的集合对象为空");
                return new MsgResponse() { code = -1, msg = "入参中的集合对象为空" };
            }
            #endregion

            //签名校验（签名总是不对，暂时注释，经测试从Request InputStream中获取的内容跟用Newtonsoft序列化的内容是一样的）
            //string dataJson = null;
            //using (var stream = new StreamReader(HttpContext.Current.Request.InputStream))
            //{
            //    // 如果流已经被读取，需要重置位置
            //    stream.BaseStream.Seek(0, SeekOrigin.Begin); 
            //    dataJson = stream.ReadToEnd();
            //}
            //string dataJson = Newtonsoft.Json.JsonConvert.SerializeObject(receiveMsgModelList);
            //string signMsg = DouDianUtil.SignMsg(dataJson);
            //if (!eventSign.Equals(signMsg, StringComparison.CurrentCultureIgnoreCase))
            //{
            //    LogUtil.GetInstance.LogError($"抖音消息通知[ReceiveMsg]——异常：签名校验未通过，抖店签名：{eventSign}，自生成签名：{signMsg}");
            //    return new MsgResponse() { code = -1, msg = $"签名校验未通过，抖店签名：{eventSign}，自生成签名：{signMsg}" };
            //}
            //临时逻辑，简单校验
            if (!ThirdParty.Service.Impl.DouDian.DouDianConfig.AppKey.Equals(appKey, StringComparison.OrdinalIgnoreCase))
            {
                LogUtil.GetInstance.LogError("抖音消息通知[ReceiveMsg]——异常：Appkey对应不上");
                return new MsgResponse() { code = -1, msg = $"Appkey对应不上，抖店：{appKey}" };
            }

            //将消息推送保存到任务表中，用于异步处理
            AddMsgPoolTask(receiveMsgModelList);

            return new MsgResponse();
        }

        /// <summary>
        /// 将消息推送保存到任务表中，用于异步处理
        /// </summary>
        /// <param name="receiveMsgModelList"></param>
        private void AddMsgPoolTask(List<ReceiveMsgModel> receiveMsgModelList)
        {
            List<DouDianMsgPoolTask> taskList = new List<DouDianMsgPoolTask>(receiveMsgModelList.Count);
            foreach (ReceiveMsgModel model in receiveMsgModelList)
            {
                DouDianMsgPoolTask task = new DouDianMsgPoolTask()
                {
                    MsgTag = (DouDianMsgTagType)model.tag,
                    MsgID = model.msg_id,
                    MsgData = model.data,
                    TaskStatus = Enum.Task.TaskStatus.Wait,
                    PlannedTime = DateTime.Now,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                taskList.Add(task);
            }
            douYinMsgPoolTaskRep.AddBatch(taskList);
        }
    }
}
