using Mc.Mall.Code;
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

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 享道出行
    /// </summary>
    public class SaicMobilityController : BaseApiController
    {
        static SaicMobilityService saicMobilityService = new SaicMobilityService();

        /// <summary>
        /// 发优惠券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SendCoupon(XDCXDiscountRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await saicMobilityService.SendCoupon(request.MallID, request.UID);
            return result;
        }

        /// <summary>
        /// 获取优惠规则配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<XDCXGetRightSetResponse> GetRightSet(XDCXGetRightSetRequest request)
        {
            XDCXGetRightSetResponse result = new XDCXGetRightSetResponse();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await saicMobilityService.GetRightSet(request.MallID);
            return result;
        }

        [HttpPost]
        public async Task<ResponseModel> GetRegister(XDCXDiscountRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await saicMobilityService.GetRegister(request.MallID, request.Mobile);
            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<XDCXCouponResponse> GetFirstOrder(XDCXDiscountRequest request)
        {
            XDCXCouponResponse result = new XDCXCouponResponse();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await saicMobilityService.GetFirstOrder(request.MallID, request.Mobile);
            return result;
        }

        [HttpPost]
        public async Task<XDCXCouponResponse> GetFirstOrderOut(XDCXDiscountRequest request)
        {
            XDCXCouponResponse result = new XDCXCouponResponse();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await saicMobilityService.GetFirstOrder(request.MallID, request.Mobile);
            return result;
        }

        [HttpPost]
        public async Task<ResponseModel> GetActive(XDCXDiscountRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await saicMobilityService.GetActive(request.MallID, request.Mobile);
            return result;
        }

        [HttpPost]
        public async Task<XDCXConfigResponse> GetConfigInfo(XDCXDiscountRequest request)
        {
            XDCXConfigResponse result = new XDCXConfigResponse();
            if (request == null)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await saicMobilityService.GetConfigInfo(request.MallID);
            return result;
        }

        [HttpPost]
        public async Task<ResponseModel> GetCoupon(XDCXDiscountRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null || string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                // 兼容脏数据处理
                request.Mobile = request.Mobile.ToLower().Replace("&mobile", "");
            }
            catch {}
            result = await saicMobilityService.GetCoupon(request.MallID, request.Mobile);
            return result;
        }
    }
}
