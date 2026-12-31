package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageSideBar;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModel;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModelV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4Model;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4ModelV2;
import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageLog;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 页面发布服务类 - 处理所有正式环境相关的业务逻辑
 * 对应 C# VPage 的功能，只操作正式表 (IndexPageRepo)
 */
@Slf4j
@Service
public class PagePublishService {

    // region 构造器注入的仓储依赖 - 正式表
    private final IndexPageRepo indexPageRepo;
    private final IndexPageLogRepo pageLogRepo;
    private final RowRepo rowRepo;
    private final IndexNavigatorRepo naviRepo;
    private final FocusPhotosRepo fpRepo;
    private final IndexMenuRepo menuRepo;
    private final ArticlePageItemRepo articlePageItemRepo;
    private final CustomPageItemRepo customPageItemRepo;
    private final FlowPageItemRepo flowPageItemRepo;
    private final ShopGoodsPageItemRepo shopGoodsItemRepo;
    private final AlipayMemberPageItemRepo alipayMemberPageItemRepo;
    private final VipMemberPageItemRepo vipMemberPageItemRepo;
    private final VipInterestsPageItemRepo vipInterestsPageItemRepo;
    private final VipMemberBottomMenuPageItemRepo vipMemberBottomMenuPageItemRepo;
    private final WeChatAdPageItemRepo weChatAdPageItemRepo;
    private final MedalPageItemRepo medalPageItemRepo;
    private final SysfuncBusiness sysfuncBusiness;
    // endregion

    private final Map<PageAsse, IBaseETRepo> ItemRepoDict;
    private final ObjectMapper objectMapper;

    // PageAsse -> page getter function 映射
    private final Map<Integer, Function<IndexPage, IPageItem>> pageItemGetterMap;

    @Autowired
    public PagePublishService(
            IndexPageRepo indexPageRepo,
            IndexPageLogRepo pageLogRepo,
            RowRepo rowRepo,
            IndexNavigatorRepo naviRepo,
            FocusPhotosRepo fpRepo,
            IndexMenuRepo menuRepo,
            ArticlePageItemRepo articlePageItemRepo,
            CustomPageItemRepo customPageItemRepo,
            FlowPageItemRepo flowPageItemRepo,
            ShopGoodsPageItemRepo shopGoodsItemRepo,
            AlipayMemberPageItemRepo alipayMemberPageItemRepo,
            VipMemberPageItemRepo vipMemberPageItemRepo,
            VipInterestsPageItemRepo vipInterestsPageItemRepo,
            VipMemberBottomMenuPageItemRepo vipMemberBottomMenuPageItemRepo,
            WeChatAdPageItemRepo weChatAdPageItemRepo,
            MedalPageItemRepo medalPageItemRepo,
            SysfuncBusiness sysfuncBusiness) {
        this.indexPageRepo = indexPageRepo;
        this.pageLogRepo = pageLogRepo;
        this.rowRepo = rowRepo;
        this.naviRepo = naviRepo;
        this.fpRepo = fpRepo;
        this.menuRepo = menuRepo;
        this.articlePageItemRepo = articlePageItemRepo;
        this.customPageItemRepo = customPageItemRepo;
        this.flowPageItemRepo = flowPageItemRepo;
        this.shopGoodsItemRepo = shopGoodsItemRepo;
        this.alipayMemberPageItemRepo = alipayMemberPageItemRepo;
        this.vipMemberPageItemRepo = vipMemberPageItemRepo;
        this.vipInterestsPageItemRepo = vipInterestsPageItemRepo;
        this.vipMemberBottomMenuPageItemRepo = vipMemberBottomMenuPageItemRepo;
        this.weChatAdPageItemRepo = weChatAdPageItemRepo;
        this.medalPageItemRepo = medalPageItemRepo;
        this.sysfuncBusiness = sysfuncBusiness;

        this.objectMapper = new ObjectMapper();

        // 初始化 ItemRepoDict
        this.ItemRepoDict = new HashMap<>();
        initItemRepoDict();

        // 初始化 pageItemGetterMap
        this.pageItemGetterMap = new HashMap<>();
        initPageItemGetterMap();
    }

