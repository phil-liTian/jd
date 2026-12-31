using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.Parking;
using Mc.Custom.ClientApp.Repository.XC;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.NoPlateCar;
using Mc.Custom.ClientApp.Service.ContractModel.Parking;
using Mc.Custom.Entity;
using Mc.Custom.Entity.Parking;
using Mc.Custom.Enum.Parking;
using Mc.Custom.Enum.XC;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 车场
    /// </summary>
    public class ParkingService
    {

        private NoPlateNoRecordRepo noPlateNoRecordRepo => RepositoryContainer.Resolve<NoPlateNoRecordRepo>();

        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>> getParkID(Park.Service.ContractModel.GetParkIDRequest request)
        {
            Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long> response = new ResponseModel<long>()
            {
                Code = 1
            };
            try
            {
                var getPark = await Mc.Park.Client.APIClient.GetInstance.GetParkIDAsync(new Park.Service.ContractModel.GetParkIDRequest
                {
                    MallID = request.MallID,
                    ParkCode = request.ParkCode
                });
                if (getPark.Code != 1)
                {
                    response.Code = getPark.Code;
                    response.Message = getPark.Message;
                    return response;
                }
                response.Data = getPark.Data;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }



        /// <summary>
        /// park1903无牌车支付回调逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> PARK1903PayParkFeeNotity(MQPayParkFeeRequest request)
        {
            if (string.IsNullOrEmpty(request.Data.PlateNo))
            {
                request.Data.PlateNo = request.Data.Barcode;
            }
            // 查询待出场的无牌车
            var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.Data.MallID
                         && e.VirtualCar.Plate == request.Data.PlateNo
                         && e.NoCarStatus == NoCarStatus.ComeOut
                         && e.NoCarOutStatus == NoCarOutStatus.In
                         && e.CreateTime > DateTime.Now.AddMinutes(-5)), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));
            if (lastOut == null)
            {
                return new MQNoResultResponse { Code = 0, Message = "无待出场的无牌车" };
            }
            // 出场
            var param = Newtonsoft.Json.JsonConvert.SerializeObject(new ScanEnterModel
            {
                EnterCode = lastOut.DeviceId,
                OpenId = lastOut.OpenID,
                ParkId = lastOut.ParkCode
            });
            var notifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = lastOut.MallID == 10069 ? 9999 : lastOut.MallID,
                Method = "UnlicensedCarScanEnter",
                Args = new List<string> { param }
            })).ConfigureAwait(false);
            if (notifyRes.Code == 1)// 出场成功
            {
                lastOut.NoCarOutStatus = NoCarOutStatus.Out;
                await noPlateNoRecordRepo.UpdateOneAsync(lastOut.ID, lastOut);
                return new MQNoResultResponse { Code = 1 };
            }
            return new MQNoResultResponse { Code = 0, Message = "出场失败:" + notifyRes.Message };
        }

        /// <summary>
        /// 西溪银泰城支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> PARK11117PayParkFeeNotity(MQPayParkFeeRequest request)
        {
            // 查询待出场的无牌车
            var lastIn = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.Data.MallID
                         && e.VirtualCar.Plate == request.Data.PlateNo
                         && e.NoCarStatus == NoCarStatus.ComeIn
                         && e.NoCarOutStatus == NoCarOutStatus.In), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));
            var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.Data.MallID
                         && e.VirtualCar.Plate == request.Data.PlateNo
                         && e.NoCarStatus == NoCarStatus.ComeOut
                         && e.NoCarOutStatus == NoCarOutStatus.In), sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime));
            if (lastIn == null || lastOut == null)
            {
                return new MQNoResultResponse { Code = 0, Message = "无待出场的无牌车" };
            }
            var notifyRes = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = request.Data.MallID,
                Method = "ExitEmptyPlate",
                Args = new List<string> { lastIn.ParkCode, request.Data.OrderTradeNo, request.Data.PlateNo, lastOut.DeviceId }
            });
            if (notifyRes.Code == 1)
            {
                if (notifyRes.Data.IsSuccess)
                {
                    lastIn.NoCarOutStatus = NoCarOutStatus.Out;
                    await noPlateNoRecordRepo.UpdateOneAsync(e => e.ID == lastIn.ID, lastIn);
                    lastOut.NoCarOutStatus = NoCarOutStatus.Out;
                    await noPlateNoRecordRepo.UpdateOneAsync(e => e.ID == lastOut.ID, lastOut);
                    return new MQNoResultResponse { Code = 1 };
                }
            }
            return new MQNoResultResponse { Code = 0, Message = "出场失败:" + notifyRes.Data.Response.GetJsonString("resMsg") };
        }

        /// <summary>
        /// 海康出场回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> HKPayParkFeeNotity(MQPayParkFeeMsgModel request)
        {
            if(string.IsNullOrEmpty(request.PlateNo))
            {
                request.PlateNo = request.Barcode;
            }
            // 查询待出场的无牌车
            var lastOut = await noPlateNoRecordRepo.GetAsync(NoPlateNoRecordRepo.Filter.Where(e => e.MallID == request.MallID
                         && e.VirtualCar.Plate == request.PlateNo
                         && e.NoCarStatus == NoCarStatus.ComeOut
                         && e.NoCarOutStatus == NoCarOutStatus.In), 
                         sort: NoPlateNoRecordRepo.Sort.Descending(e => e.CreateTime),readPreference:ReadPreference.Primary);
            if (lastOut == null || lastOut.VirtualCar == null)
            {
                return new MQNoResultResponse { Code = 0, Message = "无待出场的无牌车" };
            }
            var notifyRes = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "ExitEmptyPlate",
                Args = new List<string> { lastOut.ParkCode, request.PlateNo, lastOut.VirtualCar.RefID, lastOut.DeviceId }
            });
            if (notifyRes.Code == 1)
            {
                    lastOut.NoCarOutStatus = NoCarOutStatus.Out;
                    await noPlateNoRecordRepo.UpdateOneAsync(e => e.ID == lastOut.ID, lastOut);
                    return new MQNoResultResponse { Code = 1 };
            }
            return new MQNoResultResponse { Code = 0, Message = "出场失败:" + notifyRes.Message ?? notifyRes.Data.GetJsonString("msg") };
        }
    }
}
