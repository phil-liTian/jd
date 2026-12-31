using Mc.Custom.ClientApp.Service.ContractModel.JMJT;
using Mc.Custom.MQ.Service.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class JMJTMemberCheckJob : BaseMQSubscribeJob
    {
        private static JMJTMemberCheckJob _instance;
        public static JMJTMemberCheckJob Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new JMJTMemberCheckJob();
                    Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
                }
                return _instance;
            }
        }

        public JMJTMemberCheckJob()
        {
            string exChange = "PQR.Scan.Notify";
            string routeKey = "PQR.Scan.RouteKey";
            string queue = "PQR.Scan.Record.Custom";
            string mqConfigName = "JMJTMemberCheckJob";
            string jobName = "金茂会员扫码签到";
            string mallExConfigKey = "Custom_MQ_JMJTMemberCheck_mallIds";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                //Mc.Util.LocalLog.GetInstance.LogInfo(msg);
                JMJTMemberCheckRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<JMJTMemberCheckRequest>(msg);
                if (MallIDs.Contains(request.MallID))
                {
                    var response = Mc.Custom.Client.APIClient.GetInstance.MQJMJTMemberCheck(request).GetAwaiter().GetResult();
                    //Console.WriteLine(msg);
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"{Queue}:{msg}");
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }
    }
}
