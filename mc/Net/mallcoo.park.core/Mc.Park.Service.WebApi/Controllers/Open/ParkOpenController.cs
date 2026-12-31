using Mc.Mall.Code;
using Mc.Park.Service.Open.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ParkOpenController : BaseApiController
    {
        static CalculateDiscountService discountService = new CalculateDiscountService();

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

            result = await parkOpenService.GetMemberRight(request.MallID, request.CardNo, request.Mobile);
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

            result = await parkOpenService.UseMemberRight(request.MallID, request.CardNo, request.Mobile, request.RightID);
            return result;
        }


        #region 根据车牌获取会员信息
        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberInfoOpenResponse> GetMemberInfo(GetMemberInfoOpenRequest request)
        {
            GetMemberInfoOpenResponse result = new GetMemberInfoOpenResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOpenService.GetMemberInfo(request.MallID, request.ParkCode, request.PlateNo);
            return result;
        }
        #endregion

        #region 根据车牌获取会员信息---为仁恒置地提供
        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberCardNoOpenResponse> GetMemberCardNo(GetMemberCardNoOpenRequest request)
        {
            GetMemberCardNoOpenResponse result = new GetMemberCardNoOpenResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOpenService.GetMemberCardNo(request.MallID, request.ParkCode, request.PlateNo);
            return result;
        }
        #endregion


        #region 入场通知（仅猫酷 Ver1）
        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkUserOpenResponse> GetParkUserByPlateNo(GetParkUserOpenRequest request)
        {
            GetParkUserOpenResponse result = new GetParkUserOpenResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOpenService.GetParkUserByPlateNo(request.MallID, request.ParkCode, request.PlateNo);
            return result;
        }
        #endregion

        #region 车辆入场
        /// <summary>
        /// 车辆入场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnterInfoNotify(EnterOrExitOpenRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            DateTime inTime = default(DateTime);
            DateTime.TryParse(request.InTime, out inTime);
            if (inTime == default(DateTime))
            {
                result.Code = 2;
                result.Message = "入场时间参数有误";
                return result;
            }

            result = await parkOpenService.EnterInfoNotify(request.MallID, request.ParkCode, request.PlateNo, DateTime.Parse(request.InTime), request.TradeID, request.InAttr1, request.Brand);
            return result;
        }
        #endregion

        #region 寻车

        /// <summary>
        /// 寻车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CarLocationOpenResponse> GetCarLocToOpen(CarLocationOpenRequest request)
        {
            CarLocationOpenResponse result = new CarLocationOpenResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOpenService.GetCarLocToOpen(request.MallID, request.PlateNo, request.pageIndex, request.pageSize);
            return result;
        }
        #endregion

        #region 缴费查询
        /// <summary>
        /// 查费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetParkFeeOpenResponse> GetParkFeeToOpen(GetParkFeeOpenRequest request)
        {
            GetParkFeeOpenResponse result = new GetParkFeeOpenResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkOpenService.GetParkFeeToOpen(request.MallID, request.PlateNo, request.Barcode);
            return result;
        }
        #endregion

        #region 缴费代扣
        /// <summary>
        /// 缴费代扣
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayOrderOpenResponse> PayOrder(PayOrderOpenRequest request)
        {
            //PayOrderOpenResponse result = new PayOrderOpenResponse();
            //if (request == null)
            //{
            //    result.Code = CodeEnum.ParamsError.GetValue();
            //    result.Message = CodeEnum.ParamsError.GetDesc();
            //    return result;
            //}

            //result = await parkOpenService.PayOrder(request.MallID, request.ParkCode, request.PlateNo, request.OutOrderNo, request.ParkingMinutes, request.ParkingTotalFee, request.ParkingFee, request.PaidAmount,request.CarType);
            //return result;
            var result = await discountService.PayOrderV31(request);
            return result;
        }
        
        #endregion
        #region 车辆出场
        /// <summary>
        /// 车辆出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> ExitInfoNotify(EnterOrExitOpenRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            DateTime outTime = default(DateTime);
            DateTime.TryParse(request.OutTime, out outTime);
            if (outTime == default(DateTime))
            {
                result.Code = 2;
                result.Message = "出场时间参数有误";
                return result;
            }

            result = await parkOpenService.ExitInfoNotify(request.MallID, request.ParkCode, request.PlateNo, DateTime.Parse(request.OutTime), request.TradeID, request.OutAttr1, request.Brand);
            return result;
        }
        #endregion

        #region 检查用户绑定车牌

        ///// <summary>
        ///// 检查用户是否绑定该车牌
        ///// </summary>
        ///// <returns></returns>
        //public async Task<CheckUserBindCarResponse> CheckUserBindCar(CheckUserBindCarRequest request)
        //{
        //    return await parkOpenService.CheckUserBindCar(request);
        //}

        /// <summary>
        /// 获取用户绑定的车牌
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserBindCarListResponse> GetUserBindCarList(GetUserBindCarListRequest request)
        {
            return await parkOpenService.GetUserBindCarList(request);
        }
        #endregion

        #region 根据订单号查询订单详情
        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OrderQueryResponse> OrderQuery(OrderQueryRequest request)
        {
            OrderQueryResponse result = new OrderQueryResponse();
            if (request == null || string.IsNullOrWhiteSpace(request.OrderTradeNo))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            return await parkOpenService.OrderQuery(request.MallID, request.OrderTradeNo);
        }


        #endregion
    }
}
