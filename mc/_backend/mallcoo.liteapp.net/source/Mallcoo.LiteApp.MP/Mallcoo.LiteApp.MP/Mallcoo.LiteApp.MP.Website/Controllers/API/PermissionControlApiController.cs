using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Controllers;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.MP.Website.Models.Params.Control;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Website.Controllers.API
{
    [CheckPermisssionWebApi(LiteAppPermissionList.PermissionControl)]
    public class PermissionControlApiController : BasicApiController
    {
        #region init

        private PermissionControlService permissionControlService = new PermissionControlService();

        #endregion

        #region 发布权限
        /// <summary>
        /// 获取有发布权限的人
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="appType"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<string>>> getReleasePermission(ReleasePermissionRequest request)
        {
            var list = await permissionControlService.getReleasePermission(request.MiniAppId, request.MiniAppType);
            var result = new ResponseModel<List<string>>()
            {
                Code = 1,
                Data = list
            };
            return result;
        }

        /// <summary>
        /// 添加发布人
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<string>>> addReleasePermissionUser(UpdateReleasePermissionUserRequest request)
        {
            if (string.IsNullOrEmpty(request.UserName)) {
                return new ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = "请输入发布者账号"
                };
            }
            var res = await permissionControlService.addReleasePermissionUser(request.MiniAppId, request.MiniAppType, request.UserName, Identity.CMSUser.Name);
            if (res.Item1)
            {

                return new ResponseModel<List<string>>()
                {
                    Code = 1,
                    Data = res.Item3
                };
            }
            return new ResponseModel<List<string>>()
            {

                Code = 0,
                Message = res.Item2,
                Data = res.Item3
            };
        }

        /// <summary>
        /// 删除发布人
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<string>>> removeReleasePermissionUser(UpdateReleasePermissionUserRequest request)
        {
            var res = await permissionControlService.removeReleasePermissionUser(request.MiniAppId, request.MiniAppType, request.UserName, Identity.CMSUser.Name);
            if (res.Item1)
            {

                return new ResponseModel<List<string>>()
                {
                    Code = 1,
                    Data = res.Item3
                };
            }
            return new ResponseModel<List<string>>()
            {

                Code = 0,
                Message = res.Item2,
                Data = res.Item3
            };
        }
        [HttpPost]
        public async Task<ResponseModel<List<string>>> removeReleasePermissionAll(UpdateReleasePermissionUserRequest request) {
            var res = await permissionControlService.removeReleasePermissionAll(request.MiniAppId, request.MiniAppType, Identity.CMSUser.Name);
            if (res.Item1)
            {

                return new ResponseModel<List<string>>()
                {
                    Code = 1,
                };
            }
            return new ResponseModel<List<string>>()
            {

                Code = 0,
                Message = res.Item2,
            };
        }
        #endregion
    }
}
