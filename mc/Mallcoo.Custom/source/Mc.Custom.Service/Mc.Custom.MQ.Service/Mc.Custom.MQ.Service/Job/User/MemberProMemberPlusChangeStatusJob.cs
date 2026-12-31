using Mc.Custom.ClientApp.Service.ContractModel.MemberPlus;
using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    public class MemberProMemberPlusChangeStatusJob : BaseMQSubscribeJobUseMallType<MemberPlusChangeStatusRequest, MemberPlusChangeStatusModel, MemberPlusChangeStatusResponse>
    {
        private static MemberProMemberPlusChangeStatusJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new MemberProMemberPlusChangeStatusJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static MemberProMemberPlusChangeStatusJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MemberProMemberPlusChangeStatusJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public MemberProMemberPlusChangeStatusJob()
        {
            string exChange = "memberPro";
            string routeKey = "memberPro.memberPlus.ChangeStatus";
            string queue = "memberPro.memberPlus.ChangeStatus.CustomGZXLC";
            string mqConfigName = "MemberProMemberPlusChangeStatus";
            string jobName = "付费会员状态变更";
            string mallExConfigKey = "Custom_MQ_MemberProMemberPlusChangeStatus";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        const string ErrorExpireTimeEnd = " 08:00";
        protected override bool MessageReceived(string msg)
        {
            try
            {
                var jsonMsg = JsonConvert.DeserializeObject<JObject>(msg);
                string expireTime = jsonMsg.Value<string>("ExpireTime");
                if (expireTime.Contains("T") && expireTime.EndsWith(ErrorExpireTimeEnd))
                {
                    jsonMsg["ExpireTime"] = expireTime.Substring(0, expireTime.Length - ErrorExpireTimeEnd.Length) + "+08:00";
                }
                var newMsg = JsonConvert.SerializeObject(jsonMsg);
                base.MessageReceived(newMsg);
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError($"【{GetJobName()}】处理异常,{ex.Message},{msg}", ex);
                //抛出给上层继续处理
                throw ex;
            }
            return true;
        }

        protected override async Task<MemberPlusChangeStatusResponse> SendRequestTask(MemberPlusChangeStatusRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MemberPlusChangeStatus(request);
        }
    }
}
