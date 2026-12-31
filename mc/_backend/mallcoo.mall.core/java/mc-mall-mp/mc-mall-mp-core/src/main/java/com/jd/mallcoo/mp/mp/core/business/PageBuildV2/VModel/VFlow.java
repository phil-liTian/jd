package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FlowPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 活动页面项
 */
@Component
public class VFlow extends VPageItemV2 {

    public VFlow() {
    }

    public VFlow(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                 Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        FlowPageItem original = (FlowPageItem) pageItem;
        FlowPageItem cloned = convertToObject(convertToJson(original), FlowPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        FlowPageItem originModel = (FlowPageItem) orgPageItem;
        FlowPageItem model = (FlowPageItem) pageItem;

        // update
        originModel.setTitlePhoto(model.getTitlePhoto());
        originModel.setMarginTop(model.getMarginTop());
        originModel.setCategoryID(model.getCategoryID());
        originModel.setSubCategoryID(model.getSubCategoryID());
        originModel.setExhibitNum(model.getExhibitNum());
        originModel.setAttributes(model.getAttributes());
        originModel.setBtnPhoto(model.getBtnPhoto());
        originModel.setProductDisplayStyle(model.getProductDisplayStyle());
        originModel.setProductDataSource(model.getProductDataSource());
        originModel.setShoppingChoiseClassify(model.getShoppingChoiseClassify());
        originModel.setProductShowType(model.getProductShowType());
        originModel.setIsOpenDefray(model.getIsOpenDefray());
        originModel.setSupportApplyList(model.getSupportApplyList());
        originModel.setAlipayMallID(model.getAlipayMallID());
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