    private void initItemRepoDict() {
        ItemRepoDict.put(PageAsse.Row, rowRepo);
        ItemRepoDict.put(PageAsse.Navigator, naviRepo);
        ItemRepoDict.put(PageAsse.FocusPhotos, fpRepo);
        ItemRepoDict.put(PageAsse.Menu, menuRepo);
        ItemRepoDict.put(PageAsse.Article, articlePageItemRepo);
        ItemRepoDict.put(PageAsse.Custom, customPageItemRepo);
        ItemRepoDict.put(PageAsse.Activity, flowPageItemRepo);
        ItemRepoDict.put(PageAsse.Discount, flowPageItemRepo);
        ItemRepoDict.put(PageAsse.Integral, flowPageItemRepo);
        ItemRepoDict.put(PageAsse.LongGraph, rowRepo);
        ItemRepoDict.put(PageAsse.Member, flowPageItemRepo);
        ItemRepoDict.put(PageAsse.DyLongGraph, flowPageItemRepo);
        ItemRepoDict.put(PageAsse.GoodsFlow, flowPageItemRepo);
        ItemRepoDict.put(PageAsse.Shop_Goods, shopGoodsItemRepo);
        ItemRepoDict.put(PageAsse.AlipayMember, alipayMemberPageItemRepo);
        ItemRepoDict.put(PageAsse.VipMember, vipMemberPageItemRepo);
        ItemRepoDict.put(PageAsse.VipMemberBottomMenu, vipMemberBottomMenuPageItemRepo);
        ItemRepoDict.put(PageAsse.VipMemberInterests, vipInterestsPageItemRepo);
        ItemRepoDict.put(PageAsse.WechatAd, weChatAdPageItemRepo);
        ItemRepoDict.put(PageAsse.Medal, medalPageItemRepo);
    }

    private void initPageItemGetterMap() {
        pageItemGetterMap.put(PageAsse.UC_UserInfo.getCode(), IndexPage::getUserInfo);
        pageItemGetterMap.put(PageAsse.UC_UserCard.getCode(), IndexPage::getUserCard);
        pageItemGetterMap.put(PageAsse.UC_UserCardPlus.getCode(), IndexPage::getUserCardPlus);
        pageItemGetterMap.put(PageAsse.UC_ECommerce.getCode(), IndexPage::getECommerce);
        pageItemGetterMap.put(PageAsse.Tuan_Seckill.getCode(), IndexPage::getTuanSeckill);
        pageItemGetterMap.put(PageAsse.Seckill.getCode(), IndexPage::getSeckill);
        pageItemGetterMap.put(PageAsse.General_Seckill.getCode(), IndexPage::getGeneralSeckill);
        pageItemGetterMap.put(PageAsse.Buoy.getCode(), IndexPage::getBuoy);
        pageItemGetterMap.put(PageAsse.Merchant_List.getCode(), IndexPage::getMerchant);
    }

    /**
     * 根据商场ID、平台和页面类型获取已发布的页面
     * 对应 C#: VPage.PreparePage - 使用 VPage (非 VPageDraft)
     * 这是唯一读取正式表的方法
     */
    public VPageV2 getPublishedPage(long mallID, Integer platForm, Integer pageType) {
        IndexPage page = indexPageRepo.getByMallIdAndPlatFormAndPageType(mallID, platForm, pageType);
        return getVPage(page, true);
    }

