package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FlowPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 活动流组件 handler - 对应 .NET VPageItem(Activity/Discount/Integral/Member/DyLongGraph/GoodsFlow)
 */
public class VFlow extends VPageItem {

    public VFlow(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, FlowPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        FlowPageItem origin = (FlowPageItem) orgPageItem;
        FlowPageItem model = (FlowPageItem) pageItem;

        origin.setTitlePhoto(model.getTitlePhoto());
        origin.setMarginTop(model.getMarginTop());
        origin.setCategoryID(model.getCategoryID());
        origin.setSubCategoryID(model.getSubCategoryID());
        origin.setExhibitNum(model.getExhibitNum());
        origin.setAttributes(model.getAttributes());
        origin.setBtnPhoto(model.getBtnPhoto());
        origin.setProductDisplayStyle(model.getProductDisplayStyle());
        origin.setProductDataSource(model.getProductDataSource());
        origin.setShoppingChoiseClassify(model.getShoppingChoiseClassify());
        origin.setProductShowType(model.getProductShowType());
        origin.setIsOpenDefray(model.getIsOpenDefray());
        origin.setSupportApplyList(model.getSupportApplyList());
        origin.setAlipayMallID(model.getAlipayMallID());
        return origin;
    }
}
