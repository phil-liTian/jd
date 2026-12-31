package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageLog;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Scope;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.function.BiFunction;
import java.util.stream.Collectors;

@Slf4j
@Component
@Scope("prototype")
public class VPage {

    protected IndexPage page;
    protected List<IPageItem> exItemList;

    private long mallID;
    private long userID;
    private String userName;
    private LocalDateTime updateTime;

    private List<SysfunctionRes> sysResList;
    private List<SysfunctionRes> rowResList;
    private List<SysfunctionRes> bottomResList;
    private List<SysfunctionRes> userInfoResList;

    protected IndexPageRepo pageRepo;
    protected Map<PageAsse, Object> itemRepoDict;

    @Autowired
    private RowRepo rowRepo;
    @Autowired
    private IndexNavigatorRepo naviRepo;
    @Autowired
    private FocusPhotosRepo fpRepo;
    @Autowired
    private IndexMenuRepo menuRepo;
    @Autowired
    private ArticlePageItemRepo articlePageItemRepo;
    @Autowired
    private CustomPageItemRepo customPageItemRepo;
    @Autowired
    private FlowPageItemRepo flowPageItemRepo;
    @Autowired
    private IndexPageLogRepo pageLogRepo;
    @Autowired
    private VPageItemFactory vPageItemFactory;

    public VPage() {
    }

    public VPage(IndexPage page, List<IPageItem> pageItemList, long mallID, long userID, String userName, LocalDateTime updateTime) {
        this.page = page;
        this.exItemList = pageItemList;
        this.userID = userID;
        this.userName = userName;
        this.updateTime = updateTime;
        this.mallID = mallID;
        initRepo();
    }

    public VPage(IndexPage page, List<IPageItem> pageItemList, long mallID, long userID, String userName) {
        this(page, pageItemList, mallID, userID, userName, null);
    }

    public boolean getIsPubModel() {
        return true;
    }

    public List<SysfunctionRes> getSysResList() {
        return sysResList;
    }

    public void setSysResList(List<SysfunctionRes> sysResList) {
        this.sysResList = sysResList;
    }

    public List<SysfunctionRes> getRowResList() {
        return rowResList;
    }

    public void setRowResList(List<SysfunctionRes> rowResList) {
        this.rowResList = rowResList;
    }

    public List<SysfunctionRes> getBottomResList() {
        return bottomResList;
    }

    public void setBottomResList(List<SysfunctionRes> bottomResList) {
        this.bottomResList = bottomResList;
    }

    public List<SysfunctionRes> getUserInfoResList() {
        return userInfoResList;
    }

    public void setUserInfoResList(List<SysfunctionRes> userInfoResList) {
        this.userInfoResList = userInfoResList;
    }

    public IndexPage getPage() {
        return page;
    }

    public void setPage(IndexPage page) {
        this.page = page;
    }

    public List<IPageItem> getExItemList() {
        return exItemList;
    }

    public void setExItemList(List<IPageItem> exItemList) {
        this.exItemList = exItemList;
    }

    public VPage getVPage(long mallID, long pageID) {
        IndexPage p = pageRepo.get(pageID);
        if (p == null || !p.getMallID().equals(this.mallID)) {
            return null;
        }
        return getVPage(p);
    }

    public VPage getVPage(long mallID, Integer platForm, Integer pageType) {
        IndexPage p = pageRepo.getByMallIdAndPlatFormAndPageType(mallID, platForm, pageType);
        return getVPage(p);
    }

