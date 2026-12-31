using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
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
    public class MallCardGradeRetainJob : BaseMQTopicSubscribeJobSingle<MQGradeRetainRequest, MQGradeRetainNotifyModel>
    {
        //protected List<string> ExConfigData;
        private static MallCardGradeRetainJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new MallCardGradeRetainJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static MallCardGradeRetainJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MallCardGradeChangeJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public MallCardGradeRetainJob()
        {
            string exChange = "usertopic";
            string routeKey = "usertopic.graderetain.*";
            string queue = "usertopic.graderetain.custom";
            string mqConfigName = "UsertopicGraderetainAllJob";
            string jobName = "会员保级成功事件";
            string mallExConfigKey = "Custom_MQ_UsertopicGraderetainAll";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        //protected override bool MessageReceivedFunc(string msg)
        //{
        //    var basic = GetBasicMQMessageModel(msg);
        //    var json = JsonConvert.DeserializeObject<JObject>(msg);
        //    json["MallId"] = basic.GetMallId();
        //    var newMsg = JsonConvert.SerializeObject(json);
        //    return base.MessageReceivedFunc(newMsg);
        //}

        protected override async Task<MQNoResultResponse> SendRequestTask(MQGradeRetainRequest request)
        {
            return await Client.APIClient.GetInstance.MQGradeRetainNotify(request);
        }
    }
}
