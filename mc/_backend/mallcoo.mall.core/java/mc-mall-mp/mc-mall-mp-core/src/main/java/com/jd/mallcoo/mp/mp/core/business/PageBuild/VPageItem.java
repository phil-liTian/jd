package com.jd.mallcoo.mp.mp.core.business.PageBuild;

import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IDraft;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import lombok.Getter;
import lombok.Setter;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.function.BiFunction;
import java.util.stream.Collectors;

@Slf4j
@Getter
@Setter
public abstract class VPageItem {

    protected Object repo;
    protected List<SysfunctionRes> sysResList = new ArrayList<>();
    protected boolean isPubModel;
    protected boolean isCopyDraft;
    protected long mallID;
    protected long userID;
    protected String userName;

    protected IPageItem pageItem;

    @Autowired
    protected SysfuncBusiness sysfuncBusiness;

    public VPageItem() {
    }

    public VPageItem(IPageItem pageItem, List<SysfunctionRes> sysResList, Object repo,
            long mallID, long userID, String userName, boolean isPubModel) {
        this.pageItem = pageItem;
        this.repo = repo;
        this.mallID = mallID;
        this.userID = userID;
        this.userName = userName;
        this.isPubModel = isPubModel;
        initSysResList(sysResList);
    }

    public void update() {
        Object bson = setData();
        if (isPubModel && pageItem instanceof IDraft) {
            convertPubModel();
        }
        if (!(pageItem instanceof BaseCommonEntity)) {
            return;
        }
        BaseCommonEntity model = (BaseCommonEntity) pageItem;
        if (repo instanceof IBaseETRepo) {
            ((IBaseETRepo) repo).updateOne(model, bson, userID, userName);
        }
    }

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
            if (repo instanceof IBaseETRepo) {
                Object originModel = ((IBaseETRepo) repo).getOne(pageItem.getPageAsseID());
                orgPageItem = originModel instanceof IPageItem ? (IPageItem) originModel : null;
                if (orgPageItem == null) {
                    return bson;
                }
                bson = originModel;

                setSysRes(orgPageItem);
                IPageItem chgOrgPageItem = setData(orgPageItem);
                chgOrgPageItem = setCommonData(chgOrgPageItem);

                pageItem = chgOrgPageItem;
            }
        } else {
            setSysRes(null);
        }
        return bson;
    }

    private void updateSysRes() {
        List<ISysfunctionRes> itemList = getResList();
        if (sysfuncBusiness != null) {
            sysfuncBusiness.dealRes(mallID, itemList, sysResList, userID, userName);
        }
    }

    private void copySysRes(IPageItem orgPageItem) {
        List<ISysfunctionRes> itemList = getResList();
        List<Long> orgResIDList = getOrgResIDList(orgPageItem);
        if (sysfuncBusiness != null) {
            sysfuncBusiness.copyRes(itemList, orgResIDList, userID, userName);
        }
    }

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

    @SuppressWarnings("unchecked")
    public void setFinalUrl(BiFunction<Long, List<Long>, Map<Long, Object>> urlHandler) {
        List<ISysfunctionRes> resList = getResList();
        if (resList == null) {
            return;
        }

        List<Long> resIDs = resList.stream()
                .filter(t -> t.getSysfunctionResID() != null && t.getSysfunctionResID() > 0)
                .map(ISysfunctionRes::getSysfunctionResID)
                .distinct()
                .collect(Collectors.toList());

        if (resIDs.isEmpty()) {
            return;
        }

        Map<Long, Object> urlDict = urlHandler.apply(mallID, resIDs);
        if (urlDict == null) {
            return;
        }

        for (ISysfunctionRes res : resList) {
            if (res.getSysfunctionResID() == null || !urlDict.containsKey(res.getSysfunctionResID())) {
                res.setUrl("");
                res.setTarOption(null);
                continue;
            }
            Object tuple = urlDict.get(res.getSysfunctionResID());
            if (tuple instanceof Object[]) {
                Object[] arr = (Object[]) tuple;
                if (arr.length >= 3) {
                    res.setUrl(arr[1] != null ? arr[1].toString() : "");
                    res.setTarOption(arr[2] != null ? ((MSysfunctionList) arr[2]).getCode() : null);
                } else if (arr.length >= 2) {
                    res.setUrl(arr[1] != null ? arr[1].toString() : "");
                }
            }
        }
    }
}
