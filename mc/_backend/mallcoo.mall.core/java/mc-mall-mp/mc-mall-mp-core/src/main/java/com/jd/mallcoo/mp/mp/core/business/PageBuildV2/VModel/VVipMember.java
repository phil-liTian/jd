package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipMemberPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 付费会员页面项
 */
@Component
public class VVipMember extends VPageItemV2 {

    public VVipMember() {
    }

    public VVipMember(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                       Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        VipMemberPageItem original = (VipMemberPageItem) pageItem;
        VipMemberPageItem cloned = convertToObject(convertToJson(original), VipMemberPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        VipMemberPageItem originModel = (VipMemberPageItem) orgPageItem;
        VipMemberPageItem model = (VipMemberPageItem) pageItem;

        // update
        originModel.setChoiseStyle(model.getChoiseStyle());
        originModel.setTitleColor(model.getTitleColor());
        originModel.setTitleColorStyle(model.getTitleColorStyle());
        originModel.setMemberFontColor(model.getMemberFontColor());
        originModel.setFontColor(model.getFontColor());
        originModel.setPriceColor(model.getPriceColor());
        originModel.setBtnBgColor(model.getBtnBgColor());
        originModel.setBtnFontColor(model.getBtnFontColor());
        originModel.setInterestsImg(model.getInterestsImg());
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