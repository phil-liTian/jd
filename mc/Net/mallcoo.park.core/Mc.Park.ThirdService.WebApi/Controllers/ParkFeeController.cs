using Mallcoo.AspNetCore.Tracing.Filters;
using Mc.Mobile.API.Util.Controllers;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;
using Mc.Park.ThirdService.ContractModel;
using Mc.Park.ThirdService.WebApi.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Park.ThirdService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ParkFeeController : BasicApiController
    {
        [HttpGet]
        public string Test(string test = "")
        {
            string encryptKey = "cmVmb3JtZXJyZWZvcm1lcg==";
            var res = EncryptHelper.AesDecryptFor365Plus(test, encryptKey);
            return "success" + res;
        }

        /// <summary>
        /// 查费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo( GetPaymentRequest request)
        {
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var parkService = await Mc.Park.ThirdService.WebApi.Util.ParkServiceFactory.CreateParkService(request.MallID, request.PID);
                res = await parkService.GetParkingPaymentInfo(request.PlateNo, request.Barcode, request.CardNo, request.MemberCardID, request.MemberCardNo, request.MemberMobile, request.FreeMinutes, request.FreeAmount, request.CouponId, request.ParkCode);
                try
                {
                    if (res.Code != 1)
                    {
                        // 产品要求最多60个字符
                        res.Message = $"{res.Message.SubstringEx(60)}";
                    }
                }
                catch { }

            }
            catch { }
            return res;
        }

        /// <summary>
        /// 缴费
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task <ResponseModel<bool>> PayParkingFee(GetPayParkingFeeRequest request)//
        {
            //Entity.ParkFeeOrder
            ResponseModel<bool> res = new ResponseModel<bool>();
            try
            {
                var parkService = await Mc.Park.ThirdService.WebApi.Util.ParkServiceFactory.CreateParkService(request.MallID, request.PID);
                var order = JsonConvert.DeserializeObject<Entity.ParkFeeOrder>(request.orderDetails);
                res = await parkService.PayParkingFee(order);
            }
            catch
            {

            }
            return res;
        }

        /// <summary>
        /// 获取车位状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<ResponseModel<List<ParkingSpaceStatus>>> GetSpaceInfo(GetSpaceInfoRequest request)
        {
            ResponseModel<List<ParkingSpaceStatus>> res = new ResponseModel<List<ParkingSpaceStatus>>();
            try
            {
                var parkService = await Mc.Park.ThirdService.WebApi.Util.ParkServiceFactory.CreateParkService(request.MallID, request.PID);
                res = await parkService.GetSpaceInfo(request.ParkCode, request.FloorId);
            }
            catch { }
            return res;
        }

        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(GetFreeSpaceNumRequest request)
        {
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();
            try
            {
                var parkService = await Mc.Park.ThirdService.WebApi.Util.ParkServiceFactory.CreateParkService(request.MallID, request.PID);
                res = await parkService.GetFreeSpaceNum(request.ParkCode, request.FloorId, request.AreaId);
            }
            catch { }
            return res;
        }

        /// <summary>
        /// 模糊找车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        public async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(GetCarLocInfoRequest request)
        {
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            try
            {
                var parkService = await Mc.Park.ThirdService.WebApi.Util.ParkServiceFactory.CreateParkService(request.MallID, request.PID);
                res = await parkService.GetCarLocInfoList(request.ParkCode, request.PlateNo, request.PageIndex, request.PageSize);
            }
            catch { }
            return res;
        }

        //车场流量 和 第三方支付平台的两个接口不做

    }
}
