package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ShopGoodsPageItem;

/**
 * 店铺商品组件 handler
 */
public class VShopGoods extends VPageItem {

    public VShopGoods(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, ShopGoodsPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        ShopGoodsPageItem origin = (ShopGoodsPageItem) orgPageItem;
        ShopGoodsPageItem model = (ShopGoodsPageItem) pageItem;
        origin.setAttributes(model.getAttributes());
        origin.setIsShowTitle(model.getIsShowTitle());
        origin.setTitleStyle(model.getTitleStyle());
        origin.setIsOpenMore(model.getIsOpenMore());
        origin.setStyleChoise(model.getStyleChoise());
        origin.setShowEffect(model.getShowEffect());
        origin.setShowLineCount(model.getShowLineCount());
        origin.setShowGoodsCount(model.getShowGoodsCount());
        origin.setProductDataSource(model.getProductDataSource());
        origin.setIsShowGoodsName(model.getIsShowGoodsName());
        origin.setIsShowGoodsPrice(model.getIsShowGoodsPrice());
        origin.setGoodsPriceColor(model.getGoodsPriceColor());
        origin.setIsShowScribingPrice(model.getIsShowScribingPrice());
        origin.setIsShowDiscountTab(model.getIsShowDiscountTab());
        origin.setIsShowCountDown(model.getIsShowCountDown());
        origin.setIsShowButton(model.getIsShowButton());
        origin.setButtonImg(model.getButtonImg());
        origin.setGoodsCategoryItems(model.getGoodsCategoryItems());
        return origin;
    }
}
