using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Manager.LiteApp2
{
    public class LiteApp2ServiceClient
    {
        #region 初始化

        private static LiteApp2ServiceClient _instance = null;
        private RpcHttpClient _client;

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static LiteApp2ServiceClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行" + nameof(LiteApp2ServiceClient) + ".Init初始化方法");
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
        private LiteApp2ServiceClient(RpcHttpClient client)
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
            _instance = new LiteApp2ServiceClient(client);
        }

        #endregion

        /// <summary>
        /// 单个商品判断其是否属于活动商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="goodsId"></param>
        /// <param name="businessType"></param>
        /// <returns></returns>
        public async Task<LiteApp2ResponseModel<GetPrivacySettingDefaultResponse>> GetPrivacySettingDefaultAsync(GetPrivacySettingDefaultRequest request)
        {
            string methodPath = "setting/getPrivacySettingDefault";
            return await _client.PostAsync<GetPrivacySettingDefaultRequest, LiteApp2ResponseModel<GetPrivacySettingDefaultResponse>>(methodPath, request);
        }
    }
}
