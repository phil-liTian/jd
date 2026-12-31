using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Promotion;
using Mc.OpenPlatform.ClientApp.Service.Promotion;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Event.Controllers.V1
{
    /// <summary>
    /// 优惠接口
    /// </summary>
    [Route("Event/Promotion/v1")]
    public class PromotionController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 活动优惠服务
        /// </summary>
        private static PromotionService promService = new PromotionService();

        #endregion

        /// <summary>
        /// 获取优惠分类列表  一天600次
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCategoryList")]
        public async Task<APIResponse<List<PromotionCategoryModel>>> GetCategoryList([FromBody]GetPromotionCategoryListParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<List<PromotionCategoryModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<PromotionCategoryModel>>(ClientCode.BasicInfoIsNull);

            var result = await promService.GetPromotionCategoryList(basicInfo.MallID, param.ParentID);
            return result;
        }

        /// <summary>
        /// 获取优惠列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<List<PromotionModel>>> GetList([FromBody]GetPromotionListParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<List<PromotionModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<PromotionModel>>(ClientCode.BasicInfoIsNull);

            var result = await promService.GetPromotionList(basicInfo.MallID, param.PromotionCategoryID, param.PromotionSubCategoryID, param.SortField, param.PageIndex, param.PageSize, param.State);
            return result;
        }

        /// <summary>
        /// 获取优惠详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<PromotionDetailModel>> GetDetail([FromBody]GetPromotionParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<PromotionDetailModel>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<PromotionDetailModel>(ClientCode.BasicInfoIsNull);

            var result = await promService.GetPromotion(param.PromotionID, basicInfo.MallID);
            if (result.Code == (int)ClientCode.Success)
                result.Data.PageUrl = $"{Core.WebConfig.SiteDomain_WebSite}a/home/{basicInfo.MallID}/promotion/detail?id={param.PromotionID}";
            return result;
        }
    }
}
