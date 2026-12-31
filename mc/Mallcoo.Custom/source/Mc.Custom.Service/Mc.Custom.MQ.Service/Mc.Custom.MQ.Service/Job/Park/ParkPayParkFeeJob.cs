using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 车场缴费通知
    /// </summary>
    public class ParkPayParkFeeJob : BaseMQSubscribeWithChildJob<MQPayParkFeeRequest, MQPayParkFeeMsgModel>
    {
        #region 静态单例化
        /// <summary>
        /// 静态构造初始化
        /// </summary>
        static ParkPayParkFeeJob()
        {
            Init();
        }
        private static ParkPayParkFeeJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new ParkPayParkFeeJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static ParkPayParkFeeJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(ParkPayParkFeeJob)}.Init初始化方法");
                }
                return _instance;
            }
        }
        #endregion
        public ParkPayParkFeeJob()
        {
            string exChange = "payParkFee";
            string routeKey = "park.payParkFee";
            string queue = "park.payParkFee.Custom";
            string mqConfigName = "ParkPayParkFeeJob";
            string jobName = "停车场缴费通知";
            string mallExConfigKey = "Custom_MQ_ParkPayParkFee";
            string connectionString = Util.Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected async override Task<MQNoResultResponse> SendRequestTask(MQPayParkFeeRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQPayParkFee(request);
        }
    }
}
