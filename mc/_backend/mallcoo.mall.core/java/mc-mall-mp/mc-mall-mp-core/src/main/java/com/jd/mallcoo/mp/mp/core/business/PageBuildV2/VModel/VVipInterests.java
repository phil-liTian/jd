package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipInterestsPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * VIP权益页面项
 */
@Component
public class VVipInterests extends VPageItemV2 {

    public VVipInterests() {
    }

    public VVipInterests(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                         Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        VipInterestsPageItem original = (VipInterestsPageItem) pageItem;
        VipInterestsPageItem cloned = convertToObject(convertToJson(original), VipInterestsPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        VipInterestsPageItem originModel = (VipInterestsPageItem) orgPageItem;
        VipInterestsPageItem model = (VipInterestsPageItem) pageItem;

        // update
        originModel.setMemberCardStyle(model.getMemberCardStyle());
        originModel.setShowCountByLine(model.getShowCountByLine());
        originModel.setShoweffect(model.getShoweffect());
        originModel.setRevealRows(model.getRevealRows());
        originModel.setMarginTop(model.getMarginTop());
        originModel.setTitleStyle(model.getTitleStyle());
        originModel.setTitleColer(model.getTitleColer());
        originModel.setTitleImg(model.getTitleImg());
        originModel.setNameColor(model.getNameColor());
        originModel.setDescColor(model.getDescColor());
        originModel.setSplitLineColor(model.getSplitLineColor());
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