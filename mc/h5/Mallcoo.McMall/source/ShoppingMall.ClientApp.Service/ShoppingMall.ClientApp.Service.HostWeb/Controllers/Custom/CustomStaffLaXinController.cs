using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 员工分享官拉新活动
    /// </summary>
    public class CustomStaffLaXinController : BaseApiController
    {

        /// <summary>
        /// 获取员工开单作业活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Route("get/staff/act")]
        public ResponseModel<GetStaffLaXinActInfoModel> GetStaffAct(GetStaffLaXinActInfoRequest request)
        {
            return CustomStaffLaXinService.GetInstance.GetStaffAct(request, UID);
        }

        /// <summary>
        /// 员工分享详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Route("get/staff/share")]
        public async Task<ResponseModel<StaffActShareInfoModel>> GetStaffShere(StaffActShareInfoRequest request)
        {
            return await CustomStaffLaXinService.GetInstance.GetStaffShereInfo(request, UID);
        }

        /// <summary>
        /// 员工分享领取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Route("receive/staff/share")]
        public ResponseModel Receive(StaffActShareInfoRequest request)
        {
            return CustomStaffLaXinService.GetInstance.Receive(request, UID);
        }
    }
}
