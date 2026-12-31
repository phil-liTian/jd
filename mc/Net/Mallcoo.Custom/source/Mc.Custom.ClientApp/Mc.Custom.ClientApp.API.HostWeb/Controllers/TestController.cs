using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Test;
using Mc.Custom.ClientApp.Service.MQBusiness.WuYue.CMember;
using Mc.Custom.WeiXin;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 健康检测
    /// </summary>
    public class TestController : BaseApiController
    {
        /// <summary>
        /// 点火及心跳支持
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IHttpActionResult Invoke()
        {
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("OK") });
        }

        [HttpPost]
        public async Task<ResponseModel<SPLBIProjectGetUserTagsByMemberIDRsponse>> UserTags(DelayRequest request)
        {
            //查询 用户 标签
            var SPLBIProjectGetUserTagsByMemberIDRsponse = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectGetUserTagsByMemberID(new BIAPIClient.ContractModel.SPLBIProjectGetUserTagsByMemberIDRequest()
            {
                Url = "https://middleware.spl-bi.com/",
                projectId = 17,
                Secret = "Ure11gc5u57VOEhN$Dyi",
                biAction = "api/query/GetUserTags/1",
                memberId = "20210000026872",
            });
            return new ResponseModel<SPLBIProjectGetUserTagsByMemberIDRsponse> { Data = SPLBIProjectGetUserTagsByMemberIDRsponse };
        }

        [HttpPost]
        public async Task<ResponseModel<string>> DelayInterface(DelayRequest request)
        {
            var ms = new Random().Next(2000, request.MiniSeconds);
            await Task.Delay(ms);
            return new ResponseModel<string> { };
        }

        [HttpPost]
        public string RequestInfo()
        {
            return $"HTTP_X_FORWARDED_FOR:{HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]},REMOTE_ADDR:{HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]}";
        }

        [HttpGet]
        public async Task<object> GetPromotionByNo(string no)
        {
            if (!string.IsNullOrWhiteSpace(no))
            {
                var res = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetOrderByOrderNoAsync(new Promotion.Service.ContractModel.Activity.GetOrderByOrderNoRequest()
                {
                    OrderNo = no
                });
                return res;
            }
            return new ResponseModel() { Message = "Error" };
        }

        [HttpGet]
        public async Task<string> UpdateWYOrg()
        {
            await InnerAuthService.UpdateGroupID();
            return "OK";
        }


        /// <summary>
        /// 新城同步商户主数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> XCSyncMainShopID()
        {
            await WuYueCMemberService.XCSyncMainShopID();
            return new ResponseModel<string> { };
        }

        /// <summary>
        /// 电商数据重新同步
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> ReInitSyncDate(ReInitSyncDateRequest request)
        {
            return await CommonService.ReInitSyncDate(request);
        }

        /// <summary>
        /// 商户等数据同步时间设定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> ReSyncRecord(ReSyncRecordRequest request)
        {
            return await CommonService.ReSyncRecord(request);
        }

        /// <summary>
        /// 修改用户状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> SetUserStatus(StatusRequest request)
        {
            return await InnerAuthService.SetUserStatus(request);
        }

        /// <summary>
        /// 删除关联关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> DelDBCommercialSync(BaseMallIdRequest request)
        {
            return await DataSyncService.DelDBCommercialSync(request);
        }

        /// <summary>
        /// 清除ExceptionLog日志
        /// </summary>
        /// <param name="saveMonth"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<object>> ClearExceptionLog(int saveMonth)
        {
            var res = await Service.Logs.ExceptionLogService.ClearExceptionLog(saveMonth);
            return new ResponseModel<object> { Data = res };
        }

#if DEBUG
        [HttpPost]
        public async Task<ResponseModel<string>> SyncToTrdYitianHolidayPlazaSignTest()
        {
            var res = await (new Service.SyncToTrd.SyncToTrdYitianHolidayPlazaService()).SignTest();
            return new ResponseModel<string> {  Data = res };
        }
#endif
    }
}
