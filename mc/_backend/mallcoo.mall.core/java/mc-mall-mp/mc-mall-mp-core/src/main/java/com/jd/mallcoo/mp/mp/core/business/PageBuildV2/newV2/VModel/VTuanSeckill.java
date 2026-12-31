package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 团购秒杀组件 handler - 无需写子表
 */
public class VTuanSeckill extends VPageItem {

    public VTuanSeckill(IPageItem pageItem) {
        super(pageItem);
    }

    /** 容器型组件，不写独立子表，对齐 C# VTuanSeckill.Update() 空实现 */
    @Override
    public boolean needPersist() {
        return false;
    }
}
