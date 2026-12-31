using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param;
using Mc.OpenPlatform.ClientApp.Service.BI;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.BI.Controllers.V1
{
    /// <summary>
    /// BI数据
    /// </summary>
    [Route("BI/Event/v1")]
    public class BIEventController:BaseController
    {
        #region 初始化

        /// <summary>
        /// BI数据服务
        /// </summary>
        private static BIEventService biEventService = new BIEventService();

        #endregion


        [HttpPost]
        [Route("Data/Import")]
        public async Task<APIResponse<ImportDataModel>> DataImport([FromBody]EventDataImportParam param)
        {
            var result = new APIResponse<ImportDataModel>();

            if (param == null || param.EventType <= 0 || string.IsNullOrEmpty(param.EventData))
            {
                return ResponseBuilder.Create<ImportDataModel>(ClientCode.ParamsError, "参数异常，请正确传入参数EventType和EventData");
            }
            if (Encoding.Default.GetByteCount(param.EventData)>100*1000)
            {
                return ResponseBuilder.Create<ImportDataModel>(ClientCode.ParamsError, "参数异常，EventData超出最大100k字节限制");
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ImportDataModel>(ClientCode.BasicInfoIsNull);

            result = await biEventService.DataImport(basicInfo.MallID,param.EventType,param.EventData, basicInfo.AppID);

            return result;
        }

        [HttpPost]
        [Route("Local/Data/Import")]
        public async Task<APIResponse<ImportDataModel>> LocalDataImport([FromBody] LocalEventDataImportParam param)
        {
            if (param == null || param.EventType <= 0 || string.IsNullOrEmpty(param.EventData))
            {
                return ResponseBuilder.Create<ImportDataModel>(ClientCode.ParamsError, "参数异常，请正确传入参数EventType和EventData");
            }

            if (Encoding.Default.GetByteCount(param.EventData) > 100 * 1000)
            {
                return ResponseBuilder.Create<ImportDataModel>(ClientCode.ParamsError, "参数异常，EventData超出最大100k字节限制");
            }

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ImportDataModel>(ClientCode.BasicInfoIsNull);

            return await biEventService.DataImport(param.MallID, param.EventType, param.EventData, basicInfo.AppID);
        }


    }


}
