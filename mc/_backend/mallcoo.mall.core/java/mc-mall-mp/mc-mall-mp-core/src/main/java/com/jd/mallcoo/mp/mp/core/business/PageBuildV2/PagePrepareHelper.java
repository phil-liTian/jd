package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.SerializationFeature;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageSideBar;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.PageDraftService;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.PagePublishService;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageContext;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4LocModel;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModel;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4Model;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.IndexPageRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 页面准备帮助类 - 改造为使用PageBuildServiceV2
 */
@Component
public class PagePrepareHelper {

    private static final ObjectMapper objectMapper;
    static {
        JavaTimeModule javaTimeModule = new JavaTimeModule();
        javaTimeModule.addDeserializer(LocalDateTime.class,
                new LocalDateTimeDeserializer(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        objectMapper = new ObjectMapper()
                .configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false)
                .configure(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS, false)
                .registerModule(javaTimeModule);
    }

    @Autowired
    private IndexPageRepo pageRepo;

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private PageDraftService pageDraftService;

    @Autowired
    private PagePublishService pagePublishService;

    private static final List<PageAsse> PAGE_ASSE_LIST = Arrays.asList(
            PageAsse.Member, PageAsse.LongGraph, PageAsse.DyLongGraph,
            PageAsse.Integral, PageAsse.Discount, PageAsse.Activity, PageAsse.GoodsFlow
    );

    public VPageDraftV2 preparePageDraft(String pageData, String strPageItemList, String resListData,
                                         String rowResListData, String bottomResListData, String userInfoResListData,
                                         boolean isPublish, boolean isNew, boolean isAddMall,
                                         Long mallID, Long userID, String userName, String appId) {
        return preparePageDraft(pageData, strPageItemList, resListData, rowResListData,
                bottomResListData, userInfoResListData, isPublish, isNew, isAddMall, 0L, 0L, mallID, userID, userName, appId);
    }

    public VPageDraftV2 preparePageDraft(String pageData, String strPageItemList, String resListData,
                                         String rowResListData, String bottomResListData, String userInfoResListData,
                                         boolean isPublish, boolean isNew, boolean isAddMall,
                                         long pageId, long buoySysid,
                                         Long mallID, Long userID, String userName, String appId) {
        IndexPageDraft pageDraft = JSON.parseObject(pageData, IndexPageDraft.class);

        if (pageDraft.getBuoy() != null && pageDraft.getBuoy().getBuoyMenuItem() != null
                && pageDraft.getBuoy().getBuoyMenuItem().getSysfunctionResID() != null
                && pageDraft.getBuoy().getBuoyMenuItem().getSysfunctionResID() < 1) {
            pageDraft.getBuoy().getBuoyMenuItem().setSysfunctionResID(buoySysid);
        }

        pageDraft.setVerson(2);
        if (pageDraft.getId() == null || pageDraft.getId() < 1) {
            if (!isAddMall) {
                pageDraft.setPageType(PageType.None.getCode());
            }
            pageDraft.setIsActive(false);
        }
        if (pageDraft.getId() == null || pageDraft.getId() < 1) {
            pageDraft.setId(pageId);
        }
        pageDraft.setPublishState(isPublish ? 1 : 0);
        pageDraft.setDraftID(pageDraft.getId());

        List<IPageItem> exPageItemList = deserializePageItemList(strPageItemList, buoySysid);

        validData(pageDraft);

        setPageAsseID(exPageItemList);
        fixPage(pageDraft, exPageItemList, isNew);

        VPageDraftV2 vPage = new VPageDraftV2(pageDraft, exPageItemList, mallID, userID, userName);
        // vPage.initRes(resListData, rowResListData, bottomResListData, userInfoResListData); // 不再使用

        return vPage;
    }

    /**
     * @deprecated 请使用 pageDraftService.getDraftPage() 代替
     */
    @Deprecated
    public VPageV2 preparePageDraft(Long mallID, Long pageID, Long userID, String userName) {
        return pageDraftService.getDraftPage(mallID, pageID);
    }

    /**
     * @deprecated 请使用 pageDraftService 代替
     */
    @Deprecated
    public VPageV2 preparePage(VPageDraftV2 vPageDraft, Long mallID, Long userID, String userName, String appId) {
        List<IPageItem> delPageItemList = new ArrayList<>();
        IndexPage page = reUsePageItemID(vPageDraft, delPageItemList, appId);
        return new VPageV2(page, vPageDraft.getExItemList(), mallID, userID, userName);
    }

    /**
     * @deprecated 请使用 pagePublishService.getPublishedPage() 代替
     */
    @Deprecated
    public VPageV2 preparePage(Long mallID, PlatForm platForm, PageType pageType, Long userID, String userName) {
        return pagePublishService.getPublishedPage(mallID, platForm.getCode(), pageType.getCode());
    }

    /**
     * 获取页面草稿V2
     */
    public VPageV2 preparePageDraftV2(Long mallID, Long pageID, String pageGuid, boolean isPublish,
                                      Long userID, String userName) {
        return pageDraftService.getNewDraftPage(mallID, pageID, pageGuid, isPublish);
    }

    /**
     * 复制首页数据V2
     */
    public VPageV2 copyPreparePageDraftV2(Long mallID, Long pageID, String pageGuid,
                                          List<String> guidList, Long userID, String userName) {
        return pageDraftService.copyDraftPage(mallID, pageID, pageGuid, guidList);
    }

    private IndexPage reUsePageItemID(VPageDraftV2 vPageDraft, List<IPageItem> delPageItemList, String appId) {
        List<IPageItem> exItemList = vPageDraft.getExItemList();
        IndexPage newPubPage = JSON.parseObject(JSON.toJSONString(vPageDraft.getPage()), IndexPage.class);
        newPubPage.setId(0L);
        if (newPubPage.getPageItemList() != null) {
            newPubPage.getPageItemList().forEach(t -> t.setPageAsseID(0L));
        }
        if (exItemList != null) {
            exItemList.forEach(t -> {
                if (t.getPageAsse() != PageAsse.Custom.getCode()) {
                    t.setPageAsseID(0L);
                }
            });
        }

        IndexPage pubModel = pageRepo.getByMallIdAndPlatFormAndPageTypeAndAppId(newPubPage.getMallID(), newPubPage.getPlatForm(),
                newPubPage.getPageType(), appId);
        if (pubModel != null) {
            newPubPage.setId(pubModel.getId());
            if (pubModel.getPageItemList() != null) {
                List<IPageItem> pubList = new ArrayList<>();
                for (PageItem item : pubModel.getPageItemList()) {
                    pubList.add((IPageItem) item);
                }
                if (exItemList != null) {
                    for (IPageItem newOne : exItemList) {
                        if (pubList.isEmpty()) {
                            break;
                        }
                        if (newOne.getPageAsse() == PageAsse.Custom.getCode()) {
                            continue;
                        }
                        IPageItem pubOne = null;
                        for (IPageItem item : pubList) {
                            if (item.getPageAsse().equals(newOne.getPageAsse())) {
                                pubOne = item;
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
        }

        if (exItemList != null) {
            List<PageItem> pageItemList = exItemList.stream()
                    .map(t -> {
                        PageItem pageItem = new PageItem();
                        pageItem.setPageAsse(t.getPageAsse());
                        pageItem.setPageAsseID(t.getPageAsseID());
                        return pageItem;
                    })
                    .collect(Collectors.toList());
            newPubPage.setPageItemList(pageItemList);

            exItemList.forEach(t -> {
                if (t instanceof BasePageItem) {
                    BasePageItem item = (BasePageItem) t;
                    if (item != null) {
                        item.setId(item.getPageAsseID());
                    }
                }
            });
        }
        return newPubPage;
    }

    public void setPageAsseID(List<IPageItem> exPageItemList) {
        if (exPageItemList == null) {
            return;
        }
        int index = 0;
        for (IPageItem pageItem : exPageItemList) {
            index++;
            if (!(pageItem instanceof BasePageItem)) {
                continue;
            }
            BasePageItem item = (BasePageItem) pageItem;
            if (item != null) {
                item.setPageAsseID(item.getId());
            }
        }
    }

    public void fixPage(IndexPage page, List<IPageItem> exPageItemList, boolean isNew) {
        if (page != null && page.getBottomMenu() != null && page.getBottomMenu().getPageAsse() == 0) {
            page.getBottomMenu().setPageAsse(PageAsse.BottomMenu.getCode());
        }
        if (page != null && page.getPageType() == PageType.UCPage.getCode()
                && page.getUserInfo() != null
                && (page.getUserInfo().getButtonList() == null || page.getUserInfo().getButtonList().isEmpty())) {
            // TODO: 设置默认按钮列表
        }
        if (!isNew && exPageItemList != null) {
            for (IPageItem pageItem : exPageItemList) {
                if (pageItem instanceof BasePageItem) {
                    BasePageItem basePageItem = (BasePageItem) pageItem;
                    basePageItem.setPlatForm(page.getPlatForm());
                    basePageItem.setPageType(page.getPageType());
                }
            }
        }
    }

    public void validData(IndexPage page) {
        if (page == null) {
            throw new RuntimeException("提交数据有误！(page null)");
        }
        if (page.getMallID() == null || page.getMallID() <= 0) {
            throw new RuntimeException("提交数据有误！(mallID)");
        }
    }

    public List<IPageItem> deserializePageItemList(String strPageItemList, long buoySysid) {
        List<IPageItem> pageItemList = new ArrayList<>();
        try {
            JSONArray jArray = JSON.parseArray(strPageItemList);
            for (int i = 0; i < jArray.size(); i++) {
                JSONObject jToken = jArray.getJSONObject(i);
                IPageItem pageItem = null;

                // 兼容大驼峰（前端传 PageAsse）和小驼峰（pageAsse）
                Integer pageAsseCode = jToken.getInteger("PageAsse");
                if (pageAsseCode == null) {
                    pageAsseCode = jToken.getInteger("pageAsse");
                }
                PageAsse pageAsse = PageAsse.fromcode(pageAsseCode);
                if (pageAsse == null) {
                    continue;
                }

                switch (pageAsse) {
                    case Navigator: {
                        IndexNavigatorDraft navi = parseItem(jToken, IndexNavigatorDraft.class);
                        if (navi != null && Boolean.TRUE.equals(navi.getHasSideBar())) {
                            Integer sideBar = navi.getSideBar();
                            if (sideBar != null && sideBar == PageSideBar.Style4.getCode()) {
                                List<Long> mallIDList = navi.getMallIDList();
                                if (mallIDList != null && !mallIDList.isEmpty()) {
                                    navi.setSideBarStyle4Content(getMallByIDList(mallIDList));
                                }
                            } else if (sideBar != null && sideBar == PageSideBar.Style3.getCode()) {
                                String sideBarContent = navi.getSideBarContent();
                                if (sideBarContent != null && !sideBarContent.isEmpty()) {
                                    navi.setSideBarStyle4Content(getMallByIDListV2(sideBarContent));
                                }
                            }
                        }
                        pageItem = navi;
                        break;
                    }
                    case FocusPhotos:
                        pageItem = parseItem(jToken, FocusPhotosDraft.class);
                        break;
                    case Menu:
                        pageItem = parseItem(jToken, IndexMenuDraft.class);
                        break;
                    case Row:
                    case LongGraph: {
                        RowDraft row = parseItem(jToken, RowDraft.class);
                        if (row != null && Long.valueOf(122L).equals(row.getTemplateID())) {
                            if (row.getAttributes() != null) {
                                for (Attribute attr : row.getAttributes()) {
                                    if ("padding-left".equals(attr.getName()) || "padding-right".equals(attr.getName())) {
                                        attr.setValue("0px");
                                    }
                                }
                            }
                        }
                        pageItem = row;
                        break;
                    }
                    case Article:
                        pageItem = parseItem(jToken, ArticlePageItemDraft.class);
                        break;
                    case Activity:
                    case Discount:
                    case Integral:
                    case Member:
                    case DyLongGraph:
                    case GoodsFlow: {
                        FlowPageItemDraft flow = parseItem(jToken, FlowPageItemDraft.class);
                        if (flow != null && pageAsse == PageAsse.GoodsFlow) {
                            if (flow.getProductDisplayStyle() == null || flow.getProductDisplayStyle() == 0) {
                                flow.setProductDisplayStyle(2);
                            }
                            if (flow.getProductShowType() == null || flow.getProductShowType() == 0) {
                                flow.setProductShowType(2);
                            }
                            if (flow.getProductDataSource() == null || flow.getProductDataSource() == 0) {
                                flow.setProductDataSource(2);
                            }
                        }
                        pageItem = flow;
                        break;
                    }
                    case Custom:
                        pageItem = parseItem(jToken, CustomPageItem.class);
                        break;
                    case UC_UserInfo:
                        pageItem = parseItem(jToken, UserInfoPageItemDraft.class);
                        break;
                    case UC_UserCard:
                        pageItem = parseItem(jToken, UserCardPageItemDraft.class);
                        break;
                    case UC_UserCardPlus:
                        pageItem = parseItem(jToken, UserCardPlusPageItemDraft.class);
                        break;
                    case UC_ECommerce:
                        pageItem = parseItem(jToken, ECommercePageItemDraft.class);
                        break;
                    case Tuan_Seckill:
                        pageItem = parseItem(jToken, TuanSeckillPageItemDraft.class);
                        break;
                    case Seckill:
                        pageItem = parseItem(jToken, SeckillPageItemDraft.class);
                        break;
                    case General_Seckill:
                        pageItem = parseItem(jToken, GeneralSeckillPageItemDraft.class);
                        break;
                    case Buoy: {
                        BuoyPageItemDraft buoy = parseItem(jToken, BuoyPageItemDraft.class);
                        if (buoy != null && buoy.getBuoyMenuItem() != null
                                && (buoy.getBuoyMenuItem().getSysfunctionResID() == null
                                || buoy.getBuoyMenuItem().getSysfunctionResID() < 1)) {
                            buoy.getBuoyMenuItem().setSysfunctionResID(buoySysid);
                        }
                        pageItem = buoy;
                        break;
                    }
                    case Shop_Goods:
                        pageItem = parseItem(jToken, ShopGoodsPageItemDraft.class);
                        break;
                    case AlipayMember:
                        pageItem = parseItem(jToken, AlipayMemberPageItemDraft.class);
                        break;
                    case Merchant_List:
                        pageItem = parseItem(jToken, MerchantPageItemDraft.class);
                        break;
                    case VipMember:
                        pageItem = parseItem(jToken, VipMemberPageItemDraft.class);
                        break;
                    case VipMemberBottomMenu:
                        pageItem = parseItem(jToken, VipMemberBottomMenuPageItemDraft.class);
                        break;
                    case VipMemberInterests:
                        pageItem = parseItem(jToken, VipInterestsPageItemDraft.class);
                        break;
                    case WechatAd:
                        pageItem = parseItem(jToken, WeChatAdPageItemDraft.class);
                        break;
                    case Medal:
                        pageItem = parseItem(jToken, MedalPageItemDraft.class);
                        break;
                    case Empty:
                        pageItem = parseItem(jToken, EmptyPageItemDraft.class);
                        break;
                    default:
                        continue;
                }

                if (pageItem != null) {
                    pageItemList.add(pageItem);
                }
            }
        } catch (Exception ex) {
            return new ArrayList<>();
        }
        return pageItemList;
    }

    private <T> T parseItem(JSONObject jToken, Class<T> clazz) {
        try {
            return objectMapper.readValue(jToken.toJSONString(), clazz);
        } catch (Exception e) {
            return null;
        }
    }

    public String getMallByIDList(List<Long> mallIdList) {
        List<NaviStyle4Model> result = new ArrayList<>();
        List<Mall> mallList = mallRepo.getListByMallIDList(mallIdList);
        if (mallList != null && !mallList.isEmpty()) {
            Map<String, List<Mall>> mallGroupMap = mallList.stream()
                    .collect(Collectors.groupingBy(Mall::getCity));

            for (Map.Entry<String, List<Mall>> entry : mallGroupMap.entrySet()) {
                NaviStyle4Model cityMall = new NaviStyle4Model();
                cityMall.setCity(entry.getKey());
                List<NaviStyle4MallModel> mallModelList = new ArrayList<>();

                for (Mall mallItem : entry.getValue()) {
                    NaviStyle4MallModel mallModel = new NaviStyle4MallModel();
                    mallModel.setMallId(mallItem.getId().intValue());
                    mallModel.setMallName(mallItem.getName());
                    NaviStyle4LocModel location = new NaviStyle4LocModel();
                    if (mallItem.getLocation() != null) {
                        location.setLatitude(mallItem.getLocation().getLatitude());
                        location.setLongitude(mallItem.getLocation().getLongitude());
                    }
                    mallModel.setLocation(location);
                    mallModel.setMallAddress(mallItem.getCity() + mallItem.getDistrict() + mallItem.getAddress());
                    mallModelList.add(mallModel);
                }
                cityMall.setMall(mallModelList);
                result.add(cityMall);
            }
        }
        return JSON.toJSONString(result);
    }

    public String getMallByIDListV2(String style3Content) {
        List<NaviStyle4Model> result = new ArrayList<>();
        try {
            List<Long> mallIdList = new ArrayList<>();
            List<NaviStyle4Model> sideBarContentEn = JSON.parseArray(style3Content, NaviStyle4Model.class);
            for (NaviStyle4Model item : sideBarContentEn) {
                if (item.getMall() != null) {
                    mallIdList.addAll(item.getMall().stream()
                            .map(m -> m.getMallId().longValue())
                            .collect(Collectors.toList()));
                }
            }
            List<Mall> mallList = mallRepo.getListByMallIDList(mallIdList);

            for (NaviStyle4Model item : sideBarContentEn) {
                NaviStyle4Model style3Style = new NaviStyle4Model();
                style3Style.setCity(item.getCity());
                style3Style.setMall(new ArrayList<>());

                if (item.getMall() != null) {
                    for (NaviStyle4MallModel childItem : item.getMall()) {
                        Mall findMallEn = null;
                        for (Mall mall : mallList) {
                            if (mall.getId().equals(childItem.getMallId().longValue())) {
                                findMallEn = mall;
                                break;
                            }
                        }
                        if (findMallEn != null) {
                            NaviStyle4MallModel newModel = new NaviStyle4MallModel();
                            newModel.setMallId(childItem.getMallId());
                            newModel.setMallName(childItem.getMallName());
                            NaviStyle4LocModel loc = new NaviStyle4LocModel();
                            if (findMallEn.getLocation() != null) {
                                loc.setLatitude(findMallEn.getLocation().getLatitude());
                                loc.setLongitude(findMallEn.getLocation().getLongitude());
                            }
                            newModel.setLocation(loc);
                            newModel.setMallAddress(findMallEn.getCity() + findMallEn.getDistrict() + findMallEn.getAddress());
                            style3Style.getMall().add(newModel);
                        } else {
                            style3Style.getMall().add(childItem);
                        }
                    }
                }
                result.add(style3Style);
            }
        } catch (Exception e) {
            result = new ArrayList<>();
        }
        return JSON.toJSONString(result);
    }

    public Tuple2<Integer, Boolean> declareShopWaterfallFlowCount(String strPageItemList) {
        int count = 0;
        boolean isChoiseGoods = true;
        try {
            JSONArray jArray = JSON.parseArray(strPageItemList);
            for (int i = 0; i < jArray.size(); i++) {
                JSONObject jToken = jArray.getJSONObject(i);
                PageAsse pageAsse = PageAsse.fromcode(jToken.getInteger("pageAsse"));
                if (pageAsse == null) {
                    continue;
                }
                switch (pageAsse) {
                    case DyLongGraph:
                        count++;
                        break;
                    case GoodsFlow: {
                        // 对齐 C# PageBuilder.DeclareShopWaterfallFlowCount L782-808
                        FlowPageItemDraft flow = jToken.toJavaObject(FlowPageItemDraft.class);
                        if (flow != null) {
                            // 默认值填充（==0 设 2，对齐 C# L784-795）
                            if (flow.getProductDisplayStyle() != null && flow.getProductDisplayStyle() == 0) {
                                flow.setProductDisplayStyle(2);
                            }
                            if (flow.getProductDataSource() != null && flow.getProductDataSource() == 0) {
                                flow.setProductDataSource(2);
                            }
                            if (flow.getProductShowType() != null && flow.getProductShowType() == 0) {
                                flow.setProductShowType(2);
                            }
                            // ProductShowType != 3 才计入 count；==3 时检查精选商品分类是否为空
                            if (flow.getProductShowType() == null || flow.getProductShowType() != 3) {
                                count++;
                            } else {
                                if (flow.getShoppingChoiseClassify() == null || flow.getShoppingChoiseClassify().isEmpty()) {
                                    isChoiseGoods = false;
                                }
                            }
                        }
                        break;
                    }
                    default:
                        continue;
                }
            }
        } catch (Exception ex) {
            return new Tuple2<>(count, isChoiseGoods);
        }
        return new Tuple2<>(count, isChoiseGoods);
    }

    public static class Tuple2<T1, T2> {
        private final T1 item1;
        private final T2 item2;

        public Tuple2(T1 item1, T2 item2) {
            this.item1 = item1;
            this.item2 = item2;
        }

        public T1 getItem1() {
            return item1;
        }

        public T2 getItem2() {
            return item2;
        }
    }
}