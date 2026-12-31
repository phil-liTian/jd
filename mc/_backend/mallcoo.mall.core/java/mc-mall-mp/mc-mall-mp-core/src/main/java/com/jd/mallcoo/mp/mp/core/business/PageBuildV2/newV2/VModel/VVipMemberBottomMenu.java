package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipMemberBottomMenuPageItem;

/**
 * VIP会员底部菜单组件 handler
 */
public class VVipMemberBottomMenu extends VPageItem {

    public VVipMemberBottomMenu(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, VipMemberBottomMenuPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        VipMemberBottomMenuPageItem origin = (VipMemberBottomMenuPageItem) orgPageItem;
        VipMemberBottomMenuPageItem model = (VipMemberBottomMenuPageItem) pageItem;
        origin.setCardStyle(model.getCardStyle());
        origin.setLeftBtnBGColor(model.getLeftBtnBGColor());
        origin.setLeftBtnFontColor(model.getLeftBtnFontColor());
        origin.setBtnBGColor(model.getBtnBGColor());
        origin.setBtnFontColor(model.getBtnFontColor());
        origin.setBottomColor(model.getBottomColor());
        origin.setShareBtnImg(model.getShareBtnImg());
        origin.setExchangeBtnImg(model.getExchangeBtnImg());
        origin.setShareImg(model.getShareImg());
        origin.setShareContent(model.getShareContent());
        return origin;
    }
}
