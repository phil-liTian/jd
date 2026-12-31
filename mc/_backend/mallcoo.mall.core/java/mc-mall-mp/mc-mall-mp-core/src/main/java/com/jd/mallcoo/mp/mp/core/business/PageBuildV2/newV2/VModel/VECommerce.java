package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 电商组件 handler - 无需写子表
 */
public class VECommerce extends VPageItem {

    public VECommerce(IPageItem pageItem) {
        super(pageItem);
    }

    /** 容器型组件，不写独立子表，对齐 C# VECommerce.Update() 空实现 */
    @Override
    public boolean needPersist() {
        return false;
    }
}
