using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WeBank;
using Mc.Custom.ClientApp.Service.MQ;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 微众业务逻辑
    /// </summary>
    public class WeBankController : BaseApiController
    {
        /// <summary>
        /// 微众用户激活发布消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> RegisterNotifyPublish(RegisterNotifyRequest request)
        {
            return await WeBankService.Publish(request);
        }

        /// <summary>
        /// 文件上传成功通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UploadNotify(UploadNotifyRequest request)
        {
            return await WeBankService.UploadNotify(request);
        }

        /// <summary>
        /// 用户同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> WeBankUserSync(WeBankUserSyncRequest request)
        {
            request.UserID = $"{request.MallID}_view_{UID}";
            return await WeBankService.WeBankUserSync(request);
        }
    }
}