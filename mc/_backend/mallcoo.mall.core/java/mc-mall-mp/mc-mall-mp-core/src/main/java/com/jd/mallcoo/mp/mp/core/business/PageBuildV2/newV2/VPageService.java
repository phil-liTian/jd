package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageSideBar;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModel;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModelV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4Model;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4ModelV2;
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
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 发布页面核心 Service - 对应 .NET VPage 的所有方法
 *
 * <p>直接依赖各 Repo，不再通过 VModel 层转发。
 * 操作对象为 {@link IndexPage}（正式发布表）。
 */
@Slf4j
@Service
public class VPageService {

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
    private final VPageItemService vPageItemService;

    private final Map<PageAsse, IBaseETRepo> itemRepoDict;
    private final Map<Integer, Function<IndexPage, IPageItem>> pageItemGetterMap;
    private final ObjectMapper objectMapper;

    @Autowired
    public VPageService(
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
            VPageItemService vPageItemService) {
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
        this.vPageItemService = vPageItemService;

        this.objectMapper = new ObjectMapper();
        this.itemRepoDict = new HashMap<>();
        initItemRepoDict();
        this.pageItemGetterMap = new HashMap<>();
        initPageItemGetterMap();
    }

    // =========================================================================
    // 读方法 - 对应 .NET VPage.GetVPage（正式表）
    // =========================================================================

    /**
     * 按平台+页面类型读取已发布页面
     * 对应 .NET: VPage.GetVPage(mallID, platForm, pageType)
     */
    public VPage getPublishedPage(long mallID, Integer platForm, Integer pageType) {
        IndexPage page = indexPageRepo.getByMallIdAndPlatFormAndPageType(mallID, platForm, pageType);
        return buildVPage(page, mallID);
    }

    // =========================================================================
    // 写方法 - 对应 .NET VPage.Save / SetActive
    // =========================================================================

    /**
     * 保存到发布表（写主表 + 组件子表）
     * 对应 .NET: VPage.Save(isCopyDraft)
     */
    public void save(VPage vPage, boolean isCopyDraft) {
        updateItems(vPage, isCopyDraft);
        updateBottomMenu(vPage, isCopyDraft);
        saveContainer(vPage);
    }

    /**
     * 仅保存发布主表（不含组件子表），用于发布流程中 ID 复用场景
     * 对应 .NET: VPage.Save() 在 PreparePublish 之后只需写主表
     */
    public void saveContainer(VPage vPage) {
        IndexPage page = vPage.getPage();
        List<IPageItem> exItemList = vPage.getExItemList();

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
            if (originModel != null) {
                setContainerData(originModel, page);
                indexPageRepo.update(originModel, null,
                        vPage.getUserId(), vPage.getUserName(), vPage.getUpdateTime(), true);
                return;
            }
        }

