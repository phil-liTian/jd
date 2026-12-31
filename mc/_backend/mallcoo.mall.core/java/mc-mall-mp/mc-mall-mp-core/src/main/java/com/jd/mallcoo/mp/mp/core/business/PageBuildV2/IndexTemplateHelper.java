package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.common.SysfuncOptionType;
import com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageTemplateStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserInfoButton;
import org.springframework.stereotype.Component;
import com.jd.mallcoo.mp.pojo.entity.picks.*;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Component
public class IndexTemplateHelper {

    public List<BasePageItem> getNewTmplDatas(long mallID, PlatForm platForm, PageType pageType) {
        List<BasePageItem> pageItemList = new ArrayList<>();

        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setFocusPhotoStyle(1);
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
        userInfo.getButtonList().add(new UserInfoButton(1, true));
        userInfo.getButtonList().add(new UserInfoButton(2, true));
        userInfo.getButtonList().add(new UserInfoButton(3, true));
        userInfo.getButtonList().add(new UserInfoButton(4, true));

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

    public Object getIndexPageTemplateData(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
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

        IndexNavigatorDraft navi = new IndexNavigatorDraft();
        navi.setMallID(mallID);
        navi.setPlatForm(platForm.getCode());

        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setMallID(mallID);
        fp.setPlatForm(platForm.getCode());

        IndexMenu menu = null;

        if (templateStyle != PageTemplateStyle.FullScreen) {
            menu = new IndexMenu();
            menu.setMallID(mallID);
            menu.setPlatForm(platForm.getCode());
            menu.setIndexMenuStyle(IndexMenuStyle.Four.getCode());
            menu.setMenuItemList(new ArrayList<>());
            menu.getMenuItemList().add(new MenuItem("商户列表", "sp_mall/b6/f4/24/5e-709a-47af-b89d-28d3ecd027ff.png", "商户列表"));
            menu.getMenuItemList().add(new MenuItem("商场简介", "sp_mall/08/2f/34/91-1757-45c5-941b-f3a351c37282.png", "商场简介"));
            menu.getMenuItemList().add(new MenuItem("个人中心", "sp_mall/80/6f/97/1d-bc8b-4e64-94d1-38a667571f6f.png", "个人中心>会员首页"));
            menu.getMenuItemList().add(new MenuItem("意见反馈", "sp_mall/c3/5b/6c/32-b02e-44dc-86d6-a2bded6d88ec.png", "意见反馈"));
        }

        resList = getIndexPageResList(mallID);

        switch (templateStyle) {
            case Normal:
                navi.setNaviLeftStyle(1);
                navi.setNaviLeftAlign(1);
                navi.setNaviLeftPhoto(mallLogo);
                navi.setNaviLeftText(mallName);
                navi.setNaviRightStyle(2);
                navi.setNaviRightCustomerButton(1);
                navi.setIsNaviFloat(false);
                navi.setHasSideBar(false);
                fp.setFocusPhotoStyle(1);
                fp.setDisplayWidth(750.0);
                fp.setDisplayHeight(320.0);
                fp.setIsBow(false);
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图1");setPhoto("sp_mall/e8/82/05/77-62c4-4a67-bf4a-6fd6905a2392.png");}});
                break;

            case SideBar:
                navi.setNaviLeftStyle(1);
                navi.setNaviLeftAlign(2);
                navi.setNaviLeftText(mallName);
                navi.setNaviRightStyle(2);
                navi.setNaviRightCustomerButton(1);
                navi.setIsNaviFloat(true);
                navi.setHasSideBar(true);
                navi.setSideBar(1);
                navi.setSideBarTopStyle(1);
                navi.setSideBarTopPhoto(mallLogo);
                navi.setSideBarButtonStyle(1);
                navi.setSideBarButtonList(new ArrayList<>());
                navi.getSideBarButtonList().add(new FunctionButton("选项1", "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项2", "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项3", "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项4", "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项5", "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项6", "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"));
                navi.setSideBarContent("");
                fp.setFocusPhotoStyle(2);
                fp.setDisplayWidth(750.0);
                fp.setDisplayHeight(440.0);
                fp.setIsBow(true);
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图1");setPhoto("sp_mall/8a/34/ec/1f-e7fe-4fc4-acd3-4a3bd0ffd116.png");}});
                break;

            case FullScreen:
                navi.setNaviLeftStyle(0);
                navi.setNaviRightStyle(0);
                navi.setIsNaviFloat(false);
                navi.setHasSideBar(true);
                navi.setSideBar(2);
                navi.setSideBarTopStyle(1);
                navi.setSideBarButtonStyle(1);
                navi.setSideBarButtonList(new ArrayList<>());
                navi.getSideBarButtonList().add(new FunctionButton("选项1", "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项2", "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项3", "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项4", "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项5", "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项6", "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"));
                navi.setSideBarContent("");
                fp.setFocusPhotoStyle(3);
                fp.setDisplayWidth(750.0);
                fp.setDisplayHeight(1334.0);
                fp.setIsBow(false);
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图1");setPhoto("sp_mall/b6/69/58/70-d0be-485a-b436-7710000cbd97.png");}});
                break;
            default:
                break;
        }

        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.Navigator.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.FocusPhotos.getCode(), null));
        if (menu != null) {
            page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
        }

