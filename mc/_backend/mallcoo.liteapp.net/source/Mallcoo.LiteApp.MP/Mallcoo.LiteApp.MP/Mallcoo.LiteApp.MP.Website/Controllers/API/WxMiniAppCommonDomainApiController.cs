using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.API
{
    /// <summary>
    /// 小程序通用域名接口
    /// </summary>
    public class WxMiniAppCommonDomainApiController : BasicApiController
    {
        #region init

        private WxMiniAppCommonDomainService commonDomainService = new WxMiniAppCommonDomainService();

        #endregion

        /// <summary>
        /// 获取通用域名信息列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<CommonDomainesModel>> GetCommonDomaines()
        {
            var result = new ResponseModel<CommonDomainesModel>()
            {
                Code = 1,
                Data = new CommonDomainesModel()
            };
            Func<DomainType, List<WxMiniAppCommonDomain>, List<CommonDomaine>> funcGetTypeDomain = (domainType, domainList) =>
            {
                var resultDomainList = domainList.Where(x => x.DomainType == domainType).Select(x => new CommonDomaine()
                {
                    ID = x.ID,
                    DomainName = x.DomainName
                }).ToList();
                return resultDomainList;
            };
            var commonDomaines = await commonDomainService.GetAllCommonDomaines();
            result.Data = new CommonDomainesModel()
            {
                RequestDomaines = funcGetTypeDomain(DomainType.Request, commonDomaines),
                WsRequestDomaines = funcGetTypeDomain(DomainType.WsRequest, commonDomaines),
                UploadDomaines = funcGetTypeDomain(DomainType.Upload, commonDomaines),
                DownloadDomains = funcGetTypeDomain(DomainType.Download, commonDomaines),
                WebviewDomaines = funcGetTypeDomain(DomainType.Webview, commonDomaines)
            };
            return result;
        }

        /// <summary>
        /// 添加通用域名
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<AddCommonDomainModel>> AddCommonDomain(AddCommonDomainRequest request)
        {
            var result = new ResponseModel<AddCommonDomainModel>()
            {
                Code = 1,
                Data = new AddCommonDomainModel()
            };
            var miniappHistories = await commonDomainService.AddCommonDomain(request.DomainName, request.DomainType);
            return result;
        }

        /// <summary>
        /// 删除通用域名
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<ResponseModel<DeleteCommonDomainModel>> DeleteCommonDomain(DeleteCommonDomainRequest request)
        {
            ResponseModel<DeleteCommonDomainModel> result = new ResponseModel<DeleteCommonDomainModel>()
            {
                Code = 1
            };
            await commonDomainService.DeleteCommonDomain(request.CommonDomainId);
            return result;
        }

    }
}