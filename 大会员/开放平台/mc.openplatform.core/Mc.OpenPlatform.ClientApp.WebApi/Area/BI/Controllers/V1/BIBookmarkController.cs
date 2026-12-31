using Mc.DataAccess.Model.Bookmark.BaseModel;
using Mc.DataAccess.Model.Bookmark.ImplRequest;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Param;
using Mc.OpenPlatform.ClientApp.Service.BI;
using Mc.OpenPlatform.ClientApp.Service.Dev;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.BI.Controllers.V1
{
    /// <summary>
    /// BI数据
    /// </summary>
    [Route("BI/BookMark/v1")]
    public class BIBookMarkController : BaseController
    {
        #region 初始化

        /// <summary>
        /// BI数据服务
        /// </summary>
        private static BIBookMarkService biBookMarkService = new BIBookMarkService();

        #endregion


        /// <summary>
        /// 事件分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/EventResult")]
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkEventResult([FromBody]CommonParam param)
        {
            var paramRequest = HttpUtility.UrlDecode(param.Param);
            BookmarkEventResultRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<BookmarkEventResultRequest>(paramRequest);
        
            var result = new APIResponse<BaseBookmarkModel>();

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.BasicInfoIsNull);

            result = await biBookMarkService.GetBookmarkEventResult(request);

            return result;
        }

        /// <summary>
        /// 模板分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/TemplateResult")]
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkTemplateResult([FromBody]CommonParam param)
        {
            var paramRequest = HttpUtility.UrlDecode(param.Param);
            BookmarkTemplateResultRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<BookmarkTemplateResultRequest>(paramRequest);
            var result = new APIResponse<BaseBookmarkModel>();

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.BasicInfoIsNull);

            result = await biBookMarkService.GetBookmarkTemplateResult(request);

            return result;
        }

        /// <summary>
        /// 分布分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ScatterResult")]
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkScatterResult([FromBody]CommonParam param)
        {
            var paramRequest = HttpUtility.UrlDecode(param.Param);
            BookmarkScatterResultRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<BookmarkScatterResultRequest>(paramRequest);
            var result = new APIResponse<BaseBookmarkModel>();

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.BasicInfoIsNull);

            result = await biBookMarkService.GetBookmarkScatterResult(request);

            return result;
        }

        /// <summary>
        /// 留存分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/RetentionResult")]
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkRetentionResult([FromBody]CommonParam param)
        {
            var paramRequest = HttpUtility.UrlDecode(param.Param);
            BookmarkRetentionResultRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<BookmarkRetentionResultRequest>(paramRequest);
            var result = new APIResponse<BaseBookmarkModel>();

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.BasicInfoIsNull);

            result = await biBookMarkService.GetBookmarkRetentionResult(request);

            return result;
        }

        /// <summary>
        /// 漏斗分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/FunnelResult")]
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkFunnelResult([FromBody]CommonParam param)
        {
            var paramRequest = HttpUtility.UrlDecode(param.Param);
            BookmarkFunnelResultRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<BookmarkFunnelResultRequest>(paramRequest);
            var result = new APIResponse<BaseBookmarkModel>();

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.BasicInfoIsNull);

            result = await biBookMarkService.GetBookmarkFunnelResult(request);

            return result;
        }

        /// <summary>
        /// 关联分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/AssociationResult")]
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkAssociationResult([FromBody]CommonParam param)
        {
            var paramRequest = HttpUtility.UrlDecode(param.Param);
            BookmarkAssociationResultRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<BookmarkAssociationResultRequest>(paramRequest);
            var result = new APIResponse<BaseBookmarkModel>();

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.BasicInfoIsNull);

            result = await biBookMarkService.GetBookmarkAssociationResult(request);

            return result;
        }

        /// <summary>
        /// 属性分析
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/AttributeResult")]
        public async Task<APIResponse<BaseBookmarkModel>> GetBookmarkAttributeResult([FromBody]CommonParam param)
        {
            var paramRequest = HttpUtility.UrlDecode(param.Param);
            BookmarkAttributeResultRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<BookmarkAttributeResultRequest>(paramRequest);
            var result = new APIResponse<BaseBookmarkModel>();

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<BaseBookmarkModel>(ClientCode.BasicInfoIsNull);

            result = await biBookMarkService.GetBookmarkAttributeResult(request);

            return result;
        }

    }


}
