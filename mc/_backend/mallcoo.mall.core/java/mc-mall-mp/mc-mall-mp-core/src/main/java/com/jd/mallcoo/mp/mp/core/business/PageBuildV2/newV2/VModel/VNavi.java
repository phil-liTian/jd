package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FunctionButton;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IndexNavigator;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 导航栏组件 handler - 对应 .NET VPageItem(Navigator)
 */
public class VNavi extends VPageItem {

    public VNavi(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, IndexNavigator.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        IndexNavigator origin = (IndexNavigator) orgPageItem;
        IndexNavigator model = (IndexNavigator) pageItem;

        origin.setNaviLeftStyle(model.getNaviLeftStyle());
        origin.setNaviLeftAlign(model.getNaviLeftAlign());
        origin.setNaviLeftPhoto(model.getNaviLeftPhoto());
        origin.setNaviLeftText(model.getNaviLeftText());
        origin.setNaviRightStyle(model.getNaviRightStyle());
        origin.setNaviRightCustomerButton(model.getNaviRightCustomerButton());
        origin.setNaviRightPhoto(model.getNaviRightPhoto());
        origin.setSysfunctionResID(model.getSysfunctionResID());
        origin.setResDesc(model.getResDesc());
        origin.setIsNaviFloat(model.getIsNaviFloat());
        origin.setHasSideBar(model.getHasSideBar());
        origin.setSideBar(model.getSideBar());
        origin.setIsVertical(model.getIsVertical());
        origin.setIsCustomerSideBarMenuIcon(model.getIsCustomerSideBarMenuIcon());
        origin.setSideBarOpenIcon(model.getSideBarOpenIcon());
        origin.setSideBarCloseIcon(model.getSideBarCloseIcon());
        origin.setSideBarTopStyle(model.getSideBarTopStyle());
        origin.setSideBarTopPhoto(model.getSideBarTopPhoto());
        origin.setSideBarButtonStyle(model.getSideBarButtonStyle());
        origin.setSideBarButtonList(model.getSideBarButtonList());
        origin.setSideBarContent(model.getSideBarContent());
        origin.setPublishState(model.getPublishState());
        origin.setMallIDList(model.getMallIDList());
        origin.setSideBarStyle4Content(model.getSideBarStyle4Content());
        return origin;
    }

    @Override
    public List<ISysfunctionRes> getResList() {
        IndexNavigator model = (IndexNavigator) pageItem;
        List<FunctionButton> itemList = model.getSideBarButtonList();
        List<ISysfunctionRes> resList = Boolean.TRUE.equals(model.getHasSideBar()) && itemList != null
                ? itemList.stream().map(t -> (ISysfunctionRes) t).collect(Collectors.toList())
                : new ArrayList<>();
        resList.add(0, (ISysfunctionRes) model);
        return resList;
    }

    @Override
    public List<Long> getOrgResIDList(IPageItem orgPageItem) {
        IndexNavigator model = (IndexNavigator) orgPageItem;
        if (model == null) return null;
        List<FunctionButton> itemList = model.getSideBarButtonList();
        List<Long> ids = Boolean.TRUE.equals(model.getHasSideBar()) && itemList != null
                ? itemList.stream().map(t -> t.getSysfunctionResID()).collect(Collectors.toList())
                : new ArrayList<>();
        ids.add(0, model.getSysfunctionResID());
        return ids;
    }
}
