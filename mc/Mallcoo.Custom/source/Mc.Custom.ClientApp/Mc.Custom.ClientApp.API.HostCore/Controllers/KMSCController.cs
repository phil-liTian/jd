using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 昆明顺城-定制
    /// </summary>
    public class KMSCController : BaseApiController
    {

        private static ParkService parkService = new ParkService();

        /// <summary>
        /// 查询消费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<QueryConsumeResponse> QueryConsume(CommonRequest request)
        {
            request.UID = UID;
            return await parkService.QueryConsume(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> BindParkCoupon(BindParkCouponRequest request)
        {
            return await parkService.BindParkCoupon(request,UID);
        }

        /// <summary>
        /// 会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<CardLevelRightResponse> QueryRight(CommonRequest request)
        {
            request.UID = UID;
            return await parkService.QueryRight(request);
        }

        /// <summary>
        /// 查询停车信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<QueryParkInfoResponse> QueryParkInfo(QueryParkInfoRequest request)
        {
            return await parkService.QueryParkInfo(request);
        }

    }
}
