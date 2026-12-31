package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageSideBar;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModel;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModelV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4Model;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4ModelV2;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageLog;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Objects;
import java.util.Map;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * 草稿页面核心 Service - 对应 .NET VPageDraft 的所有方法
 *
 * <p>直接依赖各 Repo，不再通过 VModel 层转发。
 * 操作对象为 {@link IndexPageDraft}（草稿表）。
 */
@Slf4j
@Service
public class VPageDraftService {

    private final IndexPageDraftRepo indexPageDraftRepo;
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
    private final IndexPageLogRepo pageLogRepo;
    private final VPageItemService vPageItemService;

    private final Map<PageAsse, IBaseETRepo> itemRepoDict;
    private final Map<Integer, Function<IndexPage, IPageItem>> pageItemGetterMap;
    private final ObjectMapper objectMapper;

    @Autowired
    public VPageDraftService(
            IndexPageDraftRepo indexPageDraftRepo,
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
            IndexPageLogRepo pageLogRepo,
            VPageItemService vPageItemService) {
        this.indexPageDraftRepo = indexPageDraftRepo;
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
        this.pageLogRepo = pageLogRepo;
        this.vPageItemService = vPageItemService;

        this.objectMapper = new ObjectMapper();
        this.itemRepoDict = new HashMap<>();
        initItemRepoDict();
        this.pageItemGetterMap = new HashMap<>();
        initPageItemGetterMap();
    }

    // =========================================================================
    // 读方法 - 对应 .NET VPageDraft.GetVPage / GetNewVPage / CopyNewVPage
    // =========================================================================

    /**
     * 按 pageID 读取草稿
     * 对应 .NET: VPageDraft.GetVPage(mallID, pageID)
     */
    public VPageDraft getDraftPage(long mallID, long pageID) {
        IndexPageDraft page = indexPageDraftRepo.getById(pageID);
        if (page == null || page.getMallID() != mallID) {
            return null;
        }
        return buildVPageDraft(page, false, mallID);
    }

    /**
     * 读取草稿（V2，设置 Verson=2，清空 PlatForm）
     * 对应 .NET: VPageDraft.GetNewVPage(mallID, pageID, pageGuid, isPublish)
     */
    public VPageDraft getNewDraftPage(long mallID, long pageID, String pageGuid, boolean isPublish) {
        IndexPageDraft page = indexPageDraftRepo.getById(pageID);
        if (page == null || page.getMallID() != mallID) {
            return null;
        }
        page.setDraftID(pageID);
        page.setVerson(2);
        page.setPlatForm(PlatForm.None.getCode());
        if (page.getPageApplyPlatformList() == null || page.getPageApplyPlatformList().isEmpty()) {
            page.setPageApplyPlatformList(new ArrayList<>());
        }
        return buildVPageDraft(page, isPublish, mallID);
    }

    /**
     * 复制草稿，按 guidList 过滤 PageApplyPlatformList
     * 对应 .NET: VPageDraft.CopyNewVPage(mallID, pageID, pageGuid, guidList)
     */
    public VPageDraft copyDraftPage(long mallID, long pageID, String pageGuid, List<String> guidList) {
        IndexPageDraft page = indexPageDraftRepo.getById(pageID);
        if (page == null || page.getMallID() != mallID) {
            return null;
        }
        page.setVerson(2);
        if (guidList != null && !guidList.isEmpty()
                && page.getPageApplyPlatformList() != null && !page.getPageApplyPlatformList().isEmpty()) {
            List<PageApplyPlatform> filtered = new ArrayList<>();
            for (PageApplyPlatform item : page.getPageApplyPlatformList()) {
                if (guidList.contains(item.getGuid())) {
                    item.setPageStatus(0);
                    filtered.add(item);
                }
            }
            page.setPageApplyPlatformList(filtered);
        } else {
            page.setPageApplyPlatformList(new ArrayList<>());
        }
        return buildVPageDraft(page, false, mallID);
    }

    // =========================================================================
    // 写方法 - 对应 .NET VPageDraft.Save / SetActive / SetActiveV2
    // =========================================================================

    /**
     * 保存草稿（写主表 + 各组件子表）
     * 对应 .NET: VPageDraft.Save(isCopyDraft)
     */
    public void saveDraft(VPageDraft vPageDraft, boolean isCopyDraft) {
        updateItems(vPageDraft, isCopyDraft);
        updateBottomMenu(vPageDraft, isCopyDraft);
        saveContainer(vPageDraft);
    }

