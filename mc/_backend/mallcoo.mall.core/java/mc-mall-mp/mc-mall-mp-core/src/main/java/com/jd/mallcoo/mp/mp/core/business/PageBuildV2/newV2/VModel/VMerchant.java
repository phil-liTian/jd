package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 商户列表组件 handler - 无需写子表
 */
public class VMerchant extends VPageItem {

    public VMerchant(IPageItem pageItem) {
        super(pageItem);
    }

    /** 容器型组件，不写独立子表，对齐 C# VMerchant.Update() 空实现 */
    @Override
    public boolean needPersist() {
        return false;
    }
}
