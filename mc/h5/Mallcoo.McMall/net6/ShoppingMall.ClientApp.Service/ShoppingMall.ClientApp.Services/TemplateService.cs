using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Template;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 模板
    /// </summary>
    public class TemplateService
    {
        /// <summary>
        /// 首页滚屏
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="sid">ShopID</param>
        /// <param name="fpType">商户层的滚屏区分</param>
        /// <returns></returns>
        public FocusPhotosSModel GetFocusPhoto(long mid, long? sid = 0, Enum.FocusPhotosType fpType = Enum.FocusPhotosType.Index)
        {
            FocusPhotos fp = TemplateBusiness.GetInstance.Get(mid, sid, fpType);
            FocusPhotosSModel fpSModel = ModelConverter.ConvertObject<FocusPhotos, FocusPhotosSModel>(fp);
            if (fpSModel != null)
            {
                fpSModel.PhotoInfoList = fp.PhotoInfoList.OrderByDescending(o => o.Rank).Select(x => ModelConverter.ConvertObject<FocusPhotosInfo, FocusPhotosInfoSModel>(x)).ToList();
            }
            return fpSModel;
        }

        /// <summary>
        /// 获取首页模板
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public ResponseModel<List<HtmlResult>> GetTemplateList(long mallId, long? sid)
        {
            ResponseModel<List<HtmlResult>> response = new ResponseModel<List<HtmlResult>>() { Data = new List<HtmlResult>() };
            var r = StandardTemplateUseBusiness.GetInstance.GetTemplateUseList(mallId, sid);
            foreach (var item in r)
            {
                var htmlResult = Facade.GetOperatorByName(item.TemplateName).ToHtmlResult(item.Html);
                if (htmlResult != null && htmlResult.HtmlImages != null)
                {
                    foreach (var img in htmlResult.HtmlImages)
                    {
                        img.File = ImageUtility.GetPhotoUrl(img.File);
                    }
                }
                response.Data.Add(htmlResult);
            }
            return response;
        }
    }
}
