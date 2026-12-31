package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageFocusPhotoStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageTemplateStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.IndexTemplateHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PagePrepareHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ShoppingTemplateHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.UcTemplateHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageV2;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import org.apache.commons.lang3.BooleanUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.AbstractMap.SimpleEntry;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * 页面构建服务
 * 根据IndexPage构建VPageV2，包含页面组件的解析和修复
 */
@Service
public class PageBuilderV2Service {

    private static final Logger log = LoggerFactory.getLogger(PageBuilderV2Service.class);

    @Autowired
    private IndexPageRepo indexPageRepo;
    @Autowired
    private IndexPageDraftRepo indexPageDraftRepo;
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
    private MallRepository mallRepository;
    @Autowired
    private IndexTemplateHelper indexTemplateHelper;
    @Autowired
    private ShoppingTemplateHelper shoppingTemplateHelper;
    @Autowired
    private UcTemplateHelper ucTemplateHelper;
    @Autowired
    private PageTemplateDataService pageTemplateDataService;

    private Map<PageAsse, Object> itemRepoMap;



    /**
     * 根据商场ID和页面ID获取VPage（草稿）
     */
    public VPageV2 getVPageByDraft(Long mallID, Long pageID) {
        IndexPageDraft page = indexPageDraftRepo.getById(pageID);
        if (page == null || !mallID.equals(page.getMallID())) {
            return null;
        }
        return getVPage(page);
    }

    /**
     * 根据商场ID和页面ID获取VPage（已发布）
     */
    public VPageV2 getVPage(Long mallID, Long pageID,Boolean isDraft) {
        IndexPage page = null;
        if (BooleanUtils.isTrue(isDraft)) {
            page =indexPageDraftRepo.getById(pageID);
        }else {
            page = indexPageRepo.getById(pageID);
        }

        if (page == null || !mallID.equals(page.getMallID())) {
            return null;
        }
        return getVPage(page);
    }

    /**
     * 根据IndexPage获取VPage
     */
    public VPageV2 getVPage(IndexPage page) {
        if (page == null) {
            return null;
        }
        fixPage(page);
        List<IPageItem> exPageItemList = buildExPageItemList(page);
        return new VPageV2(page, exPageItemList, page.getMallID(), null, null);
    }

    /**
     * 根据IndexPageDraft获取VPage
     */
    public VPageV2 getVPage(IndexPageDraft page) {
        if (page == null) {
            return null;
        }
        fixPage(page);
        List<IPageItem> exPageItemList = buildExPageItemList(page);
        return new VPageV2(page, exPageItemList, page.getMallID(), null, null);
    }

    /**
     * 构建页面组件列表
     */
    private List<IPageItem> buildExPageItemList(IndexPage page) {
        List<IPageItem> exPageItemList = new ArrayList<>();
        List<PageItem> pageItemList = page.getPageItemList();
        if (pageItemList == null) {
            return exPageItemList;
        }

        for (PageItem pageItem : pageItemList) {
            IPageItem iPageItem = resolvePageItem(page, pageItem);
            if (iPageItem != null) {
                exPageItemList.add(iPageItem);
            }
        }
        return exPageItemList;
    }

    /**
     * 解析单个页面组件
     */
    private IPageItem resolvePageItem(IndexPage page, PageItem pageItem) {
        PageAsse pageAsse = CommonEnum.getEnum(pageItem.getPageAsse(), PageAsse.class);
        if (pageAsse == null) {
            return null;
        }

        // 嵌入式组件直接从page获取
        IPageItem iPageItem = getEmbeddedItem(page, pageAsse, pageItem);
        if (iPageItem != null) {
            return iPageItem;
        }

        // 从对应Repository获取
        Object repo = getItemRepoMap().get(pageAsse);
        if (repo == null || pageItem.getPageAsseID() == null || pageItem.getPageAsseID() <= 0) {
            return null;
        }

        iPageItem = getOneFromRepo(repo, pageItem.getPageAsseID());
        if (iPageItem == null) {
            return null;
        }

        // Custom类型特殊处理
        if (pageAsse == PageAsse.Custom && (iPageItem.getPageAsseID() == null || iPageItem.getPageAsseID() == 0)) {
            iPageItem.setPageAsseID(pageItem.getPageAsseID());
        }
        if (iPageItem.getPageAsse() == null || iPageItem.getPageAsse() == 0) {
            iPageItem.setPageAsse(pageItem.getPageAsse());
        }
        return iPageItem;
    }

