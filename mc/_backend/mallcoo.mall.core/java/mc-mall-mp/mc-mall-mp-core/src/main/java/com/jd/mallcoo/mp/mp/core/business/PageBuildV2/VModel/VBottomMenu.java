package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BottomMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 底部菜单页面项
 */
@Component
public class VBottomMenu extends VPageItemV2 {

    private IPageItem orgPageItem;

    public VBottomMenu() {
    }

    public VBottomMenu(IPageItem pageItem, IPageItem orgPageItem, List<SysfunctionRes> sysResList,
                       IBaseETRepo repo, Long mallID, Long userID, String userName, Boolean isPubModel, Boolean isCopyDraft) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, null);
        this.orgPageItem = orgPageItem;
        this.isCopyDraft = isCopyDraft;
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
        List<ISysfunctionRes> iResList = itemList.stream()
                .map(t -> (ISysfunctionRes) t)
                .collect(Collectors.toList());
        return iResList;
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
        List<Long> orgResIDList = itemList.stream()
                .map(t -> t.getSysfunctionResID())
                .collect(Collectors.toList());
        return orgResIDList;
    }
}