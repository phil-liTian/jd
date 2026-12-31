package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FunctionButton;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserInfoPageItem;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 用户信息组件 handler - 对应 .NET VPageItem(UC_UserInfo)
 *
 * <p>只做资源处理（setSysRes），资源来自 buttonListExt。数据内嵌主表，无需写子表。
 */
public class VUserInfo extends VPageItem {

    public VUserInfo(IPageItem pageItem) {
        super(pageItem);
    }

    /**
     * 容器型组件，数据存在 IndexPage 主表，不写独立子表
     */
    @Override
    public boolean needPersist() {
        return false;
    }

    @Override
    public List<ISysfunctionRes> getResList() {
        UserInfoPageItem model = (UserInfoPageItem) pageItem;
        List<FunctionButton> itemList = model.getButtonListExt();
        if (itemList == null) return null;
        return itemList.stream().map(t -> (ISysfunctionRes) t).collect(Collectors.toList());
    }

    @Override
    public List<Long> getOrgResIDList(IPageItem orgPageItem) {
        UserInfoPageItem model = (UserInfoPageItem) orgPageItem;
        if (model == null || model.getButtonListExt() == null) return null;
        return model.getButtonListExt().stream()
                .map(t -> t.getSysfunctionResID()).collect(Collectors.toList());
    }
}
