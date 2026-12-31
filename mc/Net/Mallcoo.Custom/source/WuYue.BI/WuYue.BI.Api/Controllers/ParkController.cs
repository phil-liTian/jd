using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.BI.ContractModel;
using WuYue.BI.Service;

namespace WuYue.BI.Api.Controllers
{
    /// <summary>
    /// 停车场
    /// </summary>
    public class ParkController : ApiController
    {
        /// <summary>
        /// 车场空车位、当日车流量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> Traffic(TrafficStatisticsRequest request)
        {
            return await ParkingService.Traffic(request);
        }

        /// <summary>
        /// 进出场纪录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> EntryAndExit(EntryAndExitRequest request)
        {
            return await ParkingService.EntryAndExit(request);
        }

        /// <summary>
        /// 车牌修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CarNoCorrect(CarNoCorrectRequest request)
        {
            return await ParkingService.CarNoCorrect(request);
        }

        /// <summary>
        /// 异常放行
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AbnormalRelease(AbnormalReleaseRequest request)
        {
            return await ParkingService.AbnormalRelease(request);
        }

        [HttpPost]
        public async Task<GetTrafficResponse> GetTraffic(GetTrafficRequest request)
        {
            return await ParkingService.GetTraffic(request);
        }

        /// <summary>
        /// 停车场日数据清零服务接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel> ClearParkInfoTask(RequestModel request)
        {
            await ParkingService.ClearParkInfoTask();
            return new ContractModel.ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 刷新进出场明细数据
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> ReflushEntryAndExit()
        {
            await ParkingService.ReflushEntryAndExit();
            return new ContractModel.ResponseModel() { Code = 1 };
        }
    }
}
