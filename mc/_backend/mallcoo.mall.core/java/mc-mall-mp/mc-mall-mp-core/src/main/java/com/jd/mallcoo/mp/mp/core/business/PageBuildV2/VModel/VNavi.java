package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FunctionButton;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IndexNavigator;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 导航栏页面项
 */
@Component
public class VNavi extends VPageItemV2 {

    public VNavi() {
    }

    public VNavi(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                 Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        IndexNavigator original = (IndexNavigator) pageItem;
        IndexNavigator cloned = convertToObject(convertToJson(original), IndexNavigator.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        IndexNavigator originModel = (IndexNavigator) orgPageItem;
        IndexNavigator model = (IndexNavigator) pageItem;

        // update
        originModel.setNaviLeftStyle(model.getNaviLeftStyle());
        originModel.setNaviLeftAlign(model.getNaviLeftAlign());
        originModel.setNaviLeftPhoto(model.getNaviLeftPhoto());
        originModel.setNaviLeftText(model.getNaviLeftText());

        originModel.setNaviRightStyle(model.getNaviRightStyle());
        originModel.setNaviRightCustomerButton(model.getNaviRightCustomerButton());
        originModel.setNaviRightPhoto(model.getNaviRightPhoto());
        originModel.setSysfunctionResID(model.getSysfunctionResID());
        originModel.setResDesc(model.getResDesc());

        originModel.setIsNaviFloat(model.getIsNaviFloat());

        // 侧边栏
        originModel.setHasSideBar(model.getHasSideBar());
        originModel.setSideBar(model.getSideBar());
        originModel.setIsVertical(model.getIsVertical());
        originModel.setIsCustomerSideBarMenuIcon(model.getIsCustomerSideBarMenuIcon());
        originModel.setSideBarOpenIcon(model.getSideBarOpenIcon());
        originModel.setSideBarCloseIcon(model.getSideBarCloseIcon());
        originModel.setSideBarTopStyle(model.getSideBarTopStyle());
        originModel.setSideBarTopPhoto(model.getSideBarTopPhoto());
        originModel.setSideBarButtonStyle(model.getSideBarButtonStyle());
        originModel.setSideBarButtonList(model.getSideBarButtonList());
        originModel.setSideBarContent(model.getSideBarContent());
        originModel.setPublishState(model.getPublishState());
        originModel.setMallIDList(model.getMallIDList());
        originModel.setSideBarStyle4Content(model.getSideBarStyle4Content());

        return originModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        IndexNavigator model = (IndexNavigator) pageItem;
        List<FunctionButton> itemList = model.getSideBarButtonList();
        List<ISysfunctionRes> iResList = Boolean.TRUE.equals(model.getHasSideBar()) && itemList != null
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
        List<Long> orgResIDList = Boolean.TRUE.equals(model.getHasSideBar()) && itemList != null
                ? itemList.stream().map(t -> t.getSysfunctionResID()).collect(Collectors.toList())
                : new ArrayList<>();

        // navi right res
        orgResIDList.add(0, model.getSysfunctionResID());
        return orgResIDList;
    }

    private String convertToJson(Object obj) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().writeValueAsString(obj);
        } catch (Exception e) {
            return "{}";
        }
    }

    private <T> T convertToObject(String json, Class<T> clazz) {
        try {
            return new com.fasterxml.jackson.databind.ObjectMapper().readValue(json, clazz);
        } catch (Exception e) {
            return null;
        }
    }
}