package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.*;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.IndexTemplateHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ShoppingTemplateHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.UcTemplateHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.PageTemplateDataService;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Variable;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.ImgConstraint;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Content;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 页面模板数据帮助类（newV2 版本）
 * 对应 C#: PageTemplateDataHelper
 */
@Service
public class PageTemplateDataHelper {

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

    // 新建组件数据（对应 C#: GetNewTmplDatas，旧版）
    public List<BasePageItem> getNewTmplDatas(long mallID, PlatForm platForm, PageType pageType) {
        List<BasePageItem> pageItemList = new ArrayList<>();

        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setFocusPhotoStyle(PageFocusPhotoStyle.BannerNarrow.getCode());
        fp.setPhotoInfoList(new ArrayList<>());
        for (int i = 1; i <= 4; i++) {
            PhotoInfo photoInfo = new PhotoInfo();
            photoInfo.setName("选项" + i);
            fp.getPhotoInfoList().add(photoInfo);
        }

        IndexMenu menu = new IndexMenu();
        menu.setIndexMenuStyle(IndexMenuStyle.Five.getCode());
        menu.setMenuItemList(new ArrayList<>());
        for (int i = 1; i <= 5; i++) {
            MenuItem menuItem = new MenuItem();
            menuItem.setName("选项" + i);
            menu.getMenuItemList().add(menuItem);
        }

        IndexMenu ucMenu = new IndexMenu();
        ucMenu.setIndexMenuStyle(IndexMenuStyle.OneLevel_NRows.getCode());
        ucMenu.setMarginTop(10);
        ucMenu.setName("标题");
        ucMenu.setMenuItemList(new ArrayList<>());
        for (int i = 1; i <= 4; i++) {
            MenuItem menuItem = new MenuItem();
            menuItem.setName("选项" + i);
            ucMenu.getMenuItemList().add(menuItem);
        }

        BottomMenu bottomMenu = new BottomMenu();
        bottomMenu.setItemList(new ArrayList<>());
        for (int i = 1; i <= 5; i++) {
            BottomMenu item = new BottomMenu();
            item.setName("选项" + i);
            bottomMenu.getItemList().add(item);
        }

        ArticlePageItem article = new ArticlePageItem();
        CustomPageItem custom = new CustomPageItem();
        EmptyPageItem emptyPageItem = new EmptyPageItem();

        FlowPageItem activity = new FlowPageItem();
        activity.setPageAsse(PageAsse.Activity.getCode());
        FlowPageItem discount = new FlowPageItem();
        discount.setPageAsse(PageAsse.Discount.getCode());
        FlowPageItem integral = new FlowPageItem();
        integral.setPageAsse(PageAsse.Integral.getCode());
        FlowPageItem member = new FlowPageItem();
        member.setPageAsse(PageAsse.Member.getCode());
        FlowPageItem dyLongGraph = new FlowPageItem();
        dyLongGraph.setPageAsse(PageAsse.DyLongGraph.getCode());
        FlowPageItem goodsFlow = new FlowPageItem();
        goodsFlow.setPageAsse(PageAsse.GoodsFlow.getCode());

        UserInfoPageItem userInfo = new UserInfoPageItem();
        userInfo.setUserInfoStyle(1);
        userInfo.setHasCardBg(false);
        userInfo.setButtonList(new ArrayList<>());
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.Message.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.Integral.getCode(), true));

        PaidMemberInfo seniorMember = new PaidMemberInfo();
        seniorMember.setContent(new ArrayList<>(Arrays.asList(new TitleContent(), new TitleContent())));
        userInfo.setSeniorMember(seniorMember);

        UserCardPageItem userCard = new UserCardPageItem();
        userCard.setUserCardStyle(1);

        UserCardPlusPageItem userCardPlus = new UserCardPlusPageItem();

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
        pageItemList.add(activity);
        pageItemList.add(discount);
        pageItemList.add(integral);
        pageItemList.add(member);
        pageItemList.add(dyLongGraph);
        pageItemList.add(goodsFlow);

        for (BasePageItem pageItem : pageItemList) {
            pageItem.setMallID(mallID);
            pageItem.setPlatForm(platForm.getCode());
            pageItem.setPageType(pageType.getCode());
        }

        return pageItemList;
    }

    // 新建组件（对应 C#: GetNewTemplate）
    public List<BasePageItem> getNewTemplate(long mallID, PlatForm platForm, PageType pageType) {
        List<BasePageItem> pageItemList = new ArrayList<>();

        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setFocusPhotoStyle(PageFocusPhotoStyle.BannerNarrow.getCode());
        fp.setPhotoInfoList(new ArrayList<>());
        for (int i = 1; i <= 4; i++) {
            fp.getPhotoInfoList().add(new PhotoInfo("选项" + i, null));
        }

        IndexMenu menu = new IndexMenu();
        menu.setIndexMenuStyle(IndexMenuStyle.Five.getCode());
        menu.setMenuItemList(new ArrayList<>());
        for (int i = 1; i <= 5; i++) {
            MenuItem menuItem = new MenuItem();
            menuItem.setName("选项" + i);
            menu.getMenuItemList().add(menuItem);
        }

        IndexMenu ucMenu = new IndexMenu();
        ucMenu.setIndexMenuStyle(IndexMenuStyle.OneLevel_NRows.getCode());
        ucMenu.setMarginTop(10);
        ucMenu.setName("标题");
        ucMenu.setMenuItemList(new ArrayList<>());
        for (int i = 1; i <= 4; i++) {
            MenuItem menuItem = new MenuItem();
            menuItem.setName("选项" + i);
            ucMenu.getMenuItemList().add(menuItem);
        }

        BottomMenu bottomMenu = new BottomMenu();
        bottomMenu.setItemList(new ArrayList<>());
        for (int i = 1; i <= 5; i++) {
            BottomMenu item = new BottomMenu();
            item.setName("选项" + i);
            bottomMenu.getItemList().add(item);
        }

        ArticlePageItem article = new ArticlePageItem();
        CustomPageItem custom = new CustomPageItem();
        EmptyPageItem emptyPageItem = new EmptyPageItem();

        FlowPageItem activity = new FlowPageItem();
        activity.setPageAsse(PageAsse.Activity.getCode());
        FlowPageItem discount = new FlowPageItem();
        discount.setPageAsse(PageAsse.Discount.getCode());
        FlowPageItem integral = new FlowPageItem();
        integral.setPageAsse(PageAsse.Integral.getCode());
        FlowPageItem member = new FlowPageItem();
        member.setPageAsse(PageAsse.Member.getCode());
        FlowPageItem dyLongGraph = new FlowPageItem();
        dyLongGraph.setPageAsse(PageAsse.DyLongGraph.getCode());
        FlowPageItem goodsFlow = new FlowPageItem();
        goodsFlow.setPageAsse(PageAsse.GoodsFlow.getCode());

        UserInfoPageItem userInfo = new UserInfoPageItem();
        userInfo.setUserInfoStyle(1);
        userInfo.setHasCardBg(false);
        userInfo.setButtonList(new ArrayList<>());
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.Message.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.Integral.getCode(), true));

        PaidMemberInfo seniorMember = new PaidMemberInfo();
        seniorMember.setContent(new ArrayList<>(Arrays.asList(new TitleContent(), new TitleContent())));
        userInfo.setSeniorMember(seniorMember);

        UserCardPageItem userCard = new UserCardPageItem();
        userCard.setUserCardStyle(1);

        UserCardPlusPageItem userCardPlus = new UserCardPlusPageItem();
        ECommercePageItem ecommerce = new ECommercePageItem();
        TuanSeckillPageItem tuanSeckill = new TuanSeckillPageItem();
        SeckillPageItem seckill = new SeckillPageItem();
        GeneralSeckillPageItem generalSeckill = new GeneralSeckillPageItem();
        BuoyPageItem buoy = new BuoyPageItem();
        MerchantPageItem merchant = new MerchantPageItem();
        ShopGoodsPageItem shopGoods = new ShopGoodsPageItem();
        AlipayMemberPageItem alipayMember = new AlipayMemberPageItem();
        VipMemberPageItem vipMember = new VipMemberPageItem();
        VipMemberBottomMenuPageItem vipMemberBottomMenu = new VipMemberBottomMenuPageItem();
        VipInterestsPageItem vipInterests = new VipInterestsPageItem();
        WeChatAdPageItem weChatAd = new WeChatAdPageItem();
        MedalPageItem medal = new MedalPageItem();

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
        pageItemList.add(tuanSeckill);
        pageItemList.add(seckill);
        pageItemList.add(generalSeckill);
        pageItemList.add(buoy);
        pageItemList.add(merchant);
        pageItemList.add(shopGoods);
        pageItemList.add(alipayMember);
        pageItemList.add(vipMember);
        pageItemList.add(vipMemberBottomMenu);
        pageItemList.add(vipInterests);
        pageItemList.add(weChatAd);
        pageItemList.add(medal);
        pageItemList.add(activity);
        pageItemList.add(discount);
        pageItemList.add(integral);
        pageItemList.add(member);
        pageItemList.add(dyLongGraph);
        pageItemList.add(goodsFlow);

        for (BasePageItem pageItem : pageItemList) {
            pageItem.setMallID(mallID);
            if (platForm != null) {
                pageItem.setPlatForm(platForm.getCode());
            }
            if (pageType != null) {
                pageItem.setPageType(pageType.getCode());
            }
        }

        return pageItemList;
    }

    /**
     * 旧版重载（仅 mallID，不设 PlatForm/PageType）—— 兼容 V2 PageV2Controller 等不关心平台归属的调用方
     */
    public List<BasePageItem> getNewTemplate(long mallID) {
        return getNewTemplate(mallID, null, null);
    }

    // 整体模板数据（对应 C#: GetPageTemplateDataList）
    public List<Object> getPageTemplateDataList(long mallID, PlatForm platForm, PageType pageType) {
        List<Object> objList = new ArrayList<>();

        if (pageType == null || pageType == PageType.IndexPage) {
            Mall mall = mallRepository.findById(mallID);

            // 小程序首页模板（Bug修复：条件应是 WeiXinMini，不是 WeiXin）
            if (platForm == PlatForm.WeiXinMini) {
                objList.addAll(pageTemplateDataService.getMiniIndexPageTemplates(mall));
            }

            objList.add(indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm));
            objList.add(indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.SideBar, platForm));
            objList.add(indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.FullScreen, platForm));
            objList.add(indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.ThirdIndex, platForm));

            objList.add(shoppingTemplateHelper.getShoppingTemplateData(mall, PageTemplateStyle.ShoppingIndexTemplate1, platForm));
        }

        if (pageType == null || pageType == PageType.UCPage) {
            objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm));
            objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc2, platForm));
            objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc3, platForm));
            objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc4, platForm));
            objList.add(ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.UcThirdIndex, platForm));
        }

        return objList;
    }

    // 整体模板数据（对应 C#: GetNewPageTemplateDataList）
    public List<Object> getNewPageTemplateDataList(long mallID, PlatForm platForm) {
        List<Object> objList = new ArrayList<>();

        Mall mall = mallRepository.findById(mallID);
        if (mall == null) {
            return objList;
        }

        // 小程序首页模板（Bug修复：条件应是 WeiXinMini，不是 WeiXin）
        if (platForm == PlatForm.WeiXinMini) {
            // Bug修复：应用 addAll 追加列表，不是赋值替换
            objList.addAll(pageTemplateDataService.getMiniIndexPageTemplates(mall));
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

    // 默认配置数据（对应 C#: GetPageDataDefault）
    public Object getPageDataDefault(long mallID, PlatForm platForm, PageType pageType) {
        Object obj = null;
        if (pageType == PageType.IndexPage) {
            Mall mall = mallRepository.findById(mallID);
            obj = getIndexPageDataDefault(mall, platForm);
        } else if (pageType == PageType.UCPage) {
            obj = ucTemplateHelper.getUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm);
        }
        return obj;
    }

    // 新商场初始化（对应 C#: InitMallPage）
    // TODO: 实现初始化逻辑，需注入 PageBuilderV2 并调用 saveAndPublish
    public void initMallPage(PlatForm platForm, PageType pageType, String environmentType,
                             long mallID, String mallName, String logoSrc,
                             long userID, String userName, PageJsonSettings settings) {
        // TODO: 对应 C# 中的 InitMallPage，依赖 PageBuilder.SaveAndPublish 和 GetInitMallHtmls
        // 涉及 H5 旧时代 HTML 模板逻辑，暂留 TODO
        throw new UnsupportedOperationException("initMallPage not yet implemented in newV2");
    }

    // 付费会员模板1（对应 C#: GetVipMemberTemplateData）
    private Object getVipMemberTemplateData(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
        List<IPageItem> exPageItemList = new ArrayList<>();

        Long mallID = mall.getId();
        String mallName = mall.getName();
        if (mallName != null && mallName.length() > 20) {
            mallName = mallName.substring(0, 20);
        }

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPageTemplateStyle(templateStyle.getCode());
        page.setPlatForm(platForm.getCode());
        page.setPageType(PageType.VipMember.getCode());

        PageGlobalSetting globalSetting = new PageGlobalSetting();
        globalSetting.setBgColor("");
        globalSetting.setBgPhoto("sp_mall/7f/70/s6/4d-fd5f-4b3b-85eb-211c3b3ad843.png");
        globalSetting.setIsCollect(false);
        globalSetting.setIsGrayTheme(false);
        globalSetting.setIsTurnOnHomeBtn(1);
        page.setGlobalSetting(globalSetting);

        // 付费会员卡片
        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.VipMember.getCode(), null));
        VipMemberPageItem vipMemberPageItem = new VipMemberPageItem();
        vipMemberPageItem.setMallID(mallID);
        vipMemberPageItem.setPlatForm(platForm.getCode());
        vipMemberPageItem.setChoiseStyle(1);
        vipMemberPageItem.setTitleColor("1");
        vipMemberPageItem.setTitleColorStyle(1);
        vipMemberPageItem.setFontColor("#E3C092");
        vipMemberPageItem.setPriceColor("#E3C092");
        vipMemberPageItem.setBtnBgColor("#FFC798");
        vipMemberPageItem.setBtnFontColor("#000000");
        vipMemberPageItem.setInterestsImg("sp_mall/7a/51/h7/0b-7ca0-4a8d-ac81-88a6086b23ed.png");
        exPageItemList.add(vipMemberPageItem);

        // 图文导航
        page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
        IndexMenu menu = new IndexMenu();
        menu.setMallID(mallID);
        menu.setPlatForm(platForm.getCode());
        menu.setIndexMenuStyle(IndexMenuStyle.Four.getCode());
        menu.setRevealEffect(1);
        menu.setRevealRows(2);
        menu.setBgChoise(2);
        menu.setMenuItemList(new ArrayList<>());
        menu.getMenuItemList().add(new MenuItem("会员专属券", "sp_mall/78/58/i9/ad-7615-48a0-aa08-2ec5aa0f2539.png", ""));
        menu.getMenuItemList().add(new MenuItem("我的券包", "sp_mall/7f/57/i7/42-33ff-4e7f-b045-da6a55075c0c.png", ""));
        menu.getMenuItemList().add(new MenuItem("我的券码", "sp_mall/72/5e/i1/e2-12bc-4d7a-af03-fd9b61c6d4e9.png", ""));
        menu.getMenuItemList().add(new MenuItem("自助积分", "sp_mall/71/55/i1/89-57cb-4a2d-a6d9-f6784d125198.png", ""));
        exPageItemList.add(menu);

        // 图文模板-单图
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        Row row = buildSinglePhotoRow(
                107, "temp7",
                new String[]{"margin-top:10px", "padding-left:16px", "padding-right:16px"},
                null,
                750, 750, 200, 750, 300,
                "sp_mall/7f/58/i6/49-0606-4dd7-ba9f-4fcb2609aaa8.png", 750, 200, 750, 300,
                PlatForm.WeiXinMini.getCode(), PageType.VipMember.getCode()
        );
        exPageItemList.add(row);

        // 付费会员权益
        page.getPageItemList().add(new PageItem(PageAsse.VipMemberInterests.getCode(), null));
        VipInterestsPageItem vipInterestsPageItem = new VipInterestsPageItem();
        vipInterestsPageItem.setMallID(mallID);
        vipInterestsPageItem.setPlatForm(platForm.getCode());
        vipInterestsPageItem.setMemberCardStyle(2);
        vipInterestsPageItem.setMarginTop(0);
        vipInterestsPageItem.setTitleStyle(1);
        vipInterestsPageItem.setTitleColer("#000000");
        vipInterestsPageItem.setNameColor("#333333");
        vipInterestsPageItem.setDescColor("#999999");
        vipInterestsPageItem.setSplitLineColor("#F5F5F5");
        exPageItemList.add(vipInterestsPageItem);

        // 付费会员底图
        page.getPageItemList().add(new PageItem(PageAsse.VipMemberBottomMenu.getCode(), null));
        VipMemberBottomMenuPageItem vipBottomMenu = new VipMemberBottomMenuPageItem();
        vipBottomMenu.setMallID(mallID);
        vipBottomMenu.setPlatForm(platForm.getCode());
        vipBottomMenu.setCardStyle(1);
        vipBottomMenu.setLeftBtnBGColor("#242225");
        vipBottomMenu.setLeftBtnFontColor("#E3C092");
        vipBottomMenu.setBtnBGColor("#FFC798");
        vipBottomMenu.setBtnFontColor("#000000");
        vipBottomMenu.setBottomColor("#FFFFFF");
        vipBottomMenu.setShareBtnImg("sp_mall/76/7e/xa/87-85f8-4a39-bde6-daf29fe152a8.png");
        vipBottomMenu.setExchangeBtnImg("sp_mall/78/7e/xf/8e-dfce-4ba2-a943-c3a699bbca13.png");
        vipBottomMenu.setShareImg("sp_mall/7b/59/ib/a9-56e8-4b78-b5e7-d0f35e9bafa6.png");
        vipBottomMenu.setShareContent("快来一起解锁特权吧~");
        exPageItemList.add(vipBottomMenu);

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");
        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);
        return result;
    }

    // 付费会员模板2（对应 C#: GetVipMemberTemplateData2）
    private Object getVipMemberTemplateData2(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
        List<IPageItem> exPageItemList = new ArrayList<>();

        Long mallID = mall.getId();
        String mallName = mall.getName();
        if (mallName != null && mallName.length() > 20) {
            mallName = mallName.substring(0, 20);
        }

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPageTemplateStyle(templateStyle.getCode());
        page.setPlatForm(platForm.getCode());
        page.setPageType(PageType.VipMember.getCode());

        PageGlobalSetting globalSetting = new PageGlobalSetting();
        globalSetting.setBgColor("");
        globalSetting.setBgPhoto("sp_mall/77/78/s8/13-cc75-45d3-8173-8119dfe7c1aa.png");
        globalSetting.setIsCollect(false);
        globalSetting.setIsGrayTheme(false);
        globalSetting.setIsTurnOnHomeBtn(1);
        page.setGlobalSetting(globalSetting);

        page.setPageItemList(new ArrayList<>());

        // 付费会员卡片
        page.getPageItemList().add(new PageItem(PageAsse.VipMember.getCode(), null));
        VipMemberPageItem vipMemberPageItem = new VipMemberPageItem();
        vipMemberPageItem.setMallID(mallID);
        vipMemberPageItem.setPlatForm(platForm.getCode());
        vipMemberPageItem.setChoiseStyle(2);
        vipMemberPageItem.setTitleColor("2");
        vipMemberPageItem.setTitleColorStyle(2);
        vipMemberPageItem.setMemberFontColor("#E3C092");
        vipMemberPageItem.setFontColor("#E3C092");
        vipMemberPageItem.setPriceColor("#FFFFFF");
        vipMemberPageItem.setBtnBgColor("#A48EE6 ");
        vipMemberPageItem.setBtnFontColor("#FFFFFF");
        vipMemberPageItem.setInterestsImg("");
        exPageItemList.add(vipMemberPageItem);

        // 图文导航
        page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
        IndexMenu menu = new IndexMenu();
        menu.setMallID(mallID);
        menu.setPlatForm(platForm.getCode());
        menu.setIndexMenuStyle(IndexMenuStyle.Four.getCode());
        menu.setRevealEffect(1);
        menu.setRevealRows(2);
        menu.setBgChoise(2);
        menu.setMenuItemList(new ArrayList<>());
        menu.getMenuItemList().add(new MenuItem("会员专属券", "sp_mall/7a/5f/i3/a9-c504-4df3-94fd-4f701dbd2e71.png", ""));
        menu.getMenuItemList().add(new MenuItem("我的券包", "sp_mall/70/55/i3/d4-31e1-4cae-be34-37f6875599e7.png", ""));
        menu.getMenuItemList().add(new MenuItem("我的券码", "sp_mall/7d/56/i4/f9-e9eb-4c19-88ae-78f5262de2ef.png", ""));
        menu.getMenuItemList().add(new MenuItem("自助积分", "sp_mall/74/51/if/b4-9e35-4b1c-b6a5-f4f6cbbadc41.png", ""));
        exPageItemList.add(menu);

        // 图文模板-单图
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        Row row = buildSinglePhotoRow(
                107, "temp7",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px"},
                null,
                750, 750, 200, 750, 300,
                "sp_mall/7f/58/i6/49-0606-4dd7-ba9f-4fcb2609aaa8.png", 750, 200, 750, 300,
                PlatForm.WeiXinMini.getCode(), PageType.VipMember.getCode()
        );
        exPageItemList.add(row);

        // 付费会员权益
        page.getPageItemList().add(new PageItem(PageAsse.VipMemberInterests.getCode(), null));
        VipInterestsPageItem vipInterestsPageItem = new VipInterestsPageItem();
        vipInterestsPageItem.setMallID(mallID);
        vipInterestsPageItem.setPlatForm(platForm.getCode());
        vipInterestsPageItem.setMemberCardStyle(1);
        vipInterestsPageItem.setShowCountByLine(3);
        vipInterestsPageItem.setShoweffect(1);
        vipInterestsPageItem.setMarginTop(0);
        vipInterestsPageItem.setTitleStyle(2);
        vipInterestsPageItem.setTitleColer("");
        vipInterestsPageItem.setNameColor("#FFD6AB");
        vipInterestsPageItem.setDescColor("");
        vipInterestsPageItem.setSplitLineColor("");
        vipInterestsPageItem.setTitleImg("sp_mall/7b/5e/id/f6-b880-4e17-a86c-dd33c02062b2.png");
        exPageItemList.add(vipInterestsPageItem);

        // 付费会员底图
        page.getPageItemList().add(new PageItem(PageAsse.VipMemberBottomMenu.getCode(), null));
        VipMemberBottomMenuPageItem vipBottomMenu = new VipMemberBottomMenuPageItem();
        vipBottomMenu.setMallID(mallID);
        vipBottomMenu.setPlatForm(platForm.getCode());
        vipBottomMenu.setCardStyle(2);
        vipBottomMenu.setLeftBtnBGColor("");
        vipBottomMenu.setLeftBtnFontColor("");
        vipBottomMenu.setBtnBGColor("#625686");
        vipBottomMenu.setBtnFontColor("#E3C092");
        vipBottomMenu.setBottomColor("#202020");
        vipBottomMenu.setShareBtnImg("sp_mall/72/7a/xc/92-f22b-4140-b0a0-725ecd358019.png");
        vipBottomMenu.setExchangeBtnImg("");
        vipBottomMenu.setShareImg("sp_mall/7b/59/ib/a9-56e8-4b78-b5e7-d0f35e9bafa6.png");
        vipBottomMenu.setShareContent("快来一起解锁特权吧~");
        exPageItemList.add(vipBottomMenu);

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");
        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);
        return result;
    }

    // 会员权益模板（对应 C#: GetEquityTemplateData）
    private Object getEquityTemplateData(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
        List<IPageItem> exPageItemList = new ArrayList<>();

        Long mallID = mall.getId();

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPageTemplateStyle(templateStyle.getCode());
        page.setPlatForm(platForm.getCode());
        page.setPageType(PageType.MemberEquity.getCode());
        page.setPageItemList(new ArrayList<>());

        // 滚屏
        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setMallID(mallID);
        fp.setPlatForm(platForm.getCode());
        fp.setFocusPhotoStyle(PageFocusPhotoStyle.BannerNarrow.getCode());
        fp.setDisplayWidth(750.0);
        fp.setDisplayHeight(320.0);
        fp.setIsBow(false);
        fp.setAttributes(new ArrayList<>());
        fp.getAttributes().add(new Attribute("margin-left", "0"));
        fp.getAttributes().add(new Attribute("margin-right", "0"));
        fp.setPhotoInfoList(new ArrayList<>());
        fp.getPhotoInfoList().add(new PhotoInfo("选项1", "sp_mall/7d/m5/02/99-2cdf-4f4c-a93f-fc7095fd36d0.png"));
        exPageItemList.add(fp);
        page.getPageItemList().add(new PageItem(PageAsse.FocusPhotos.getCode(), null));

        // 图文导航1
        IndexMenu menu1 = new IndexMenu();
        menu1.setMallID(mallID);
        menu1.setPlatForm(platForm.getCode());
        menu1.setIndexMenuStyle(IndexMenuStyle.Four.getCode());
        menu1.setRevealEffect(1);
        menu1.setMenuItemList(new ArrayList<>());
        menu1.getMenuItemList().add(new MenuItem("快递", "sp_mall/74/m4/04/4a-c40e-4549-b1c9-373eb41277b1.png", ""));
        menu1.getMenuItemList().add(new MenuItem("阅读", "sp_mall/7d/m2/0e/e8-a1c6-468f-9a39-61d62a8e5dfc.png", ""));
        menu1.getMenuItemList().add(new MenuItem("会员礼", "sp_mall/75/md/00/e8-65a9-42ae-be13-7413be1147af.png", ""));
        menu1.getMenuItemList().add(new MenuItem("积分", "sp_mall/7a/me/02/c0-81bd-4bf1-b314-ef5323c973f8.png", ""));
        page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
        exPageItemList.add(menu1);

        // 图文导航2
        IndexMenu menu2 = new IndexMenu();
        menu2.setMallID(mallID);
        menu2.setPlatForm(platForm.getCode());
        menu2.setIndexMenuStyle(IndexMenuStyle.Four.getCode());
        menu2.setRevealEffect(1);
        menu2.setMenuItemList(new ArrayList<>());
        menu2.getMenuItemList().add(new MenuItem("同城配送", "sp_mall/7b/m5/0c/ca-1605-4510-b439-4163636ce94b.png", ""));
        menu2.getMenuItemList().add(new MenuItem("外卖", "sp_mall/72/ma/08/c4-ebc6-4a58-a160-df5e08d48ae6.png", ""));
        menu2.getMenuItemList().add(new MenuItem("快餐", "sp_mall/7d/m5/0a/a8-498c-4d8a-8434-c34955237f9a.png", ""));
        menu2.getMenuItemList().add(new MenuItem("咖啡", "sp_mall/74/n5/b7/db-78eb-4d69-b341-f41e45716b1b.png", ""));
        page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
        exPageItemList.add(menu2);

        // 图文模板-单图1 (height=630)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildSinglePhotoRow(107, "temp7",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px"},
                630, 750, 750, 300, 750, 400,
                "sp_mall/74/m7/0a/e0-f309-44f6-8fe4-e1cbecf3f71e.png", 750, 630, 750, 400,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-单图2 (height=678)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildSinglePhotoRow(107, "temp7",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px"},
                678, 750, 750, 300, 750, 400,
                "sp_mall/7d/n2/cc/be-d61e-4806-893f-82af7dda2409.png", 750, 678, 750, 400,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-单图3 (height=126)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildSinglePhotoRow(107, "temp7",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px"},
                126, 750, 750, 300, 750, 400,
                "sp_mall/72/m1/0a/0e-c0a0-4a41-91cc-78c79ca8dba9.png", 750, 126, 750, 400,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-双图1 (height=368)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildDualPhotoRow(112, "temp14",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px", "margin-between:"},
                368,
                375, 375, 200, 375, 180, "sp_mall/7a/nc/bc/d3-cac9-475d-bfa0-64aaf76bad47.jpg", 375, 368, 375, 180,
                375, 375, 200, 375, 180, "sp_mall/7e/m7/03/22-d6d2-4f39-8357-9b76d539a21b.png", 375, 368, 375, 180,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-单图4 (height=682)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildSinglePhotoRow(107, "temp7",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px"},
                682, 750, 750, 300, 750, 400,
                "sp_mall/7e/m7/0e/27-2650-4377-b509-76bf115106c4.png", 750, 682, 750, 400,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-单图5 (height=104)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildSinglePhotoRow(107, "temp7",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px"},
                104, 750, 750, 300, 750, 400,
                "sp_mall/74/mb/01/09-4a8e-4133-8ffa-ffd33a221b1f.png", 750, 104, 750, 400,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-双图2 (height=343)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildDualPhotoRow(112, "temp14",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px", "margin-between:"},
                343,
                375, 375, 200, 375, 180, "sp_mall/74/m4/01/d2-5154-4bdd-8e9d-1f060e6c4c02.png", 375, 343, 375, 180,
                375, 375, 200, 375, 180, "sp_mall/75/ne/bc/54-8570-464f-8891-2a2aafafa90f.jpg", 375, 343, 375, 180,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-双图3 (height=343)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildDualPhotoRow(112, "temp14",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px", "margin-between:"},
                343,
                375, 375, 200, 375, 180, "sp_mall/7d/mc/0c/4c-623d-42ee-b768-4b77e1f7acc6.png", 375, 343, 375, 180,
                375, 375, 200, 375, 180, "sp_mall/7d/mb/03/e8-8a7e-4c97-ae49-560596ba8f11.png", 375, 343, 375, 180,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-双图4 (height=343)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildDualPhotoRow(112, "temp14",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px", "margin-between:"},
                343,
                375, 375, 200, 375, 180, "sp_mall/72/ma/03/e1-3b7a-45aa-9abb-cbe2902ecad7.png", 375, 343, 375, 180,
                375, 375, 200, 375, 180, "sp_mall/7c/m7/0d/65-f78f-488a-a285-3404dece28b4.png", 375, 343, 375, 180,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-单图6 (height=156)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildSinglePhotoRow(107, "temp7",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px"},
                156, 750, 750, 300, 750, 400,
                "sp_mall/71/m1/04/8d-7c62-4374-9760-4c5d83fe8984.png", 750, 156, 750, 400,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-双图5 (height=344)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildDualPhotoRow(112, "temp14",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px", "margin-between:"},
                344,
                375, 375, 200, 375, 180, "sp_mall/70/m9/00/63-047e-4cf2-b3df-72e39f350f83.png", 375, 344, 375, 180,
                375, 375, 200, 375, 180, "sp_mall/7e/m7/00/3d-c67b-4597-8502-321610026c9d.png", 375, 344, 375, 180,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        // 图文模板-双图6 (height=439)
        page.getPageItemList().add(new PageItem(PageAsse.Row.getCode(), null));
        exPageItemList.add(buildDualPhotoRow(112, "temp14",
                new String[]{"margin-top:0px", "padding-left:0px", "padding-right:0px", "margin-between:"},
                439,
                375, 375, 200, 375, 180, "sp_mall/71/m2/02/d5-b883-4b95-a9dd-fb197972f205.png", 375, 439, 375, 180,
                375, 375, 200, 375, 180, "sp_mall/73/m3/02/9a-7ff3-46a4-b475-70b8967e856e.png", 375, 439, 375, 180,
                PlatForm.WeiXinMini.getCode(), PageType.MemberEquity.getCode()));

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");
        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);
        return result;
    }

    // 默认首页配置（对应 C#: GetIndexPageDataDefault）
    private Object getIndexPageDataDefault(Mall mall, PlatForm platForm) {
        @SuppressWarnings("unchecked")
        Map<String, Object> templateData = (Map<String, Object>) indexTemplateHelper.getIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm);

        VPageDraftV2 vPage = (VPageDraftV2) templateData.get("VPage");
        vPage.getPage().setPageSettingName("默认配置");

        for (IPageItem item : vPage.getExItemList()) {
            if (item instanceof FocusPhotosDraft) {
                FocusPhotosDraft fp = (FocusPhotosDraft) item;
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo("图1", "sp_mall/c6/08/79/e9-778e-4d17-be76-b64770abedcd.jpg"));
                fp.getPhotoInfoList().add(new PhotoInfo("图2", "sp_mall/24/9b/35/1f-7cff-4c06-add9-4432675ea297.jpg"));
                fp.getPhotoInfoList().add(new PhotoInfo("图3", "sp_mall/4e/54/ca/b4-0ca3-46f9-9215-09d335c2b876.jpg"));
                fp.getPhotoInfoList().add(new PhotoInfo("图4", "sp_mall/8f/86/02/5b-a3a4-4362-a67c-bc22778da469.jpg"));
                fp.getPhotoInfoList().add(new PhotoInfo("图5", "sp_mall/42/b1/31/21-070a-46a7-a0f0-2177ed0e9c1c.jpg"));
                break;
            }
        }

        return templateData;
    }

    // 构建单图 Row 辅助方法
    // attrs 格式: "key:value"
    private Row buildSinglePhotoRow(int templateID, String tmplClass,
                                    String[] attrs, Integer tempHeight,
                                    int imgWidth, int sugWidth, int sugHeight, int dispWidth, int dispHeight,
                                    String photo, int photoWidth, int photoHeight, int photoDispWidth, int photoDispHeight,
                                    int platForm, int pageType) {
        Row row = new Row();
        row.setTemplateID((long) templateID);
        row.setTmplClass(tmplClass);
        row.setPageAsse(PageAsse.Row.getCode());
        row.setPlatForm(platForm);
        row.setPageType(pageType);
        if (tempHeight != null) {
            row.setTempHeight(tempHeight);
        }

        List<Attribute> attrList = new ArrayList<>();
        if (attrs != null) {
            for (String attr : attrs) {
                int idx = attr.indexOf(':');
                if (idx > 0) {
                    attrList.add(new Attribute(attr.substring(0, idx), attr.substring(idx + 1)));
                }
            }
        }
        row.setAttributes(attrList);

        Variable varPhoto = new Variable();
        varPhoto.setVarType(VariableType.Photo.getCode());
        ImgConstraint constraint = new ImgConstraint();
        constraint.setWhType(ImgWhType.Width.getCode());
        constraint.setWidth(imgWidth);
        constraint.setHeight(0);
        constraint.setSugWidth(sugWidth);
        constraint.setSugHeight(sugHeight);
        constraint.setDisplayWidth(dispWidth);
        constraint.setDisplayHeight(dispHeight);
        constraint.setSize(4.0);
        varPhoto.setImgConstraint(constraint);

        Variable varUrl = new Variable();
        varUrl.setVarType(VariableType.Url.getCode());

        Content content = new Content();
        content.setPhoto(photo);
        content.setWidth(photoWidth);
        content.setHeight(photoHeight);
        content.setDisplayWidth(photoDispWidth);
        content.setDisplayHeight(photoDispHeight);
        content.setSysfunctionResID(0L);
        content.setUrl("");

        Block block = new Block();
        block.setBlockType(BlockType.Normal.getCode());
        block.setVariables(new ArrayList<>(Arrays.asList(varPhoto, varUrl)));
        block.setContents(new ArrayList<>(Arrays.asList(content)));

        row.setBlocks(new ArrayList<>(Arrays.asList(block)));
        return row;
    }

    // 构建双图 Row 辅助方法
    private Row buildDualPhotoRow(int templateID, String tmplClass,
                                  String[] attrs, Integer tempHeight,
                                  int w1, int sw1, int sh1, int dw1, int dh1, String p1, int pw1, int ph1, int pdw1, int pdh1,
                                  int w2, int sw2, int sh2, int dw2, int dh2, String p2, int pw2, int ph2, int pdw2, int pdh2,
                                  int platForm, int pageType) {
        Row row = new Row();
        row.setTemplateID((long) templateID);
        row.setTmplClass(tmplClass);
        row.setPageAsse(PageAsse.Row.getCode());
        row.setPlatForm(platForm);
        row.setPageType(pageType);
        if (tempHeight != null) {
            row.setTempHeight(tempHeight);
        }

        List<Attribute> attrList = new ArrayList<>();
        if (attrs != null) {
            for (String attr : attrs) {
                int idx = attr.indexOf(':');
                if (idx > 0) {
                    attrList.add(new Attribute(attr.substring(0, idx), attr.substring(idx + 1)));
                } else {
                    attrList.add(new Attribute(attr, ""));
                }
            }
        }
        row.setAttributes(attrList);

        row.setBlocks(new ArrayList<>(Arrays.asList(
                buildPhotoBlock(w1, sw1, sh1, dw1, dh1, p1, pw1, ph1, pdw1, pdh1),
                buildPhotoBlock(w2, sw2, sh2, dw2, dh2, p2, pw2, ph2, pdw2, pdh2)
        )));

        return row;
    }

    private Block buildPhotoBlock(int imgWidth, int sugWidth, int sugHeight, int dispWidth, int dispHeight,
                                      String photo, int photoWidth, int photoHeight, int photoDispWidth, int photoDispHeight) {
        Variable varPhoto = new Variable();
        varPhoto.setVarType(VariableType.Photo.getCode());
        ImgConstraint constraint = new ImgConstraint();
        constraint.setWhType(ImgWhType.Width.getCode());
        constraint.setWidth(imgWidth);
        constraint.setHeight(0);
        constraint.setSugWidth(sugWidth);
        constraint.setSugHeight(sugHeight);
        constraint.setDisplayWidth(dispWidth);
        constraint.setDisplayHeight(dispHeight);
        constraint.setSize(4.0);
        varPhoto.setImgConstraint(constraint);

        Variable varUrl = new Variable();
        varUrl.setVarType(VariableType.Url.getCode());

        Content content = new Content();
        content.setPhoto(photo);
        content.setWidth(photoWidth);
        content.setHeight(photoHeight);
        content.setDisplayWidth(photoDispWidth);
        content.setDisplayHeight(photoDispHeight);
        content.setSysfunctionResID(0L);
        content.setUrl("");

        Block block = new Block();
        block.setBlockType(BlockType.Normal.getCode());
        block.setVariables(new ArrayList<>(Arrays.asList(varPhoto, varUrl)));
        block.setContents(new ArrayList<>(Arrays.asList(content)));
        return block;
    }
}
