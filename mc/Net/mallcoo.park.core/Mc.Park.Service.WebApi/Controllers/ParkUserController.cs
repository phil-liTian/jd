using Mc.Mall.Code;
using Mc.Park.Service.WebApi.Filter;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ParkUserController : BaseApiController
    {
        /// <summary>
        /// 设置会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberRightsResponse> SetUserRight(MemberRightsRequest request)
        {
            MemberRightsResponse result = new MemberRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.SetUserRight(request.MallID, request.UID, request.Mobile, request.CardNo, request.PromotionID, request.CouponID);
            return result;
        }

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberRightsResponse> GetUserRight(MemberRightsRequest request)
        {
            MemberRightsResponse result = new MemberRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.GetUserRight(request.MallID, request.UID);
            return result;
        }

        /// <summary>
        /// 获取常用车牌列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<CommonPlateListResponse> GetCommonPlateList(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.GetCommonPlateList(request.MallID, request.ParkID, UID, request.OpenId, request.UUID, request.CarInputType);
            return result;
        }

        /// <summary>
        /// 删除常用车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<CommonPlateListResponse> DelCommonPlateList(CommonPlateListRequest request)
        {
            CommonPlateListResponse result = new CommonPlateListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.DelCommonPlateList(request.MallID, request.ParkID, UID, request.OpenId, request.UUID, request.CarInputType);
            return result;
        }


        /// <summary>
        /// 根据车牌获取车场用户(开放)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkUserResponse> GetParkUserByPlateNo(GetParkUserRequest request)
        {
            GetParkUserResponse result = new GetParkUserResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkUserService.GetParkUserByPlateNo(request.MallID, request.ParkCode, request.PlateNo);
            return result;
        }

        /// <summary>        
        /// 根据商场ID和UID获取车牌        
        /// </summary>        
        /// <param name="request"></param>        
        /// <returns></returns>        
        [HttpPost]
        public async Task<GetPlateNoByUIDResponse> GetPlateNoByUID(GetPlateNoByUIDRequest request)
        {
            GetPlateNoByUIDResponse result = new GetPlateNoByUIDResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetPlateNoByUID(request.MallID, request.UID);
            return result;
        }
    }
}
