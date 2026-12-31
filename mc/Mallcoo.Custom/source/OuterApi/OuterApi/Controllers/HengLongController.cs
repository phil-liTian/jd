using OuterApi.Models.HengLong;
using OuterApi.Models.WeBank;
using OuterApi.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    /// <summary>
    /// 恒隆 
    /// </summary>
    public class HengLongController : BaseApiController
    {

        private const string APPSECRET = "01aaeffd1d2d4ce9a1b17eb2afdf1b4e";

        /// <summary>
        /// 港汇恒隆 - 地锁状态变更通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("henglong/floorlock/notify")]
        [HttpPost]
        public async Task<HengLongFloorLockResponse> FloorLockNotify([FromBody] HengLongFloorLockRequest body)
        {
            // 重置body指针
            //(await Request.Content.ReadAsStreamAsync()).Seek(0, System.IO.SeekOrigin.Begin);
            //var content = await Request.Content.ReadAsStringAsync();//content "appId=E1510BBD8&nonceStr=59b6386927f348e7a8262efa742a06d3&outLiftNum=124&sign=84CAFA8C2F47CBB12E11D9AFB0807E7F&signType=MD5&timeStamp=20221020164104"
          
            var checkResult = body.CheckSign(APPSECRET);
            if (!checkResult)
            {
                return new HengLongFloorLockResponse
                {
                    errCode = "-1",
                    Message = "签名校验失败"
                };
            }
            //通知，及状态
            if (body.Event == "1" || body.Event == "0" || body.Event == "7")
            {
                var result = await Mc.Custom.Client.APIClient.GetInstance.OuterAPIGHHLFloorLockStatusNotification(new Mc.Custom.ClientApp.Service.ContractModel.HL.HengLongFloorLockRequest
                {
                    AppID = body.AppID,
                    Event = body.Event,
                    LockState = body.LockState,
                    ParkingState = body.ParkingState,
                    CarNumber = body.CarNumber,
                    LockNum = body.LockNum,
                    OutDeviceNum = body.OutDeviceNum,
                    IsOutLift = body.IsOutLift,
                    OutLiftNum = body.OutLiftNum,
                    LiftTime = body.LiftTime,
                    Timestamp = body.Timestamp,
                    NonceStr = body.NonceStr,
                    Sign = body.Sign
                });
                if (result.Code == 1)
                {
                    return new HengLongFloorLockResponse
                    {
                        errCode = "0",
                        Message = ""
                    };
                }
                return new HengLongFloorLockResponse
                {
                    errCode = "-2",
                    Message = result.Message
                };
            }
            return new HengLongFloorLockResponse
            {
                errCode = "-1",
                Message = "参数异常"
            };
        }


    }
}