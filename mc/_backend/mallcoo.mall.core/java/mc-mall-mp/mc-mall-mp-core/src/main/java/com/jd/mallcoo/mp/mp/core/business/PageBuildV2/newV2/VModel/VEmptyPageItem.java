package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 占位组件 handler - 对应 .NET VPageItem(Empty)
 *
 * <p>占位块数据内嵌在主表 emptyPageItems 中，无需写子表。
 */
public class VEmptyPageItem extends VPageItem {

    public VEmptyPageItem(IPageItem pageItem) {
        super(pageItem);
    }

    /**
     * 容器型组件，占位块数据存在 IndexPage 主表 emptyPageItems 中，不写独立子表
     * （对齐 C# VEmptyPageItem.Update() 空实现）
     */
    @Override
    public boolean needPersist() {
        return false;
    }
}
