using Mallcoo.Park.ParkingSevice.Util;
using Mc.Park.Entity;
using Mc.Park.Entity.MQEntity;
using Mc.Park.Service.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Park.ParkingSevice
{
    public class MqUUIDBindSubJob
    {
        private readonly static ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<MqUUIDBindSubJob>();

        private static string QUNEUE_NAME = "usertopic.lightuser.uuidbindpayandpark";
        private static string RouteKey = "usertopic.lightuser.*";
        private static string Exchange = "usertopic";

        private static UUIDUpdateTaskRepo uUIDUpdateTaskRepo = RepositoryContainer.Resolve<UUIDUpdateTaskRepo>();

        private static string prefix = "订阅MqUUIDBindSubJobs";

        /// <summary>
        /// 启动订阅
        /// </summary>
        public static void Run()
        {
            _logger.LogError(prefix + "开启");
            try
            {
                //订阅
                MQClient.Instance.MqClient.Subscribe(QUNEUE_NAME, Exchange, RouteKey, CallBackFun);
            }
            catch (Exception ex)
            {
                _logger.LogError(prefix + "异常:" + ex.Message);
            }

            _logger.LogInformation(prefix + "开启正常");
        }

       
        /// <summary>
        /// 停止订阅
        /// </summary>
        public static void Stop()
        {
            _logger.LogError("订阅MqUUIDBindSubJob停止");
            if (MQClient.Instance.MqClient.Available)
            {
                _logger.LogError("订阅MqUUIDBindSubJob关闭Available");
                MQClient.Instance.MqClient.Dispose();
            }
        }

        private static bool CallBackFun(string mqconsume)
        {
            try
            {
                try
                {
                    _logger.LogInformation("CallBackFun:" + mqconsume);
                }
                catch { }
                var data = JsonConvert.DeserializeObject<MQLightUserMerge>(mqconsume);
                if (data != null && !string.IsNullOrWhiteSpace(data.LightUID) && data.UID > 0 && data.MallID > 0)
                {
                    return RenewalDataAsync(data).Result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message,ex);
                return true;
            }
            return true;
        }


        private static async Task<bool> RenewalDataAsync(MQLightUserMerge data)
        {
            
            try
            {
                await AddUuidInfo(data.LightUID, data.UID, data.MallID);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message,ex);
                return true;
            }
            return true;
        }

        private static async Task<bool> AddUuidInfo(string UUID, long UID, long MallID)
        {
            bool result = true;

            try
            {
                // 添加UUID更新任务
                await uUIDUpdateTaskRepo.InsertAsync(new UUIDUpdateTask()
                {
                    UUID = UUID,
                    MallID = MallID,
                    UID = UID,
                    UUIDInfoID = "",
                    NextRunTime = DateTime.Now.AddSeconds(1)
                });
            }
            catch (Exception ex)
            {
                result = false;
            }
            return result;
        }

        private static async Task<bool> AddUuidInfoPay(string UUID, long UID, long MallID)
        {
            bool result = true;

            try
            {
                // 添加UUID更新任务
                await Mc.MallcooPayOrder.Service.Client.ServiceClient.GetInstance.AddUUIDTaskAsync(new Mc.MallcooPayOrder.Service.ContractModel.AddUUIDTaskRequest()
                {
                    UUID = UUID,
                    MallID = MallID,
                    UID = UID
                });
            }
            catch (Exception ex)
            {
                result = false;
            }
            return result;
        }
    }
}
