package com.jd.mallcoo.mp.mp.core.business.PageBuild;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;

import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.common.SysfuncOptionType;
import com.jd.mallcoo.mp.common.enums.pagebuild.IndexMenuStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageTemplateStyle;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel.VPageDraft;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Slf4j
public class PageTemplateDataHelper {

    private static final String LOGO_IMG_HTML = "<img src=\"{logo}\" alt=\"logo\">";
    private static final String NAVI_HTML = "<header class=\"hd_nav hd_nav_v2 \" style=\"display:block;\"> <div class=\"header-top\"> <h1 class=\"taL\"> {logoImg}<span class=\"font18\">{mallName}</span></h1><a href=\"javascript:;\" class=\"icon-scan\" id=\"TwoCode\"><span class=\"icon-scan_img\"></span></a></div> </header><div class=\"mask\"></div>";
    private static final String FP_HTML = "<div class=\"swiper-container swiper-container-top\" style=\"height:4.266666666666667rem;\"> <div class=\"swiper-wrapper\"> <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/c60879e9-778e-4d17-be76-b64770abedcd_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>     <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/249b351f-7cff-4c06-add9-4432675ea297_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>     <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/4e54cab4-0ca3-46f9-9215-09d335c2b876_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>     <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/8f86025b-a3a4-4362-a67c-bc22778da469_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div> <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/42b13121-070a-46a7-a0f0-2177ed0e9c1c_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>    </div> <div class=\"swiper-pagination swiper-top\"></div> <div class=\"swiper-button-prev\"></div> <div class=\"swiper-button-next\"></div> </div>";
    private static final String MENU_HTML = "<div class=\"nav-container\">   <div style=\"\" class=\"nav-wrapper\"> <ul class=\"col-4 clearfixed\">  <li data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/shop/list\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/b6f4245e-709a-47af-b89d-28d3ecd027ff_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">商户列表</span></a></li>  <li data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Mall/Introduction\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/082f3491-1757-45c5-941b-f3a351c37282_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">商场简介</span></a></li>  <li data-href=\"//m-t.mallcoo.cn/a/user/{mallID}/center\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/806f971d-bc8b-4e64-94d1-38a667571f6f_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">个人中心</span></a></li>  <li data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Feedback/List\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/c35b6c32-b02e-44dc-86d6-a2bded6d88ec_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">意见反馈</span></a></li>  </ul>  </div> </div>";
    private static final String USER_INFO_HTML = "<div id=\"userInfoTop\" class=\"mine-topB \" data-userstyle=\"1\" data-hascardbg=\"false\" data-bgtype=\"0\" data-userbg=\"\" style=\"margin-top:0px;background-color: !important; color:; \"> <div class=\"circlebg\"></div> <div class=\"innercon\"><div class=\"head-icon\"> <a data-href=\"/a/user/{mallID}/Info\"><span id=\"imgAvatar\" style=\"\" alt=\"\" class=\"pic\"></span></a> <div class=\"infor\"> <dl class=\"inner\" id=\"userInfo\" style=\"display:none;\"> <dt> <span class=\"font20\" id=\"nickName\" style=\"color:!important\">读取中...</span> <span class=\"nicksex font20\" id=\"nicksex\" style=\"display:none;\"></span> </dt> <dd class=\"cor-66 font14\" id=\"cardMsg\" style=\"display:none;\"> <span id=\"cardTitle\" class=\"infor-tit\" style=\"color:!important\"></span> </dd> <dd class=\"mart10\" id=\"cardMsg1\" style=\"display:none;\"> <div class=\"inner-inte font14\" id=\"pointMine\" style=\"color:!important\"> <em id=\"bonus\">--</em>积分 </div> <i class=\"Sicon-refresh2\" id=\"refreshMember\"></i> </dd> </dl> <dl class=\"inner\" id=\"notLogin\" style=\"display:none;\"> <dt><button class=\"not-online\" id=\"gotoLogin\">立即登录</button></dt> </dl> </div> </div>  <div class=\"slef-card\" style=\"background-color: !important; color:;\"> <div class=\"mine-hd\"> <a data-href=\"/a/home/{mallID}/Shop/FavouriteList?\"><em id=\"favoriteCount\" class=\"font20 fc_default\">--</em><span class=\"font14\">收藏店铺</span></a> <a data-href=\"/a/user/{mallID}/Notice/List\" id=\"center_notice_count\"><em id=\"noticeCount\" class=\"font20 fc_default\">--</em><span class=\"font14\">新消息<i class=\"newtip\"></i></span></a> <a id=\"checkIn\" data-theme-hide=\"10131\"><em id=\"checkinCount\" class=\"font20 fc_default\">--</em><span class=\"font14\" id=\"checkinSpan\"></span></a> </div> </div> </div> </div>";
    private static final String USER_CARD_HTML = "<div id=\"card_style_box\" style='display:;' data-cardstyle=\"1\"> <div style=\"margin-top:0px;\" data-theme-hide=\"10119\">  <div id=\"gradeRaidersBox\"> </div> </div> <div style=\"overflow: hidden; height: 0px;\" id=\"newerAward\"> <div class=\"giftentry taL font14\"> <i class=\"Sicon-gift marr10\"></i><span id=\"gotoAward\">您有一个新人大礼包，请点击领取！</span><span class=\"delbtn\" id=\"delBtn\">×</span> </div> </div>  <div>  <div id=\"div_notexis\" class=\"card-index\" style=\"background-color: !important; display: none;\"> <div class=\"pic\"> <p class=\"pic-title font20\">未开通会员卡</p> <p class=\"pic-des font14 cor-99\">开通会员卡可享受商场折扣与积分特权</p> <div class=\"op-card-btns\"> <button class=\"font16\" id=\"op-card\">开通会员卡</button>  </div> </div> </div>  <div id=\"div_progressing\" class=\"card-index\" style=\"background-color: !important; display: none;\"> <div class=\"pic\"> <p class=\"pic-title font20\">会员卡开通中</p> <p class=\"pic-des font14 cor-99\">会员系统正在为您开卡，预计10分钟内开卡完成，请耐心等待</p> <div class=\"op-card-btns\"> <button class=\"font16\" id=\"refres\">刷新</button> </div> </div> </div> <div id=\"div_success\" class=\"op-card-index font16\" style=\"background-color: !important;display: none;\">   <div class=\"publicarea\" style=\"overflow: hidden;height: 0px;display:none;\"> <a href=\"javascript:void(0);\" id=\"link_aliCard\"><img src=\"http://m{evFlag}.mallcoo.cn/a/user/assets/images/koubei.png\" width=\"100%\"></a> <span class=\"delbtn\" id='link_aliCard_delbtn'>关闭</span> </div>  <div class=\"pic\"> <div id=\"cardPhotoD\" style=\"background: url(http://res{evFlag}.mallcoo.net/mobile/css/1.0.0/images/bt_loading.gif) no-repeat 50% 50% / 80px;padding:32%;\"></div> <img id=\"cardPhoto\" src=\"\" alt=\"\" width=\"100%\"> </div>  <p class=\"op-card-tit font16\" style=\"color:\" id=\"cardNo\"></p> <div class=\"op-card-btns\" id=\"div_success_use\"> <button class=\"font16\" id=\"use_card\">使用会员卡</button> <button class=\"font16\" id=\"unbind_card\" style=\"display:none;\">解绑</button> </div> </div> </div> </div>";
    private static final String UC_MENU_1 = "<div class=\"mine-kinds\">  <div class=\"mine-box \" style=\"margin-top:0px;background-color: !important; color:; border-bottom:0px\">  <div class=\"name\"> <s class=\"mbc-icon\"><img src=\"//i1.mallcoo.cn/sp_mall/e3ff8df0-d6a4-47c9-a5bf-f5beb662cb3a_92x92_3_0_80.jpg\" alt=\"\" width=\"100%\"></s> <span class=\"font14\">会员中心</span> </div>  <div class=\"con\">   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/user/{mallID}/Point/List\" id=\"#u74\"><a><span class=\"font16\" style=\"color:;\">积分查询</span><i class=\"icon-arrow-r\"></i></a></div>   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/user/{mallID}/Right/Privilege\" id=\"#u143\"><a><span class=\"font16\" style=\"color:;\">会员权益</span><i class=\"icon-arrow-r\"></i></a></div>   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Feedback/List\" id=\"#u124\"><a><span class=\"font16\" style=\"color:;\">意见反馈</span><i class=\"icon-arrow-r\"></i></a></div>  </div> </div>  </div> ";
    private static final String UC_MENU_2 = "<div class=\"mine-kinds\">  <div class=\"mine-box padtb10\" style=\"margin-top:0px;background-color: !important; color:; border-bottom:0px\">  <div class=\"name\"> <s class=\"mbc-icon\"><img src=\"//i1.mallcoo.cn/sp_mall/4ed28bdb-e2ba-450c-bf78-2956c95c0220_92x92_3_0_80.jpg\" alt=\"\" width=\"100%\"></s> <span class=\"font14\">我的卡券</span> </div>  <div class=\"con\">   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Coupon/Index\" id=\"#u142\"><a><span class=\"font16\" style=\"color:;\">我的券包</span><i class=\"icon-arrow-r\"></i></a></div>  </div> </div></div>";

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private PageTemplateDataHelperExt pageTemplateDataHelperExt;

