package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipInterestsPageItem;

/**
 * VIP权益组件 handler
 */
public class VVipInterests extends VPageItem {

    public VVipInterests(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, VipInterestsPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        VipInterestsPageItem origin = (VipInterestsPageItem) orgPageItem;
        VipInterestsPageItem model = (VipInterestsPageItem) pageItem;
        origin.setMemberCardStyle(model.getMemberCardStyle());
        origin.setShowCountByLine(model.getShowCountByLine());
        origin.setShoweffect(model.getShoweffect());
        origin.setRevealRows(model.getRevealRows());
        origin.setMarginTop(model.getMarginTop());
        origin.setTitleStyle(model.getTitleStyle());
        origin.setTitleColer(model.getTitleColer());
        origin.setTitleImg(model.getTitleImg());
        origin.setNameColor(model.getNameColor());
        origin.setDescColor(model.getDescColor());
        origin.setSplitLineColor(model.getSplitLineColor());
        return origin;
    }
}