    private void fixPage(IndexPage p) {
        if (p == null) {
            return;
        }
        if (p.getBottomMenu() != null && (p.getBottomMenu().getPageAsse() == null || p.getBottomMenu().getPageAsse() == 0)) {
            p.getBottomMenu().setPageAsse(PageAsse.BottomMenu.getCode());
        }
        if (p.getPageType() != null && p.getPageType() == PageType.UCPage.getCode() && p.getUserInfo() != null) {
            if (p.getUserInfo().getButtonList() == null || p.getUserInfo().getButtonList().isEmpty()) {
                List<UserInfoButton> buttons = Arrays.asList(
                    new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true),
                    new UserInfoButton(UserInfoButtonType.Message.getCode(), true),
                    new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true)
                );
                p.getUserInfo().setButtonList(buttons);
            }
        }
    }

    private VPage getVPage(IndexPage p) {
        List<IPageItem> exPageItemList = new ArrayList<>();
        if (p == null) {
            this.page = p;
            this.exItemList = exPageItemList;
            return this;
        }

        fixPage(p);

        List<PageItem> pageItemList = p.getPageItemList();
        if (pageItemList != null) {
            for (PageItem pageItem : pageItemList) {
                IPageItem iPageItem = null;
                PageAsse pageAsse = CommonEnum.getEnum(pageItem.getPageAsse(), PageAsse.class);

                if (pageAsse == PageAsse.UC_UserInfo) {
                    iPageItem = p.getUserInfo();
                } else if (pageAsse == PageAsse.UC_UserCard) {
                    iPageItem = p.getUserCard();
                } else if (pageAsse == PageAsse.UC_UserCardPlus) {
                    iPageItem = p.getUserCardPlus();
                } else if (pageAsse == PageAsse.UC_ECommerce) {
                    iPageItem = p.getECommerce();
                } else if (pageAsse == PageAsse.Empty) {
                    List<EmptyPageItem> emptyItems = p.getEmptyPageItems();
                    if (emptyItems != null) {
                        iPageItem = emptyItems.stream()
                            .filter(t -> t.getPageAsseID() != null && t.getPageAsseID().equals(pageItem.getPageAsseID()))
                            .findFirst()
                            .orElse(null);
                    }
                } else {
                    Object itemRepo = getItemRepo(pageAsse);
                    if (itemRepo == null || pageItem.getPageAsseID() == null || pageItem.getPageAsseID() <= 0) {
                        continue;
                    }
                    iPageItem = getOneFromRepo(itemRepo, pageItem.getPageAsseID());
                    if (iPageItem == null) {
                        continue;
                    }
                    if (pageAsse == PageAsse.Custom && (iPageItem.getPageAsseID() == null || iPageItem.getPageAsseID() == 0)) {
                        iPageItem.setPageAsseID(pageItem.getPageAsseID());
                    }
                }

                if (iPageItem == null) {
                    continue;
                }
                if (iPageItem.getPageAsse() == null || iPageItem.getPageAsse() == 0) {
                    iPageItem.setPageAsse(pageItem.getPageAsse());
                }
                exPageItemList.add(iPageItem);
            }
        }

        this.page = p;
        this.exItemList = exPageItemList;
        return this;
    }

    @SuppressWarnings("unchecked")
    private IPageItem getOneFromRepo(Object repo, Long id) {
        try {
            if (repo instanceof SPMallBaseRepository) {
                SPMallBaseRepository<Object, Long> baseRepo = (SPMallBaseRepository<Object, Long>) repo;
                Object entity = baseRepo.findById(id);
                if (entity instanceof IPageItem) {
                    return (IPageItem) entity;
                }
            }
        } catch (Exception e) {
            log.error("getOneFromRepo error", e);
        }
        return null;
    }

    public void save(boolean isCopyDraft) {
        updateItems(isCopyDraft);
        updateBottomMenu(isCopyDraft);
        saveContainer();
    }

    public void save() {
        save(false);
    }

    public void setFinalUrl(BiFunction<Long, List<Long>, Map<Long, Object>> urlHandler) {
        List<IPageItem> exPageItemList = this.exItemList;
        if (exPageItemList == null) {
            return;
        }
        for (IPageItem pageItem : exPageItemList) {
            VPageItem vPageItem = getVPageItem(pageItem, false);
            if (vPageItem == null || vPageItem.getPageItem() == null) {
                continue;
            }
            if (!(vPageItem.getPageItem() instanceof BaseCommonEntity)) {
                continue;
            }
            vPageItem.setFinalUrl(urlHandler);
        }
    }

    public void addPageLog(IndexPage p, String remark) {
        IndexPageLog modelLog = convertToLog(p);
        if (modelLog != null) {
            modelLog.setId(null);
            modelLog.setRemark(remark);
            pageLogRepo.insert(modelLog);
        }
    }

    private IndexPageLog convertToLog(IndexPage p) {
        if (p == null) {
            return null;
        }
        IndexPageLog log = new IndexPageLog();
        log.setMallID(p.getMallID());
        log.setPlatForm(p.getPlatForm());
        log.setPageType(p.getPageType());
        log.setPageTemplateStyle(p.getPageTemplateStyle());
        log.setPageSettingName(p.getPageSettingName());
        log.setGlobalSetting(p.getGlobalSetting());
        log.setThirdIndexUrl(p.getThirdIndexUrl());
        log.setPageItemList(p.getPageItemList());
        log.setBottomMenu(p.getBottomMenu());
        log.setUserInfo(p.getUserInfo());
        log.setUserCard(p.getUserCard());
        log.setUserCardPlus(p.getUserCardPlus());
        log.setECommerce(p.getECommerce());
        log.setEmptyPageItems(p.getEmptyPageItems());
        log.setPublishState(p.getPublishState());
        log.setMallName(p.getMallName());
        log.setAppId(p.getAppId());
        return log;
    }

    protected void initRepo() {
        if (itemRepoDict == null) {
            itemRepoDict = new HashMap<>();
            itemRepoDict.put(PageAsse.Row, rowRepo);
            itemRepoDict.put(PageAsse.Navigator, naviRepo);
            itemRepoDict.put(PageAsse.FocusPhotos, fpRepo);
            itemRepoDict.put(PageAsse.Menu, menuRepo);
            itemRepoDict.put(PageAsse.Article, articlePageItemRepo);
            itemRepoDict.put(PageAsse.Custom, customPageItemRepo);
            itemRepoDict.put(PageAsse.Activity, flowPageItemRepo);
            itemRepoDict.put(PageAsse.Discount, flowPageItemRepo);
            itemRepoDict.put(PageAsse.Integral, flowPageItemRepo);
            itemRepoDict.put(PageAsse.LongGraph, rowRepo);
            itemRepoDict.put(PageAsse.Member, flowPageItemRepo);
            itemRepoDict.put(PageAsse.DyLongGraph, flowPageItemRepo);
            itemRepoDict.put(PageAsse.GoodsFlow, flowPageItemRepo);
        }
    }

    public void saveContainer() {
        setContainerEmptyPageItems();
        
        if (exItemList != null) {
            page.setUserInfo((UserInfoPageItem) exItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.UC_UserInfo.getCode())
                .findFirst().orElse(null));
            page.setUserCard((UserCardPageItem) exItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.UC_UserCard.getCode())
                .findFirst().orElse(null));
            page.setUserCardPlus((UserCardPlusPageItem) exItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.UC_UserCardPlus.getCode())
                .findFirst().orElse(null));
            page.setECommerce((ECommercePageItem) exItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.UC_ECommerce.getCode())
                .findFirst().orElse(null));
        }

        if (page.getId() != null && page.getId() > 0) {
            IndexPage originModel = pageRepo.getById(page.getId());
            if (originModel == null) {
                return;
            }
            setContainerData(originModel);
        }

        pageRepo.updateOne(page,page.getId(), userID, userName);
    }

    public void updateItems(boolean isCopyDraft) {
        List<IPageItem> exPageItemList = this.exItemList;
        if (exPageItemList == null) {
            return;
        }

        IndexPage orgPage = pageRepo.getById(page.getId());
        UserInfoPageItem userInfoOrgPageItem = orgPage != null ? orgPage.getUserInfo() : null;

        List<PageItem> pageItemList = new ArrayList<>();
        for (IPageItem pageItem : exPageItemList) {
            VPageItem vPageItem = getVPageItem(pageItem, isCopyDraft);
            if (vPageItem == null || vPageItem.getPageItem() == null) {
                continue;
            }
            if (!(vPageItem.getPageItem() instanceof BaseCommonEntity)) {
                continue;
            }
            PageAsse pageAsse = CommonEnum.getEnum(pageItem.getPageAsse(), PageAsse.class);
            if (pageAsse == PageAsse.UC_UserInfo && vPageItem instanceof VUserInfo) {
                ((VUserInfo) vPageItem).setOrgPageItem(userInfoOrgPageItem);
            }
            vPageItem.update();
            
            BaseCommonEntity entity = (BaseCommonEntity) vPageItem.getPageItem();
            pageItemList.add(new PageItem(vPageItem.getPageItem().getPageAsse(), entity.getId()));
        }

        page.setPageItemList(pageItemList);
    }

    private void updateBottomMenu(boolean isCopyDraft) {
        BottomMenu bottomMenu = page.getBottomMenu();
        if (bottomMenu == null) {
            return;
        }
        VPageItem vPageItem = getVPageItem(bottomMenu, isCopyDraft);
        if (vPageItem != null) {
            vPageItem.update();
        }
    }

    private void setContainerEmptyPageItems() {
        List<IPageItem> exPageItemList = this.exItemList;
        if (exPageItemList == null) {
            return;
        }

        List<EmptyPageItem> emptyPageItems = exPageItemList.stream()
            .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Empty.getCode())
            .map(t -> (EmptyPageItem) t)
            .collect(Collectors.toList());
        
        page.setEmptyPageItems(emptyPageItems);
        int i = 0;
        for (EmptyPageItem item : emptyPageItems) {
            item.setPageAsseID((long) ++i);
        }

        List<PageItem> pageItemList = page.getPageItemList();
        if (pageItemList != null) {
            List<PageItem> simpleEmptyItems = pageItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Empty.getCode())
                .collect(Collectors.toList());
            int j = 0;
            for (PageItem item : simpleEmptyItems) {
                item.setPageAsseID((long) ++j);
            }
        }
    }

    private void setContainerData(IndexPage originModel) {
        originModel.setPageTemplateStyle(page.getPageTemplateStyle());
        originModel.setPageSettingName(page.getPageSettingName());
        originModel.setGlobalSetting(page.getGlobalSetting());
        originModel.setThirdIndexUrl(page.getThirdIndexUrl());
        originModel.setPageItemList(page.getPageItemList());
        originModel.setBottomMenu(page.getBottomMenu());
        originModel.setUserInfo(page.getUserInfo());
        originModel.setUserCard(page.getUserCard());
        originModel.setUserCardPlus(page.getUserCardPlus());
        originModel.setECommerce(page.getECommerce());
        originModel.setEmptyPageItems(page.getEmptyPageItems());
        originModel.setPublishState(page.getPublishState());
        if (page.getPublishState() != null && page.getPublishState() == 1) {
            originModel.setIsActive(true);
        }
        this.page = originModel;
    }

    private Object getItemRepo(PageAsse pageAsse) {
        if (itemRepoDict == null) {
            return null;
        }
        return itemRepoDict.get(pageAsse);
    }

    private VPageItem getVPageItem(IPageItem pageItem, boolean isCopyDraft) {
        if (pageItem == null || pageItem.getPageAsse() == null) {
            return null;
        }
        boolean isPubModel = getIsPubModel();
        PageAsse pageAsse = CommonEnum.getEnum(pageItem.getPageAsse(), PageAsse.class);
        Object repo = getItemRepo(pageAsse);

        return vPageItemFactory.getVPageItem(pageItem, repo, sysResList, rowResList, bottomResList, userInfoResList,
            mallID, userID, userName, isPubModel, null, isCopyDraft);
    }

    private VPageItem getVPageItem(BottomMenu bottomMenu, boolean isCopyDraft) {
        if (bottomMenu == null) {
            return null;
        }
        IndexPage orgPage = pageRepo.getById(page.getId());
        BottomMenu orgPageItem = orgPage != null ? orgPage.getBottomMenu() : null;

        boolean isPubModel = getIsPubModel();
        PageAsse pageAsse = CommonEnum.getEnum(bottomMenu.getPageAsse(), PageAsse.class);
        Object repo = getItemRepo(pageAsse);
        
        return new VBottomMenu(bottomMenu, orgPageItem, bottomResList, repo, mallID, userID, userName, isPubModel, isCopyDraft);
    }
}
