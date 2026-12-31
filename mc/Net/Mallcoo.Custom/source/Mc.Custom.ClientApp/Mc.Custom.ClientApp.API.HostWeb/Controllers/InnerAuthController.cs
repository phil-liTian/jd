using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.InnerAuth;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class InnerAuthController : BaseApiController
    {
        /// <summary>
        /// 初始化用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddUsers(ThirdMPUserRequest request)
        {
            return await InnerAuthService.AddUser(request);
        }

        /// <summary>
        /// 删除第三方用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteMPUser(RemoveThirdMPUserRequest request)
        {
            return await InnerAuthService.DeleteMPUser(request);
        }


        #region 获取第三方用户信息
        /// <summary>
        /// 获取第三方用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<MPUserModel>> QueryMPUser(QueryMPUserRequest request)
        {
            return await InnerAuthService.QueryMPUser(request);
        }
        #endregion

        #region 绑定账户解绑
        /// <summary>
        /// 绑定账户解绑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UnBindMPUser(UnBindMPUserRequest request)
        {
            return await InnerAuthService.UnBindMPUser(request);
        }
        #endregion


        #region 组织信息同步
        /// <summary>
        /// 组织信息同步
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncOrganizations(Raven.Rpc.IContractModel.RequestModel request)
        {
            return await InnerAuthService.SyncOrganizations();
        }

        /// <summary>
        /// 重置组织状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ResetOrganizations(Raven.Rpc.IContractModel.RequestModel request)
        {
            return await InnerAuthService.ResetOrganizations();
        }
        /// <summary>
        /// 同步岗位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncPosition(BaseRequest request) {
            return  await InnerAuthService.SyncPosition(request);
        }
        /// <summary>
        /// 同步人员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SyncEmployee(BaseRequest request)
        { 
           return  await InnerAuthService.SyncEmployee(request);
        }
        #endregion


        #region 第三方项目id与猫酷项目ID的关联查询
        /// <summary>
        /// 第三方项目id与猫酷项目ID的关联查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallRelationsModel>>> QueryMallRelations(QueryMallRelationsRequest request)
        {
            return await InnerAuthService.QueryMallRelations(request);
        }
        #endregion
    }
}
