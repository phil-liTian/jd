package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.FunctionButton;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IndexNavigator;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 导航视图模型
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
public class VNavi extends VPageItem {

    public VNavi(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
    }

    @Override
    protected void convertPubModel() {
        // TODO: 实现转换发布模型逻辑
        // pageItem = JsonUtil.parseObject(JsonUtil.toJsonString(pageItem), IndexNavigator.class);
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        IndexNavigator orginModel = (IndexNavigator) orgPageItem;
        IndexNavigator model = (IndexNavigator) pageItem;

        // update
        orginModel.setNaviLeftStyle(model.getNaviLeftStyle());
        orginModel.setNaviLeftAlign(model.getNaviLeftAlign());
        orginModel.setNaviLeftPhoto(model.getNaviLeftPhoto());
        orginModel.setNaviLeftText(model.getNaviLeftText());

        orginModel.setNaviRightStyle(model.getNaviRightStyle());
        orginModel.setNaviRightCustomerButton(model.getNaviRightCustomerButton());
        orginModel.setNaviRightPhoto(model.getNaviRightPhoto());
        orginModel.setSysfunctionResID(model.getSysfunctionResID());
        orginModel.setResDesc(model.getResDesc());

        orginModel.setIsNaviFloat(model.getIsNaviFloat());

        // 侧边栏
        orginModel.setHasSideBar(model.getHasSideBar());
        orginModel.setSideBar(model.getSideBar());
        orginModel.setIsVertical(model.getIsVertical());
        orginModel.setIsCustomerSideBarMenuIcon(model.getIsCustomerSideBarMenuIcon());
        orginModel.setSideBarOpenIcon(model.getSideBarOpenIcon());
        orginModel.setSideBarCloseIcon(model.getSideBarCloseIcon());
        orginModel.setSideBarTopStyle(model.getSideBarTopStyle());
        orginModel.setSideBarTopPhoto(model.getSideBarTopPhoto());
        orginModel.setSideBarButtonStyle(model.getSideBarButtonStyle());
        orginModel.setSideBarButtonList(model.getSideBarButtonList());
        orginModel.setSideBarContent(model.getSideBarContent());
        orginModel.setPublishState(model.getPublishState());
        orginModel.setMallIDList(model.getMallIDList());
        orginModel.setSideBarStyle4Content(model.getSideBarStyle4Content());

        return orginModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        IndexNavigator model = (IndexNavigator) pageItem;
        List<FunctionButton> itemList = model.getSideBarButtonList();
        List<ISysfunctionRes> iResList = model.getHasSideBar() && itemList != null 
                ? itemList.stream().map(t -> (ISysfunctionRes) t).collect(Collectors.toList()) 
                : new ArrayList<>();

        ISysfunctionRes modelIRes = (ISysfunctionRes) model;
        if (modelIRes != null) {
            iResList.add(0, modelIRes);
        }
        return iResList;
    }

    @Override
    protected List<Long> getOrgResIDList(IPageItem orgPageItem) {
        IndexNavigator model = (IndexNavigator) orgPageItem;
        if (model == null) {
            return null;
        }
        List<FunctionButton> itemList = model.getSideBarButtonList();
        List<Long> orgResIDList = model.getHasSideBar() && itemList != null 
                ? itemList.stream().map(t -> ((ISysfunctionRes) t).getSysfunctionResID()).collect(Collectors.toList()) 
                : new ArrayList<>();
        
        // navi right res
        orgResIDList.add(0, model.getSysfunctionResID());
        return orgResIDList;
    }
}
