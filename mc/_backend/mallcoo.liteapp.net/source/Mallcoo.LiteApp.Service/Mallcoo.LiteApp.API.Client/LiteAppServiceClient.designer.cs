using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol;

namespace Mallcoo.LiteApp.API.Client
{
    public partial class LiteAppServiceClient
    {
        #region 初始化

        private static LiteAppServiceClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static LiteAppServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("LiteAppServiceClient.Init初始化方法");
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
        private LiteAppServiceClient(RpcHttpClient client)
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
            _instance = new LiteAppServiceClient(client);
        }

        #endregion
    }
}
