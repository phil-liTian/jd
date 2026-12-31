using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    ///WxMiniAppLog
    /// </summary>
    [Route("api/WxMiniAppLog")]
    public class WxMiniAppLogController : ApiControllerBase
    {
        /// <summary>
        /// 批量添加日志信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddLogInfoList")]
        public async Task<bool> AddLogInfoList(AddLogListRequest request)
        {
            try
            {
                var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AddLogList(request);
                if (response.Code == Mallcoo.LiteApp.Code.ApiReponseCode.Success)
                {
                    return true;
                }
                return false;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 批量添加行为数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddBehavierList")]
        public async Task<bool> AddBehavierList(AddBehavierListRequest request)
        {
            try
            {
                var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AddBehavierList(request);
                if (response.Code != Mallcoo.LiteApp.Code.ApiReponseCode.Success)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}