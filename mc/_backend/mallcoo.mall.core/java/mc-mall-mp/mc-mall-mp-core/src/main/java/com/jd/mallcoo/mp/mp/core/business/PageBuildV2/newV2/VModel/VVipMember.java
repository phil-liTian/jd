package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipMemberPageItem;

/**
 * VIP付费会员组件 handler
 */
public class VVipMember extends VPageItem {

    public VVipMember(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, VipMemberPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        VipMemberPageItem origin = (VipMemberPageItem) orgPageItem;
        VipMemberPageItem model = (VipMemberPageItem) pageItem;
        origin.setChoiseStyle(model.getChoiseStyle());
        origin.setTitleColor(model.getTitleColor());
        origin.setTitleColorStyle(model.getTitleColorStyle());
        origin.setMemberFontColor(model.getMemberFontColor());
        origin.setFontColor(model.getFontColor());
        origin.setPriceColor(model.getPriceColor());
        origin.setBtnBgColor(model.getBtnBgColor());
        origin.setBtnFontColor(model.getBtnFontColor());
        origin.setInterestsImg(model.getInterestsImg());
        return origin;
    }
}
