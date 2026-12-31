using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Mallcoo.OPService.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mallcoo.LiteApp.Code;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class WxMiniAppConfigApiController : BasicApiController
    {
        private static WxMiniAppConfigService wxMiniAppConfigService = new WxMiniAppConfigService();

        /// <summary>
        /// 添加或修改配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UpdateWxMiniAppConfigResponse> AddOrUpdateWxMiniAppConfig(UpdateWxMiniAppConfigRequest request)
        {
            UpdateWxMiniAppConfigResponse response = new UpdateWxMiniAppConfigResponse();
            WxMiniAppConfig config = new WxMiniAppConfig()
            {
                AppID = request.AppID,
                AppSecrect = request.AppSecrect,
                IsOpenGetToken = request.IsOpenGetToken,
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
            await wxMiniAppConfigService.AddOrUpdateWxMiniAppConfig(config);
            response.Code = 1;
            return response;
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetWxMiniAppConfigResponse> GetWxMiniAppConfig(GetWxMiniAppConfigRequest request)
        {
            GetWxMiniAppConfigResponse response = new GetWxMiniAppConfigResponse();

            var config = await wxMiniAppConfigService.GetWxMiniAppConfig(request.ID);
            response.Data = Mc.Util.ModelConverter.ConvertObject<WxMiniAppConfig, WxMiniAppConfigModel>(config);

            return response;
        }

        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetWxMiniAppConfigListResponse> GetWxMiniAppConfigList(GetWxMiniAppConfigListRequest request)
        {
            GetWxMiniAppConfigListResponse response = new GetWxMiniAppConfigListResponse();

            var configTuple = await wxMiniAppConfigService.GetWxMiniAppConfigList(request.MallID, request.KeyWord, request.PageIndex, request.PageSize);
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<WxMiniAppConfig>, List<WxMiniAppConfigModel>>(configTuple.Item1);
            response.Count = configTuple.Item2;

            return response;
        }

        /// <summary>
        /// 删除微信小程序配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteWxMiniConfig(RemoveWxMiniConfigRequest request)
        {
            ResponseModel result = new ResponseModel() { Code = 1 };
            await wxMiniAppConfigService.DeleteOne(request.ID);
            return result;

        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetAppSecrectIsValidate(GetAppSecrectIsValidateRequest request)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            try
            {
                var isValidate = await wxMiniAppConfigService.GetAppSecrectIsValidate(request.AppId, request.AppSecrect);
                response.Data = isValidate.GetDesc();
            }
            catch(Exception ex)
            {
                response.Message = ex.Message;
                response.Code = -1;
                response.Data = "";
            }
            return response;
        }

        /// <summary>
        /// 修改是否开启获取accesstoken
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> UpdateIsCanGetToken(UpdateIsCanGetTokenRequest request)
        {
            var result = new ResponseModel<bool>()
            {
                Code = 1
            };
            try
            {
                await wxMiniAppConfigService.UpdateIsCanGetToken(request.Id);
                result.Data = true;
            }
            catch(Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

    }
}
