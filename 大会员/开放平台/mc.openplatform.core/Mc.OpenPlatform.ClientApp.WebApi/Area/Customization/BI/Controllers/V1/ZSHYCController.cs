using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param;
using Mc.OpenPlatform.ClientApp.Service.BI;
using Mc.OpenPlatform.ClientApp.Service.Customization;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.BI.Model;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.BI.Controllers.V1
{
    [Route("Customization/BI/v1/ZSHYC")]
    public class ZSHYCController : BaseController
    {
        /// <summary>
        /// BI数据服务
        /// </summary>
        private static BIEventService biEventService = new BIEventService();
        private Lazy<CustomService> customService = new Lazy<CustomService>();

        /// <summary>
        ///每天900
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Event/Data/Import")]
        public async Task<APIResponse> DataImport([FromBody] EventDataImportParam param)
        {
            var result = new APIResponse();

            if (param == null || param.EventType <= 0 || string.IsNullOrEmpty(param.EventData))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "参数异常，请正确传入参数EventType和EventData");
            }
            if (Encoding.Default.GetByteCount(param.EventData) > 100 * 1000)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "参数异常，EventData超出最大100k字节限制");
            }
            if (param.EventType != 103001)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "参数异常，此接口只接收视频客流数据");
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

            //格式化
            List<ZSHYCEventDataImportModel> request = JsonConvert.DeserializeObject<List<ZSHYCEventDataImportModel>>(System.Web.HttpUtility.UrlDecode(param.EventData, System.Text.Encoding.UTF8));
            var convertList = await customService.Value.GetPassengerFlowBIDic(basicInfo.MallID);
            foreach (var requestModel in request)
            {
                if (requestModel == null || string.IsNullOrWhiteSpace(requestModel.mall_area))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError, "参数异常，EventData格式不正确");
                }
                if (convertList.Count == 0)
                {
                    return ResponseBuilder.Create(ClientCode.ConfigIsError, "接口配置错误");
                }
                foreach (var item in convertList)
                {
                    if (item.Name == requestModel.mall_area)
                    {
                        requestModel.position_type = item.Value;
                        break;
                    }
                }
                //else
                //{
                //    //return ResponseBuilder.Create(ClientCode.ConfigIsError, $"未配置此区域[{requestModel.mall_area}]信息");
                //}

            }

            var biJson = JsonConvert.SerializeObject(request, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });

            var res = await biEventService.DataImport(basicInfo.MallID, param.EventType, System.Web.HttpUtility.UrlEncode(biJson, System.Text.Encoding.UTF8), basicInfo.AppID);
            if (res.Code == 1)
            {
                result = ResponseBuilder.Create(ClientCode.Success);
            }
            else
            {
                result.Code = res.Code;
                result.Message = res.Message;
            }

            return result;
        }
    }
}
