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
using Mc.DataAccess.Model.MallTags;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.BI.Controllers.V1
{
    /// <summary>
    /// 
    /// </summary>
    [Route("BI/User/v1")]
    public class BIUserController:BaseController
    {
        #region 初始化
        private BIUserService biuserService = new BIUserService();
        #endregion

        #region 根据手机号或者会员卡号获取用户的标签

        /// <summary>
        /// 用户标签查询 单日600
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/TagList/")]
        public async Task<APIResponse<List<UserTagModel>>> TagList([FromBody]UserTagsParam param)
        {
            #region 参数判断
            if (param == null)
                return ResponseBuilder.Create<List<UserTagModel>>(Code.ClientCode.ParamsError);
            if (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.MallCardNo) && string.IsNullOrWhiteSpace(param.OpenUserID))
                return ResponseBuilder.Create<List<UserTagModel>>(Code.ClientCode.ParamsError);
            #endregion

            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<UserTagModel>>(Code.ClientCode.BasicInfoIsNull);
            #endregion

            #region 调用service
            return await biuserService.GetUserTags(param: param, mallID: basicInfo.MallID);
            #endregion
        }
        #endregion


        #region 给批量用户打标签

        /// <summary>
        /// 给用户打标签(批量)
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Import/TagList/")]
        public async Task<APIResponse> ImportTagsBatch([FromBody]TagListParam param)
        {
            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(Code.ClientCode.BasicInfoIsNull);
            #endregion

            #region 调用service
            return await biuserService.ImportTagsBatchAsync(param: param, mallID: basicInfo.MallID);
            #endregion
        }
        #endregion

        #region 删除用户标签

        /// <summary>
        /// 删除用户标签(批量)
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Delete/TagList/")]
        public async Task<APIResponse> DeleteTagsBatch([FromBody]TagListParam param)
        {
            #region 获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create(Code.ClientCode.BasicInfoIsNull);
            #endregion

            #region 调用service
            return await biuserService.DeleteTagsBatchAsync(param: param, mallID: basicInfo.MallID);
            #endregion
        }
        #endregion



    }


}