    /**
     * 设置草稿为激活状态（V1，批量置其他草稿未激活）
     * 对应 .NET: VPageDraft.SetActive
     */
    public void setActive(VPageDraft vPageDraft, Long mallID, Long id,
                          Integer platForm, Integer pageType, String pageSettingName, String appId) {
        indexPageDraftRepo.updateActive(mallID, id, platForm, pageType, appId);

        IndexPage page = vPageDraft.getPage();
        page.setPublishState(1);
        page.setIsActive(true);
        if (pageSettingName != null && !pageSettingName.isEmpty()) {
            page.setPageSettingName(pageSettingName);
        }
        saveContainer(vPageDraft);
    }

    /**
     * 设置草稿为激活状态（V2，直接修改当前草稿状态）
     * 对应 .NET: VPageDraft.SetActiveV2
     */
    public void setActiveV2(VPageDraft vPageDraft, Long mallID, Long id,
                            Integer platForm, Integer pageType, String pageSettingName, String appId) {
        IndexPage page = vPageDraft.getPage();
        page.setPageType(pageType);
        page.setPlatForm(platForm);
        page.setPublishState(1);
        page.setIsActive(true);
        if (pageSettingName != null && !pageSettingName.isEmpty()) {
            page.setPageSettingName(pageSettingName);
        }
        indexPageDraftRepo.update(page, null,
                vPageDraft.getUserId(), vPageDraft.getUserName(), LocalDateTime.now(), true);
    }

    /**
     * 添加页面操作日志
     * 对应 .NET: VPageDraft.AddPageLog
     */
    public void addPageLog(IndexPage page, String remark) {
        IndexPageLog log = ModelConverter.convertObject(page, IndexPageLog.class);
        // 清空 ID，避免从 page 复制过来的 ID 导致 insert 时 _id 冲突（对应 C# modelLog.ID = 0）
        log.setId(null);
        log.setRemark(remark);
        pageLogRepo.insert(log);
    }

    // =========================================================================
    // 私有：构建 VPageDraft（读流程）
    // =========================================================================

    private VPageDraft buildVPageDraft(IndexPageDraft page, boolean isPublish, long mallID) {
        fixPage(page);
        List<IPageItem> exItemList = loadExItemList(page, isPublish);
        VPageDraft draft = new VPageDraft(page, exItemList, mallID, null, null, LocalDateTime.now());
        return draft;
    }

