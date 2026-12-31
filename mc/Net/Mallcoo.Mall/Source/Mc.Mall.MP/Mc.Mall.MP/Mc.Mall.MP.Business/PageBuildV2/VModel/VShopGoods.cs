using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    /// <summary>
    /// 
    /// </summary>
    public class VShopGoods : VPageItem
    {
        public VShopGoods(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
                   : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<ShopGoodsPageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as ShopGoodsPageItem;
            var model = PageItem as ShopGoodsPageItem;

            //update
            orginModel.Attributes = model.Attributes;
            orginModel.IsShowTitle = model.IsShowTitle;
            orginModel.TitleStyle = model.TitleStyle;
            orginModel.IsOpenMore = model.IsOpenMore;
            orginModel.StyleChoise = model.StyleChoise;
            orginModel.ShowEffect = model.ShowEffect;
            orginModel.ShowLineCount = model.ShowLineCount;
            orginModel.ShowGoodsCount = model.ShowGoodsCount;
            orginModel.ProductDataSource = model.ProductDataSource;
            orginModel.IsShowGoodsName = model.IsShowGoodsName;
            orginModel.IsShowGoodsPrice = model.IsShowGoodsPrice;
            orginModel.GoodsPriceColor = model.GoodsPriceColor;
            orginModel.IsShowScribingPrice = model.IsShowScribingPrice;
            orginModel.IsShowDiscountTab = model.IsShowDiscountTab;
            orginModel.IsShowCountDown = model.IsShowCountDown;
            orginModel.IsShowButton = model.IsShowButton;
            orginModel.ButtonImg = model.ButtonImg;
            orginModel.GoodsCategoryItems = model.GoodsCategoryItems;
            return orginModel;
        }
    }
}
