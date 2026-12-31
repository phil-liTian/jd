using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Park;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Park.Controllers.V1
{
    /// <summary>
    /// 停车场接口
    /// </summary>
    [Route("Parking/v1")]
    public class ParkingController : BaseController
    {
        #region 初始化

        private static ParkService parkService = new ParkService();
        #endregion

        /// <summary>
        /// 车辆入场
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EnterInfoNotify")]
        public async Task<APIResponse> EnterInfoNotify([FromBody] EnterInfoParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号";
                return result;
            }

            DateTime intime;
            if (string.IsNullOrWhiteSpace(param.InTime) || !DateTime.TryParseExact(param.InTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out intime))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：入场时间";
                return result;
            }

            result = await parkService.EnterInfoNotify(basicInfo.MallID, param.ParkCode, param.PlateNo, param.InTime, param.TradeID, param.InAttr1, param.OutAttr1, param.Brand, param.PlateColor, param.VehicleType);

            return result;
        }


        /// <summary>
        /// 找车
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCarLocation")]
        public async Task<APIResponse<List<CarLocation>>> GetCarLocation([FromBody] GetCarLocationParam param)
        {
            var result = new APIResponse<List<CarLocation>>();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号";
                return result;
            }

            if (param.PlateNo.Length < 4)
            {
                return ResponseBuilder.Create<List<CarLocation>>(ClientCode.CarLocationIsNullByPlateNo);
            }

            long mallID = param.MallID > 0 ? param.MallID : basicInfo.MallID;
            result = await parkService.GetCarLocation(mallID, HttpUtility.UrlDecode(param.PlateNo));

            return result;

        }

        /// <summary>
        /// 缴费查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetParkFee")]
        public async Task<APIResponse<ParkFee>> GetParkFee([FromBody] GetParkFeeParam param)
        {
            var result = new APIResponse<ParkFee>();

            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo) && string.IsNullOrWhiteSpace(param.Barcode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号和小票号必须选传一个";
                return result;
            }

            long mallID = param.MallID > 0 ? param.MallID : basicInfo.MallID;
            result = await parkService.GetParkFee(mallID, HttpUtility.UrlDecode(param.PlateNo), param.Barcode);

            if (result.Data != null)
            {
                result.Data.Url = string.Format("{0}a/park/{1}/ParkFee/FeeDetails?pid={2}&plate={3}",
                    WebConfig.SiteDomain_WebSite, basicInfo.MallID, result.Data.ParkID, HttpUtility.UrlEncode(result.Data.PlateNo));
            }

            return result;
        }

        /// <summary>
        /// 缴费代扣
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("PayOrder")]
        public async Task<APIResponse<PayOrder>> PayOrder([FromBody] PayOrderParam param)
        {
            var result = new APIResponse<PayOrder>();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.OutOrderNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：订单编号";
                return result;
            }

            int parkingMinutes;
            if (string.IsNullOrWhiteSpace(param.ParkingMinutes) || !int.TryParse(param.ParkingMinutes, out parkingMinutes))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：停车时长";
                return result;
            }

            int parkingTotalFee;
            if (string.IsNullOrWhiteSpace(param.ParkingTotalFee) || !int.TryParse(param.ParkingTotalFee, out parkingTotalFee))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：停车总费用";
                return result;
            }

            int parkingFee;
            if (string.IsNullOrWhiteSpace(param.ParkingFee) || !int.TryParse(param.ParkingFee, out parkingFee))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：本次应付费用";
                return result;
            }

            int paidAmount;
            if (string.IsNullOrWhiteSpace(param.PaidAmount) || !int.TryParse(param.PaidAmount, out paidAmount))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：已经支付费用";
                return result;
            }

            int? carType = param.CarType;

            result = await parkService.PayOrder(basicInfo.MallID, param.ParkCode, param.PlateNo, param.OutOrderNo, parkingMinutes, parkingTotalFee, parkingFee, paidAmount, carType);

            return result;
        }

        /// <summary>
        /// 车辆出场
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ExitInfoNotify")]
        public async Task<APIResponse> ExitInfoNotify([FromBody] ExitInfoParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号";
                return result;
            }

            DateTime outtime;
            if (string.IsNullOrWhiteSpace(param.OutTime) || !DateTime.TryParseExact(param.OutTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out outtime))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：出场时间";
                return result;
            }

            result = await parkService.ExitInfoNotify(basicInfo.MallID, param.ParkCode, param.PlateNo, param.OutTime, param.TradeID, param.OutAttr1, param.Brand);

            return result;
        }

        /// <summary>
        /// 通过车牌获取会员信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetMemberInfo")]
        public async Task<APIResponse<MemberInfo>> GetMemberInfo([FromBody] MemberInfoParam param)
        {
            var result = new APIResponse<MemberInfo>();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号";
                return result;
            }

            result = await parkService.GetMemberInfo(basicInfo.MallID, param.ParkCode, param.PlateNo);

            return result;
        }

        /// <summary>
        /// 通过车牌获取会员信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetMemberCardNo")]
        public async Task<APIResponse<MemberCardNo>> GetMemberCardNo([FromBody] MemberInfoParam param)
        {
            var result = new APIResponse<MemberCardNo>();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车牌号";
                return result;
            }

            result = await parkService.GetMemberCardNo(basicInfo.MallID, param.ParkCode, param.PlateNo);

            return result;
        }


        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetMemberRight")]
        public async Task<APIResponse<MemberRight>> GetMemberRight([FromBody] MemberRightsParam param)
        {
            var result = new APIResponse<MemberRight>();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.CardNo) && string.IsNullOrWhiteSpace(param.Mobile))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：会员卡号和手机号必须二选一";
                return result;
            }

            result = await parkService.GetMemberRight(basicInfo.MallID, param.CardNo, param.Mobile);

            return result;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UseMemberRight")]
        public async Task<APIResponse> UseMemberRight([FromBody] UseMemberRightParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.RightID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：权益ID";
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.CardNo) && string.IsNullOrWhiteSpace(param.Mobile))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：会员卡号和手机号必须二选一";
                return result;
            }

            result = await parkService.UseMemberRight(basicInfo.MallID, param.CardNo, param.Mobile, param.RightID);

            return result;
        }

        /// <summary>
        /// 检查用户绑定的车牌
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CheckUserBindCar")]
        public async Task<APIResponse<CheckUserBindCarModel>> CheckUserBindCar([FromBody] CheckUserBindCarParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.Mobile) || string.IsNullOrEmpty(param.PlateNo))
                return ResponseBuilder.Create<CheckUserBindCarModel>(ClientCode.ParamsError);

            param.PlateNo = HttpUtility.UrlDecode(param.PlateNo);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<CheckUserBindCarModel>(ClientCode.BasicInfoIsNull);

            var result = await parkService.CheckUserBindCar(basicInfo.MallID, param);

            return result;
        }

        /// <summary>
        /// 获取用户绑定的车牌列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetUserBindCarList")]
        public async Task<APIResponse<List<string>>> GetUserBindCarList([FromBody] GetUserBindCarListParam param)
        {
            if (param == null || (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.MallCardNo)))
                return ResponseBuilder.Create<List<string>>(ClientCode.ParamsError);

            //param.PlateNo = HttpUtility.UrlDecode(param.PlateNo);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<string>>(ClientCode.BasicInfoIsNull);

            var result = await parkService.GetUserBindCarList(basicInfo.MallID, param);

            return result;
        }

        /// <summary>
        /// 猫酷方停车场订单详情查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("OrderQuery")]
        public async Task<APIResponse<OrderQueryModel>> OrderQuery([FromBody] OrderQueryParam param)
        {
            if (param == null || (string.IsNullOrEmpty(param.OrderTradeNo)))
                return ResponseBuilder.Create<OrderQueryModel>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<OrderQueryModel>(ClientCode.BasicInfoIsNull);

            var result = await parkService.OrderQuery(basicInfo.MallID, param);

            return result;
        }
    }
}
