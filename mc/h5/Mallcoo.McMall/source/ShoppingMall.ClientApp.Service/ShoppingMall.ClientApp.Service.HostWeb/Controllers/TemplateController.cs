using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Template;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    public class TemplateController : BaseApiController
    {
        private TemplateService templateService;
        public TemplateController()
        {
            templateService = new TemplateService();
        }

        /// <summary>
        /// 首页滚屏 1 首页  3 搜索页
        /// </summary>
        /// <param name="fpType">商户层的滚屏区分</param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public ResponseModel<FocusPhotosSModel> GetFocusPhoto(Enum.FocusPhotosType fpType = Enum.FocusPhotosType.Index)
        {

            var data = templateService.GetFocusPhoto(MallID, ShopID, fpType);
            ResponseModel<FocusPhotosSModel> result = new ResponseModel<FocusPhotosSModel>(data);
            return result;
        }
        /// <summary>
        /// 获取首页模板
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public ResponseModel<List<HtmlResult>> GetTemplateList()
        {
            return templateService.GetTemplateList(MallID, ShopID);
        }
    }
}