    private List<IPageItem> loadExItemList(IndexPage page, boolean isPublish) {
        List<IPageItem> result = new ArrayList<>();
        if (page.getPageItemList() == null) {
            return result;
        }
        for (PageItem pageItem : page.getPageItemList()) {
            IPageItem iPageItem = resolvePageItem(page, pageItem, isPublish);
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

    private IPageItem resolvePageItem(IndexPage page, PageItem pageItem, boolean isPublish) {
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
        if (pageItem.getPageAsse() == PageAsse.Navigator.getCode()) {
            return handleNaviStyle3(baseET, isPublish);
        }
        IPageItem item = (IPageItem) baseET;
        if (pageItem.getPageAsse() == PageAsse.Custom.getCode() && item.getPageAsseID() == 0) {
            item.setPageAsseID(pageItem.getPageAsseID());
        }
        return item;
    }

    // =========================================================================
    // 私有：写流程（updateItems / updateBottomMenu / saveContainer）
    // =========================================================================

    private void updateItems(VPageDraft vPageDraft, boolean isCopyDraft) {
        IndexPage page = vPageDraft.getPage();
        List<IPageItem> exPageItemList = vPageDraft.getExItemList();

        // 资源列表：按 PageAsse 分发到各组件 handler（对齐 C# VPage.GetVPageItem 按 PageAsse 传 sysResList/rowResList/...）
        // C# SysfuncBusiness.DealRes 会消费 sysResList 逐个更新组件的 SysfunctionResID，这里复用同一份列表，按组件顺序消费。
        // 采用可变副本，每匹配一个组件的资源就移除已用部分（对齐 C# InitSysResList 的 RemoveRange 语义）。
        List<SysfunctionRes> sysResList = new ArrayList<>(vPageDraft.getSysResList());
        List<SysfunctionRes> rowResList = new ArrayList<>(vPageDraft.getRowResList());
        List<SysfunctionRes> bottomResList = new ArrayList<>(vPageDraft.getBottomResList());
        List<SysfunctionRes> userInfoResList = new ArrayList<>(vPageDraft.getUserInfoResList());
        log.info("[sysfunc-debug] updateItems 开始, exPageItemList.size={}, sysResList.size={}, rowResList.size={}, bottomResList.size={}, userInfoResList.size={}",
                exPageItemList != null ? exPageItemList.size() : 0, sysResList.size(), rowResList.size(), bottomResList.size(), userInfoResList.size());

        List<PageItem> pageItemList = new ArrayList<>();

        for (IPageItem pageItem : exPageItemList) {
            VPageItem handler = VPageItemFactory.create(pageItem);

            if (handler == null || !(handler.pageItem instanceof BaseCommonEntity)) {
                log.info("[sysfunc-debug] updateItems 跳过组件 (handler null 或非 BaseCommonEntity), PageAsse={}", pageItem != null ? pageItem.getPageAsse() : null);
                continue;
            }

            log.info("[sysfunc-debug] updateItems 处理组件 PageAsse={}, class={}, needPersist={}",
                    pageItem.getPageAsse(), handler.getClass().getSimpleName(), handler.needPersist());
            // 按 PageAsse 分发对应资源列表（对齐 C# VPageItemFactory.GetVPageItem 的传参）
            dispatchResList(handler, sysResList, rowResList, bottomResList, userInfoResList);
            log.info("[sysfunc-debug] dispatchResList 后 handler.sysResList.size={}, 剩余 sysResList.size={}",
                    handler.sysResList != null ? handler.sysResList.size() : 0, sysResList.size());

            // 容器型组件（电商/秒杀/浮标/商户等）不写独立子表，对齐 C# VPageItem.Update() 空实现。
            // 这类组件的 PageAsseID 在 reUsePageItemID/saveContainer 流程中处理，无需 repo。
            if (!handler.needPersist()) {
                PageItem item = new PageItem();
                item.setPageAsse(handler.pageItem.getPageAsse());
                item.setPageAsseID(((BaseCommonEntity) handler.pageItem).getId());
                pageItemList.add(item);
                continue;
            }

            IBaseETRepo repo = getItemRepo(pageItem.getPageAsse());
            vPageItemService.update(handler, repo,
                    vPageDraft.getMallId(), vPageDraft.getUserId(), vPageDraft.getUserName(),
                    false, isCopyDraft);

            PageItem item = new PageItem();
            item.setPageAsse(handler.pageItem.getPageAsse());
            item.setPageAsseID(((BaseCommonEntity) handler.pageItem).getId());
            pageItemList.add(item);
        }

        page.setPageItemList(pageItemList);
    }

    /**
     * 按 PageAsse 分发资源列表到组件 handler，并对齐 C# InitSysResList：按组件资源数量从对应 resList 头部消费。
     *
     * <p>对应 C# VPageItemFactory.GetVPageItem：Navigator/FocusPhotos/Menu 用 sysResList，
     * Row/LongGraph 用 rowResList，BottomMenu 用 bottomResList，UC_UserInfo 用 userInfoResList。
     * 每个组件消费时，按其 getResList().size() 从对应列表头部取走相应数量（C# InitSysResList 的 GetRange+RemoveRange 语义）。
     */
    private void dispatchResList(VPageItem handler,
                                 List<SysfunctionRes> sysResList,
                                 List<SysfunctionRes> rowResList,
                                 List<SysfunctionRes> bottomResList,
                                 List<SysfunctionRes> userInfoResList) {
        Integer pageAsse = handler.pageItem.getPageAsse();
        List<SysfunctionRes> target = null;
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
            log.info("[sysfunc-debug] dispatchResList target=null (PageAsse={} 不消费 resList)", pageAsse);
            return;
        }

        // 对齐 C# InitSysResList：按组件 getResList().size() 从 target 头部消费
        List<ISysfunctionRes> resList = handler.getResList();
        int count = resList != null ? resList.size() : 0;
        log.info("[sysfunc-debug] dispatchResList PageAsse={}, getResList.count={}, target.size={}",
                pageAsse, count, target != null ? target.size() : -1);
        if (count <= 0 || count > target.size()) {
            // 资源数量不匹配，按 C# 语义直接返回（不消费），避免错位
            log.warn("[sysfunc-debug] dispatchResList 守卫 bail! count={}, target.size={}, 不消费 (组件没拿到资源 → 不会更新)",
                    count, target != null ? target.size() : -1);
            return;
        }
        List<SysfunctionRes> consumed = new ArrayList<>(target.subList(0, count));
        handler.setSysResList(consumed);
        target.subList(0, count).clear();
        log.info("[sysfunc-debug] dispatchResList 消费成功, consumed 第一个={}",
                !consumed.isEmpty() && consumed.get(0) != null
                        ? "ID=" + consumed.get(0).getId() + ",CmsType=" + consumed.get(0).getCmsType() + ",OL1=" + consumed.get(0).getOptionLevel1()
                        : (consumed.isEmpty() ? "空列表" : "null元素"));
    }

    private void updateBottomMenu(VPageDraft vPageDraft, boolean isCopyDraft) {
        IndexPage page = vPageDraft.getPage();
        BasePageItem pageItem = page.getBottomMenu();
        if (pageItem == null) {
            return;
        }
        IndexPageDraft orgPage = indexPageDraftRepo.getById(page.getId());
        BasePageItem orgPageItem = orgPage != null ? orgPage.getBottomMenu() : null;

        IBaseETRepo repo = getItemRepo(pageItem.getPageAsse());
        VPageItem handler = VPageItemFactory.create(pageItem);
        if (handler == null) {
            return;
        }
        // 固底菜单消费 bottomResList（对齐 C# VPage.UpdateBottomMenu → GetVPageItem 传 BottomResList）
        dispatchResList(handler,
                new ArrayList<>(), new ArrayList<>(),
                new ArrayList<>(vPageDraft.getBottomResList()), new ArrayList<>());
        vPageItemService.updateSysResOnly(handler, orgPageItem,
                vPageDraft.getMallId(), AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName(),
                false, isCopyDraft);
    }

    private void saveContainer(VPageDraft vPageDraft) {
        IndexPage page = vPageDraft.getPage();
        List<IPageItem> exItemList = vPageDraft.getExItemList();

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
            IndexPageDraft originModel = indexPageDraftRepo.getById(page.getId());
            if (originModel == null) {
                // 对齐 C#：ID > 0 但查不到，直接 return，不做任何操作
                return;
            }
            setContainerData(originModel, page);
            indexPageDraftRepo.update(originModel, null,
                    AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName(), vPageDraft.getUpdateTime(), true);
            return;
        }

        // ID = 0：新建，对齐 C# upsert 语义，直接 insert
        indexPageDraftRepo.insert(page, vPageDraft.getUserId(), vPageDraft.getUserName());
    }

