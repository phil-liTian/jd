using MallCoo.CustomApi.Helper.Base;
using MallCoo.CustomApi.Helper.MPUser.ContractModel;
using Mc.Custom.Entity.InnerAuth;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Util.Client
{
    public class MPUserIAuthOutSideHelper
    {
        private RpcHttpClient _client;
        private static MPUserIAuthOutSideHelper _instance = null;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static MPUserIAuthOutSideHelper GetInstance
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private MPUserIAuthOutSideHelper(RpcHttpClient client)
        {
            _client = client;

        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new MPUserIAuthOutSideHelper(client);
        }

        /// <summary>
        /// 获取角色信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseDefResponse<List<McRoleModel>>> GetMcRoleAsync(GetMcRoleRequest request)
        {
            return await _client.PostAsync<GetMcRoleRequest, BaseDefResponse<List<McRoleModel>>>("/UserRole/v1/GetMcRole", request);
        }

        /// <summary>
        /// 添加用户角色
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseDefResponse<long>> InsertUserRoleAsync(InsertUserRoleRequest request)
        {
            return await _client.PostAsync<InsertUserRoleRequest, BaseDefResponse<long>>("/UserRole/v1/Insert", request);
        }

        /// <summary>
        /// 删除用户角色
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseDefResponse<long>> DeleteUserRoleAsync(DeleteUserRoleRequest request)
        {
            return await _client.PostAsync<DeleteUserRoleRequest, BaseDefResponse<long>>("/UserRole/v1/Delete", request);
        }
    }
}
