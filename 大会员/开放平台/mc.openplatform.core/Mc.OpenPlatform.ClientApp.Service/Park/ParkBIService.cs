using EmitMapper;
using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;
using WuYue.BI.Client.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Model;


namespace Mc.OpenPlatform.ClientApp.Service.Park
{
    /// <summary>
    /// 吾悦BI
    /// </summary>
    public class ParkBIService
    {
        /// <summary>
        /// 推送车场空车位、当日车流量 一天17万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> Traffic(long mallID, TrafficParam param)
        {
            var res = await WuYue.BI.Client.APIClient.GetInstance.TrafficAsync(new TrafficStatisticsRequest
            {
                MallID = mallID,
                Date = param.SendTime,
                EmptyCount = param.EmptyCount,
                InCount = param.InCount,
                OutCount = param.OutCount,
                ParkCode = param.ParkCode
            });
            if (res.Code != ClientCode.Success.GetValue())
            {
                return new APIResponse
                {
                    Code = ClientCode.Fail.GetValue(),
                    Message = res.Message
                };
            }
            return new APIResponse { Code = ClientCode.Success.GetValue() };
        }

        /// <summary>
        /// 历史车辆进出场明细 一天2万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> EntryAndExit(long mallID, EntryAndExitParam param)
        {
            var res = await WuYue.BI.Client.APIClient.GetInstance.EntryAndExitAsync(new EntryAndExitRequest
            {
                MallID = mallID,
                ParkCode = param.ParkCode,
                EntryAndExits = Mc.Util.ModelConverter.ConvertObject<List<ContractModel.DTO.API.V1.Park.Param.EntryAndExitModel>, List<WuYue.BI.Client.ContractModel.EntryAndExitModel>>(param.EntryAndExits)
            });
            if (res.Code != ClientCode.Success.GetValue())
            {
                return new APIResponse
                {
                    Code = ClientCode.Fail.GetValue(),
                    Message = res.Message
                };
            }
            return new APIResponse { Code = ClientCode.Success.GetValue() };
        }

        /// <summary>
        /// 车牌修改 一天1万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> CarNoCorrect(long mallID, CarNoCorrectParam param)
        {
            var res = await WuYue.BI.Client.APIClient.GetInstance.CarNoCorrectAsync(new CarNoCorrectRequest
            {
                MallID = mallID,
                ParkCode = param.ParkCode,
                CarNoCorrects = Mc.Util.ModelConverter.ConvertObject<List<ContractModel.DTO.API.V1.Park.Param.CarNoCorrectModel>, List<WuYue.BI.Client.ContractModel.CarNoCorrectModel>>(param.CarNoCorrects)
            });
            if (res.Code != ClientCode.Success.GetValue())
            {
                return new APIResponse
                {
                    Code = ClientCode.Fail.GetValue(),
                    Message = res.Message
                };
            }
            return new APIResponse { Code = ClientCode.Success.GetValue() };
        }

        /// <summary>
        ///  一天1000次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> AbnormalRelease(long mallID, AbnormalReleaseParam param)
        {
            var res = await WuYue.BI.Client.APIClient.GetInstance.AbnormalReleaseAsync(new AbnormalReleaseRequest
            {
                MallID = mallID,
                ParkCode = param.ParkCode,
                AbnormalReleases = Mc.Util.ModelConverter.ConvertObject<List<ContractModel.DTO.API.V1.Park.Param.AbnormalReleaseModel>, List<WuYue.BI.Client.ContractModel.AbnormalReleaseModel>>(param.AbnormalReleases)
            });
            if (res.Code != ClientCode.Success.GetValue())
            {
                return new APIResponse
                {
                    Code = ClientCode.Fail.GetValue(),
                    Message = res.Message
                };
            }
            return new APIResponse { Code = ClientCode.Success.GetValue() };
        }

        /// <summary>
        ///  一天2万次
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<APIResponse<TrafficModel>> GetTraffic(long mallID)
        {
            var res = await WuYue.BI.Client.APIClient.GetInstance.GetTraffic(new GetTrafficRequest()
            {
                MallID = mallID
            });
            if (res.Code != ClientCode.Success.GetValue())
            {
                return new APIResponse<TrafficModel> { Code = res.Code, Message = res.Message };
            }
            if (res.Data == null)
            {
                return new APIResponse<TrafficModel> { Code = 0, Message = "无数据" };
            }
            return new APIResponse<TrafficModel>
            {
                Data = new TrafficModel()
                {
                    Supplier = res.Data.Supplier,
                    EmptyCount = res.Data.EmptyCount,
                    TotalCount = res.Data.TotalCount,
                    InCount = res.Data.InCount,
                    OutCount = res.Data.OutCount,
                }
            };
        }
    }
}
