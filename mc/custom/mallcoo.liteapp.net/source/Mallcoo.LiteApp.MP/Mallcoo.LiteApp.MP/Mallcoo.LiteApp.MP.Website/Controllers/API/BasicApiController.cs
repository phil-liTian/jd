using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity.Export;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.Service;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Mvc;
using TokenUtils = Mallcoo.LiteApp.MP.Core.TokenUtils;

namespace Mallcoo.LiteApp.MP.Controllers
{
    [CheckLoginAPI]
    [LiteAppException]
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BasicApiController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        #region 初始化

        private ExportTaskService exportTaskService = new ExportTaskService();

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        #endregion

        /// <summary>
        /// 获取optoken
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetOpenToken()
        {
            string result = string.Empty;
            Mc.OPService.ContractModel.GetCATokenRequest request = new Mc.OPService.ContractModel.GetCATokenRequest()
            {
                AuthKey = WebConfig.OpAuthKey
            };
            var response = await TokenUtils.GetOPTokenAsync(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }

            return result;
        }

        /// <summary>
        /// 获取小程序accesstoken
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetMiniToken(string appId)
        {
            string result = string.Empty;
            Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
            {
                appID = appId
            };
            var response = await TokenUtils.GetAppAccessToken(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }

            return result;
        }

        /// <summary>
        /// 获取支付宝小程序的的miniToken（AppAuthToken）
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<string> GetAlipayMiniToken(string appId)
        {
            string result = string.Empty;
            Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
            {
                appID = appId,
                PlatForm = Mc.OPService.Enum.PlatForm.Ali
            };
            var response = await TokenUtils.GetAppAccessToken(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                result = response.Data;
            }

            return result;
        }

        /// <summary>
        /// 添加下载文件
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        protected async Task<ExportTask> addExportTask(String path)
        {
            ExportTask exportTask = new ExportTask();
            exportTask.CreateTime = DateTime.Now;
            string downloadUrl = ossUpload(path);
            exportTask.SuccessTime = DateTime.Now;
            exportTask.Updator = Identity.CMSUser.Name;
            exportTask.Creator = Identity.CMSUser.Name;
            exportTask.DownloadUrl = downloadUrl;
            return await exportTaskService.CreateExportTask(exportTask);
        }

        /// <summary>
        /// 上传文件方法
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="Business.McException"></exception>
        protected string ossUpload(String path)
        {
            var uploadResult =
                Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload3, "liteapp", path);

            if (string.IsNullOrEmpty(uploadResult.Item1))
            {
                try
                {
                    System.IO.File.Delete(path);
                }
                catch (Exception e)
                {
                }

                var ossFileName = "小程序导出数据" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                //修改导出状态
                return uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
            }

            throw new McException(ApiReponseCode.Error, "下载失败，请稍后再试！");
        }
    }
}