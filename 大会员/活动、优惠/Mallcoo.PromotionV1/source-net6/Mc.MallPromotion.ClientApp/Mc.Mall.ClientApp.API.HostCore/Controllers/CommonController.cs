using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Service.Proxy;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 公用方法
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class CommonController : BaseApiController
    {
        #region 业务
        private readonly ActivityThirdService activityThirdService;
        public CommonController(ActivityThirdService activityThirdService)
        {
            this.activityThirdService = activityThirdService;
        }
        #endregion

        #region 刷新图形验证码
        [CheckUserToken]
        [HttpPost]
        public async Task<GetVCodeResponse> RefreshVCode(GetVCodeRequest request)
        {
            return await activityThirdService.RefreshVCode(request);
        }
        #endregion

        [HttpGet]
        [HttpPost]
        public ResponseModel RefundCode()
        {
            return new ResponseModel()
            {
                Code = 998899,
                Message = "请访问正确的域名"
            };
        }

        #region 获取验证码版本
        /// <summary>
        /// 获取验证码版本
        /// </summary>
        /// <param name="request">入参（scene：场景标识）</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<GetCaptchaVersionResponse> GetCaptchaVersion(GetCaptchaVersionRequest request)
        {
            return await SlideCaptchaClient.GetInstance.GetCaptchaVersionAsync(request);
        }
        #endregion

        #region 获取滑块验证码会话ID
        /// <summary>
        /// 获取滑块验证码会话ID
        /// </summary>
        /// <param name="request">入参（userAgent/clientType/uuid/fingerPrint 由客户端传入；clientVersion 可选；ip 由服务端注入）</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<GetSlideSessionIdResponse> GetSlideSessionId(GetSlideSessionIdRequest request)
        {
            if (request == null)
            {
                request = new GetSlideSessionIdRequest();
            }
            request.Ip = GetClientRealIpAddress();
            return await SlideCaptchaClient.GetInstance.GetSlideSessionIdAsync(request);
        }
        #endregion

        #region 获取客户端真实IP地址
        /// <summary>
        /// 获取客户端真实IP地址（依次取 X-Forwarded-For / X-Real-IP / CF-Connecting-IP / RemoteIpAddress）
        /// </summary>
        /// <returns>客户端IP地址</returns>
        private string GetClientRealIpAddress()
        {
            var httpContext = HttpContext;
            if (httpContext == null)
                return string.Empty;

            var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                var ips = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (ips.Length > 0)
                {
                    return ips[0].Trim();
                }
            }

            var realIp = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp.Trim();
            }

            var cfConnectingIp = httpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(cfConnectingIp))
            {
                return cfConnectingIp.Trim();
            }

            return httpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        }
        #endregion
    }
}