    // =========================================================================
    // 私有：公共辅助方法
    // =========================================================================

    private void fixPage(IndexPage page) {
        if (page.getBottomMenu() != null && page.getBottomMenu().getPageAsse() == 0) {
            page.getBottomMenu().setPageAsse(PageAsse.BottomMenu.getCode());
        }
        if (page.getPageType() == PageType.UCPage.getCode()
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

    private IPageItem handleNaviStyle3(BasePageItem baseET, boolean isPublish) {
        if (isPublish) {
            return (IPageItem) baseET;
        }
        try {
            IndexNavigator nav = (IndexNavigator) baseET;
            if (Objects.equals(nav.getSideBar(), PageSideBar.Style3.getCode())) {
                List<NaviStyle4Model> models = objectMapper.readValue(nav.getSideBarContent(),
                        objectMapper.getTypeFactory().constructCollectionType(List.class, NaviStyle4Model.class));
                nav.setSideBarContent(style3ToJson(models));
            }
            return nav;
        } catch (Exception e) {
            log.warn("handleNaviStyle3 failed", e);
            return (IPageItem) baseET;
        }
    }

    private String style3ToJson(List<NaviStyle4Model> models) {
        List<NaviStyle4ModelV2> result = new ArrayList<>();
        if (models == null) {
            return "[]";
        }
        for (NaviStyle4Model item : models) {
            NaviStyle4ModelV2 city = new NaviStyle4ModelV2();
            city.setCity(item.getCity());
            city.setMall(new ArrayList<>());
            if (item.getMall() != null) {
                for (NaviStyle4MallModel child : item.getMall()) {
                    NaviStyle4MallModelV2 mall = new NaviStyle4MallModelV2();
                    mall.setMallId(child.getMallId());
                    mall.setMallName(child.getMallName());
                    city.getMall().add(mall);
                }
            }
            result.add(city);
        }
        try {
            return objectMapper.writeValueAsString(result);
        } catch (Exception e) {
            return "[]";
        }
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
