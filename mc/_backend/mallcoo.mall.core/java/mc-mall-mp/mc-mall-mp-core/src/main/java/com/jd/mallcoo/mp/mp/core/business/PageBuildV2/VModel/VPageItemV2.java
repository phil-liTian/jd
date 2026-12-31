package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;

import com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import lombok.Getter;
import lombok.Setter;
import lombok.extern.slf4j.Slf4j;

import java.util.ArrayList;
import java.util.List;

/**
 * 页面项基类 - 改造为通过构造器注入SysfuncBusiness
 */
@Slf4j
@Getter
@Setter
public abstract class VPageItemV2 {

    /**
     * 草稿仓储或线上仓储
     */
    protected IBaseETRepo repo;

    protected List<SysfunctionRes> sysResList = new ArrayList<>();

    protected Boolean isPubModel;

    public Boolean isCopyDraft;

    protected Long mallID;

    protected Long userID;

    protected String userName;

    public IPageItem pageItem;

    /**
     * 系统功能业务类 - 通过构造器注入
     */
    protected final SysfuncBusiness sysfuncBusiness;

    public VPageItemV2() {
        this.sysfuncBusiness = null; // 默认值，供子类调用
    }

    public VPageItemV2(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo,
                       Long mallID, Long userID, String userName, Boolean isPubModel, SysfuncBusiness sysfuncBusiness) {
        this.pageItem = pageItem;
        this.repo = repo;
        this.mallID = mallID;
        this.userID = userID;
        this.userName = userName;
        this.isPubModel = isPubModel;
        this.sysfuncBusiness = sysfuncBusiness;

        initSysResList(sysResList);
    }

    /**
     * 更新
     */
    public void update() {
        Object bson = setData();
        if (isPubModel && pageItem instanceof IDraft) {
            convertPubModel();
        }
        BaseCommonEntity model = pageItem instanceof BaseCommonEntity ? (BaseCommonEntity) pageItem : null;
        if (model == null) {
            return;
        }
        try {
            repo.updateOne(model, bson, userID, userName);
        } catch (Exception ex) {
            log.error("Update page item error", ex);
        }
    }

    /**
     * 防止db保存_t字段
     */
    protected void convertPubModel() {
    }

    protected void initSysResList(List<SysfunctionRes> sysResList) {
        if (sysResList == null || sysResList.isEmpty()) {
            return;
        }

        List<ISysfunctionRes> itemList = getResList();
        int count = itemList != null ? itemList.size() : 0;
        if (count > sysResList.size()) {
            return;
        }

        this.sysResList.addAll(sysResList.subList(0, count));
        sysResList.subList(0, count).clear();
    }

    /**
     * 返回变更后的原组件orgPageItem
     */
    protected IPageItem setData(IPageItem orgPageItem) {
        return orgPageItem;
    }

    private IPageItem setCommonData(IPageItem orgPageItem) {
        if (!(pageItem instanceof BasePageItem) || !(orgPageItem instanceof BasePageItem)) {
            return orgPageItem;
        }

        BasePageItem basePageItem = (BasePageItem) pageItem;
        BasePageItem baseOrgPageItem = (BasePageItem) orgPageItem;

        baseOrgPageItem.setPageAsseID(basePageItem.getPageAsseID());

        // style
        baseOrgPageItem.setBgPhoto(basePageItem.getBgPhoto());
        baseOrgPageItem.setBgColor(basePageItem.getBgColor());
        baseOrgPageItem.setFontColor(basePageItem.getFontColor());
        baseOrgPageItem.setMarginTop(basePageItem.getMarginTop());
        baseOrgPageItem.setMarginLeft(basePageItem.getMarginLeft());
        baseOrgPageItem.setMarginRight(basePageItem.getMarginRight());

        return orgPageItem;
    }

    protected List<ISysfunctionRes> getResList() {
        return null;
    }

    protected List<Long> getOrgResIDList(IPageItem orgPageItem) {
        return null;
    }

    private Object setData() {
        Object bson = null;
        IPageItem orgPageItem = null;
        if (pageItem.getPageAsseID() != null && pageItem.getPageAsseID() > 0) {
            Object originModel = repo.getOne(pageItem.getPageAsseID());
            orgPageItem = originModel instanceof IPageItem ? (IPageItem) originModel : null;
            if (orgPageItem != null && orgPageItem.getPageAsse() == PageAsse.Menu.getCode()) {
                IndexMenu orgMenu = (IndexMenu) orgPageItem;
                IndexMenu currentMenu = (IndexMenu) pageItem;
                orgMenu.setRevealEffect(currentMenu.getRevealEffect());
                orgMenu.setRevealRows(currentMenu.getRevealRows());
                orgMenu.setBgChoise(currentMenu.getBgChoise());
                orgMenu.setBgColor(currentMenu.getBgColor());
                if (currentMenu.getIndexMenuStyle() == IndexMenuStyle.OneLevel_NRows.getCode() ||
                    currentMenu.getIndexMenuStyle() == IndexMenuStyle.TwoLevel_LeftRight.getCode() ||
                    currentMenu.getIndexMenuStyle() == IndexMenuStyle.TwoLevel_UpDown.getCode()) {
                    orgMenu.setRevealEffect(1);
                    orgMenu.setRevealRows(0);
                }
            }
            if (orgPageItem == null) {
                return bson;
            }
            bson = originModel;

            setSysRes(orgPageItem);
            IPageItem chgOrgPageItem = setData(orgPageItem);
            chgOrgPageItem = setCommonData(chgOrgPageItem);

            pageItem = chgOrgPageItem;
        } else {
            setSysRes(null);
        }
        return bson;
    }

    // region SysRes

    private void updateSysRes() {
        List<ISysfunctionRes> itemList = getResList();
        if (sysfuncBusiness != null) {
            sysfuncBusiness.dealRes(mallID, itemList, sysResList, userID, userName);
        }
    }

    /**
     * 复制草稿中的资源进行发布
     */
    private void copySysRes(IPageItem orgPageItem) {
        List<ISysfunctionRes> itemList = getResList();
        List<Long> orgResIDList = getOrgResIDList(orgPageItem);
        if (sysfuncBusiness != null) {
            sysfuncBusiness.copyRes(itemList, orgResIDList, userID, userName);
        }
    }

    /**
     * 从草稿复制新草稿，将原资源复制新建一份（注意:新旧资源id不能一样）
     */
    private void copyNewRes() {
        List<ISysfunctionRes> itemList = getResList();
        List<Long> srcResIDList = getOrgResIDList(pageItem);
        if (sysfuncBusiness != null) {
            sysfuncBusiness.copyNewRes(itemList, srcResIDList, userID, userName);
        }
    }

    protected void setSysRes(IPageItem orgPageItem) {
        if (isPubModel) {
            copySysRes(orgPageItem);
        } else {
            if (isCopyDraft) {
                copyNewRes();
            } else {
                updateSysRes();
            }
        }
    }
}