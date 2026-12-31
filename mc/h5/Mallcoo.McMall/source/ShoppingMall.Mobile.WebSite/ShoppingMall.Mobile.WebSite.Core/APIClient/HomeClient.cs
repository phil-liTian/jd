using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template;

namespace ShoppingMall.Mobile.WebSite.Core.APIClient
{
    /// <summary>
    /// 首页
    /// </summary>
    public static class HomeClient
    {
        /// <summary>
        /// 滚屏
        /// </summary>
        /// <param name="fpType">商户层的滚屏区分</param>
        /// <returns></returns>
        public static ResponseModel<FocusPhotosSModel> GetFocusPhoto(Enum.FocusPhotosType fpType = Enum.FocusPhotosType.None)
        {
            var data = new Dictionary<string, string>()
            {
                {"fpType",fpType.ToString()}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<FocusPhotosSModel>>(ClientAPIUrlConfig.Home_FocusPhotos, data);
        }

        /// <summary>
        /// 根据类别ID获取类别名称
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static ResponseModel<string> GetCateName(long id) {
            var data = new Dictionary<string, string>()
            {
                { "id",id.ToString()}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<string>>(ClientAPIUrlConfig.GetCateName, data);
        }

        /// <summary>
        /// 首页模板
        /// </summary>
        /// <returns></returns>
        public static ResponseModel<List<HtmlResult>> GetTemplateList()
        {
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<List<HtmlResult>>>(ClientAPIUrlConfig.Home_TemplateList);
        }

        /// <summary>
        /// 精选商品
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public static ResponseModel<ChosenList> GetChosenList(long? cid)
        {
            var data = new Dictionary<string, string>()
            {
                {"cid",cid.ToString()}
            };
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<ChosenList>>(ClientAPIUrlConfig.Home_ChosenList, data);
        }

        public static ResponseModel<List<CustomerCategoryChosenItemSModel>> GetChosenMoreList()
        {
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<List<CustomerCategoryChosenItemSModel>>>(ClientAPIUrlConfig.Home_ChosenMoreList);
        }
    }
}
