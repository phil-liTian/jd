using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Activity;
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
    /// 活动接口
    /// </summary>
    [Route("Event/Activity/v1")]
    public class ActivityController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 活动优惠服务
        /// </summary>
        private static PromotionService promService = new PromotionService();

        #endregion

        /// <summary>
        /// 获取活动分类列表  一天100次
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCategoryList")]
        public async Task<APIResponse<List<ActivityCategoryModel>>> GetCategoryList([FromBody]GetActivityCategoryListParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<List<ActivityCategoryModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<ActivityCategoryModel>>(ClientCode.BasicInfoIsNull);

            var result = await promService.GetActivityCategoryList(basicInfo.MallID, param.ParentID);
            return result;
        }

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<List<ActivityModel>>> GetList([FromBody]GetActivityListParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<List<ActivityModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<ActivityModel>>(ClientCode.BasicInfoIsNull);

            var result = await promService.GetActivityList(basicInfo.MallID, param.ActivityCategoryID, param.ActivitySubCategoryID, param.SortField, param.PageIndex, param.PageSize, param.State);
            return result;
        }

        /// <summary>
        /// 获取活动详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<ActivityDetailModel>> GetDetail([FromBody]GetActivityParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<ActivityDetailModel>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<ActivityDetailModel>(ClientCode.BasicInfoIsNull);

            var result = await promService.GetActivity(param.ActivityID, basicInfo.MallID);
            if (result.Code == (int)ClientCode.Success)
                result.Data.PageUrl = $"{Core.WebConfig.SiteDomain_WebSite}a/home/{basicInfo.MallID}/activity/detail?id={param.ActivityID}";
            return result;
        }
    }
}
