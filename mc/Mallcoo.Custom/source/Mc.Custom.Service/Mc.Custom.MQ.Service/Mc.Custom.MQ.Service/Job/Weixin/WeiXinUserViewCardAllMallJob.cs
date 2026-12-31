using Mc.Custom.MP.Business;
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
    public class WeiXinUserViewCardAllMallJob : BaseMQSubscribeJob
    {
        //protected List<string> ExConfigData;
        private static WeiXinUserViewCardAllMallJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new WeiXinUserViewCardAllMallJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static WeiXinUserViewCardAllMallJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行WeiXinUserViewCardAllMallJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public WeiXinUserViewCardAllMallJob()
        {
            string exChange = "wx.event";
            string routeKey = "wxevent.user_view_card.allmall";
            string queue = "wxevent.wxevent.user_view_card.allmall.custom";
            string mqConfigName = "WeiXinUserViewCardAllMallJob";
            string jobName = "微信查看会员卡事件";
            string mallExConfigKey = "";
            string connectionString = Config.OpServiceMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        public override async Task Start()
        {
            await CheckUpdate();
            Subscribe(ConnectionString);
        }

        public override async Task CheckUpdate()
        {
            var cardConfigs = await WeiXinBusiness.GetAllAsync();
            MallIDs = cardConfigs.Select(o => o.MallID).Distinct().ToList();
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
                //var msgData = msg.Split('|');
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.WeiXin.WeiXinUserViewCardRequest>(msg);
                if (MallIDs.Contains(requestData.MallID))
                {
                    //Client模式
                    var result = Mc.Custom.Client.APIClient.GetInstance.WeiXinUserViewCardAsync(requestData).GetAwaiter().GetResult();

#if DEBUG
                    Mc.Util.LocalLog.GetInstance.LogInfo(JobName + "-处理返回" + Environment.NewLine + JsonConvert.SerializeObject(result));
                    if (result.Code == 1)
                    {

                    }
                    else
                    {
                        //Mc.Util.LocalLog.GetInstance.LogInfo(result.Message);
                    }
#endif
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }
    }
}
