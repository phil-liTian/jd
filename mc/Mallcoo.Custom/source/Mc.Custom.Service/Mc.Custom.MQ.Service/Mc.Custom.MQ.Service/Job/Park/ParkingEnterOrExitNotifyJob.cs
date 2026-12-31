using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 停车场车辆出入场通知队列
    /// </summary>
    public class ParkingEnterOrExitNotifyJob : BaseMQSubscribeWithChildJob<MQParkingEnterOrExitNotifyRequest, MQParkingEnterOrExitNotifyData>
    {
        #region 静态单例化
        /// <summary>
        /// 静态构造初始化
        /// </summary>
        static ParkingEnterOrExitNotifyJob()
        {
            Init();
        }
        private static ParkingEnterOrExitNotifyJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new ParkingEnterOrExitNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static ParkingEnterOrExitNotifyJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(ParkingEnterOrExitNotifyJob)}.Init初始化方法");
                }
                return _instance;
            }
        }
        #endregion
        public ParkingEnterOrExitNotifyJob()
        {
            string exChange = "enterOrExitNotify";
            string routeKey = "park.enterOrExitNotify";
            string queue = "park.enterOrExitNotify.Custom";
            string mqConfigName = "ParkingEnterOrExitNotifyJob";
            string jobName = "停车场车辆出入场通知";
            string mallExConfigKey = "Custom_MQ_ParkingEnterOrExit";
            string connectionString = Util.Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }
        protected override async Task<MQNoResultResponse> SendRequestTask(MQParkingEnterOrExitNotifyRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQParkingEnterOrExitNotify(request);
        }
    }
}
