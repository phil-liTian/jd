using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.WebApi.Filter;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ParkDeduController : BaseApiController
    {
        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException=false)]
        public async Task<GetParkCouponResponse> GetParkCoupon(GetParkCouponRequest request)
        {
            GetParkCouponResponse result = new GetParkCouponResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkDeduService.GetParkCoupon(request.MallID, UID, request.ParkID);
            return result;
        }

        /// <summary>
        /// 获取用户权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberRightResponse> GetMemberRight(GetMemberRightRequest request)
        {
            GetMemberRightResponse result = new GetMemberRightResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkDeduService.GetMemberRight(request.MallID, request.CardNo, request.Mobile);
            return result;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="rightID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UseMemberRightResponse> UseMemberRight(UseMemberRightRequest request)
        {
            UseMemberRightResponse result = new UseMemberRightResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkDeduService.UseMemberRight(request.MallID, request.CardNo, request.Mobile, request.RightID);
            return result;
        }


        /// <summary>
        /// 抵扣回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ParkDeduPreRollBack(RefundRequest request)
        {
            ResponseModel result = new ResponseModel();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkDeduService.ParkDeduPreRollBack(request.RefundID);
            return result;
        }
    }
}
