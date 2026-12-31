package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BottomMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 底部菜单组件 handler - 对应 .NET VPageItem(BottomMenu)
 *
 * <p>底部菜单只做资源处理（setSysRes），不走标准 setData 流程。
 */
public class VBottomMenu extends VPageItem {

    public VBottomMenu(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public List<ISysfunctionRes> getResList() {
        BottomMenu model = (BottomMenu) pageItem;
        List<BottomMenu> itemList = model.getItemList();
        if (itemList == null) return null;
        return itemList.stream().map(t -> (ISysfunctionRes) t).collect(Collectors.toList());
    }

    @Override
    public List<Long> getOrgResIDList(IPageItem orgPageItem) {
        BottomMenu model = (BottomMenu) orgPageItem;
        if (model == null || model.getItemList() == null) return null;
        return model.getItemList().stream()
                .map(t -> t.getSysfunctionResID()).collect(Collectors.toList());
    }
}
