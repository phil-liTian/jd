using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ITC;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 新鸿基首页积分换礼配置
    /// </summary>
    public class XHGController : BaseController<XHGSerivce>
    {
        /// <summary>
        /// 新鸿基首页Tab以及查看更多配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<XHGGiftConfigResponse>> GetConfig(XHGGiftConfigRequesrt request)
        {
            return await GetResult2(baseBusiness.GetConfig, request);
        }
        /// <summary>
        ///新鸿基选择tab接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<List<XHGHomeGiftConfigResponse>>> GetHomeGiftSource(XHGTab request)
        {
            return await GetResult2(baseBusiness.GetHomeGiftSource, request);
        }
        [HttpPost]
        public async Task<PageResponseModel<List<XHGLiveConfigModel>>> GetLiveRooms(XHGLiveRoomPageRequst request)
        {
            return await GetResult(baseBusiness.GetLiveRooms, request);
        }
        [HttpPost]
        public async Task<ResponseModel<XHGLiveConfigModel>> GetLiveRoom(XHGLiveRoomRequest request)
        {
            return await GetResult2(baseBusiness.GetLiveRoom, request);
        }
    }
}