    @Autowired
    private PageBuilder pageBuilder;

    public List<BasePageItem> getNewTmplDatas(long mallID, PlatForm platForm, PageType pageType) {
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
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.Message.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true));
        userInfo.getButtonList().add(new UserInfoButton(UserInfoButtonType.Integral.getCode(), true));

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

    public List<Object> getPageTemplateDataList(long mallID, PlatForm platForm, PageType pageType) {
        List<Object> objList = new ArrayList<>();

        if (pageType == null || pageType == PageType.IndexPage) {
            Mall mall = mallRepo.get(mallID);

            if (platForm == PlatForm.WeiXinMini) {
                objList.addAll(pageTemplateDataHelperExt.getMiniIndexPageTemplates(mall));
            }

            objList.add(getIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm));
            objList.add(getIndexPageTemplateData(mall, PageTemplateStyle.SideBar, platForm));
            objList.add(getIndexPageTemplateData(mall, PageTemplateStyle.FullScreen, platForm));
            objList.add(getIndexPageTemplateData(mall, PageTemplateStyle.ThirdIndex, platForm));
        }
        if (pageType == null || pageType == PageType.UCPage) {
            objList.add(getUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm));
            objList.add(getUcTemplateData(mallID, PageTemplateStyle.Uc2, platForm));
            objList.add(getUcTemplateData(mallID, PageTemplateStyle.Uc3, platForm));
            objList.add(getUcTemplateData(mallID, PageTemplateStyle.Uc4, platForm));
            objList.add(getUcTemplateData(mallID, PageTemplateStyle.UcThirdIndex, platForm));
        }

        return objList;
    }

    private Object getIndexPageTemplateData(Mall mall, PageTemplateStyle templateStyle, PlatForm platForm) {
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
                fp.getPhotoInfoList().add(new PhotoInfo("图1", "sp_mall/e8/82/05/77-62c4-4a67-bf4a-6fd6905a2392.png"));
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

        VPageDraft vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");

        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);

        return result;
    }

    private Object getUcTemplateData(long mallID, PageTemplateStyle templateStyle, PlatForm platForm) {
        List<SysfunctionRes> resList = new ArrayList<>();
        List<IPageItem> exPageItemList = new ArrayList<>();

        IndexPageDraft page = new IndexPageDraft();
        page.setMallID(mallID);
        page.setPlatForm(PlatForm.WeiXin.getCode());
        page.setPageType(PageType.UCPage.getCode());
        page.setPageSettingName("默认配置");
        page.setPageTemplateStyle(templateStyle.getCode());

        int userInfoStyle = 0;
        int userCardStyle = 0;
        String userInfoBgPhoto = "";
        String defBgPhoto = "sp_mall/c1/6f/f1/5b-0466-4030-893b-a19b3f56690f.png";
        boolean cardBg = false;
        String fontColor = null;

        switch (templateStyle) {
            case Uc1:
                userInfoStyle = 1;
                userCardStyle = 1;
                break;
            case Uc2:
                userInfoStyle = 2;
                userInfoBgPhoto = defBgPhoto;
                userCardStyle = 1;
                break;
            case Uc3:
                userInfoStyle = 1;
                userInfoBgPhoto = defBgPhoto;
                fontColor = "#FFFFFF";
                userCardStyle = 2;
                break;
            case Uc4:
                userInfoStyle = 1;
                userInfoBgPhoto = defBgPhoto;
                cardBg = true;
                userCardStyle = 2;
                break;
            case UcThirdIndex:
                VPageDraft vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
                Map<String, Object> thirdResult = new HashMap<>();
                thirdResult.put("VPage", vPage);
                thirdResult.put("ResList", resList);
                return thirdResult;
            default:
                return null;
        }

        UserInfoPageItem userInfo = new UserInfoPageItem();
        userInfo.setUserInfoStyle(userInfoStyle);
        userInfo.setUserInfoBgPhoto(userInfoBgPhoto);
        userInfo.setHasCardBg(cardBg);
        userInfo.setFontColor(fontColor);
        userInfo.setButtonList(getUserInfoButtonsDef());
        page.setUserInfo(userInfo);

        UserCardPageItem userCard = new UserCardPageItem();
        userCard.setUserCardStyle(userCardStyle);
        page.setUserCard(userCard);

        IndexMenuDraft menu1 = new IndexMenuDraft();
        menu1.setIndexMenuStyle(IndexMenuStyle.TwoLevel_LeftRight.getCode());
        menu1.setName("会员中心");
        menu1.setPhoto("sp_mall/e3/ff/8d/f0-d6a4-47c9-a5bf-f5beb662cb3a.png");
        menu1.setMenuItemList(new ArrayList<>());
        menu1.getMenuItemList().add(new MenuItem("积分查询", "", "个人中心>积分查询"));
        menu1.getMenuItemList().add(new MenuItem("会员权益", "", "个人中心>会员权益"));
        menu1.getMenuItemList().add(new MenuItem("意见反馈", "", "意见反馈"));

        IndexMenuDraft menu2 = new IndexMenuDraft();
        menu2.setIndexMenuStyle(IndexMenuStyle.TwoLevel_LeftRight.getCode());
        menu2.setName("我的卡券");
        menu2.setPhoto("sp_mall/4e/d2/8b/db-e2ba-450c-bf78-2956c95c0220.png");
        menu2.setMenuItemList(new ArrayList<>());
        menu2.getMenuItemList().add(new MenuItem("我的券包", "", "个人中心>我的券包"));

        resList = getUcResList(mallID);

        page.setPageItemList(new ArrayList<>());
        page.getPageItemList().add(new PageItem(PageAsse.UC_UserInfo.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.UC_UserCard.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));
        page.getPageItemList().add(new PageItem(PageAsse.Menu.getCode(), null));

        exPageItemList.add(page.getUserInfo());
        exPageItemList.add(page.getUserCard());
        exPageItemList.add(menu1);
        exPageItemList.add(menu2);

        for (IPageItem pageItem : exPageItemList) {
            if (pageItem instanceof BasePageItem) {
                BasePageItem basePageItem = (BasePageItem) pageItem;
                basePageItem.setMallID(mallID);
                basePageItem.setPlatForm(platForm.getCode());
                basePageItem.setPageType(PageType.UCPage.getCode());
            }
        }

        VPageDraft vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
        Map<String, Object> result = new HashMap<>();
        result.put("VPage", vPage);
        result.put("ResList", resList);

        return result;
    }

    private List<UserInfoButton> getUserInfoButtonsDef() {
        List<UserInfoButton> btnList = new ArrayList<>();
        btnList.add(new UserInfoButton(UserInfoButtonType.FavorShop.getCode(), true));
        btnList.add(new UserInfoButton(UserInfoButtonType.Message.getCode(), true));
        btnList.add(new UserInfoButton(UserInfoButtonType.CheckIn.getCode(), true));
        return btnList;
    }

    public Object getPageDataDefault(long mallID, PlatForm platForm, PageType pageType) {
        Object obj = null;
        if (pageType == PageType.IndexPage) {
            Mall mall = mallRepo.get(mallID);
            obj = getIndexPageDataDefault(mall, platForm);
        } else if (pageType == PageType.UCPage) {
            obj = getUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm);
        }
        return obj;
    }

    private Object getIndexPageDataDefault(Mall mall, PlatForm platForm) {
        Map<String, Object> templateData = (Map<String, Object>) getIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm);

        VPageDraft vPage = (VPageDraft) templateData.get("VPage");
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

    public void initMallPage(PlatForm platForm, PageType pageType, String environmentType,
            long mallID, String mallName, String logoSrc, long userID, String userName, PageJsonSettings settings) {
        List<Object> templateDataList = getPageTemplateDataList(mallID, platForm, pageType);
        Map<String, Object> templateData = (Map<String, Object>) templateDataList.get(0);
        VPageDraft vpage = (VPageDraft) templateData.get("VPage");
        List<SysfunctionRes> resList = (List<SysfunctionRes>) templateData.get("ResList");

        if (pageType == PageType.IndexPage) {
            List<SysfunctionRes> fixResList = new ArrayList<>();
            fixResList.add(null);
            fixResList.add(null);
            fixResList.addAll(resList);
            resList = fixResList;
        }

        vpage.getPage().setPageSettingName("默认配置");
        String pageData = JsonUtil.obj2String(vpage.getPage());
        String strPageItemList = JsonUtil.obj2String(vpage.getExItemList());
        String resListData = JsonUtil.obj2String(resList);
        List<String> htmlList = getInitMallHtmls(mallID, mallName, logoSrc, platForm, pageType, environmentType);

        PageBuilder builder = new PageBuilder(mallID, userID, userName, settings);
        builder.saveAndPublish(pageData, strPageItemList, resListData, "[]", "[]", "[]", htmlList, "", false);
    }

    private List<String> getInitMallHtmls(long mallID, String mallName, String logoSrc, PlatForm platForm, PageType pageType, String environmentType) {
        List<String> htmlList = new ArrayList<>();

        String evFlag = "-t";
        if ("1".equals(environmentType)) {
            evFlag = "-p";
        } else if ("2".equals(environmentType)) {
            evFlag = "";
        }
        String mEvFlag = String.format("m%s.mallcoo.cn", evFlag);

        if (pageType == PageType.IndexPage) {
            String logImgHtml = "";
            if (logoSrc != null && !logoSrc.isEmpty()) {
                logImgHtml = LOGO_IMG_HTML.replace("{logo}", logoSrc);
            }
            String naviHtml = NAVI_HTML.replace("{logoImg}", logImgHtml);
            naviHtml = naviHtml.replace("{mallName}", mallName != null ? mallName : "");

            htmlList.add(naviHtml);
            htmlList.add(FP_HTML);
            htmlList.add(MENU_HTML);
        } else if (pageType == PageType.UCPage) {
            htmlList.add(USER_INFO_HTML);
            htmlList.add(USER_CARD_HTML);
            htmlList.add(UC_MENU_1);
            htmlList.add(UC_MENU_2);
        }

        for (int i = 0; i < htmlList.size(); i++) {
            String html = htmlList.get(i);
            html = html.replace("{mallID}", String.valueOf(mallID));
            html = html.replace("{mallName}", mallName != null ? mallName : "");
            html = html.replace("m-t.mallcoo.cn", mEvFlag);
            html = html.replace("{evFlag}", evFlag);
            htmlList.set(i, html);
        }

        return htmlList;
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

    private List<SysfunctionRes> getUcResList(long mallID) {
        List<SysfunctionRes> resList = new ArrayList<>();

        SysfunctionRes res1 = new SysfunctionRes();
        res1.setMallID(mallID);
        res1.setCmsType(CmsType.Sysfunc.getCode());
        res1.setOptionType(SysfuncOptionType.Url.getCode());
        res1.setOptionLevel1(MSysfunctionList.UserCenter.getCode());
        res1.setOptionLevel2(MSysfunctionList.BonusSearch.getCode());
        res1.setResDesc("个人中心>积分查询");
        resList.add(res1);

        SysfunctionRes res2 = new SysfunctionRes();
        res2.setMallID(mallID);
        res2.setCmsType(CmsType.Sysfunc.getCode());
        res2.setOptionType(SysfuncOptionType.Url.getCode());
        res2.setOptionLevel1(MSysfunctionList.UserCenter.getCode());
        res2.setOptionLevel2(MSysfunctionList.MemberBenefits.getCode());
        res2.setResDesc("个人中心>会员权益");
        resList.add(res2);

        SysfunctionRes res3 = new SysfunctionRes();
        res3.setMallID(mallID);
        res3.setCmsType(CmsType.Sysfunc.getCode());
        res3.setOptionType(SysfuncOptionType.Url.getCode());
        res3.setOptionLevel1(MSysfunctionList.Application.getCode());
        res3.setOptionLevel2(MSysfunctionList.Feedback.getCode());
        res3.setResDesc("意见反馈");
        resList.add(res3);

        SysfunctionRes res4 = new SysfunctionRes();
        res4.setMallID(mallID);
        res4.setCmsType(CmsType.Sysfunc.getCode());
        res4.setOptionType(SysfuncOptionType.Url.getCode());
        res4.setOptionLevel1(MSysfunctionList.UserCenter.getCode());
        res4.setOptionLevel2(MSysfunctionList.CouponIndex.getCode());
        res4.setResDesc("个人中心>我的券包");
        resList.add(res4);

        return resList;
    }
}