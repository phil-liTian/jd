using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Product;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using System.Web.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 酒鬼酒活动定制接口 - 主题相关接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomTitleController : BaseApiController
    {
        public CustomTitleController()
        {
        }

        /// <summary>
        /// 获取主题列表，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<GetTitleConfigListResponse> GetTitleConfigs(GetTitleConifgListRequest request)
        {
            return CustomTitleService.GetInstance.GetTitleConfigs(request, UID);
        }

        /// <summary>
        /// 获取主题模板列表，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetTitleTemplateListResponse> GetTitleTemplates(GetTitleTemplateListRequest request)
        {
            return CustomTitleService.GetInstance.GetTitleTemplates(request);
        }

        /// <summary>
        /// 获取主题模板详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetTitleTemplateResponse> GetTitleTemplate(GetTitleTemplateRequest request)
        {
            return CustomTitleService.GetInstance.GetTitleTemplate(request);
        }

        /// <summary>
        /// 获取主题酒标、徽标列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<TitleLabelListResponse> GetTitleLabels(GetTitleLabelListRequest request)
        {
            return CustomTitleService.GetInstance.GetTitleLabels(request);
        }

        /// <summary>
        /// 获取主题模板3D预览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetTitleTemplatePreDateModel> GetTemplatePreData(GetTitleTemplateRequest request)
        {
            return CustomTitleService.GetInstance.GetTempPreData(request);
        }

        /// <summary>
        /// 校验主题是否仅有一个模板
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<CheckTitleTemplateModel> CheckTitleTemplate(CheckTitleTemplateRequest request) {
            return CustomTitleService.GetInstance.CheckTitleTemplate(request);
        }
    }
}