using Mc.Mall.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;
using Mc.OpenPlatform.ClientApp.Service.Park;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Park.Controllers.V1
{
    /// <summary>
    /// 吾悦车场BI接
    /// </summary>
    [Route("Customization/Park/v1")]
    public class ParkBIController : BaseController
    {
        static ParkBIService parkBIService = new ParkBIService();

        /// <summary>
        /// 推送车场空车位、当日车流量 单日16万
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Traffic")]
        public async Task<APIResponse> Traffic([FromBody]TrafficParam param)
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
                result.Message = "参数异常：车场编号为空";
                return result;
            }

            result = await parkBIService.Traffic(basicInfo.MallID, param);

            return result;
        }

        /// <summary>
        /// 历史车辆进出场明细 一天2万次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("EntryAndExit")]
        public async Task<APIResponse> EntryAndExit([FromBody]EntryAndExitParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }


            if (string.IsNullOrEmpty(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号为空";
                return result;
            }

            result = await parkBIService.EntryAndExit(basicInfo.MallID, param);

            return result;
        }


        /// <summary>
        /// 识别车牌修改 一天1万次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CarNoCorrect")]
        public async Task<APIResponse> CarNoCorrect([FromBody]CarNoCorrectParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }


            if (string.IsNullOrEmpty(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号为空";
                return result;
            }

            return await parkBIService.CarNoCorrect(basicInfo.MallID, param);
        }

        /// <summary>
        /// 车辆异常放行记录一天1000次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AbnormalRelease")]
        public async Task<APIResponse> AbnormalRelease([FromBody]AbnormalReleaseParam param)
        {
            var result = new APIResponse();
            var basicInfo = GetBasicInfo();

            if (param == null)
            {
                result.Code = ClientCode.ParamsError.GetValue();
                result.Message = ClientCode.ParamsError.GetDesc();
                return result;
            }


            if (string.IsNullOrEmpty(param.ParkCode))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "参数异常：车场编号为空";
                return result;
            }

            return await parkBIService.AbnormalRelease(basicInfo.MallID, param);
        }

        /// <summary>
        /// 获取车位信息一天2万次
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetTraffic")]
        public async Task<APIResponse<TrafficModel>> GetTraffic()
        {
            var basicInfo = GetBasicInfo();
            return await parkBIService.GetTraffic(basicInfo.MallID);
        }
    }
}
