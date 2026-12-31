using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 定制接口修改
    /// </summary>
    public class CustomizedController : BaseApiController
    {
        #region 定制
        private static CustomizedService customizedService = new CustomizedService();
        #endregion

        #region 查询可用场次
        /// <summary>
        /// 查询可用场次
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetSessionListResponse> GetSessionList(GetSessionListRequest request)
        {
            return await customizedService.GetSessionList(request);
        }
        #endregion

        #region 获取实名信息
        /// <summary>
        /// 获取实名信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetOrderRealNameResponse> GetOrderRealName(GetOrderRealNameRequest request)
        {
            return await customizedService.GetOrderRealName(request);
        }
        #endregion

        #region 更改报名信息
        /// <summary>
        /// 更改报名信息
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> ChangeSignInformation(ChangeSignInfoRequest request)
        {
            return await customizedService.ChangeSignInformation(request, UID);
        }
        #endregion

    }
}
