using Raven.Rpc.HttpProtocol;
using ShoppingMall.ThirdParty.Service.Impl.Alarm.Request;
using ShoppingMall.ThirdParty.Service.Impl.Alarm.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Alarm
{
    /// <summary>
    /// 告警中心服务客户端
    /// </summary>
    public class AlarmCenterClient
    {
        #region 接口客户端初始化

        protected static AlarmCenterClient _instance = null;
        protected RpcHttpClient _client;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static AlarmCenterClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        protected AlarmCenterClient(RpcHttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new AlarmCenterClient(client);
        }

        #endregion

        /// <summary>
        /// 推送告警信息 异步方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AlarmResult<string>> SendSync(AlarmSendRequest request)
        {
            return await _client.PostAsync<AlarmSendRequest, AlarmResult<string>>(AlarmConfig.SEND_URL, request);
        }

        /// <summary>
        /// 推送告警信息 同步方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AlarmResult<string> Send(AlarmSendRequest request)
        {
            return _client.Post<AlarmSendRequest, AlarmResult<string>>(AlarmConfig.SEND_URL, request);
        }
    }
}
