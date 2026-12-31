using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Open.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    public class OpenController : BaseApiController
    {
        [HttpGet]
        [HttpPost]
        public async Task<PayOrderOpenResponse> PayOrder(PayOrderOpenRequest request)
        {
            //PayOrderOpenResponse result = new PayOrderOpenResponse();
            //result = await parkOpenService.PayOrder(request.MallID, request.ParkCode, request.PlateNo, request.OutOrderNo, request.ParkingMinutes, request.ParkingTotalFee, request.ParkingFee, request.PaidAmount,request.CarType);
            //return result;
            var result = await discountService.PayOrderV31(request);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<Service.Open.ContractModel.ResponseModel> EnterInfoNotify(EnterOrExitOpenRequest request)
        {
            Service.Open.ContractModel.ResponseModel result = new Service.Open.ContractModel.ResponseModel();
            DateTime inTime = default(DateTime);
            DateTime.TryParse(request.InTime, out inTime);
            if (inTime == default(DateTime))
            {
                result.Code = 2;
                result.Message = "入场时间参数有误";
                return result;
            }
            result = await parkOpenService.EnterInfoNotify(request.MallID, request.ParkCode, request.PlateNo, inTime, request.TradeID, request.InAttr1, request.Brand);
            return result;
        }

        [HttpGet]
        [HttpPost]
        public async Task<Service.Open.ContractModel.ResponseModel> ExitInfoNotify(EnterOrExitOpenRequest request)
        {
            Service.Open.ContractModel.ResponseModel result = new Service.Open.ContractModel.ResponseModel();
            DateTime outTime = default(DateTime);
            DateTime.TryParse(request.OutTime, out outTime);
            if (outTime == default(DateTime))
            {
                result.Code = 2;
                result.Message = "出场时间参数有误";
                return result;
            }
            result = await parkOpenService.ExitInfoNotify(request.MallID, request.ParkCode, request.PlateNo, outTime, request.TradeID, request.OutAttr1, request.Brand);
            return result;
        }

        [HttpGet]
        [HttpPost]
        public async Task<Entity.dingzhi.HjToken> BjHjLoginForToken(MallRequestModel request)
        {
            var result = await parkOpenService.BjHjLoginForToken(request.MallID);
            return result;
        }

        [HttpGet]
        [HttpPost]
        public async Task<Entity.dingzhi.HjToken> LoginForTokenByThird(MallRequestModel request)
        {
            var result = await parkOpenService.LoginForTokenByThird(request.MallID, request.Mobile);
            return result;
        }

    }
}