    /**
     * 获取嵌入式组件
     */
    private IPageItem getEmbeddedItem(IndexPage page, PageAsse pageAsse, PageItem pageItem) {
        switch (pageAsse) {
            case UC_UserInfo: return page.getUserInfo();
            case UC_UserCard: return page.getUserCard();
            case UC_UserCardPlus: return page.getUserCardPlus();
            case UC_ECommerce: return page.getECommerce();
            case Tuan_Seckill: return page.getTuanSeckill();
            case Seckill: return page.getSeckill();
            case General_Seckill: return page.getGeneralSeckill();
            case Buoy: return page.getBuoy();
            case Merchant_List: return page.getMerchant();
            case Empty:
                List<EmptyPageItem> emptyItems = page.getEmptyPageItems();
                if (emptyItems == null) return null;
                return emptyItems.stream()
                    .filter(t -> Objects.equals(t.getPageAsseID(), pageItem.getPageAsseID()))
                    .findFirst().orElse(null);
            default: return null;
        }
    }

    /**
     * 修复页面数据
     */
    private void fixPage(IndexPage page) {
        if (page == null) return;

        // 修复底部菜单
        BottomMenu bottomMenu = page.getBottomMenu();
        if (bottomMenu != null && (bottomMenu.getPageAsse() == null || bottomMenu.getPageAsse() == 0)) {
            bottomMenu.setPageAsse(PageAsse.BottomMenu.getCode());
        }

        // 修复用户中心默认按钮
        if (page.getPageType() != null && page.getPageType() == PageType.UCPage.getCode()) {
            UserInfoPageItem userInfo = page.getUserInfo();
            if (userInfo != null && (userInfo.getButtonList() == null || userInfo.getButtonList().isEmpty())) {
                userInfo.setButtonList(Arrays.asList(
                    new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true),
                    new UserInfoButton(UserInfoButtonType.Message.getCode(), true),
                    new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true)
                ));
            }
        }
    }

    @SuppressWarnings("unchecked")
    private IPageItem getOneFromRepo(Object repo, Long id) {
        try {
            if (repo instanceof SPMallBaseRepository) {
                Object entity = ((SPMallBaseRepository<Object, Long>) repo).findById(id);
                if (entity instanceof IPageItem) {
                    return (IPageItem) entity;
                }
            }
        } catch (Exception e) {
            log.error("getOneFromRepo error", e);
        }
        return null;
    }

    private Map<PageAsse, Object> getItemRepoMap() {
        if (itemRepoMap == null) {
            itemRepoMap = new EnumMap<>(PageAsse.class);
            itemRepoMap.put(PageAsse.Row, rowRepo);
            itemRepoMap.put(PageAsse.Navigator, naviRepo);
            itemRepoMap.put(PageAsse.FocusPhotos, fpRepo);
            itemRepoMap.put(PageAsse.Menu, menuRepo);
            itemRepoMap.put(PageAsse.Article, articlePageItemRepo);
            itemRepoMap.put(PageAsse.Custom, customPageItemRepo);
            itemRepoMap.put(PageAsse.Activity, flowPageItemRepo);
            itemRepoMap.put(PageAsse.Discount, flowPageItemRepo);
            itemRepoMap.put(PageAsse.Integral, flowPageItemRepo);
            itemRepoMap.put(PageAsse.LongGraph, rowRepo);
            itemRepoMap.put(PageAsse.Member, flowPageItemRepo);
            itemRepoMap.put(PageAsse.DyLongGraph, flowPageItemRepo);
            itemRepoMap.put(PageAsse.GoodsFlow, flowPageItemRepo);
        }
        return itemRepoMap;
    }

    /**
     * 获取新模板页面组件列表
     * 对应C#: GetNewTemplate
     */
    public List<BasePageItem> getNewTemplate(Long mallID) {
        List<BasePageItem> pageItemList = new ArrayList<>();

        // FocusPhotos - 滚动屏焦点图
        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setFocusPhotoStyle(PageFocusPhotoStyle.BannerNarrow.getCode());
        fp.setPhotoInfoList(new ArrayList<>());
        for (int i = 1; i <= 4; i++) {
            PhotoInfo photoInfo = new PhotoInfo();
            photoInfo.setName("选项" + i);
            fp.getPhotoInfoList().add(photoInfo);
        }

        // IndexMenu - 首页菜单
        IndexMenu menu = new IndexMenu();
        menu.setIndexMenuStyle(IndexMenuStyle.Five.getCode());
        menu.setMenuItemList(new ArrayList<>());
        for (int i = 1; i <= 5; i++) {
            MenuItem menuItem = new MenuItem();
            menuItem.setName("选项" + i);
            menu.getMenuItemList().add(menuItem);
        }

        // IndexMenu - 用户中心菜单 (一级多行结构)
        IndexMenu ucMenu = new IndexMenu();
        ucMenu.setIndexMenuStyle(IndexMenuStyle.OneLevel_NRows.getCode());
        ucMenu.setName("标题");
        ucMenu.setMenuItemList(new ArrayList<>());
        for (int i = 1; i <= 4; i++) {
            MenuItem menuItem = new MenuItem();
            menuItem.setName("选项" + i);
            ucMenu.getMenuItemList().add(menuItem);
        }

        // BottomMenu - 固底菜单
        BottomMenu bottomMenu = new BottomMenu();
        bottomMenu.setItemList(new ArrayList<>());
        for (int i = 1; i <= 5; i++) {
            BottomMenu item = new BottomMenu();
            item.setName("选项" + i);
            bottomMenu.getItemList().add(item);
        }

        // ArticlePageItem - 富文本
        ArticlePageItem article = new ArticlePageItem();

        // CustomPageItem - 自定义组件
        CustomPageItem custom = new CustomPageItem();

        // EmptyPageItem - 辅助空白组件
        EmptyPageItem emptyPageItem = new EmptyPageItem();

        // FlowPageItem - 活动组件
        FlowPageItem activity = new FlowPageItem(PageAsse.Activity.getCode());
        FlowPageItem discount = new FlowPageItem(PageAsse.Discount.getCode());
        FlowPageItem integral = new FlowPageItem(PageAsse.Integral.getCode());
        FlowPageItem member = new FlowPageItem(PageAsse.Member.getCode());
        FlowPageItem dyLongGraph = new FlowPageItem(PageAsse.DyLongGraph.getCode());
        FlowPageItem goodsFlow = new FlowPageItem(PageAsse.GoodsFlow.getCode());

        // UserInfoPageItem - 会员信息
        UserInfoPageItem userInfo = new UserInfoPageItem();
        userInfo.setUserInfoStyle(1);
        userInfo.setHasCardBg(false);
        userInfo.setButtonList(Arrays.asList(
                new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true),
                new UserInfoButton(UserInfoButtonType.Message.getCode(), true),
                new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true),
                new UserInfoButton(UserInfoButtonType.Integral.getCode(), true)
        ));
        PaidMemberInfo seniorMember = new PaidMemberInfo();
        seniorMember.setContent(Arrays.asList(new TitleContent(), new TitleContent()));
        userInfo.setSeniorMember(seniorMember);

        // UserCardPageItem - 会员卡
        UserCardPageItem userCard = new UserCardPageItem();
        userCard.setUserCardStyle(1);

        // UserCardPlusPageItem - 付费会员卡
        UserCardPlusPageItem userCardPlus = new UserCardPlusPageItem();

        // ECommercePageItem - 电商推广组件
        ECommercePageItem ecommerce = new ECommercePageItem();

        // TuanSeckillPageItem - 电商团购秒杀
        TuanSeckillPageItem tuanseckill = new TuanSeckillPageItem();

        // SeckillPageItem - 限时秒杀
        SeckillPageItem seckill = new SeckillPageItem();

        // GeneralSeckillPageItem - 普通秒杀
        GeneralSeckillPageItem generalseckill = new GeneralSeckillPageItem();

        // BuoyPageItem - 浮标
        BuoyPageItem buoy = new BuoyPageItem();

        // MerchantPageItem - 商户列表
        MerchantPageItem merchant = new MerchantPageItem();

        // ShopGoodsPageItem - 商品2.0
        ShopGoodsPageItem shopgoods = new ShopGoodsPageItem();

        // AlipayMemberPageItem - 小程序会员卡【支付宝】
        AlipayMemberPageItem alipayMember = new AlipayMemberPageItem();

        // VipMemberPageItem - 付费会员会员卡
        VipMemberPageItem vipmember = new VipMemberPageItem();

        // VipMemberBottomMenuPageItem - 付费会员底栏
        VipMemberBottomMenuPageItem vipMemberBottomMenu = new VipMemberBottomMenuPageItem();

        // VipInterestsPageItem - 付费会员权益
        VipInterestsPageItem vipInterestsPageItem = new VipInterestsPageItem();

        // WeChatAdPageItem - 微信广告
        WeChatAdPageItem wechatAdPageItem = new WeChatAdPageItem();

        // MedalPageItem - 勋章
        MedalPageItem medalPageItem = new MedalPageItem();

        // 添加到列表
        pageItemList.add(fp);
        pageItemList.add(menu);
        pageItemList.add(ucMenu);
        pageItemList.add(bottomMenu);
        pageItemList.add(article);
        pageItemList.add(custom);
        pageItemList.add(emptyPageItem);
        pageItemList.add(userInfo);
        pageItemList.add(userCard);
        pageItemList.add(userCardPlus);
        pageItemList.add(ecommerce);
        pageItemList.add(tuanseckill);
        pageItemList.add(seckill);
        pageItemList.add(generalseckill);
        pageItemList.add(buoy);
        pageItemList.add(merchant);
        pageItemList.add(shopgoods);
        pageItemList.add(alipayMember);
        pageItemList.add(vipmember);
        pageItemList.add(vipMemberBottomMenu);
        pageItemList.add(vipInterestsPageItem);
        pageItemList.add(wechatAdPageItem);
        pageItemList.add(medalPageItem);
        pageItemList.add(activity);
        pageItemList.add(discount);
        pageItemList.add(integral);
        pageItemList.add(member);
        pageItemList.add(dyLongGraph);
        pageItemList.add(goodsFlow);

        // 设置MallID
        for (BasePageItem pageItem : pageItemList) {
            pageItem.setMallID(mallID);
        }

        return pageItemList;
    }

    /**
     * 获取新页面模板数据列表
     * 对应C#: GetNewPageTemplateDataList
     */
    public List<Object> getNewPageTemplateDataList(Long mallID, PlatForm platForm) {
        List<Object> objList = new ArrayList<>();

        Mall mall = mallRepository.findById(mallID);
        if (mall == null) {
            return objList;
        }

        // 小程序首页模板
        if (platForm == PlatForm.WeiXin) {
            // 小程序首页模板逻辑 - 可以根据需要实现
            objList.add(pageTemplateDataService.getMiniIndexPageTemplates(mall));
        }

        objList.add(indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm));
        objList.add(indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.SideBar, platForm));
        objList.add(indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.FullScreen, platForm));
        objList.add(indexTemplateHelper.getIndexPageTemplateDataV2(mall, PageTemplateStyle.ThirdIndex, platForm));

        objList.add(shoppingTemplateHelper.getShoppingTemplateData(mall, PageTemplateStyle.ShoppingIndexTemplate1, platForm));

        objList.add(getVipMemberTemplateData(mall, PageTemplateStyle.VipMemberTemplate1, platForm));
        objList.add(getVipMemberTemplateData2(mall, PageTemplateStyle.VipMemberTemplate2, platForm));

        objList.add(getEquityTemplateData(mall, PageTemplateStyle.MemberEquityTemplate1, platForm));

        objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm));
        objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc2, platForm));
        objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc3, platForm));
        objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc4, platForm));
        objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc5, platForm));
        objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.UcThirdIndex, platForm));

        return objList;
    }

    /**
     * 获取付费会员首页模板数据
     * 对应C#: GetVipMemberTemplateData
     */
    private Object getVipMemberTemplateData(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<IPageItem> exPageItemList = new ArrayList<>();

        Long mallID = mall.getId();
        String mallLogo = mall.getLogo();
        String mallName = mall.getName();
        if (mallName != null && mallName.length() > 20) {
            mallName = mallName.substring(0, 20);
        }

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPageTemplateStyle(templateStyle.getCode());
        page.setPlatForm(platForm.getCode());
        page.setPageType(PageType.VipMember.getCode());

        // 导航栏
        IndexNavigatorDraft navi = new IndexNavigatorDraft();
        navi.setMallID(mallID);
        navi.setPlatForm(platForm.getCode());
        navi.setNaviLeftStyle(1);
        navi.setNaviLeftAlign(1);
        navi.setNaviLeftPhoto(mallLogo);
        navi.setNaviLeftText(mallName);
        navi.setNaviRightStyle(0);
        exPageItemList.add(navi);

        // 焦点图
        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setMallID(mallID);
        fp.setPlatForm(platForm.getCode());
        fp.setFocusPhotoStyle(PageFocusPhotoStyle.BannerNarrow.getCode());
        fp.setDisplayWidth(750.0);
        fp.setDisplayHeight(320.0);
        fp.setPhotoInfoList(new ArrayList<>());
        fp.getPhotoInfoList().add(new PhotoInfo("图1", "sp_mall/e8/82/05/77-62c4-4a67-bf4a-6fd6905a2392.png"));
        exPageItemList.add(fp);

        // 会员卡
        VipMemberPageItem vipMember = new VipMemberPageItem();
        vipMember.setMallID(mallID);
        vipMember.setPlatForm(platForm.getCode());
        exPageItemList.add(vipMember);

        // 底部菜单
        BottomMenu bottomMenu = new BottomMenu();
        bottomMenu.setPageAsse(PageAsse.BottomMenu.getCode());
        bottomMenu.setMallID(mallID);
        bottomMenu.setPlatForm(platForm.getCode());
        bottomMenu.setItemList(new ArrayList<>());
        bottomMenu.getItemList().add(createBottomMenuItem("首页", "sp_mall/68/t9/sf/47-3000-4b9b-b577-6b242d1ee159.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("分类", "sp_mall/6a/te/s3/66-0725-4c09-a446-36aa068056dc.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("购物车", "sp_mall/69/ta/sb/0e-9397-4861-923a-123424a4aedb.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("我的订单", "sp_mall/69/t4/se/53-6e6e-4e95-89f7-06089b372264.png", 40, 40));
        bottomMenu.getItemList().add(createBottomMenuItem("个人中心", "sp_mall/61/ta/s4/70-eaae-498c-9cf8-54553dc66d2e.png", 40, 40));
        page.setBottomMenu(bottomMenu);

        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.Navigator.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.FocusPhotos.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.VipMember.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.BottomMenu.getCode(), null));

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");

        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", new ArrayList<>());

        return result;
    }

    /**
     * 获取付费会员首页模板数据2
     * 对应C#: GetVipMemberTemplateData2
     */
    private Object getVipMemberTemplateData2(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<IPageItem> exPageItemList = new ArrayList<>();

        Long mallID = mall.getId();
        String mallLogo = mall.getLogo();
        String mallName = mall.getName();
        if (mallName != null && mallName.length() > 20) {
            mallName = mallName.substring(0, 20);
        }

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPageTemplateStyle(templateStyle.getCode());
        page.setPlatForm(platForm.getCode());
        page.setPageType(PageType.IndexPage.getCode());

        // 导航栏
        IndexNavigatorDraft navi = new IndexNavigatorDraft();
        navi.setMallID(mallID);
        navi.setPlatForm(platForm.getCode());
        navi.setNaviLeftStyle(1);
        navi.setNaviLeftAlign(1);
        navi.setNaviLeftPhoto(mallLogo);
        navi.setNaviLeftText(mallName);
        navi.setNaviRightStyle(0);
        exPageItemList.add(navi);

        // 会员信息
        UserInfoPageItem userInfo = new UserInfoPageItem();
        userInfo.setMallID(mallID);
        userInfo.setPlatForm(platForm.getCode());
        userInfo.setUserInfoStyle(5);
        userInfo.setHasCardBg(false);
        userInfo.setButtonList(Arrays.asList(
                new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true),
                new UserInfoButton(UserInfoButtonType.Message.getCode(), true),
                new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true),
                new UserInfoButton(UserInfoButtonType.Integral.getCode(), true)
        ));
        exPageItemList.add(userInfo);

        // 会员卡plus
        UserCardPlusPageItem userCardPlus = new UserCardPlusPageItem();
        userCardPlus.setMallID(mallID);
        userCardPlus.setPlatForm(platForm.getCode());
        exPageItemList.add(userCardPlus);

        // 底部菜单
        VipMemberBottomMenuPageItem vipBottomMenu = new VipMemberBottomMenuPageItem();
        vipBottomMenu.setMallID(mallID);
        vipBottomMenu.setPlatForm(platForm.getCode());
        exPageItemList.add(vipBottomMenu);

        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.Navigator.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.UC_UserInfo.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.UC_UserCardPlus.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.VipMemberBottomMenu.getCode(), null));

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");

        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", new ArrayList<>());

        return result;
    }

    /**
     * 获取会员权益模板数据
     * 对应C#: GetEquityTemplateData
     */
    private Object getEquityTemplateData(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<IPageItem> exPageItemList = new ArrayList<>();

        Long mallID = mall.getId();
        String mallLogo = mall.getLogo();
        String mallName = mall.getName();
        if (mallName != null && mallName.length() > 20) {
            mallName = mallName.substring(0, 20);
        }

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPageTemplateStyle(templateStyle.getCode());
        page.setPlatForm(platForm.getCode());
        page.setPageType(PageType.MemberEquity.getCode());

        // 导航栏
        IndexNavigatorDraft navi = new IndexNavigatorDraft();
        navi.setMallID(mallID);
        navi.setPlatForm(platForm.getCode());
        navi.setNaviLeftStyle(1);
        navi.setNaviLeftAlign(1);
        navi.setNaviLeftPhoto(mallLogo);
        navi.setNaviLeftText(mallName);
        navi.setNaviRightStyle(0);
        exPageItemList.add(navi);

        // 会员权益
        VipInterestsPageItem vipInterests = new VipInterestsPageItem();
        vipInterests.setMallID(mallID);
        vipInterests.setPlatForm(platForm.getCode());
        exPageItemList.add(vipInterests);

        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.Navigator.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.VipMemberInterests.getCode(), null));

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");

        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", new ArrayList<>());

        return result;
    }

    private BottomMenu createBottomMenuItem(String name, String photo, int width, int height) {
        BottomMenu item = new BottomMenu();
        item.setName(name);
        item.setPhoto(photo);
        item.setPhotoWidth(width);
        item.setPhotoHeight(height);
        return item;
    }

    /**
     * 统计瀑布流商品组件数量并检查精选商品信息
     * 对应C#: DeclareShopWaterfallFlowCount
     */
    public Tuple2<Integer, Boolean> declareShopWaterfallFlowCount(String strPageItemList) {
        int count = 0;
        boolean isChoiseGoods = true;
        try {
            ObjectMapper mapper = new ObjectMapper();
            JsonNode jArray = mapper.readTree(strPageItemList);
            for (JsonNode jToken : jArray) {
                PageAsse pageAsse = CommonEnum.getEnum(jToken.get("PageAsse").asInt(), PageAsse.class);
                if (pageAsse == null) {
                    continue;
                }
                switch (pageAsse) {
                    case DyLongGraph:
                        count++;
                        break;
                    case GoodsFlow:
                        FlowPageItemDraft pageItem1 = mapper.convertValue(jToken, FlowPageItemDraft.class);
                        if (pageItem1.getProductDisplayStyle() == 0) {
                            pageItem1.setProductDisplayStyle(2);
                        }
                        if (pageItem1.getProductDataSource() == 0) {
                            pageItem1.setProductDataSource(2);
                        }
                        if (pageItem1.getProductShowType() == 0) {
                            pageItem1.setProductShowType(2);
                        }
                        if (pageItem1.getProductShowType() != 3) {
                            count++;
                        } else {
                            if (pageItem1.getShoppingChoiseClassify() == null || pageItem1.getShoppingChoiseClassify().isEmpty()) {
                                isChoiseGoods = false;
                            }
                        }
                        break;
                    default:
                        continue;
                }
            }
        }catch (Exception ex) {
            return new PageBuilderV2Service.Tuple2<>(count, isChoiseGoods);
        }
        return new PageBuilderV2Service.Tuple2<>(count, isChoiseGoods);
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
