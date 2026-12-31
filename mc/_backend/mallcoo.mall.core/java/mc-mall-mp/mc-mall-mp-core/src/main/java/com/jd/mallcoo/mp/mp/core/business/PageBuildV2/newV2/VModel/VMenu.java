package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;
import com.jd.mallcoo.mp.common.utils.JsonUtil;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 菜单组件 handler - 对应 .NET VPageItem(Menu)
 */
public class VMenu extends VPageItem {

    public VMenu(IPageItem pageItem) {
        super(pageItem);
    }

    @Override
    public void convertPubModel() {
        try {
            String json = JsonUtil.obj2String(pageItem);
            pageItem = JsonUtil.string2Obj(json, IndexMenu.class);
        } catch (Exception ignored) {
        }
    }

    @Override
    public IPageItem setData(IPageItem orgPageItem) {
        IndexMenu origin = (IndexMenu) orgPageItem;
        IndexMenu model = (IndexMenu) pageItem;

        origin.setIndexMenuStyle(model.getIndexMenuStyle());
        origin.setHasBackgroundPhoto(model.getHasBackgroundPhoto());
        origin.setBgChoise(model.getBgChoise());
        origin.setBgColor(model.getBgColor());
        origin.setButtonNumPerRow(model.getButtonNumPerRow());
        origin.setName(model.getName());
        origin.setPhoto(model.getPhoto());
        origin.setPhotoWidth(model.getPhotoWidth());
        origin.setPhotoHeight(model.getPhotoHeight());
        origin.setMenuItemList(model.getMenuItemList());
        origin.setPublishState(model.getPublishState());
        return origin;
    }

    @Override
    public List<ISysfunctionRes> getResList() {
        IndexMenu model = (IndexMenu) pageItem;
        List<MenuItem> itemList = model.getMenuItemList();
        if (itemList == null) return null;
        return itemList.stream().map(t -> (ISysfunctionRes) t).collect(Collectors.toList());
    }

    @Override
    public List<Long> getOrgResIDList(IPageItem orgPageItem) {
        IndexMenu model = (IndexMenu) orgPageItem;
        if (model == null || model.getMenuItemList() == null) return null;
        return model.getMenuItemList().stream()
                .map(t -> t.getSysfunctionResID()).collect(Collectors.toList());
    }
}
