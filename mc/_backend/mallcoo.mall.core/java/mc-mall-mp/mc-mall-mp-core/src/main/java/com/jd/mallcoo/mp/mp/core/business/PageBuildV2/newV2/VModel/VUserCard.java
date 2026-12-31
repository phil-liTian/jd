package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 用户卡片组件 handler - 对应 .NET VPageItem(UC_UserCard)
 *
 * <p>数据内嵌在主表，无需写子表也无资源处理。
 */
public class VUserCard extends VPageItem {

    public VUserCard(IPageItem pageItem) {
        super(pageItem);
    }

    /**
     * 容器型组件，数据存在 IndexPage 主表，不写独立子表（对齐 C# VUserCard.Update() 空实现）
     */
    @Override
    public boolean needPersist() {
        return false;
    }
}
