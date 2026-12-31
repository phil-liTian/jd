using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Controllers;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 中国移动积分
    /// </summary>
    public class YDBonusController : BaseApiController
    {
        static YDBonusService ydBonusService = new YDBonusService();

        /// <summary>
        /// 获取优惠规则配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<YDBonusGetRightSetResponse> GetConfigInfo(YDBonusGetRightSetRequest request)
        {
            YDBonusGetRightSetResponse result = new YDBonusGetRightSetResponse();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await ydBonusService.GetConfigInfo(request.MallID);
            return result;
        }

        /// <summary>
        /// 获取记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<YDBonusGetUseListResponse> GetUseList(YDBonusGetRightSetRequest request)
        {
            YDBonusGetUseListResponse result = new YDBonusGetUseListResponse();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await ydBonusService.GetUseList(request.MallID, UID);
            return result;
        }

        /// <summary>
        /// 获取兑换结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<YDBonusGetResultResponse> GetResult(YDBonusGetRightSetRequest request)
        {
            YDBonusGetResultResponse result = new YDBonusGetResultResponse();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await ydBonusService.GetResult(request.MallID, UID, request.ReqUnix);
            return result;
        }

    }
}
