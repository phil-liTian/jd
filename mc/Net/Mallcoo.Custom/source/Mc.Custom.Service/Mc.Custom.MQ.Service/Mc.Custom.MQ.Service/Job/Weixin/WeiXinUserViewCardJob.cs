using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 微信查看会员卡
    /// </summary>
    public class WeiXinUserViewCardJob : BaseMultipleMQSubscribeJob
    {
        //protected List<string> ExConfigData;
        private static WeiXinUserViewCardJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new WeiXinUserViewCardJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static WeiXinUserViewCardJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行WeiXinUserViewCardJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public WeiXinUserViewCardJob()
        {
            string exChange = "wx.event";
            string routeKey = "wxevent.user_view_card.{mallid}";
            string queue = "wxevent.user_view_card.{mallid}.wxcardspc";
            string mqConfigName = "WeiXinUserViewCardJob";
            string jobName = "微信查看会员卡事件";
            string mallExConfigKey = "Custom_MQ_WXEventUserViewCardMallIDs";
            string connectionString = Config.OpServiceMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        /// <summary>
        /// 收到消息时的处理
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool MessageReceived(string msg)
        {
            //Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-收到消息");
            try
            {
                var msgData = msg.Split('|');
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.WeiXin.WeiXinUserViewCardRequest>(msgData[1]);
                requestData.MallID = long.Parse(msgData[0]);
                //Client模式
                var result = Mc.Custom.Client.APIClient.GetInstance.WeiXinUserViewCardAsync(requestData).GetAwaiter().GetResult();
#if DEBUG
                //Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-处理返回" + Environment.NewLine + JsonConvert.SerializeObject(result));
                if (result.Code == 1)
                {

                }
                else
                {
                    //Mc.Util.LocalLog.GetInstance.LogInfo(result.Message);
                }
#endif
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }

        public override void CancelSubscribe(long mallId = 0)
        {
            base.CancelSubscribe(mallId);
            //移除队列
            if (mallId == 0)
            {
                foreach (var item in MallIDs)
                {
                    RemoveQueue(item);
                }
            }
            else
            {
                RemoveQueue(mallId);
            }
        }
    }
}
