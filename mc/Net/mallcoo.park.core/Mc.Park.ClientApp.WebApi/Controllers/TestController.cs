using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Raven.AspNetCore.WebApiExtensions.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    public class TestController: BaseApiController
    {
        [HttpGet]
        [NonTracing]
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        public string Invoke()
        {
            return "OK";
        }
        [HttpGet]
        [CheckUserToken(false)]
        public string InvokeCheckLogin()
        {
            return "OK";
        }
        /// <summary>
        /// 获取用户选择的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserAuthInfoResponse> UserDeductionOrderRecord(GetUserAuthInfoRequest request)
        {
            GetUserAuthInfoResponse result = new GetUserAuthInfoResponse();
            if (request == null || request.MallID != 10070)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.UserDeductionOrderRecord();
            return result;
        }

        /// <summary>
        /// 环球港、七宝万科 无感支付 扣积分失败 刷数据
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="u"></param>
        /// <returns></returns>
        [HttpPost]
        [NonTracing]
        public async Task<Service.ContractModel.ResponseModel<string>> HqgRoolbackBonus(string key ,long mid,int u =1)
        {
            if (key != "201809071528")
                return null;
            var result = await bindCarService.HqgRoolbackBonusData(mid,u);
            return result;
        }

        [HttpGet]
        [HttpPost]
        public async Task<string> GetTokenCallback(string signNo, string cardNo, string bankCardType, string orderId)
        {
            await bindCarService.GetTokenCallback(signNo, cardNo, bankCardType, orderId);
            return "ok";
        }

        [HttpGet]
        [NonTracing]
        public async Task<string> HandleCMB(string key, long mallID)
        {
            if (key != "20210601")
                return key;
            await cmbCarService._DelEnterNotifyTask(mallID);
            return "ok";
        }

        [HttpGet]
        [NonTracing]
        public async Task<string> HandleCMBByMallID(string key, long mallID)
        {
            if (key != "20210601")
                return key;
            await cmbCarService._DelEnterNotifyTaskByMallID(mallID);
            return "ok";
        }

        [HttpGet]
        [NonTracing]
        public async Task<string> HandleCMBMobile(string key, long mallID, long uid, string plateNo, string mobile)
        {
            if (key != "20210601")
                return key;
            await cmbCarService._EditCMBBind(mallID, uid, plateNo, mobile);
            return "ok";
        }

        [HttpGet]
        [NonTracing]
        public async Task<string> HandlCallParkFeeOrder(string key)
        {
            if (key != "20210601")
                return key;
            var result = await parkOrderService.HandlePayCenterOrderStateTemp();
            if (result.Code != 1)
            {
                return result.Message;
            }
            return "ok";
        }
        [HttpGet]
        [NonTracing]
        public async Task<string> ParkOrderUpdateFeeIdCount(long mallId = 10070)
        {
            var list = await parkOrderService.GetOrderFeeIds(mallId);
            return list.Count + "";
        }
        [HttpGet]
        [NonTracing]
        public async Task<string> ParkOrderUpdateFeeId(long mallId = 10070)
        {
            var list =await parkOrderService.GetOrderFeeIds(mallId);
            var i = 0;
            foreach (var item in list)
            {
                if (item.FeeID != null && item.FeeID.Contains("$"))
                {
                    i++;
                    var feeId = item.FeeID.Split('$')[0];
                    await parkOrderService.UpdateOrderFeeId(item.ID,feeId);
                }
            }
            return "ok,更新条数" + i;
        }

        #region 根据订单号，更新UUID

        [HttpGet]
        [NonTracing]
        public async Task<string> UpdateUUIDWithOrder(string test, string orderTradeNo, string uuid)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            if (string.IsNullOrWhiteSpace(uuid) || string.IsNullOrWhiteSpace(orderTradeNo))
            {
                return "UUID";
            }

            await parkOrderService.UpdateUUIDWithOrder(orderTradeNo, uuid);

            return "OK";
        }

        #endregion


        [HttpGet]
        [NonTracing]
        public async Task<string> FixUUID(DateTime start, DateTime end)
        {
            await parkOrderService.FixUUID(start, end);
            return start.ToString("yyyy-MM-dd HH:mm:ss") + "fixed" + end.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [HttpGet]
        [NonTracing]
        public async Task<string> DLogFix()
        {
            await parkOrderService.DLogFix();
            return "ok";
        }

    }
}
