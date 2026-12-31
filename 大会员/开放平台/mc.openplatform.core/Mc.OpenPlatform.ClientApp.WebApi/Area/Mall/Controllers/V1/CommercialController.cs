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

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Mall.Controllers.V1
{
    /// <summary>
    /// 商场-业态
    /// </summary>
    [Route("Mall/Commercial/v1")]
    public class CommercialController : BaseController
    {
        /// <summary>
        /// 业态服务
        /// </summary>
        private static CommercialService commercialService = new CommercialService();


        /// <summary>
        /// 获取业态列表 单日800
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<IEnumerable<CommercialModel>>> GetList()
        {
            var result = new APIResponse<IEnumerable<CommercialModel>>();
            var BasicInfo = GetBasicInfo();

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<IEnumerable<CommercialModel>>(ClientCode.ParamsError);
            }

            result = await commercialService.GetListAsync(BasicInfo.MallID);

            return result;
        }


        /// <summary>
        /// 更新商场业态（同步）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Update")]
        public async Task<APIResponse> Update([FromBody]UpdateCommercialListParam param)
        {
            var result = new APIResponse();

            if (param == null || param.CommercialList==null || !param.CommercialList.Any())
                return ResponseBuilder.Create(ClientCode.ParamsError);

            var BasicInfo = GetBasicInfo();
            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }

            result = await commercialService.UpdateAsync(BasicInfo.MallID,param);

            return result;
        }

        /// <summary>
        /// 新增业态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Add")]
        public async Task<APIResponse<MallCategoryV2Model>> Add([FromBody]InsertMallCateParam param)
        {
            var result = new APIResponse<MallCategoryV2Model>();

            if (param == null || string.IsNullOrEmpty(param.Name))
                return ResponseBuilder.Create<MallCategoryV2Model>(ClientCode.ParamsError);
            var BasicInfo = GetBasicInfo();

            if (BasicInfo == null)
            {
                return ResponseBuilder.Create<MallCategoryV2Model>(ClientCode.BasicInfoIsNull);
            }

            result = await commercialService.InsertMallCategory(param, BasicInfo.MallID);

            return result;
        }

        /// <summary>
        /// 更新业态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateOne")]
        public async Task<APIResponse<MallCategoryV2Model>> UpdateOne([FromBody]UpdateMallCateParam param)
        {
            var result = new APIResponse<MallCategoryV2Model>();

            if (param == null || string.IsNullOrEmpty(param.Name))
                return ResponseBuilder.Create<MallCategoryV2Model>(ClientCode.ParamsError);
            var BasicInfo = GetBasicInfo();

            if (BasicInfo == null)
            {
                return ResponseBuilder.Create<MallCategoryV2Model>(ClientCode.BasicInfoIsNull);
            }

            result = await commercialService.UpdateMallCategory(param, BasicInfo.MallID);

            return result;
        }

    }
}
