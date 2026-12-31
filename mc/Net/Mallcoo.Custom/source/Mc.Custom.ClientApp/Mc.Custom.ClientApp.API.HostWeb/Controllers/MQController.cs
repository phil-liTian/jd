using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.MQBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 消息订阅
    /// </summary>
    public class MQController : BaseApiController
    {
        Lazy<ParkingService> ParkingService = new Lazy<ParkingService>();
        Lazy<XCWYService> XCWYService = new Lazy<XCWYService>();


        /// <summary>
        /// 车场缴费
        /// </summary>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQPayParkFee(MQPayParkFeeRequest request)
        {
            switch (request.MallType)
            {
                case "INCITY":
                    return await BaiduService.MQPayParkFee(request);
                case "BFC":
                    return await BFCService.MQPayParkFeeNotity(request);
                case "PARK1903":
                    return await ParkingService.Value.PARK1903PayParkFeeNotity(request);
                case "PARK11117"://西溪银泰城
                    return await ParkingService.Value.PARK11117PayParkFeeNotity(request);
                case "ZYDataSync":
                    return await ParkOrderService.ParkOrder_ZhuoYueGroup(request.Data);
                case "FXDataSync":
                    return await ParkOrderService.ParkOrder_FXGroup(request.Data);
                case "KeTuoUnlicensedCarV3"://科拓无牌车V3版本
                    return await XCWYService.Value.UnlicensedCarRealOut_KT3(request.Data.MallID, !string.IsNullOrEmpty(request.Data.Barcode) ? request.Data.Barcode : request.Data.PlateNo);
                case "HKParkFeeSync":
                    return await ParkingService.Value.HKPayParkFeeNotity(request.Data);
                case "FSE8ParkFeeSync":
                    return await XCWYService.Value.FSE8PayParkFeeNotity(request.Data);
                case "FSE7ParkFeeSync":
                    return await XCWYService.Value.FSE7PayParkFeeNotity(request.Data);
                default:
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = $"不支持【{request.MallType}】类型"
                    };
            }
        }

        /// <summary>
        /// 车场 - 车辆出入场
        /// </summary>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQParkingEnterOrExitNotify(MQParkingEnterOrExitNotifyRequest request)
        {
            switch (request.MallType)
            {
                case "BFC":
                    return await BFCService.MQParkingEnterOrExitNotify(request);
                default:
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = $"不支持【{request.MallType}】类型"
                    };
            }
        }

        /// <summary>
        /// 会员保级成功事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQGradeRetainNotify(MQGradeRetainRequest request)
        {
            switch (request.MallType)
            {
                case "IXinTianDI":
                    return await XTDService.MQGradeRetain(request);
                default:
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = $"不支持【{request.MallType}】类型"
                    };
            }
        }

        /// <summary>
        /// BI事件数据导入 - 店铺销售V1
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQBIEvent401001(MQBIEvent401001Request request)
        {
            switch (request.MallType)
            {
                case "DYCBigScreen":
                    await new Service.TrdData.DYCBigScreenService().UpdateBIEvent401001(request.Data);
                    break;
                default:
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = $"不支持【{request.MallType}】类型"
                    };
            }
            return new MQNoResultResponse();
        }

        /// <summary>
        /// BI事件数据导入 - CRM消费积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> MQBIEvent504002(MQBIEvent504002Request request)
        {
            switch (request.MallType)
            {
                case "DYCBigScreen":
                    await new Service.TrdData.DYCBigScreenService().UpdateBIEvent504002(request.Data);
                    break;
                default:
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = $"不支持【{request.MallType}】类型"
                    };
            }
            return new MQNoResultResponse();
        }
    }
}
