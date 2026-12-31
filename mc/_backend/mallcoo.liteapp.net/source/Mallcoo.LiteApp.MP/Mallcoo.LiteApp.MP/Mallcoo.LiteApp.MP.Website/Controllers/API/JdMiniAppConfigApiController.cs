using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.MiniApp.jd;
using Mallcoo.LiteApp.MP.Controllers;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.MP.Website.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Website.Controllers.API
{
    public class JdMiniAppConfigApiController : BasicApiController
    {
        private static JdMiniAppConfigService jdMiniAppConfigService = new JdMiniAppConfigService();

        /// <summary>
        /// 添加或修改配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UpdateJdMiniAppConfigResponse> AddOrUpdateJdMiniAppConfig(UpdateJdMiniAppConfigRequest request)
        {
            UpdateJdMiniAppConfigResponse response = new UpdateJdMiniAppConfigResponse();
            JdMiniAppConfig config = new JdMiniAppConfig()
            {
                AppID = request.AppID,
                AppSecrect = request.AppSecrect,
                CreateTime = DateTime.Now,
                Creator = Identity.CMSUser.Name,
                CreatorID = Identity.CMSUser.ID,
                ID = request.ID,
                MallID = request.MallID,
                Status = Enum.Status.Normal,
                UpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID
            };
            await jdMiniAppConfigService.AddOrUpdateJdMiniAppConfig(config);
            response.Code = 1;
            return response;
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetJdMiniAppConfigResponse> GetJdMiniAppConfig(GetJdMiniAppConfigRequest request)
        {
            GetJdMiniAppConfigResponse response = new GetJdMiniAppConfigResponse();

            var config = await jdMiniAppConfigService.GetJdMiniAppConfig(request.ID);
            response.Data = Mc.Util.ModelConverter.ConvertObject<JdMiniAppConfig, JdMiniAppConfigModel>(config);

            return response;
        }

        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetJdMiniAppConfigListResponse> GetJdMiniAppConfigList(GetJdMiniAppConfigListRequest request)
        {
            GetJdMiniAppConfigListResponse response = new GetJdMiniAppConfigListResponse();

            var configTuple = await jdMiniAppConfigService.GetJdMiniAppConfigList(request.MallID, request.KeyWord, request.PageIndex, request.PageSize);
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<JdMiniAppConfig>, List<JdMiniAppConfigModel>>(configTuple.Item1);
            response.Count = configTuple.Item2;

            return response;
        }

        /// <summary>
        /// 删除微信小程序配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteWxMiniConfig(RemoveJdMiniAppConfigRequest request)
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            await jdMiniAppConfigService.DeleteOne(request.ID);
            return result;

        }

        //[HttpPost]
        //public async Task<ResponseModel<string>> GetAppSecrectIsValidate(GetAppSecrectIsValidateRequest request)
        //{
        //    ResponseModel<string> response = new ResponseModel<string>();
        //    try
        //    {
        //        var isValidate = await jdMiniAppConfigService.GetAppSecrectIsValidate(request.AppId, request.AppSecrect);
        //        response.Data = isValidate.GetDesc();
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Message = ex.Message;
        //        response.Code = -1;
        //        response.Data = "";
        //    }
        //    return response;
        //}

        ///// <summary>
        ///// 修改是否开启获取accesstoken
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<ResponseModel<bool>> UpdateIsCanGetToken(UpdateIsCanGetTokenRequest request)
        //{
        //    var result = new ResponseModel<bool>()
        //    {
        //        Code = 1
        //    };
        //    try
        //    {
        //        await jdMiniAppConfigService.UpdateIsCanGetToken(request.Id);
        //        result.Data = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = -1;
        //        result.Message = ex.Message;
        //    }
        //    return result;
        //}

    }
}
