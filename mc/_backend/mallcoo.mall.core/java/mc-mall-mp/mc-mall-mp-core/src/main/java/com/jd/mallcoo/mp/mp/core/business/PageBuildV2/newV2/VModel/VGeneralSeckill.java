package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 通用秒杀组件 handler - 无需写子表
 */
public class VGeneralSeckill extends VPageItem {

    public VGeneralSeckill(IPageItem pageItem) {
        super(pageItem);
    }

    /** 容器型组件，不写独立子表，对齐 C# VGeneralSeckill.Update() 空实现 */
    @Override
    public boolean needPersist() {
        return false;
    }
}
