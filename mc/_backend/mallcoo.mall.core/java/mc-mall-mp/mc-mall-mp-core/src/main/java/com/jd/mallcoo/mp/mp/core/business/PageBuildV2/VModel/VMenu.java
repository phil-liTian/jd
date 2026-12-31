package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 菜单页面项
 */
@Component
public class VMenu extends VPageItemV2 {

    public VMenu() {
    }

    public VMenu(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                 Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
    }

    @Override
    protected void convertPubModel() {
        IndexMenu original = (IndexMenu) pageItem;
        IndexMenu cloned = convertToObject(convertToJson(original), IndexMenu.class);
        pageItem = cloned;
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        IndexMenu originModel = (IndexMenu) orgPageItem;
        IndexMenu model = (IndexMenu) pageItem;

        originModel.setIndexMenuStyle(model.getIndexMenuStyle());
        originModel.setHasBackgroundPhoto(model.getHasBackgroundPhoto());
        originModel.setBgChoise(model.getBgChoise());
        originModel.setBgColor(model.getBgColor());
        originModel.setButtonNumPerRow(model.getButtonNumPerRow());
        originModel.setName(model.getName());
        originModel.setPhoto(model.getPhoto());
        originModel.setPhotoWidth(model.getPhotoWidth());
        originModel.setPhotoHeight(model.getPhotoHeight());
        originModel.setMenuItemList(model.getMenuItemList());
        originModel.setPublishState(model.getPublishState());

        return originModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        IndexMenu model = (IndexMenu) pageItem;
        List<MenuItem> itemList = model.getMenuItemList();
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
        IndexMenu model = (IndexMenu) orgPageItem;
        if (model == null) {
            return null;
        }
        List<MenuItem> itemList = model.getMenuItemList();
        if (itemList == null) {
            return null;
        }
        List<Long> orgResIDList = itemList.stream()
                .map(t -> t.getSysfunctionResID())
                .collect(Collectors.toList());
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