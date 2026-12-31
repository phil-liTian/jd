using EmitMapper;
using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;
using Mc.Park.Service.Open.Client;
using Mc.Park.Service.Open.ContractModel;
using Raven.Rpc.HttpProtocol;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Park
{
    /// <summary>
    /// 车场
    /// </summary>
    public class ParkService
    {
        /// <summary>
        /// 车辆入场  一天200万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="intime"></param>
        /// <returns></returns>
        public async Task<APIResponse> EnterInfoNotify(long mallID, string parkCode, string plateNo, string intime, string tradeID = "", string inAttr1 = "", string outAttr1 = "", string brand = "", string plateColor = "", string vehicleType = "")
        {
            var result = new APIResponse();
            var response = await ServiceClient.GetInstance.EnterInfoNotifyAsync(new EnterOrExitOpenRequest()
            {
                MallID = mallID,
                ParkCode = parkCode,
                PlateNo = System.Web.HttpUtility.UrlDecode(plateNo, Encoding.UTF8),
                InTime = intime,
                TradeID = tradeID,
                InAttr1 = System.Web.HttpUtility.UrlDecode(inAttr1, Encoding.UTF8),
                Brand = System.Web.HttpUtility.UrlDecode(brand, Encoding.UTF8),
                OutAttr1 = System.Web.HttpUtility.UrlDecode(outAttr1, Encoding.UTF8),
                PlateColor = plateColor,
                VehicleType = vehicleType
            });

            if (response.Code != ClientCode.Success.GetValue() && response.Code != 1153 /*车辆已在场内*/)
            {
                if (response.Code == ClientCode.ParkNotExsit.GetValue())
                {
                    result.Code = ClientCode.ParkNotExsit.GetValue();
                    result.Message = ClientCode.ParkNotExsit.GetDesc();
                    return result;
                }
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 寻车  一天200次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<CarLocation>>> GetCarLocation(long mallID, string plateNo)
        {
            var result = new APIResponse<List<CarLocation>>();

            var response = await ServiceClient.GetInstance.GetCarLocToOpenAsync(new CarLocationOpenRequest
            {
                MallID = mallID,
                PlateNo = plateNo,
                pageIndex = 1,
                pageSize = 20
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }
            if (response.Data == null || response.Data.Count <= 0)
            {
                return ResponseBuilder.Create<List<CarLocation>>(ClientCode.CarLocationIsNullByPlateNo);
            }

            result.Code = 1;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<List<CarLocationOpenModel>, List<CarLocation>>().Map(response.Data);

            return result;
        }

        /// <summary>
        /// 缴费查询  一天0次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ParkFee>> GetParkFee(long mallID, string plateNo, string barcode)
        {
            var result = new APIResponse<ParkFee>();

            var response = await ServiceClient.GetInstance.GetParkFeeToOpenAsync(new GetParkFeeOpenRequest
            {
                MallID = mallID,
                PlateNo = plateNo,
                Barcode = barcode
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }
            if (response.Data == null)
            {
                return ResponseBuilder.Create<ParkFee>(ClientCode.ParkFeeIsNullByPlateNo);
            }

            result.Code = 1;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<ParkFeeOpenModel, ParkFee>().Map(response.Data);

            return result;
        }

        /// <summary>
        /// 缴费代扣  一天15万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outOrderNo"></param>
        /// <param name="parkingMinutes"></param>
        /// <param name="parkingTotalFee"></param>
        /// <param name="parkingFee"></param>
        /// <param name="paidAmount"></param>
        /// <returns></returns>
        public async Task<APIResponse<PayOrder>> PayOrder(long mallID, string parkCode, string plateNo, string outOrderNo, int parkingMinutes, int parkingTotalFee, int parkingFee, int paidAmount, int? carType = 0)
        {
            var result = new APIResponse<PayOrder>();
            var response = await ServiceClient.GetInstance.PayOrderAsync(new PayOrderOpenRequest()
            {
                MallID = mallID,
                ParkCode = parkCode,
                PlateNo = System.Web.HttpUtility.UrlDecode(plateNo, Encoding.UTF8),
                OutOrderNo = System.Web.HttpUtility.UrlDecode(outOrderNo, Encoding.UTF8),
                ParkingMinutes = parkingMinutes,
                ParkingTotalFee = parkingTotalFee,
                ParkingFee = parkingFee,
                PaidAmount = paidAmount,
                CarType = carType
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                if (response.Code == ClientCode.WaitPayOrderExist.GetValue())
                {
                    result.Code = response.Code;
                }
                else
                {
                    result.Code = ClientCode.Fail.GetValue();
                }

                result.Message = response.Message;
                return result;
            }

            result.Code = 1;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<PayOrderOpenModel, PayOrder>().Map(response.Data);
            return result;
        }

        /// <summary>
        /// 缴费代扣2.0  一天8万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outOrderNo"></param>
        /// <param name="parkingMinutes"></param>
        /// <param name="parkingTotalFee"></param>
        /// <param name="parkingFee"></param>
        /// <param name="paidAmount"></param>
        /// <returns></returns>
        public async Task<APIResponse<PayParkFee>> PayParkFee(long mallID, string parkCode, string plateNo, string outOrderNo, int parkingMinutes, int parkingTotalFee, int parkingFee, int paidAmount, int? carType = 0)
        {
            var result = new APIResponse<PayParkFee>();
            var response = await ServiceClient.GetInstance.PayOrderAsync(new PayOrderOpenRequest()
            {
                MallID = mallID,
                ParkCode = parkCode,
                PlateNo = System.Web.HttpUtility.UrlDecode(plateNo, Encoding.UTF8),
                OutOrderNo = System.Web.HttpUtility.UrlDecode(outOrderNo, Encoding.UTF8),
                ParkingMinutes = parkingMinutes,
                ParkingTotalFee = parkingTotalFee,
                ParkingFee = parkingFee,
                PaidAmount = paidAmount,
                CarType = carType
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                switch (response.Code)
                {
                    case 1101:
                        result.Code = ClientCode.ParkNotExsit.GetValue();
                        break;
                    case 1129:
                        result.Code = ClientCode.WaitPayOrderExist.GetValue();
                        break;
                    case 1152:
                        result.Code = ClientCode.CarIsNotIn.GetValue();
                        break;
                    case 1163:
                        result.Code = ClientCode.ParkOrderCompleted.GetValue();
                        break;
                    case 1165:
                        result.Code = ClientCode.VehicleIsInPay.GetValue();
                        break;
                    default:
                        result.Code = ClientCode.Fail.GetValue();
                        break;
                }

                result.Message = response.Message;
                return result;
            }

            result.Code = 1;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<PayOrderOpenModel, PayParkFee>().Map(response.Data);
            return result;
        }

        /// <summary>
        /// 车辆出场  一天300万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="intime"></param>
        /// <returns></returns>
        public async Task<APIResponse> ExitInfoNotify(long mallID, string parkCode, string plateNo, string outtime, string tradeID = "", string outAttr1 = "", string brand = "")
        {
            var result = new APIResponse();
            var response = await ServiceClient.GetInstance.ExitInfoNotifyAsync(new EnterOrExitOpenRequest()
            {
                MallID = mallID,
                ParkCode = parkCode,
                PlateNo = System.Web.HttpUtility.UrlDecode(plateNo, Encoding.UTF8),
                OutTime = outtime,
                TradeID = tradeID,
                OutAttr1 = System.Web.HttpUtility.UrlDecode(outAttr1, Encoding.UTF8),
                Brand = System.Web.HttpUtility.UrlDecode(brand, Encoding.UTF8),
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                if (response.Code == ClientCode.ParkNotExsit.GetValue())
                {
                    result.Code = ClientCode.ParkNotExsit.GetValue();
                    result.Message = ClientCode.ParkNotExsit.GetDesc();
                    return result;
                }
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 通过车牌获取会员信息  一天2万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<APIResponse<MemberInfo>> GetMemberInfo(long mallID, string parkCode, string plateNo)
        {
            var result = new APIResponse<MemberInfo>();
            var response = await ServiceClient.GetInstance.GetMemberInfoAsync(new GetMemberInfoOpenRequest()
            {
                MallID = mallID,
                ParkCode = parkCode,
                PlateNo = System.Web.HttpUtility.UrlDecode(plateNo, Encoding.UTF8),
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = 1;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<MemberInfoOpenModel, MemberInfo>().Map(response.Data);
            return result;
        }


        /// <summary>
        /// 通过车牌获取会员信息  一天21万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<APIResponse<MemberCardNo>> GetMemberCardNo(long mallID, string parkCode, string plateNo)
        {
            var result = new APIResponse<MemberCardNo>();
            var response = await ServiceClient.GetInstance.GetMemberCardNoAsync(new GetMemberCardNoOpenRequest()
            {
                MallID = mallID,
                ParkCode = parkCode,
                PlateNo = System.Web.HttpUtility.UrlDecode(plateNo, Encoding.UTF8),
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = 1;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<MemberCardNoOpenModel, MemberCardNo>().Map(response.Data);
            return result;
        }

        /// <summary>
        /// 获取会员权益  一天1000次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<APIResponse<MemberRight>> GetMemberRight(long mallID, string cardNo, string mobile)
        {
            var result = new APIResponse<MemberRight>();
            var response = await ServiceClient.GetInstance.GetMemberRightAsync(new GetMemberRightRequest()
            {
                MallID = mallID,
                CardNo = cardNo,
                Mobile = mobile
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = 1;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<MemberRightOpenModel, MemberRight>().Map(response.Data);
            return result;
        }

        /// <summary>
        /// 核销会员权益  一天200次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<APIResponse> UseMemberRight(long mallID, string cardNo, string mobile, string rightID)
        {
            var result = new APIResponse();
            var response = await ServiceClient.GetInstance.UseMemberRightAsync(new UseMemberRightRequest()
            {
                MallID = mallID,
                CardNo = cardNo,
                Mobile = mobile,
                RightID = rightID
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 检查用户绑定的车牌  一天300次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.API.V1.Park.CheckUserBindCarModel>> CheckUserBindCar(long mallID, CheckUserBindCarParam param)
        {
            var result = new APIResponse<ContractModel.DTO.API.V1.Park.CheckUserBindCarModel>();
            if (param == null || mallID <= 0 || string.IsNullOrWhiteSpace(param.Mobile) || string.IsNullOrWhiteSpace(param.PlateNo))
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }

            var response = await Mc.Park.Service.Open.Client.ServiceClient.GetInstance.CheckUserBindCarAsync(new CheckUserBindCarRequest
            {
                MallID = mallID,
                Mobile = param.Mobile,
                PlateNo = param.PlateNo
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = response.Code;
            result.Data = new ContractModel.DTO.API.V1.Park.CheckUserBindCarModel
            {
                IsBind = response.Data != null && response.Data.IsBind
            };
            return result;
        }

        /// <summary>
        /// 获取用户绑定的车牌列表  一天0次
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<string>>> GetUserBindCarList(long mallID, GetUserBindCarListParam param)
        {
            var result = new APIResponse<List<string>>();
            var response = await Mc.Park.Service.Open.Client.ServiceClient.GetInstance.GetUserBindCarListAsync(new Mc.Park.Service.Open.ContractModel.GetUserBindCarListRequest
            {
                MallID = mallID,
                Mobile = param.Mobile,
                CardNo = param.MallCardNo
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                result.Code = ClientCode.Fail.GetValue();
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = response.Code;
            result.Data = response.Data;
            return result;
        }

        /// <summary>
        /// 猫酷方停车场订单详情查询  一天300次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<OrderQueryModel>> OrderQuery(long mallID, OrderQueryParam param)
        {
            var result = new APIResponse<OrderQueryModel>();
            var response = await Mc.Park.Service.Open.Client.ServiceClient.GetInstance.OrderQueryAsync(new Mc.Park.Service.Open.ContractModel.OrderQueryRequest
            {
                MallID = mallID,
                OrderTradeNo = param.OrderTradeNo
            });

            if (response.Code != ClientCode.Success.GetValue())
            {
                switch (response.Code)
                {
                    case 1124:
                        result.Code = ClientCode.OrderNotExist.GetValue();
                        break;
                    default:
                        result.Code = ClientCode.Fail.GetValue();
                        break;
                }
                result.Message = response.Message; //"调用车场服务失败";
                return result;
            }

            result.Code = response.Code;
            result.Data = ObjectMapperManager.DefaultInstance.GetMapper<OrderQueryOpenModel, OrderQueryModel>().Map(response.Data);
            return result;
        }
    }
}
