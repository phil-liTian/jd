using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.Service.User;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.ClientApp.Service.BI;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param;
using Mc.DataAccess.Model.UserTags;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.BI.Controllers.V1
{
    [Route("BI/Project/v1")]
    public class BIProjectController:BaseController
    {
        #region 初始化
        private BIProjectService biProjectService = new BIProjectService();
        #endregion

        #region 项目标签列表查询

        /// <summary>
        /// 项目标签列表查询() 一年3次
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/MallTags/")]
        public async Task<APIResponse<List<MallTagModel>>> GetMallTags([FromBody]MallTagsParam param)
        {
            #region 参数判断
            if (param == null)
                return ResponseBuilder.Create<List<MallTagModel>>(Code.ClientCode.ParamsError);
            #endregion

            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<MallTagModel>>(Code.ClientCode.BasicInfoIsNull);
            #endregion
            #region 调用service
            return await biProjectService.GetMallTags(param, basicInfo.MallID);
            #endregion
        }
        #endregion

        #region 项目标签人数查询

        /// <summary>
        /// 项目标签人数查询
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/Segment/")]
        public async Task<APIResponse<SegmentModel>> GetSegment([FromBody]SegmentParam param)
        {
            #region 参数判断
            if (param == null)
                return ResponseBuilder.Create<SegmentModel>(Code.ClientCode.ParamsError);
            #endregion

            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<SegmentModel>(Code.ClientCode.BasicInfoIsNull);
            #endregion
            #region 调用service
            return await biProjectService.GetSegment(param);
            #endregion
        }
        #endregion

    }
}
