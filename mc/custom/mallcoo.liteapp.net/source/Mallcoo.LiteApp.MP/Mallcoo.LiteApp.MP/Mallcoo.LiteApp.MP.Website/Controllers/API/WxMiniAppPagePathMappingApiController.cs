using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Web.Http;
using Mallcoo.LiteApp.MP.Models;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Service;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Enum;
using System.Net;
using System.IO;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.MP.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.API
{
   
    public class WxMiniAppPagePathMappingApiController : BasicApiController
    {
        #region init

        private WxMiniAppPagePathMappingService pagePathMappingService = new WxMiniAppPagePathMappingService();

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<GetWxMiniAppPathMappingPageModel>> GetWxMiniAppPathMappings(GetWxMiniPathMappingsRequest request)
        {
            var result = new ResponseModel<GetWxMiniAppPathMappingPageModel>()
            {
                Code = 1,
                Data = new GetWxMiniAppPathMappingPageModel()
            };

            var miniappMppings = await pagePathMappingService.GetWxMiniAppPagePathMappings(request.BusinessName, request.PageSize, request.PageIndex);
            result.Data = new GetWxMiniAppPathMappingPageModel()
            {
                MiniAppPathMappings = new Pager<GetWxMiniAppPathMappingPageEntity>()
                {
                    Data = new List<GetWxMiniAppPathMappingPageEntity>(),
                    TotalCount = miniappMppings.TotalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                }
            };

            foreach (var item in miniappMppings.Data)
            {
                result.Data.MiniAppPathMappings.Data.Add(new GetWxMiniAppPathMappingPageEntity()
                {
                    ID = item.ID,
                    PagePath = item.PagePath,
                    BusinessName = item.BusinessName,
                    CreateTime = item.CreateTime,
                    LastUpdateTime = item.LastUpdateTime.Value,
                    Creator  = item.Creator,
                    Updator = item.Updator
                });
            }

            return result;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<LiteAppPathMappingAddModel>> AddLiteAppPathMapping(LiteAppPathMappingAddRequest request)
        {
            ResponseModel<LiteAppPathMappingAddModel> result = new ResponseModel<LiteAppPathMappingAddModel>()
            {
                Code = 1,
                Data = new LiteAppPathMappingAddModel()
            };

            WxMiniAppPagePathMapping appPagePathMapping = new WxMiniAppPagePathMapping()
            {
                PagePath = request.PagePath,
                BusinessName = request.BusinessName,
                Creator = Identity.CMSUser.Name,
                Updator = Identity.CMSUser.Name
            };
            await pagePathMappingService.AddWxMiniAppPagePathMapping(appPagePathMapping);
           
            return result;
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<UpdateMiniAppPathMappingModel>> UpdateMiniAppPathMapping(UpdateMiniAppPathMappingRequest request)
        {
            ResponseModel<UpdateMiniAppPathMappingModel> result = new ResponseModel<UpdateMiniAppPathMappingModel>()
            {
                Code = 1
            };

            try
            {
                var appPagePathMapping = await pagePathMappingService.GetWxMiniAppPagePathing(request.ID);
                if (appPagePathMapping == null)
                {
                    throw new McException(Code.ApiReponseCode.ParameterError, "");
                }
                appPagePathMapping.PagePath = request.PagePath;
                appPagePathMapping.BusinessName = request.BusinessName;
                appPagePathMapping.Updator = Identity.CMSUser.Name;
                await pagePathMappingService.UpdateMiniAppPagePathMapping(appPagePathMapping);
            }
            catch (Exception ex)
            {
                return new ResponseModel<UpdateMiniAppPathMappingModel>()
                {
                    Code = -1,
                    Message = ex.Message
                };
            }

            return result;
        }

        /// <summary>
        /// 获取地址映射的数据
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<WxMiniAppPagePathMapping>> GetWxMiniAppPagePathing(GetWxMiniAppPagePathMappingRequest app)
        {
            ResponseModel<WxMiniAppPagePathMapping> result = new ResponseModel<WxMiniAppPagePathMapping>()
            {
                Code = (int)ApiReponseCode.Success,
                Message = ApiReponseCode.Success.GetDesc()
            };
            result.Data = await pagePathMappingService.GetWxMiniAppPagePathing(app.PagePathMappingId);
            return result;
        }

        /// <summary>
        /// 移除
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<DeleteMiniAppPathMappingModel>> DeleteMiniAppPathMapping(DeleteMiniAppPathMappingRequest request)
        {
            ResponseModel<DeleteMiniAppPathMappingModel> result = new ResponseModel<DeleteMiniAppPathMappingModel>()
            {
                Code = 1
            };
            await pagePathMappingService.DeletePathMapping(request.MappingId);
            return result;
        }

    }
}