    /**
     * 获取VPageV2实例
     */
    private VPageV2 getVPage(IndexPage page, boolean isPublish) {
        List<IPageItem> exPageItemList = new ArrayList<>();
        if (page == null) {
            return new VPageV2(null, exPageItemList, null, null, null, null);
        }

        fixPage(page);

        for (PageItem pageItem : page.getPageItemList()) {
            IPageItem iPageItem = null;

            // 先尝试从 pageItemGetterMap 获取
            Function<IndexPage, IPageItem> getter = pageItemGetterMap.get(pageItem.getPageAsse());
            if (getter != null) {
                iPageItem = getter.apply(page);
            } else if (pageItem.getPageAsse() == PageAsse.Empty.getCode()) {
                iPageItem = page.getEmptyPageItems().stream()
                        .filter(t -> t.getPageAsseID() != null && t.getPageAsseID().equals(pageItem.getPageAsseID()))
                        .findFirst()
                        .orElse(null);
            } else {
                // 从 Repo 获取
                IBaseETRepo itemRepo = getItemRepo(pageItem.getPageAsse());
                if (itemRepo == null || pageItem.getPageAsseID() == null || pageItem.getPageAsseID() <= 0) {
                    continue;
                }

                BasePageItem baseET = (BasePageItem) itemRepo.getOne(pageItem.getPageAsseID());
                if (baseET == null) {
                    continue;
                }

                // 处理导航栏样式3
                if (pageItem.getPageAsse() == PageAsse.Navigator.getCode()) {
                    iPageItem = handleNaviStyle3(baseET, isPublish);
                } else {
                    iPageItem = (IPageItem) baseET;
                }

                // 处理自定义组件
                if (pageItem.getPageAsse() == PageAsse.Custom.getCode() && iPageItem.getPageAsseID() == 0) {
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

        return new VPageV2(page, exPageItemList, page.getMallID(), null, null, LocalDateTime.now());
    }

    /**
     * 处理导航栏样式3
     */
    private IPageItem handleNaviStyle3(BasePageItem baseET, boolean isPublish) {
        if (!isPublish) {
            try {
                IndexNavigator navigationEn = (IndexNavigator) baseET;
                if (Objects.equals(navigationEn.getSideBar(), PageSideBar.Style3.getCode())) {
                    String sideBarContent = navigationEn.getSideBarContent();
                    List<NaviStyle4Model> sideBarContentEn = objectMapper.readValue(sideBarContent,
                            objectMapper.getTypeFactory().constructCollectionType(List.class, NaviStyle4Model.class));
                    navigationEn.setSideBarContent(style3ToJson(sideBarContentEn));
                }
                return navigationEn;
            } catch (Exception e) {
                log.warn("Failed to handle navi style3", e);
                return (IPageItem) baseET;
            }
        }
        return (IPageItem) baseET;
    }

    /**
     * 修复页面数据
     */
    private void fixPage(IndexPage page) {
        if (page != null && page.getBottomMenu() != null && page.getBottomMenu().getPageAsse() == 0) {
            page.getBottomMenu().setPageAsse(PageAsse.BottomMenu.getCode());
        }
        if (page != null && page.getPageType() != null && page.getPageType() == 4 && page.getUserInfo() != null
                && (page.getUserInfo().getButtonList() == null || page.getUserInfo().getButtonList().isEmpty())) {
            List<UserInfoButton> buttonList = new ArrayList<>();
            UserInfoButton favorBtn = new UserInfoButton();
            favorBtn.setButtonType(UserInfoButtonType.FavorShop.getCode());
            favorBtn.setDisplay(true);
            buttonList.add(favorBtn);

            UserInfoButton msgBtn = new UserInfoButton();
            msgBtn.setButtonType(UserInfoButtonType.Message.getCode());
            msgBtn.setDisplay(true);
            buttonList.add(msgBtn);

            UserInfoButton checkInBtn = new UserInfoButton();
            checkInBtn.setButtonType(UserInfoButtonType.CheckIn.getCode());
            checkInBtn.setDisplay(true);
            buttonList.add(checkInBtn);

            page.getUserInfo().setButtonList(buttonList);
        }
    }

    /**
     * 将Style3样式转换为JSON
     */
    private String style3ToJson(List<NaviStyle4Model> naviStyle4Models) {
        List<NaviStyle4ModelV2> result = new ArrayList<>();
        if (naviStyle4Models == null) {
            return "[]";
        }

        for (NaviStyle4Model item : naviStyle4Models) {
            NaviStyle4ModelV2 cityEn = new NaviStyle4ModelV2();
            cityEn.setCity(item.getCity());
            cityEn.setMall(new ArrayList<>());
            if (item.getMall() != null) {
                for (NaviStyle4MallModel childItem : item.getMall()) {
                    NaviStyle4MallModelV2 mallModel = new NaviStyle4MallModelV2();
                    mallModel.setMallId(childItem.getMallId());
                    mallModel.setMallName(childItem.getMallName());
                    cityEn.getMall().add(mallModel);
                }
            }
            result.add(cityEn);
        }

        try {
            return objectMapper.writeValueAsString(result);
        } catch (Exception e) {
            return "[]";
        }
    }

    /**
     * 获取元素仓储
     */
    private IBaseETRepo getItemRepo(Integer pageAsse) {
        if (pageAsse == null) {
            return null;
        }
        PageAsse fromcode = PageAsse.fromcode(pageAsse);
        return ItemRepoDict.get(fromcode);
    }

    // ================== 生产环境发布方法 ==================

    /**
     * 保存已发布的页面到正式表
     * 对应 C#: VPage.Save()
     */
    public void savePublishedPage(VPageV2 vPage) {
        VPageContext ctx = new VPageContext();
        ctx.setPage(vPage.getPage());
        ctx.setExItemList(vPage.getExItemList());
        ctx.setMallId(vPage.getMallId());
        ctx.setUserId(vPage.getUserId());
        ctx.setUserName(vPage.getUserName());
        ctx.setUpdateTime(LocalDateTime.now());
        saveContainer(ctx);
    }

    /**
     * 保存容器数据到正式表
     */
    private void saveContainer(VPageContext ctx) {
        IndexPage page = ctx.getPage();
        List<IPageItem> exItemList = ctx.getExItemList();

        setContainerEmptyPageItems(page, exItemList);

        page.setUserInfo(findByPageAsse(exItemList, PageAsse.UC_UserInfo.getCode(), UserInfoPageItem.class));
        page.setUserCard(findByPageAsse(exItemList, PageAsse.UC_UserCard.getCode(), UserCardPageItem.class));
        page.setUserCardPlus(findByPageAsse(exItemList, PageAsse.UC_UserCardPlus.getCode(), UserCardPlusPageItem.class));
        page.setECommerce(findByPageAsse(exItemList, PageAsse.UC_ECommerce.getCode(), ECommercePageItem.class));
        page.setTuanSeckill(findByPageAsse(exItemList, PageAsse.Tuan_Seckill.getCode(), TuanSeckillPageItem.class));
        page.setSeckill(findByPageAsse(exItemList, PageAsse.Seckill.getCode(), SeckillPageItem.class));
        page.setGeneralSeckill(findByPageAsse(exItemList, PageAsse.General_Seckill.getCode(), GeneralSeckillPageItem.class));
        page.setBuoy(findByPageAsse(exItemList, PageAsse.Buoy.getCode(), BuoyPageItem.class));
        page.setMerchant(findByPageAsse(exItemList, PageAsse.Merchant_List.getCode(), MerchantPageItem.class));

        if (page.getId() != null && page.getId() > 0) {
            IndexPage originModel = indexPageRepo.findById(page.getId());
            if (originModel == null) {
                return;
            }
            setContainerData(originModel, page);
        }

        indexPageRepo.update(page, null, ctx.getUserId(), ctx.getUserName(), ctx.getUpdateTime(), true);
    }

    /**
     * 设置容器中的空页面元素
     */
    private void setContainerEmptyPageItems(IndexPage page, List<IPageItem> exItemList) {
        List<IPageItem> emptyPageItems = exItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Empty.getCode())
                .collect(Collectors.toList());

        page.setEmptyPageItems(new ArrayList<>());
        int count = 0;
        for (IPageItem item : emptyPageItems) {
            page.getEmptyPageItems().add((EmptyPageItem) item);
            item.setPageAsseID((long) ++count);
        }

        List<PageItem> simpleEmptyItems = page.getPageItemList().stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Empty.getCode())
                .collect(Collectors.toList());
        int i = 0;
        for (PageItem item : simpleEmptyItems) {
            item.setPageAsseID((long) ++i);
        }
    }

    /**
     * 设置容器数据
     */
    private void setContainerData(IndexPage originModel, IndexPage page) {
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
        originModel.setTuanSeckill(page.getTuanSeckill());
        originModel.setSeckill(page.getSeckill());
        originModel.setGeneralSeckill(page.getGeneralSeckill());
        originModel.setBuoy(page.getBuoy());
        originModel.setMerchant(page.getMerchant());
        originModel.setEmptyPageItems(page.getEmptyPageItems());
        originModel.setPublishState(page.getPublishState());
        if (page.getPublishState() != null && page.getPublishState() == 1) {
            originModel.setIsActive(true);
        }
    }

    /**
     * 根据PageAsse查找页面元素
     */
    @SuppressWarnings("unchecked")
    private <T extends IPageItem> T findByPageAsse(List<IPageItem> list, Integer pageAsse, Class<T> clazz) {
        return (T) list.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse().equals(pageAsse))
                .findFirst()
                .orElse(null);
    }

    /**
     * 添加页面日志
     */
    public void addPageLog(IndexPage page, String remark) {
        IndexPageLog modelLog = ModelConverter.convertObject(page, IndexPageLog.class);
        modelLog.setRemark(remark);
        pageLogRepo.insert(modelLog);
    }

    /**
     * 设置页面为活跃状态 - V2版本
     * 对应 C#: VPageDraft.setActiveV2() 但保存到正式表
     */
    public void setActiveV2(VPageDraftV2 vPageDraft, Long mallID, Long ID, Integer platForm,
                            Integer pageType, String pageSettingName, String appId) {
        IndexPage page = vPageDraft.getPage();
        page.setPageType(pageType);
        page.setPlatForm(platForm);
        page.setPublishState(1);
        page.setIsActive(true);
        if (pageSettingName != null && !pageSettingName.isEmpty()) {
            page.setPageSettingName(pageSettingName);
        }

        indexPageRepo.update(page, null, vPageDraft.getUserId(), vPageDraft.getUserName(), LocalDateTime.now(), true);
    }
}