        exPageItemList.add(navi);
        exPageItemList.add(fp);
        if (menu != null) {
            exPageItemList.add(menu);
        }

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");

        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);

        return result;
    }

    public Object getIndexPageDataDefault(Mall mall, PlatForm platForm) {
        Map<String, Object> templateData = (Map<String, Object>) getIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm);

        VPageDraftV2 vPage = (VPageDraftV2) templateData.get("VPage");
        vPage.getPage().setPageSettingName("默认配置");

        for (IPageItem item : vPage.getExItemList()) {
            if (item instanceof FocusPhotosDraft) {
                FocusPhotosDraft fp = (FocusPhotosDraft) item;
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图1");setPhoto("sp_mall/c6/08/79/e9-778e-4d17-be76-b64770abedcd.jpg");}});
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图2");setPhoto("sp_mall/24/9b/35/1f-7cff-4c06-add9-4432675ea297.jpg");}});
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图3");setPhoto("sp_mall/4e/54/ca/b4-0ca3-46f9-9215-09d335c2b876.jpg");}});
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图4");setPhoto("sp_mall/8f/86/02/5b-a3a4-4362-a67c-bc22778da469.jpg");}});
                fp.getPhotoInfoList().add(new PhotoInfo(){{setName("图5");setPhoto("sp_mall/42/b1/31/21-070a-46a7-a0f0-2177ed0e9c1c.jpg");}});
                break;
            }
        }

        return templateData;
    }

    public Object getIndexPageTemplateDataV2(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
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

        IndexNavigatorDraft navi = new IndexNavigatorDraft();
        navi.setMallID(mallID);
        navi.setPlatForm(platForm.getCode());

        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setMallID(mallID);
        fp.setPlatForm(platForm.getCode());

        switch (templateStyle) {
            case Normal:
                navi.setNaviLeftStyle(1);
                navi.setNaviLeftAlign(1);
                navi.setNaviLeftPhoto(mallLogo);
                navi.setNaviLeftText(mallName);
                navi.setNaviRightStyle(2);
                navi.setNaviRightCustomerButton(1);
                navi.setIsNaviFloat(false);
                break;

            case SideBar:
                navi.setNaviLeftStyle(1);
                navi.setNaviLeftAlign(2);
                navi.setNaviLeftText(mallName);
                navi.setNaviRightStyle(2);
                navi.setNaviRightCustomerButton(1);
                navi.setIsNaviFloat(true);
                navi.setHasSideBar(true);
                navi.setSideBar(1);
                navi.setSideBarTopStyle(1);
                navi.setSideBarTopPhoto(mallLogo);
                navi.setSideBarButtonStyle(1);
                navi.setSideBarButtonList(new ArrayList<>());
                navi.getSideBarButtonList().add(new FunctionButton("选项1", "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项2", "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项3", "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项4", "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项5", "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项6", "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"));
                navi.setSideBarContent("");
                fp.setFocusPhotoStyle(2);
                fp.setDisplayWidth(750.0);
                fp.setDisplayHeight(440.0);
                fp.setIsBow(true);
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo("图1", "sp_mall/8a/34/ec/1f-e7fe-4fc4-acd3-4a3bd0ffd116.png"));
                break;

            case FullScreen:
                navi.setNaviLeftStyle(0);
                navi.setNaviRightStyle(0);
                navi.setIsNaviFloat(false);
                navi.setHasSideBar(true);
                navi.setSideBar(2);
                navi.setSideBarTopStyle(1);
                navi.setSideBarButtonStyle(1);
                navi.setSideBarButtonList(new ArrayList<>());
                navi.getSideBarButtonList().add(new FunctionButton("选项1", "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项2", "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项3", "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项4", "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项5", "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"));
                navi.getSideBarButtonList().add(new FunctionButton("选项6", "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"));
                navi.setSideBarContent("");
                fp.setFocusPhotoStyle(3);
                fp.setDisplayWidth(750.0);
                fp.setDisplayHeight(1334.0);
                fp.setIsBow(false);
                fp.setPhotoInfoList(new ArrayList<>());
                fp.getPhotoInfoList().add(new PhotoInfo("图1", "sp_mall/b6/69/58/70-d0be-485a-b436-7710000cbd97.png"));
                break;
            default:
                break;
        }

        exPageItemList.add(navi);

        VPageDraftV2 vPage = new VPageDraftV2(page, exPageItemList, mallID, 0L, "");

        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);

        return result;
    }

    public List<BasePageItem> getNewTemplate(long mallID) {
        List<BasePageItem> pageItemList = new ArrayList<>();

        FocusPhotosDraft fp = new FocusPhotosDraft();
        fp.setFocusPhotoStyle(1);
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
        userInfo.getButtonList().add(new UserInfoButton(1, true));
        userInfo.getButtonList().add(new UserInfoButton(2, true));
        userInfo.getButtonList().add(new UserInfoButton(3, true));
        userInfo.getButtonList().add(new UserInfoButton(4, true));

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
        }

        return pageItemList;
    }

    private List<SysfunctionRes> getIndexPageResList(long mallID) {
        List<SysfunctionRes> resList = new ArrayList<>();

        SysfunctionRes res1 = new SysfunctionRes();
        res1.setMallID(mallID);
        res1.setCmsType(CmsType.Sysfunc.getCode());
        res1.setOptionType(SysfuncOptionType.Url.getCode());
        res1.setOptionLevel1(MSysfunctionList.Shop.getCode());
        res1.setOptionLevel2(MSysfunctionList.ShopList.getCode());
        res1.setResDesc("商户>商户列表");
        resList.add(res1);

        SysfunctionRes res2 = new SysfunctionRes();
        res2.setMallID(mallID);
        res2.setCmsType(CmsType.Sysfunc.getCode());
        res2.setOptionType(SysfuncOptionType.Url.getCode());
        res2.setOptionLevel1(MSysfunctionList.Application.getCode());
        res2.setOptionLevel2(MSysfunctionList.MallIntro.getCode());
        res2.setResDesc("应用功能>商场简介");
        resList.add(res2);

        SysfunctionRes res3 = new SysfunctionRes();
        res3.setMallID(mallID);
        res3.setCmsType(CmsType.Sysfunc.getCode());
        res3.setOptionType(SysfuncOptionType.Url.getCode());
        res3.setOptionLevel1(MSysfunctionList.UserCenter.getCode());
        res3.setOptionLevel2(MSysfunctionList.UserCenterIndex.getCode());
        res3.setResDesc("个人中心>会员首页");
        resList.add(res3);

        SysfunctionRes res4 = new SysfunctionRes();
        res4.setMallID(mallID);
        res4.setCmsType(CmsType.Sysfunc.getCode());
        res4.setOptionType(SysfuncOptionType.Url.getCode());
        res4.setOptionLevel1(MSysfunctionList.Application.getCode());
        res4.setOptionLevel2(MSysfunctionList.Feedback.getCode());
        res4.setResDesc("意见反馈");
        resList.add(res4);

        return resList;
    }
}