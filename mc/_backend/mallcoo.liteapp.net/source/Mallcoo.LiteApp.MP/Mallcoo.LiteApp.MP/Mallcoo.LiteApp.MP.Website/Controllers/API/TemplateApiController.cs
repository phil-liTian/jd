using Mallcoo.LiteApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Mallcoo.LiteApp.MP.Models;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.WechatEnity;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.AlipayEntity.SourceCode;
using System.Configuration;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    public class TemplateApiController : BasicApiController
    {
        private static TemplateService templateService = new TemplateService();

        /// <summary>
        /// 添加或修改模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<UpdateTemplateResponse> AddOrUpdateTemplate(UpdateTemplateRequest request)
        {
            UpdateTemplateResponse response = new UpdateTemplateResponse();
            Template _template = new Template()
            {
                ID = request.ID,
                ConfigID = request.ConfigID,
                CreateTime = DateTime.Now,
                Creator = Identity.CMSUser.Name,
                Desc = request.Desc,
                IsDel = false,
                LastUpdateTime = DateTime.Now,
                OP_TemplateID = request.OP_TemplateID,
                State = Enum.State.Enable,
                Updator = Identity.CMSUser.Name,
                Version = request.Version,
                Introduce = request.Introduce,
                MiniAppType = request.MiniAppType,
                VersionType=request.VersionType,
                IsTrial= request.IsTrial,
            };
            await templateService.AddOrUpdateTemplate(_template);
            response.Code = 0;
            return response;
        }

        /// <summary>
        /// 删除模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<Models.DeleteTemplateResponse> DeleteTemplate(Models.DeleteTemplateRequest request)
        {
            Models.DeleteTemplateResponse response = new Models.DeleteTemplateResponse();

            var config = await templateService.DeleteTemplate(request.ID);
            response.Code = config.IsDel ? 1 : 0;
            return response;
        }

        /// <summary>
        /// 获取模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetTemplateResponse> GetTemplate(GetTemplateRequest request)
        {
            GetTemplateResponse response = new GetTemplateResponse();

            var config = await templateService.GetTemplate(request.ID);
            response.Data = Mc.Util.ModelConverter.ConvertObject<Template, TemplateModel>(config);

            return response;
        }

        /// <summary>
        /// 获取模板列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<Models.GetTemplateListResponse> GetTemplateList(Models.GetTemplateListRequest request)
        {
            Models.GetTemplateListResponse response = new Models.GetTemplateListResponse();
            var configTuple = await templateService.GetTemplateList(request.PageIndex, request.Version, request.PageSize, request.Desc, request.IsStanded, request.IsStabiity, request.MiniAppType);
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<Template>, List<TemplateModel>>(configTuple.Item1);

            foreach (var item in response.Data)
            {
                if (item.VersionType== VersionType.Standard)
                {
                    item.IsStanded = true;
                }
                if (item.IsStabiity.HasValue && item.IsStabiity.Value == true)
                {
                    item.IsStabilityText = "稳定版";
                }
                else
                {
                    item.IsStabilityText = "非稳定版";
                }
            }
            response.Count = configTuple.Item2;
            return response;
        }

        /// <summary>
        /// 获取草稿列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<GetDraftListResponse> GetDraftList(GetDraftListRequest request)
        {
            GetDraftListResponse response = new GetDraftListResponse();
            //这边预留异常 todo
            var draftList = await templateService.GetDraftList(await GetOpenToken());
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<TemplateManager>, List<DraftModel>>(draftList);
            foreach (var dataItem in response.Data)
            {
                dataItem.CreateTime = Util.UnixtimeStampToDateTime(dataItem.create_time.ToString());
            }
            return response;
        }

        /// <summary>
        /// 获取草稿列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<AliDraftModel>>> GetAliDraftList(GetDraftListRequest request)
        {
            var response = new ResponseModel<List<AliDraftModel>>();
            var result = await templateService.GetAliDraftList(await GetAlipayMiniToken(AspNetCore.ConfigurationManager.AppSettings["AliTemplateMiniAppId"]));
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<AppVersionInfo>, List<AliDraftModel>>(result);
            return response;
        }

        /// <summary>
        /// 将草稿箱的草稿选为小程序代码模版
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<AddDraftTemplateModel>> AddDraftToTemplate(AddDraftTemplateRequest request)
        {
            ResponseModel<AddDraftTemplateModel> result = new ResponseModel<AddDraftTemplateModel>()
            {
                Code = 1
            };
            await templateService.AddDraftToTemplate(await GetOpenToken(), request.DraftId);
            return result;
        }

        /// <summary>
        /// 获取开放平台模板列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<OpTemplateModel>>> GetOpTemplateList(OpTemplateRequest request)
        {
            ResponseModel<List<OpTemplateModel>> result = new ResponseModel<List<OpTemplateModel>>()
            {
                Code = 1,
                Data = new List<OpTemplateModel>()
            };
            try
            {
                var templateList = await templateService.GetOPTemplateList(await GetOpenToken());
                result.Data = Mc.Util.ModelConverter.ConvertObject<List<TemplateList>, List<OpTemplateModel>>(templateList);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message + " " + ex.StackTrace;
            }
            return result;
        }

        /// <summary>
        /// 获取支付宝开放平台模板列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<List<AppVersionInfoTemplateModel>>> GetAliOpTemplateList(OpTemplateRequest request)
        {
            ResponseModel<List<AppVersionInfoTemplateModel>> result = new ResponseModel<List<AppVersionInfoTemplateModel>>()
            {
                Code = 1,
                Data = new List<AppVersionInfoTemplateModel>()
            };
            try
            {
                var templateList = await templateService.GetAliOPTemplateList(await GetAlipayMiniToken(AspNetCore.ConfigurationManager.AppSettings["AliTemplateMiniAppId"]));
                result.Data = Mc.Util.ModelConverter.ConvertObject<List<AppVersionInfo>, List<AppVersionInfoTemplateModel>>(templateList);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message + " " + ex.StackTrace;
            }
            return result;
        }

        /// <summary>
        /// 删除指定开放平台模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<DeleteOpTemplateModel>> DeleteOPTemplate(DeleteOpTemplateRequest request)
        {
            ResponseModel<DeleteOpTemplateModel> result = new ResponseModel<DeleteOpTemplateModel>()
            {
                Code = 1
            };
            await templateService.DeleteOPTemplate(await GetOpenToken(), request.templateId);
            return result;
        }


        /// <summary>
        /// 修改模板稳定性
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UpdateTemplateStabilizeResponse>> UpdateStabiityAttribute(UpdateTemplateStabilizeRequest request)
        {
            var result = new ResponseModel<UpdateTemplateStabilizeResponse>()
            {
                Code = 1
            };
            await templateService.UpdateStabiityAttribute(request.ID);
            return result;
        }


        /// <summary>
        /// 获取模板最新标准版版本号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<GetTemplateResponse> GetNewestTemplate()
        {
            GetTemplateResponse response = new GetTemplateResponse();

            var template = await templateService.GetNewestStabilityTemplate();
            response.Data = Mc.Util.ModelConverter.ConvertObject<Template, TemplateModel>(template);

            return response;
        }

        /// <summary>
        /// 设置AESkey
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel> SetAesKey()
        {
            ResponseModel result = new ResponseModel();
            var templateAppId = AspNetCore.ConfigurationManager.AppSettings["AliTemplateMiniAppId"];
            var response = await Mc.OPService.Client.APIClient.GetInstance.SetAuthAppAesAsync(new Mc.OPService.ContractModel.Ali.AliRequest()
            {
                AppId = templateAppId
            });
            result.Code = response.Code == Mc.OPService.Code.CodeEnum.Success ? 1 : -1;
            result.Message = response.Message;

            //调用设置AES key方法
            return result;
        }
    }
}
