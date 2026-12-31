using Raven.Rpc.HttpProtocol;
using ShoppingMall.ThirdParty.Service.Impl.MpAuthService.Model;
using ShoppingMall.ThirdParty.Service.Impl.MpAuthService.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.MpAuthService
{
    public class MpAuthHttpClient
    {
        protected static MpAuthHttpClient _instance = null;
        protected RpcHttpClient _client;


        /// <summary>
        /// 获取实例
        /// </summary>
        public static MpAuthHttpClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MpAuthHttpClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        protected MpAuthHttpClient(RpcHttpClient client)
        {
            _client = client;
        }

        /// <summary>
        /// 初始化方法
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new MpAuthHttpClient(client);
        }


        /// <summary>
        /// 校验是否有权限
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckHasPermissionModel> CheckHasPermissionAsync(CheckHasPermissionRequest request)
        {
            return await _client.PostAsync<CheckHasPermissionRequest, CheckHasPermissionModel>("user/checkHasPermission", request);
        }

    }

}
