using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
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
    public class AlipayController : BaseApiController
    {
        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PlateNoQueryResponse> PlateNoQuery(PlateNoQueryRequest request)
        {
            PlateNoQueryResponse result = new PlateNoQueryResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await aliPayParkService.PlateNoQuery(request.auth_code, request.access_token, request.parking_id, request.car_id);
            return result;
        }

        /// <summary>
        /// 券列表（利用车牌和用户联系）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkCouponResponse> GetParkCouponInAlipay(GetParkCouponRequest request)
        {
            GetParkCouponResponse result = new GetParkCouponResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (UID == 0)
            {
                result.Code = CodeEnum.UserTokenIsNull.GetValue();
                result.Message = CodeEnum.UserTokenIsNull.GetDesc();
                return result;
            }

            result = await aliPayParkService.GetParkCouponInAlipay(request.MallID, UID, request.ParkID, request.PlateNo);
            return result;
        }

        /// <summary>
        /// 获取停车费（利用车牌和用户联系）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetParkFeeResponse> GetParkFeeInAlipay(GetParkFeeRequest request)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await aliPayParkService.GetParkFeeInAlipay(request.MallID, UID, request.ParkID, request.OpenId, request.PlateNo, request.Barcode, "", request.CouponID, request.IsUseBonus, request.ChooseBonus, request.IsUseMallAllowance, request.IsUseVipRights, request.IsVerifyWaitPay);
            return result;
        }

        /// <summary>
        /// 获取代扣状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<AgreementQueryResponse> GetAgreementQuery(AgreementQueryRequest request)
        {
            AgreementQueryResponse result = new AgreementQueryResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await aliPayParkService.GetAgreementQuery(request.mallID, request.car_number);
            return result;
        }

        [HttpGet]
        [HttpPost]
        public async Task<AgreementNofifyResponse> AgreementNotify(AgreementNotifyRequest request/*, string service = "", string charset = "", string sign_type = "", string sign = "", string biz_content = "", string operate = ""*/)
        {
            AgreementNofifyResponse result = new AgreementNofifyResponse();

            #region 参数合法性判断
            if (request == null)
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:param-error";
                result.SubMessage = "参数需要放在body中请求";
                result.DealStatus = "fail";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.service))
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:param-error";
                result.SubMessage = "service";
                result.DealStatus = "fail";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.charset))
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:param-error";
                result.SubMessage = "charset";
                result.DealStatus = "fail";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.sign_type))
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:param-error";
                result.SubMessage = "sign_type";
                result.DealStatus = "fail";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.sign))
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:param-error";
                result.SubMessage = "sign";
                result.DealStatus = "fail";
                return result;

            }

            if (string.IsNullOrWhiteSpace(request.biz_content))
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:param-error";
                result.SubMessage = "biz_content";
                result.DealStatus = "fail";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.operate))
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:param-error";
                result.SubMessage = "operate";
                result.DealStatus = "fail";
                return result;
            }
            #endregion

            result = await parkOpenService.AgreementNotifyByAlipay(request.service, request.charset, request.sign_type, request.sign, request.biz_content, request.operate, request._request_path);
            return result;
        }


        /// <summary>
        /// 场内支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AgreementQueryResponse> PaymentInfo(ALiPaymentRequest request)
        {
            AgreementQueryResponse result = new AgreementQueryResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await aliPayParkService.PaymentInfo(request.mallID, request.parking_id, request.car_number, request.serial_no, request.payment_time, request.payment_free_minutes);
            return result;
        }
    }
}
