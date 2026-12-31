using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raven.Rpc.HttpProtocol;

namespace Mc.CardVoucher.Service.Client
{
    /// <summary>
    /// 卡券接口客户端
    /// </summary>
    public partial class APIClient
    {
        #region 初始化

        private static APIClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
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

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        } 

        #endregion
    }
}
