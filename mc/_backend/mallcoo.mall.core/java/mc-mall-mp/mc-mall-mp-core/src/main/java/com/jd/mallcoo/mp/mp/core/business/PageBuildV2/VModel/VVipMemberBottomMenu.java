package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipMemberBottomMenuPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * VIP会员底部菜单页面项
 */
@Component
public class VVipMemberBottomMenu extends VPageItemV2 {

    public VVipMemberBottomMenu() {
    }

    public VVipMemberBottomMenu(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                                 Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        VipMemberBottomMenuPageItem original = (VipMemberBottomMenuPageItem) pageItem;
        VipMemberBottomMenuPageItem cloned = convertToObject(convertToJson(original), VipMemberBottomMenuPageItem.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        VipMemberBottomMenuPageItem originModel = (VipMemberBottomMenuPageItem) orgPageItem;
        VipMemberBottomMenuPageItem model = (VipMemberBottomMenuPageItem) pageItem;

        // update
        originModel.setCardStyle(model.getCardStyle());
        originModel.setLeftBtnBGColor(model.getLeftBtnBGColor());
        originModel.setLeftBtnFontColor(model.getLeftBtnFontColor());
        originModel.setBtnBGColor(model.getBtnBGColor());
        originModel.setBtnFontColor(model.getBtnFontColor());
        originModel.setBottomColor(model.getBottomColor());
        originModel.setShareBtnImg(model.getShareBtnImg());
        originModel.setExchangeBtnImg(model.getExchangeBtnImg());
        originModel.setShareImg(model.getShareImg());
        originModel.setShareContent(model.getShareContent());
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