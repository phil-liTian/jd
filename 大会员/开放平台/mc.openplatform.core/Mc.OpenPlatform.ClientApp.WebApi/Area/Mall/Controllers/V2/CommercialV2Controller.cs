using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Param;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service.Mall;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Mall.Controllers.V2
{
    /// <summary>
    /// 商场-业态V2
    /// </summary>
    [Route("Mall/Commercial/v2")]
    public class CommercialV2Controller : BaseController
    {
        /// <summary>
        /// 业态服务
        /// </summary>
        private static CommercialServiceV2 commercialServiceV2 = new CommercialServiceV2();


        /// <summary>
        /// 获取业态列表 单日2000
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<List<MallCategoryV2Model>>> GetList([FromBody]GetMallCateListV2Param param)
        {
            var result = new APIResponse<List<MallCategoryV2Model>>();

            if (param == null || param.Level == null)
                return ResponseBuilder.Create<List<MallCategoryV2Model>>(ClientCode.ParamsError);
            var BasicInfo = GetBasicInfo();

            if (BasicInfo == null)
            {
                return ResponseBuilder.Create<List<MallCategoryV2Model>>(ClientCode.BasicInfoIsNull);
            }

            result = await commercialServiceV2.GetMallCategoryListV2(param,BasicInfo.MallID);

            return result;
        }


    }
}
