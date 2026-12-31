using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.SYGJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 三亚国际数据接口
    /// </summary>
    public class SYGJController :  BaseController<SYGJBusiness>
    {
        /// <summary>
        /// 三亚国际活动详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken(false)]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<ActivityDetail>> GetActivityDetail(ActivityDetailRequest request)
        {
            return await GetResult2(baseBusiness.GetActivityDetail, request);
        }
        /// <summary>
        /// 一键领取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<bool>> Receive(ReceiveRequest request)
        {
            return await GetResult2(baseBusiness.Receive, request);
        }
    }
}
