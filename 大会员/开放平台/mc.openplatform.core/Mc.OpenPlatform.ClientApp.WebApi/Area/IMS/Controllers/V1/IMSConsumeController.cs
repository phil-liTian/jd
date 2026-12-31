using Mc.IMS.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.IMS.Param;
using Mc.OpenPlatform.ClientApp.Service.Dev;
using Mc.OpenPlatform.ClientApp.Service.IMS;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.IMS.Controllers.V1
{
    /// <summary>
    /// IMS数据
    /// </summary>
    [Route("IMS/Consume/v1")]
    public class IMSConsumeController : BaseController
    {
        /// <summary>
        /// IMSConsumeService
        /// </summary>
        private static IMSConsumeService iMSConsumeService = new IMSConsumeService();

        /// <summary>
        /// 满赠追溯 1年没访问量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ConsumeRecordList")]
        public async Task<APIResponse<GetConsumeRecordsResponse>> GetConsumeRecordList([FromBody] GetConsumeRecordListParam param)
        {
            if (param == null || param.TradeID == "" || !param.EventBeginTime.HasValue|| !param.EventEndTime.HasValue || (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.MallCardNo)))
            {
                return ResponseBuilder.Create<GetConsumeRecordsResponse>(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var basicInfo = GetBasicInfo();
			if (basicInfo == null)
			{
				return ResponseBuilder.Create<GetConsumeRecordsResponse>(ClientCode.BasicInfoIsNull);
			}
			return await iMSConsumeService.GetConsumeRecords(basicInfo.MallID, param);

        }
    }


}
