using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 定制预览页面相关
    /// </summary>
    public class GetPreDataService
    {
        #region GetInstance

        private static Lazy<GetPreDataService> _instance = new Lazy<GetPreDataService>(() => new GetPreDataService());
        public static GetPreDataService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private GetPreDataService() { }

        #endregion

        /// <summary>
        /// 添加预览数据缓存
        /// </summary>
        /// <param name="data"></param>
        public void SaveCookie(GetPreDataBaseModel data, bool isWordHand=false)
        {
            if (data == null) { return; }
            data.UniqueCode = CustomService.GetInstance.GetDataKey().Data;
            var model = new SaveArgumentsRequest
            {
                ActID = data.ActID,
                ContentImg = data.ContentImg,
                ProductID = data.ProductID,
                Property1ValueID = data.WineBody?.PropertyValueID ?? 0,
                Property2ValueID = data.Relish?.PropertyValueID ?? 0,
                TitleID = data.CustomTitleConfigBody?.ID ?? 0,
                TitleImg = data.TitleImg,
                TitleTemplateID = data?.CustomTitleTemplateBody?.ID ?? 0,
                WCFont = data.WCFont,
                WCFontSize = data.WCFontSize,
                WineLabelBackId = data.WinLabelBack?.ID ?? 0,
                WineLabelId = data.WineLabel?.ID ?? 0,
                WishContent = data.Wishes?.SubTitleExample ?? "",
                WishTitle = data.Wishes?.MainTitleExample ?? "",
                WTFont = data.WTFont,
                Year = data.WineBody?.Year ?? "",
                UniqueCode = data.UniqueCode,
                Price = data.Price2,
                WCTextAlign = data.WCTextAlign,
                WCVerticalAlign=data.WCVerticalAlign,
                IsWordHand= isWordHand
            };
            CustomService.GetInstance.SaveArguments(model);
        }
    }
}
