using Mc.Custom.MQ.Service.Models;
using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class ItcOpenCardJob : BaseMQSubscribeJob
    {
        private static ItcOpenCardJob _instance;

        public static new void Init()
        {
            _instance = new ItcOpenCardJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static ItcOpenCardJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行OpenItcCardJob.Init初始化方法");
                }
                return _instance;
            }
        }
        public ItcOpenCardJob()
        {
            string exChange = "user";
            string routeKey = "user.mallcard";
            string queue = "user.mallcard.openitccard";
            string mqConfigName = "ItcOpenMallCardJob";
            string jobName = "ITC开卡事件";
            string mallExConfigKey = "Custom_MQ_ItcClearBonusKey";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }
        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardModel>(msg);
                if (MallIDs.Contains(requestData.MallID))
                {
                    var request = new ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardRequest()
                    {
                        Data = requestData
                    };
                    var response = Mc.Custom.Client.APIClient.GetInstance.MQItcBingMallCard(request).GetAwaiter().GetResult();
#if DEBUG
                    if (response.Code != 1)
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UID},{JobName},{response.Message}");
                    }
                    else
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UID},{JobName},正确处理");
                    }
#endif
                }
                else
                {
                    //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UID},{JobName},未配置订阅，忽略");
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
