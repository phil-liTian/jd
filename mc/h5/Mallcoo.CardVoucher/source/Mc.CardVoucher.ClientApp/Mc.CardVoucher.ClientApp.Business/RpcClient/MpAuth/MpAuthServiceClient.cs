using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Business.RpcClient.MpAuth
{
    /// <summary>
    /// Mpauth service客户端
    /// </summary>
    public class MpAuthServiceClient
    {
        #region 接口具体地址
        /// <summary>
        /// 获取并检查用户权限
        /// </summary>
        private const string UserCheckHasPermissionUrl = "user/checkHasPermission";
        #endregion

        private static Raven.Rpc.HttpProtocol.RpcHttpClient client = null;

        public static void Init(Raven.Rpc.HttpProtocol.RpcHttpClient rpcClient)
        {
            client = rpcClient;
        }

        /// <summary>
        /// 获取并检查指定用户的后台账户权限
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResultV0<CheckHasPermissionModel>> CheckHasPermission(CheckHasPermissionRequest request)
        {
            ResultV0<CheckHasPermissionModel> result = null;
            try
            {
                result = await client.PostAsync<CheckHasPermissionRequest, ResultV0<CheckHasPermissionModel>>(UserCheckHasPermissionUrl, request);
            }
            catch (Exception ex)
            {
                result = new ResultV0<CheckHasPermissionModel>() { Code = -1, Message = ex.ToString() };
            }

            return result;
        }
    }
}
