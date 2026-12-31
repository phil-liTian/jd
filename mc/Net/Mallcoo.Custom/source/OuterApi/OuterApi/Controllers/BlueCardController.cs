using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using OuterApi.Models;
using System.Web.SessionState;
using OuterApi.Util;
using Newtonsoft.Json;
using OuterApi.Services;

namespace OuterApi.Controllers
{
    [System.Web.Mvc.SessionState(SessionStateBehavior.Disabled)]
    public class BlueCardController : BaseApiController
    {
        /// <summary>
        /// 蓝卡入场接口
        /// </summary>
        BlueCardService service = BlueCardService.GetInstance;
        [HttpPost]
        public async Task<BlueCardResponseParkingEnterModel> UploadInRecord(int mid)
        {
            string requestContent = await Request.Content.ReadAsStringAsync();
            return await service.ParkingEnter(mid, requestContent, Tool.GetRequestIP(Request));
        }
        /// <summary>
        /// 蓝卡入场接口
        /// </summary>
        [HttpPost]
        public async Task<BlueCardResponseParkingEnterModel> UploadInRecord()
        {
            long mallID = 10529;
            string requestContent = await Request.Content.ReadAsStringAsync();
            return await service.ParkingEnter(mallID, requestContent, Tool.GetRequestIP(Request));
        }
        /// <summary>
        /// 蓝卡出场接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BlueCardResponseParkingExitModel> UploadOutRecord()
        {
            long mallID = 10529;
            string requestContent = await Request.Content.ReadAsStringAsync();
            return await service.ParkingExit(mallID, requestContent, Tool.GetRequestIP(Request));
        }

        /// <summary>
        /// 蓝卡出场接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BlueCardResponseParkingExitModel> UploadOutRecord(int mid)
        {
            string requestContent = await Request.Content.ReadAsStringAsync();
            return await service.ParkingExit(mid, requestContent, Tool.GetRequestIP(Request));
        }
    }
}
