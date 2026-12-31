package com.jd.mallcoo.mp.mp.core.business.PageBuild;

import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageSideBar;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel.VPage;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel.VPageDraft;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Slf4j
@Component
public class PageBuilder {

    private long mallID;
    private long userID;
    private String userName;
    private PageJsonSettings settings;
    private String appId;

    private static final List<PageAsse> PAGE_ASSE_LIST = Arrays.asList(
            PageAsse.Member,
            PageAsse.LongGraph,
            PageAsse.DyLongGraph,
            PageAsse.Integral,
            PageAsse.Discount,
            PageAsse.Activity,
            PageAsse.GoodsFlow
    );

    @Autowired
    @org.springframework.beans.factory.annotation.Qualifier("pageBuildPublishBuilder")
    private PublishBuilder publishBuilder;

    public PageBuilder() {
    }

    public PageBuilder(long mallID, long userID, String userName, PageJsonSettings settings, String appId) {
        this.mallID = mallID;
        this.userID = userID;
        this.userName = userName;
        this.settings = settings;
        this.appId = appId;
    }

    public PageBuilder(long mallID, long userID, String userName, PageJsonSettings settings) {
        this(mallID, userID, userName, settings, "");
    }

    public VPageDraft saveDraft(String pageData, String strPageItemList, String resListData,
            String rowResListData, String bottomResListData, String userInfoResListData, boolean isPublish) {
        VPageDraft vPageDraft = preparePageDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, isPublish);
        vPageDraft.save();
        if (isPublish) {
            vPageDraft.setActive(vPageDraft.getPage().getMallID(), vPageDraft.getPage().getId(),
                    vPageDraft.getPage().getPlatForm(), vPageDraft.getPage().getPageType(), null, this.appId);
        }
        return vPageDraft;
    }

    public VPageDraft saveDraft(String pageData, String strPageItemList, String resListData,
            String rowResListData, String bottomResListData, String userInfoResListData) {
        return saveDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, false);
    }

    public Map<PlatForm, Long> copyAndSaveDraft(long mallID, long pageDraftID, String settingName, List<PlatForm> platForms) {
        VPage aVPageDraft = preparePageDraft(mallID, pageDraftID, false);
        VPageDraft vPageDraft = (VPageDraft) aVPageDraft;
        Map<PlatForm, Long> copyIdDict = new HashMap<>();
        for (PlatForm platForm : platForms) {
            copy(vPageDraft, settingName, platForm);
            vPageDraft.save(true);
            copyIdDict.put(platForm, vPageDraft.getPage().getId());
        }
        return copyIdDict;
    }

    public VPageDraft copyAndSaveDraftExt(long mallID, long pageDraftID, String settingName, PlatForm platForm) {
        VPage aVPageDraft = preparePageDraft(mallID, pageDraftID, false);
        VPageDraft vPageDraft = (VPageDraft) aVPageDraft;
        if (vPageDraft.getPage().getPlatForm() == PlatForm.WeiXinMini.getCode() &&
            vPageDraft.getPage().getPageType() == PageType.IndexPage.getCode()) {
            List<IPageItem> delExItemList = new ArrayList<>();
            for (IPageItem item : aVPageDraft.getExItemList()) {
                PageAsse pageAsse = PageAsse.fromcode(item.getPageAsse());
                if (pageAsse != null && PAGE_ASSE_LIST.contains(pageAsse)) {
                    delExItemList.add(item);
                }
            }
            if (!delExItemList.isEmpty()) {
                aVPageDraft.getExItemList().removeAll(delExItemList);
            }
        }
        copy(vPageDraft, settingName, platForm);
        vPageDraft.save(true);
        return vPageDraft;
    }

    private void copy(VPageDraft vPage, String settingName, PlatForm platForm) {
        IndexPage page = vPage.getPage();
        page.setId(0L);
        page.setPlatForm(platForm.getCode());
        page.setPageItemList(new ArrayList<>());
        page.setPageSettingName(settingName);
        page.setPublishState(0);
        page.setIsActive(false);
        page.setAppId(this.appId);
        if (page.getBottomMenu() != null) {
            page.getBottomMenu().setId(0L);
            page.getBottomMenu().setPageAsseID(0L);
        }

        List<IPageItem> exItemList = vPage.getExItemList();
        if (exItemList == null) {
            return;
        }
        for (IPageItem exItem : exItemList) {
            PageAsse pageAsse = PageAsse.fromcode(exItem.getPageAsse());
            if (pageAsse == PageAsse.Custom) {
                continue;
            }
            exItem.setPageAsseID(0L);
            if (exItem instanceof BasePageItem) {
                BasePageItem item = (BasePageItem) exItem;
                item.setId(0L);
                item.setPlatForm(platForm.getCode());
            }
        }
    }

    public VPage saveAndPublish(String pageData, String strPageItemList, String resListData,
            String rowResListData, String bottomResListData, String userInfoResListData,
            List<String> htmlList, String remark, boolean bLog) {
        boolean isPublish = true;
        VPageDraft vPageDraft = saveDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, isPublish);

        VPage vPage = preparePage(vPageDraft);
        vPage.save();

        if (bLog) {
            vPage.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, this.appId);

        return vPage;
    }

    public VPage saveAndPublish(String pageData, String strPageItemList, String resListData,
            String rowResListData, String bottomResListData, String userInfoResListData,
            List<String> htmlList, String remark) {
        return saveAndPublish(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, htmlList, remark, true);
    }

    public void publish(long mallID, long pageDraftID, List<String> htmlList, String remark,
            PlatForm syncPlatForm, String syncName, boolean bLog) {
        VPage aVPageDraft = preparePageDraft(mallID, pageDraftID, false);
        VPageDraft vPageDraft = (VPageDraft) aVPageDraft;
        if (syncPlatForm != null) {
            vPageDraft.getPage().setPlatForm(syncPlatForm.getCode());
        }
        Integer platForm = vPageDraft.getPage().getPlatForm();
        Integer platType = vPageDraft.getPage().getPageType();
        vPageDraft.setActive(mallID, pageDraftID, platForm, platType, syncName, this.appId);

        VPage vPage = preparePage(vPageDraft);
        vPage.save();

        if (bLog) {
            vPage.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, this.appId);
    }

    public void publish(long mallID, VPageDraft vPageDraft, List<String> htmlList, String remark,
            PlatForm syncPlatForm, String syncName, boolean bLog) {
        if (syncPlatForm != null) {
            vPageDraft.getPage().setPlatForm(syncPlatForm.getCode());
        }
        Integer platForm = vPageDraft.getPage().getPlatForm();
        Integer platType = vPageDraft.getPage().getPageType();
        vPageDraft.setActive(mallID, vPageDraft.getPage().getId(), platForm, platType, syncName, this.appId);

        VPage vPage = preparePage(vPageDraft);
        vPage.save();

        if (bLog) {
            vPage.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, this.appId);
    }

    private void setPageAsseID(List<IPageItem> exPageItemList) {
        if (exPageItemList == null) {
            return;
        }
        for (IPageItem pageItem : exPageItemList) {
            if (!(pageItem instanceof BasePageItem)) {
                continue;
            }
            BasePageItem item = (BasePageItem) pageItem;
            item.setPageAsseID(item.getId());
        }
    }

    private void fixPage(IndexPage page, List<IPageItem> exPageItemList) {
        if (page != null && page.getBottomMenu() != null && page.getBottomMenu().getPageAsse() == null) {
            page.getBottomMenu().setPageAsse(PageAsse.BottomMenu.getCode());
        }
        if (page != null && page.getPageType() == PageType.UCPage.getCode() && page.getUserInfo() != null &&
            (page.getUserInfo().getButtonList() == null || page.getUserInfo().getButtonList().isEmpty())) {
            page.getUserInfo().setButtonList(Arrays.asList(
                    new UserInfoButton() {{ setButtonType(UserInfoButtonType.FavorShop.getCode()); setDisplay(true); }},
                    new UserInfoButton() {{ setButtonType(UserInfoButtonType.Message.getCode()); setDisplay(true); }},
                    new UserInfoButton() {{ setButtonType(UserInfoButtonType.CheckIn.getCode()); setDisplay(true); }}
            ));
        }

        if (exPageItemList != null) {
            for (IPageItem pageItem : exPageItemList) {
                if (pageItem instanceof BasePageItem) {
                    BasePageItem basePageItem = (BasePageItem) pageItem;
                    basePageItem.setPlatForm(page.getPlatForm());
                    basePageItem.setPageType(page.getPageType());
                }
            }
        }
    }

    private void validData(IndexPage page) {
        if (page == null) {
            throw new RuntimeException("提交数据有误！(page null)");
        }
        if (page.getMallID() == null || page.getMallID() <= 0) {
            throw new RuntimeException("提交数据有误！(mallID)");
        }
        if (page.getPlatForm() == null || page.getPlatForm() == 0) {
            throw new RuntimeException("提交数据有误！(platform)");
        }
        if (page.getPageType() == null || page.getPageType() == 0) {
            throw new RuntimeException("提交数据有误！(pageType)");
        }
    }

    public VPageDraft preparePageDraft(String pageData, String strPageItemList, String resListData,
            String rowResListData, String bottomResListData, String userInfoResListData, boolean isPublish) {
        IndexPageDraft pageDraft = JsonUtil.string2Obj(pageData, IndexPageDraft.class);
        pageDraft.setPublishState(isPublish ? 1 : 0);
        List<IPageItem> exPageItemList = deserializePageItemList(strPageItemList);
        validData(pageDraft);

        setPageAsseID(exPageItemList);
        fixPage(pageDraft, exPageItemList);

        VPageDraft vPage = new VPageDraft(pageDraft, exPageItemList, mallID, userID, userName);
        vPage.initRes(resListData, rowResListData, bottomResListData, userInfoResListData);

        return vPage;
    }

    public VPage preparePageDraft(long mallID, long pageID, boolean isCopyDraft) {
        VPageDraft vp = new VPageDraft(null, null, mallID, userID, userName);
        VPage vPage = vp.getVPage(mallID, pageID);
        return vPage;
    }

    private VPage preparePage(VPageDraft vPageDraft) {
        List<IPageItem> delPageItemList = new ArrayList<>();
        IndexPage page = reUsePageItemID(vPageDraft, delPageItemList, this.appId);
        VPage vPage = new VPage(page, vPageDraft.getExItemList(), mallID, userID, userName);

        return vPage;
    }

    public VPage preparePage(long mallID, PlatForm platForm, PageType pageType) {
        VPage vp = new VPage(null, null, mallID, userID, userName);
        VPage vPage = vp.getVPage(mallID, platForm.getCode(), pageType.getCode());
        return vPage;
    }

    private IndexPage reUsePageItemID(VPageDraft vPageDraft, List<IPageItem> delPageItemList, String appId) {
        List<IPageItem> exItemList = vPageDraft.getExItemList();
        String pageJson = JsonUtil.obj2String(vPageDraft.getPage());
        IndexPage newPubPage = JsonUtil.string2Obj(pageJson, IndexPage.class);
        newPubPage.setId(0L);
        if (newPubPage.getPageItemList() != null) {
            newPubPage.getPageItemList().forEach(t -> t.setPageAsseID(0L));
        }
        if (exItemList != null) {
            for (IPageItem t : exItemList) {
                PageAsse pageAsse = PageAsse.fromcode(t.getPageAsse());
                if (pageAsse != PageAsse.Custom) {
                    t.setPageAsseID(0L);
                }
            }
        }

        IndexPage pubModel = null;
        if (pubModel != null) {
            newPubPage.setId(pubModel.getId());
            if (pubModel.getPageItemList() == null) {
                return newPubPage;
            }

            List<IPageItem> pubList = new ArrayList<>();
            pubList.addAll(pubModel.getPageItemList());
            if (exItemList != null) {
                for (IPageItem newOne : exItemList) {
                    if (pubList.isEmpty()) {
                        break;
                    }
                    PageAsse newOnePageAsse = PageAsse.fromcode(newOne.getPageAsse());
                    if (newOnePageAsse == PageAsse.Custom) {
                        continue;
                    }
                    IPageItem pubOne = null;
                    for (IPageItem t : pubList) {
                        if (t.getPageAsse() != null && t.getPageAsse().equals(newOne.getPageAsse())) {
                            pubOne = t;
                            break;
                        }
                    }
                    if (pubOne == null) {
                        continue;
                    }
                    if (pubOne.getPageAsseID() != null && pubOne.getPageAsseID() > 0) {
                        newOne.setPageAsseID(pubOne.getPageAsseID());
                    }
                    pubList.remove(pubOne);
                }
                delPageItemList.addAll(pubList);
            }
        }

        if (exItemList != null) {
            List<PageItem> pageItems = exItemList.stream()
                    .map(t -> new PageItem(t.getPageAsse(), t.getPageAsseID()))
                    .collect(Collectors.toList());
            newPubPage.setPageItemList(pageItems);

            for (IPageItem t : exItemList) {
                if (t instanceof BasePageItem) {
                    BasePageItem item = (BasePageItem) t;
                    item.setId(item.getPageAsseID());
                }
            }
        }
        return newPubPage;
    }

    private List<IPageItem> deserializePageItemList(String strPageItemList) {
        List<IPageItem> pageItemList = new ArrayList<>();
        try {
            ObjectMapper objectMapper = new ObjectMapper();
            JsonNode jArray = objectMapper.readTree(strPageItemList);
            for (JsonNode jToken : jArray) {
                IPageItem pageItem = null;

                int pageAsseCode = jToken.get("PageAsse").asInt();
                PageAsse pageAsse = PageAsse.fromcode(pageAsseCode);
                String jTokenStr = jToken.toString();

                switch (pageAsse) {
                    case Navigator:
                        IndexNavigatorDraft indexNavigatorDraft = JsonUtil.string2Obj(jTokenStr, IndexNavigatorDraft.class);
                        if (indexNavigatorDraft != null && indexNavigatorDraft.getHasSideBar() != null && indexNavigatorDraft.getHasSideBar() &&
                            indexNavigatorDraft.getSideBar() != null && indexNavigatorDraft.getSideBar() == PageSideBar.Style4.getCode()) {
                            indexNavigatorDraft.setSideBarStyle4Content(getMallByIDList(indexNavigatorDraft.getMallIDList()));
                            indexNavigatorDraft.setSideBarContent("");
                        }
                        pageItem = indexNavigatorDraft;
                        break;

                    case FocusPhotos:
                        pageItem = JsonUtil.string2Obj(jTokenStr, FocusPhotosDraft.class);
                        break;

                    case Menu:
                        pageItem = JsonUtil.string2Obj(jTokenStr, IndexMenuDraft.class);
                        break;

                    case Row:
                    case LongGraph:
                        pageItem = JsonUtil.string2Obj(jTokenStr, RowDraft.class);
                        break;

                    case Article:
                        pageItem = JsonUtil.string2Obj(jTokenStr, ArticlePageItemDraft.class);
                        break;

                    case Activity:
                    case Discount:
                    case Integral:
                    case Member:
                    case DyLongGraph:
                    case GoodsFlow:
                        FlowPageItemDraft pageItem1 = JsonUtil.string2Obj(jTokenStr, FlowPageItemDraft.class);
                        if (pageAsse == PageAsse.GoodsFlow) {
                            if (pageItem1.getProductDisplayStyle() == null || pageItem1.getProductDisplayStyle() == 0) {
                                pageItem1.setProductDisplayStyle(2);
                            }
                            if (pageItem1.getProductDataSource() == null || pageItem1.getProductDataSource() == 0) {
                                pageItem1.setProductDataSource(2);
                            }
                            if (pageItem1.getProductShowType() == null || pageItem1.getProductShowType() == 0) {
                                pageItem1.setProductShowType(2);
                            }
                        }
                        pageItem = pageItem1;
                        break;

                    case Custom:
                        pageItem = JsonUtil.string2Obj(jTokenStr, CustomPageItem.class);
                        break;

                    case UC_UserInfo:
                        pageItem = JsonUtil.string2Obj(jTokenStr, UserInfoPageItem.class);
                        break;

                    case UC_UserCard:
                        pageItem = JsonUtil.string2Obj(jTokenStr, UserCardPageItem.class);
                        break;

                    case UC_UserCardPlus:
                        pageItem = JsonUtil.string2Obj(jTokenStr, UserCardPlusPageItem.class);
                        break;

                    case Empty:
                        pageItem = JsonUtil.string2Obj(jTokenStr, EmptyPageItem.class);
                        break;

                    default:
                        continue;
                }

                if (pageItem != null) {
                    pageItemList.add(pageItem);
                }
            }
        } catch (Exception ex) {
            log.error("DeserializePageItemList error", ex);
            return new ArrayList<>();
        }

        return pageItemList;
    }

    private String getMallByIDList(List<Long> mallIdList) {
        return "[]";
    }
}