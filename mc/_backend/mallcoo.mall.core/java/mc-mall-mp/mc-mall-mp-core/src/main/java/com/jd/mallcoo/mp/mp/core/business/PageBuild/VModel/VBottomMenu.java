package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BottomMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 底部菜单视图模型
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
public class VBottomMenu extends VPageItem {

    private IPageItem orgPageItem;

    public VBottomMenu(IPageItem pageItem, IPageItem orgPageItem, List<SysfunctionRes> sysResList, 
            Object repo, long mallID, long userID, String userName, boolean isPubModel, boolean isCopyDraft) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
        this.orgPageItem = orgPageItem;
        setCopyDraft(isCopyDraft);
    }

    @Override
    public void update() {
        setSysRes(orgPageItem);
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        BottomMenu model = (BottomMenu) pageItem;
        List<BottomMenu> itemList = model.getItemList();
        if (itemList == null) {
            return null;
        }
        return itemList.stream()
                .map(t -> (ISysfunctionRes) t)
                .collect(Collectors.toList());
    }

    @Override
    protected List<Long> getOrgResIDList(IPageItem orgPageItem) {
        BottomMenu model = (BottomMenu) orgPageItem;
        if (model == null) {
            return null;
        }
        List<BottomMenu> itemList = model.getItemList();
        if (itemList == null) {
            return null;
        }
        return itemList.stream()
                .map(t -> ((ISysfunctionRes) t).getSysfunctionResID())
                .collect(Collectors.toList());
    }
}
