package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.MedalPageItem;

/**
 * 勋章组件 handler
 */
public class VMedal extends VPageItem {

    public VMedal(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, MedalPageItem.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        return orgPageItem;
    }
}
