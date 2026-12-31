package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import lombok.extern.slf4j.Slf4j;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 菜单视图模型
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
public class VMenu extends VPageItem {

    public VMenu(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo, 
            long mallID, long userID, String userName, boolean isPubModel) {
        super(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
    }

    @Override
    protected void convertPubModel() {
        // TODO: 实现转换发布模型逻辑
        // pageItem = JsonUtil.parseObject(JsonUtil.toJsonString(pageItem), IndexMenu.class);
    }

    @Override
    protected IPageItem setData(IPageItem orgPageItem) {
        IndexMenu orginModel = (IndexMenu) orgPageItem;
        IndexMenu model = (IndexMenu) pageItem;

        orginModel.setIndexMenuStyle(model.getIndexMenuStyle());
        orginModel.setHasBackgroundPhoto(model.getHasBackgroundPhoto());

        orginModel.setButtonNumPerRow(model.getButtonNumPerRow());
        orginModel.setName(model.getName());
        orginModel.setPhoto(model.getPhoto());
        orginModel.setPhotoWidth(model.getPhotoWidth());
        orginModel.setPhotoHeight(model.getPhotoHeight());
        orginModel.setMenuItemList(model.getMenuItemList());

        orginModel.setPublishState(model.getPublishState());

        return orginModel;
    }

    @Override
    protected List<ISysfunctionRes> getResList() {
        IndexMenu model = (IndexMenu) pageItem;
        List<MenuItem> itemList = model.getMenuItemList();
        if (itemList == null) {
            return null;
        }
        return itemList.stream()
                .map(t -> (ISysfunctionRes) t)
                .collect(Collectors.toList());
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
        return itemList.stream()
                .map(t -> ((ISysfunctionRes) t).getSysfunctionResID())
                .collect(Collectors.toList());
    }
}
