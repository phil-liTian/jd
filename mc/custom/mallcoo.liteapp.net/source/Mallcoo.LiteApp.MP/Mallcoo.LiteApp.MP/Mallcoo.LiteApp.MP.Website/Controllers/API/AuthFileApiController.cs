using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class AuthFileApiController : BasicApiController
    {
        private static AuthFileService authFileService = new AuthFileService();

        /// <summary>
        /// 添加或修改认证文件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.AuthFileEdit)]
        public async Task<UpdateAuthFileResponse> AddOrUpdateAuthFile(UpdateAuthFileRequest request)
        {
            UpdateAuthFileResponse response = new UpdateAuthFileResponse();

            var authFile = await authFileService.AddOrUpdateAuthFile(request.ID, request.Name, request.AppID, request.AuthContent, request.MallID, Identity.CMSUser.Name, Identity.CMSUser.ID);
            response.Code = authFile != null ? 1 : 0;

            return response;
        }

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.AuthFileList)]
        public async Task<GetAuthFileResponse> GetAuthFile(GetAuthFileRequest request)
        {
            GetAuthFileResponse response = new GetAuthFileResponse();

            var authFile = await authFileService.GetAuthFile(request.ID);
            response.Data = Mc.Util.ModelConverter.ConvertObject<AuthFile, AuthFileModel>(authFile);

            return response;
        }

        /// <summary>
        /// 获取认证文件列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.AuthFileList)]
        public async Task<GetAuthFileListResponse> GetAuthFileList(GetAuthFileListRequest request)
        {
            GetAuthFileListResponse response = new GetAuthFileListResponse();

            var authFileTuple = await authFileService.GetAuthFileList(request.MallID, request.KeyWord, request.PageIndex, request.PageSize);
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<AuthFile>, List<AuthFileModel>>(authFileTuple.Item1);
            response.Count = authFileTuple.Item2;

            return response;
        }

        /// <summary>
        /// 移除认证文件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.AuthFileEdit)]
        public async Task<ResponseModel> DeleteAuthFile(RemoveAuthFileRequest request)
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            await authFileService.DeleteOne(request.ID, Identity.CMSUser.Name, Identity.CMSUser.ID);
            return result;
        }
    }
}
