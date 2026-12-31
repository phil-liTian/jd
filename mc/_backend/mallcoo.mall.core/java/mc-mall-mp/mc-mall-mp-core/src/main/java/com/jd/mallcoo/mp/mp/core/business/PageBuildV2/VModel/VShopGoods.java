package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ShopGoodsPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 店铺商品页面项
 */
@Component
public class VShopGoods extends VPageItemV2 {

    public VShopGoods() {
    }

    public VShopGoods(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                       Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        ShopGoodsPageItem original = (ShopGoodsPageItem) pageItem;
        ShopGoodsPageItem cloned = convertToObject(convertToJson(original), ShopGoodsPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        ShopGoodsPageItem originModel = (ShopGoodsPageItem) orgPageItem;
        ShopGoodsPageItem model = (ShopGoodsPageItem) pageItem;

        // update
        originModel.setAttributes(model.getAttributes());
        originModel.setIsShowTitle(model.getIsShowTitle());
        originModel.setTitleStyle(model.getTitleStyle());
        originModel.setIsOpenMore(model.getIsOpenMore());
        originModel.setStyleChoise(model.getStyleChoise());
        originModel.setShowEffect(model.getShowEffect());
        originModel.setShowLineCount(model.getShowLineCount());
        originModel.setShowGoodsCount(model.getShowGoodsCount());
        originModel.setProductDataSource(model.getProductDataSource());
        originModel.setIsShowGoodsName(model.getIsShowGoodsName());
        originModel.setIsShowGoodsPrice(model.getIsShowGoodsPrice());
        originModel.setGoodsPriceColor(model.getGoodsPriceColor());
        originModel.setIsShowScribingPrice(model.getIsShowScribingPrice());
        originModel.setIsShowDiscountTab(model.getIsShowDiscountTab());
        originModel.setIsShowCountDown(model.getIsShowCountDown());
        originModel.setIsShowButton(model.getIsShowButton());
        originModel.setButtonImg(model.getButtonImg());
        originModel.setGoodsCategoryItems(model.getGoodsCategoryItems());
        return originModel;
    }

    private String convertToJson(Object obj) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().writeValueAsString(obj);
        } catch (Exception e) {
            return "{}";
        }
    }

    private <T> T convertToObject(String json, Class<T> clazz) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().readValue(json, clazz);
        } catch (Exception e) {
            return null;
        }
    }
}