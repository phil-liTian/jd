package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 自定义组件 handler - 对应 .NET VPageItem(Custom)
 *
 * <p>自定义组件不写 DB，内容由 PageJsonService 在序列化时动态填充。
 */
public class VCustom extends VPageItem {

    public VCustom(IPageItem pageItem) {
        super(pageItem);
    }
}
