package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.WeChatAdPageItem;

/**
 * 微信广告组件 handler
 */
public class VWeChatAd extends VPageItem {

    public VWeChatAd(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, WeChatAdPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        WeChatAdPageItem origin = (WeChatAdPageItem) orgPageItem;
        WeChatAdPageItem model = (WeChatAdPageItem) pageItem;
        origin.setWeChatId(model.getWeChatId());
        origin.setWechatAdType(model.getWechatAdType());
        return origin;
    }
}
