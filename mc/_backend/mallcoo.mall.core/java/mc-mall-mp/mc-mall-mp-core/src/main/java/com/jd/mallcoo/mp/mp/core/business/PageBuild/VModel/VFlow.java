package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FlowPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.List;

/**
 * 流程组件视图模型
 */
@Slf4j
public class VFlow extends VPageItem {

    public VFlow(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
    }

    @Override
    protected void convertPubModel() {
        // TODO: 实现转换发布模型逻辑
        // pageItem = JsonUtil.parseObject(JsonUtil.toJsonString(pageItem), FlowPageItem.class);
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        FlowPageItem orginModel = (FlowPageItem) orgPageItem;
        FlowPageItem model = (FlowPageItem) pageItem;

        // update
        orginModel.setTitlePhoto(model.getTitlePhoto());
        orginModel.setMarginTop(model.getMarginTop());
        orginModel.setCategoryID(model.getCategoryID());
        orginModel.setSubCategoryID(model.getSubCategoryID());
        orginModel.setExhibitNum(model.getExhibitNum());
        orginModel.setAttributes(model.getAttributes());
        orginModel.setBtnPhoto(model.getBtnPhoto());
        orginModel.setProductDisplayStyle(model.getProductDisplayStyle());
        orginModel.setProductDataSource(model.getProductDataSource());
        orginModel.setProductShowType(model.getProductShowType());
        
        return orginModel;
    }
}