        indexPageRepo.update(page, null,
                vPage.getUserId(), vPage.getUserName(), vPage.getUpdateTime(), true);
    }

    /**
     * 添加页面操作日志
     * 对应 .NET: VPage.AddPageLog
     */
    public void addPageLog(IndexPage page, String remark) {
        IndexPageLog log = ModelConverter.convertObject(page, IndexPageLog.class);
        // 清空 ID，避免从 page 复制过来的 ID 导致 insert 时 _id 冲突（对应 C# modelLog.ID = 0）
        log.setId(null);
        log.setRemark(remark);
        pageLogRepo.insert(log);
    }

    // =========================================================================
    // 私有：构建 VPage（读流程）
    // =========================================================================

    private VPage buildVPage(IndexPage page, long mallID) {
        if (page == null) {
            return new VPage(null, new ArrayList<>(), mallID, null, null);
        }
        fixPage(page);
        List<IPageItem> exItemList = loadExItemList(page);
        return new VPage(page, exItemList, mallID, null, null, LocalDateTime.now());
    }

    private List<IPageItem> loadExItemList(IndexPage page) {
        List<IPageItem> result = new ArrayList<>();
        if (page.getPageItemList() == null) {
            return result;
        }
        for (PageItem pageItem : page.getPageItemList()) {
            IPageItem iPageItem = resolvePageItem(page, pageItem);
            if (iPageItem == null) {
                continue;
            }
            if (iPageItem.getPageAsse() == null || iPageItem.getPageAsse() == 0) {
                iPageItem.setPageAsse(pageItem.getPageAsse());
            }
            result.add(iPageItem);
        }
        return result;
    }

    private IPageItem resolvePageItem(IndexPage page, PageItem pageItem) {
        Function<IndexPage, IPageItem> getter = pageItemGetterMap.get(pageItem.getPageAsse());
        if (getter != null) {
            return getter.apply(page);
        }
        if (pageItem.getPageAsse() == PageAsse.Empty.getCode()) {
            return page.getEmptyPageItems() == null ? null :
                    page.getEmptyPageItems().stream()
                            .filter(t -> t.getPageAsseID() != null && t.getPageAsseID().equals(pageItem.getPageAsseID()))
                            .findFirst().orElse(null);
        }
        IBaseETRepo repo = getItemRepo(pageItem.getPageAsse());
        if (repo == null || pageItem.getPageAsseID() == null || pageItem.getPageAsseID() <= 0) {
            return null;
        }
        BasePageItem baseET = (BasePageItem) repo.getOne(pageItem.getPageAsseID());
        if (baseET == null) {
            return null;
        }
        // 发布表读取时 isPublish=true，不做 Style3 转换
        IPageItem item = (IPageItem) baseET;
        if (pageItem.getPageAsse() == PageAsse.Custom.getCode() && item.getPageAsseID() == 0) {
            item.setPageAsseID(pageItem.getPageAsseID());
        }
        return item;
    }

    // =========================================================================
    // 私有：写流程（updateItems / updateBottomMenu / setContainerData）
    // =========================================================================

    private void updateItems(VPage vPage, boolean isCopyDraft) {
        IndexPage page = vPage.getPage();
        List<IPageItem> exPageItemList = vPage.getExItemList();

        // 资源列表：按 PageAsse 分发到各组件 handler（对齐 C# VPage.GetVPageItem 按 PageAsse 传 sysResList/rowResList/...）
        java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> sysResList = new java.util.ArrayList<>(vPage.getSysResList());
        java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> rowResList = new java.util.ArrayList<>(vPage.getRowResList());
        java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> bottomResList = new java.util.ArrayList<>(vPage.getBottomResList());
        java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> userInfoResList = new java.util.ArrayList<>(vPage.getUserInfoResList());

        List<PageItem> pageItemList = new ArrayList<>();

        for (IPageItem pageItem : exPageItemList) {
            VPageItem handler = VPageItemFactory.create(pageItem);

            if (handler == null || !(handler.pageItem instanceof BaseCommonEntity)) {
                continue;
            }

            // 按 PageAsse 分发对应资源列表（对齐 C# VPageItemFactory.GetVPageItem 的传参）
            dispatchResList(handler, sysResList, rowResList, bottomResList, userInfoResList);

            // 容器型组件（电商/秒杀/浮标/商户等）不写独立子表，对齐 C# VPageItem.Update() 空实现。
            if (!handler.needPersist()) {
                PageItem item = new PageItem();
                item.setPageAsse(handler.pageItem.getPageAsse());
                item.setPageAsseID(((BaseCommonEntity) handler.pageItem).getId());
                pageItemList.add(item);
                continue;
            }

            IBaseETRepo repo = getItemRepo(pageItem.getPageAsse());
            vPageItemService.update(handler, repo,
                    vPage.getMallId(), vPage.getUserId(), vPage.getUserName(),
                    true, isCopyDraft);

            PageItem item = new PageItem();
            item.setPageAsse(handler.pageItem.getPageAsse());
            item.setPageAsseID(((BaseCommonEntity) handler.pageItem).getId());
            pageItemList.add(item);
        }

        page.setPageItemList(pageItemList);
    }

    /**
     * 按 PageAsse 分发资源列表到组件 handler，并对齐 C# InitSysResList：按组件资源数量从对应 resList 头部消费。
     */
    private void dispatchResList(VPageItem handler,
                                 java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> sysResList,
                                 java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> rowResList,
                                 java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> bottomResList,
                                 java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> userInfoResList) {
        Integer pageAsse = handler.pageItem.getPageAsse();
        java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> target = null;
        if (pageAsse != null) {
            if (pageAsse == PageAsse.Navigator.getCode()
                    || pageAsse == PageAsse.FocusPhotos.getCode()
                    || pageAsse == PageAsse.Menu.getCode()) {
                target = sysResList;
            } else if (pageAsse == PageAsse.Row.getCode() || pageAsse == PageAsse.LongGraph.getCode()) {
                target = rowResList;
            } else if (pageAsse == PageAsse.BottomMenu.getCode()) {
                target = bottomResList;
            } else if (pageAsse == PageAsse.UC_UserInfo.getCode()) {
                target = userInfoResList;
            }
        }

        if (target == null) {
            return;
        }

        List<com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes> resList = handler.getResList();
        int count = resList != null ? resList.size() : 0;
        if (count <= 0 || count > target.size()) {
            return;
        }
        java.util.List<com.jd.mallcoo.mp.pojo.entity.SysfunctionRes> consumed = new java.util.ArrayList<>(target.subList(0, count));
        handler.setSysResList(consumed);
        target.subList(0, count).clear();
    }

    private void updateBottomMenu(VPage vPage, boolean isCopyDraft) {
        IndexPage page = vPage.getPage();
        BasePageItem pageItem = page.getBottomMenu();
        if (pageItem == null) {
            return;
        }
        IndexPage orgPage = indexPageRepo.findById(page.getId());
        BasePageItem orgPageItem = orgPage != null ? orgPage.getBottomMenu() : null;

        VPageItem handler = VPageItemFactory.create(pageItem);
        if (handler == null) {
            return;
        }
        vPageItemService.updateSysResOnly(handler, orgPageItem,
                vPage.getMallId(), vPage.getUserId(), vPage.getUserName(),
                true, isCopyDraft);
    }

    private void setContainerEmptyPageItems(IndexPage page, List<IPageItem> exItemList) {
        List<IPageItem> emptyItems = exItemList.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse() == PageAsse.Empty.getCode())
                .collect(Collectors.toList());

        page.setEmptyPageItems(new ArrayList<>());
        int count = 0;
        for (IPageItem item : emptyItems) {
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

    @SuppressWarnings("unchecked")
    private <T extends IPageItem> T findByPageAsse(List<IPageItem> list, Integer pageAsse, Class<T> clazz) {
        return (T) list.stream()
                .filter(t -> t.getPageAsse() != null && t.getPageAsse().equals(pageAsse))
                .findFirst().orElse(null);
    }

    private IBaseETRepo getItemRepo(Integer pageAsse) {
        if (pageAsse == null) {
            return null;
        }
        PageAsse key = PageAsse.fromcode(pageAsse);
        return itemRepoDict.get(key);
    }

    private void fixPage(IndexPage page) {
        if (page.getBottomMenu() != null && page.getBottomMenu().getPageAsse() == 0) {
            page.getBottomMenu().setPageAsse(PageAsse.BottomMenu.getCode());
        }
        if (page.getPageType() != null && page.getPageType() == 4
                && page.getUserInfo() != null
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

    private void initItemRepoDict() {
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
        itemRepoDict.put(PageAsse.Shop_Goods, shopGoodsItemRepo);
        itemRepoDict.put(PageAsse.AlipayMember, alipayMemberPageItemRepo);
        itemRepoDict.put(PageAsse.VipMember, vipMemberPageItemRepo);
        itemRepoDict.put(PageAsse.VipMemberBottomMenu, vipMemberBottomMenuPageItemRepo);
        itemRepoDict.put(PageAsse.VipMemberInterests, vipInterestsPageItemRepo);
        itemRepoDict.put(PageAsse.WechatAd, weChatAdPageItemRepo);
        itemRepoDict.put(PageAsse.Medal, medalPageItemRepo);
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
}
