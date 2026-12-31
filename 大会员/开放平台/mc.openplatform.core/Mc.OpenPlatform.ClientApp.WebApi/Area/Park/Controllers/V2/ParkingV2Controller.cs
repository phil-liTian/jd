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

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Park.Controllers.V2
{
    /// <summary>
    /// 停车场接口
    /// </summary>
    [Route("Parking/v2")]
    public class ParkingV2Controller : BaseController
    {
        #region 初始化

        private static ParkService parkService = new ParkService();
        #endregion

        /// 缴费代扣2.0   一天8万次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("PayOrder")]
        public async Task<APIResponse<PayParkFee>> PayOrder([FromBody]PayOrderParam param)
        {
            var result = new APIResponse<PayParkFee>();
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

            result = await parkService.PayParkFee(basicInfo.MallID, param.ParkCode, param.PlateNo, param.OutOrderNo, parkingMinutes, parkingTotalFee, parkingFee, paidAmount, carType);

            return result;
        }
    }
}
