using Mc.Mall.Code;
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
    /// <summary>
    /// 绑定车辆
    /// </summary>
    public class BindCarController : BaseApiController
    {
        /// <summary>
        /// 根据mallid获取商场的绑车配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BindCarManageInfoResponse> GetBindCarConfig(BindCarRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarConfig(request.MallID);
            return result;
        }

        /// <summary>
        /// 绑定车辆
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BindCarResponse> BindCar(BindCarRequest request)
        {
            BindCarResponse result = new BindCarResponse();

            if (request == null || request.MallID <= 0 || request.UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            
            DateTime bindCarTime = default(DateTime);
            DateTime.TryParse(request.BindTime, out bindCarTime);
            if (bindCarTime == default(DateTime))
            {
                bindCarTime = DateTime.Now;
            }

            result = await bindCarService.BindCarCustom(request.MallID, request.PlateNo, request.UID, bindCarTime, request.OpenId, request.AuthApplyId, request.CarInputType);
            return result;
        }

        /// <summary>
        /// 无月限制次数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BindCarResponse> BindCarCustomV1(BindCarRequest request)
        {
            BindCarResponse result = new BindCarResponse();

            if (request == null || request.MallID <= 0 || request.UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            DateTime bindCarTime = default(DateTime);
            DateTime.TryParse(request.BindTime, out bindCarTime);
            if (bindCarTime == default(DateTime))
            {
                bindCarTime = DateTime.Now;
            }

            result = await bindCarService.BindCarCustomV1(request.MallID, request.PlateNo, request.UID, bindCarTime, request.OpenId, request.AuthApplyId, request.CarInputType);
            return result;
        }

        /// <summary>
        /// 解绑车辆
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<UnBindCarResponse> UnBindCar(UnBindCarRequest request)
        {
            UnBindCarResponse result = new UnBindCarResponse();

            if (request == null || request.MallID <= 0 || request.UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.UnBindCar(request.MallID, request.UID, request.PlateNo, request.carInputType, request.unbindType);
            return result;
        }



        /// <summary>
        /// 绑定/解绑车辆Custom
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BindCarResponse> BindCarCustom(BindCarRequest request)
        {
            BindCarResponse result = new BindCarResponse();

            if (request == null || request.MallID <= 0 || request.UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            
            DateTime bindCarTime = default(DateTime);
            DateTime.TryParse(request.BindTime, out bindCarTime);
            if (bindCarTime == default(DateTime))
            {
                bindCarTime = DateTime.Now;
            }

            result = await bindCarService.BindCarCustomType(request.MallID, request.PlateNo, request.UID, bindCarTime, request.OperateType);
            return result;
        }


        /// <summary>
        /// 通过车牌号查询会员信息
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserInfoByPlateNoResponse> GetUserInfoByPlateNo(GetUserInfoByPlateNoRequest request)
        {
            GetUserInfoByPlateNoResponse res = new GetUserInfoByPlateNoResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            res = await bindCarService.GetUserInfoByPlateNo(request.MallID, request.PlateNo);

            return res;
        }
    }
}
