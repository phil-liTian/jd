package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.AlipayMemberPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 支付宝会员组件 handler
 */
public class VAlipayMember extends VPageItem {

    public VAlipayMember(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, AlipayMemberPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        AlipayMemberPageItem origin = (AlipayMemberPageItem) orgPageItem;
        AlipayMemberPageItem model = (AlipayMemberPageItem) pageItem;
        origin.setSupportApplyList(model.getSupportApplyList());
        origin.setUserCardAvatar(model.getUserCardAvatar());
        origin.setUserCardName(model.getUserCardName());
        origin.setDisplayEffect(model.getDisplayEffect());
        origin.setUserCardColor(model.getUserCardColor());
        origin.setUserCardBgImg(model.getUserCardBgImg());
        return origin;
    }
}
