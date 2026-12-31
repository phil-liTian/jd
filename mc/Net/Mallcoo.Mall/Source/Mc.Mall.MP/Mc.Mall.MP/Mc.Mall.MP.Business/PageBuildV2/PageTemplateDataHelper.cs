using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class PageTemplateDataHelper
    {
        #region 新商场html
        //navi 参数：{mallName}
        const string _LogoImgHtml = "<img src=\"{logo}\" alt=\"logo\">";
        const string _NaviHtml = "<header class=\"hd_nav hd_nav_v2 \" style=\"display:block;\"> <div class=\"header-top\"> <h1 class=\"taL\"> {logoImg}<span class=\"font18\">{mallName}</span></h1><a href=\"javascript:;\" class=\"icon-scan\" id=\"TwoCode\"><span class=\"icon-scan_img\"></span></a></div> </header><div class=\"mask\"></div>";
        const string _FpHtml = "<div class=\"swiper-container swiper-container-top\" style=\"height:4.266666666666667rem;\"> <div class=\"swiper-wrapper\"> <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/c60879e9-778e-4d17-be76-b64770abedcd_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>     <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/249b351f-7cff-4c06-add9-4432675ea297_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>     <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/4e54cab4-0ca3-46f9-9215-09d335c2b876_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>     <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/8f86025b-a3a4-4362-a67c-bc22778da469_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div> <div class=\"swiper-slide\" data-href=\"\"> <img src=\"//i1.mallcoo.cn/sp_mall/42b13121-070a-46a7-a0f0-2177ed0e9c1c_750x320_4_0_80.jpg\" width=\"100%\" alt=\"banner\" /> </div>    </div> <div class=\"swiper-pagination swiper-top\"></div> <div class=\"swiper-button-prev\"></div> <div class=\"swiper-button-next\"></div> </div>";
        //menu 参数：{mallID}
        const string _MenuHtml = "<div class=\"nav-container\">   <div style=\"\" class=\"nav-wrapper\"> <ul class=\"col-4 clearfixed\">  <li data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/shop/list\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/b6f4245e-709a-47af-b89d-28d3ecd027ff_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">商户列表</span></a></li>  <li data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Mall/Introduction\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/082f3491-1757-45c5-941b-f3a351c37282_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">商场简介</span></a></li>  <li data-href=\"//m-t.mallcoo.cn/a/user/{mallID}/center\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/806f971d-bc8b-4e64-94d1-38a667571f6f_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">个人中心</span></a></li>  <li data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Feedback/List\"><a href=\"javascript:void(0);\"><i class=\"nav-icon item-1\"><img src=\"//i1.mallcoo.cn/sp_mall/c35b6c32-b02e-44dc-86d6-a2bded6d88ec_90x90_1_0_80.png\" width=\"100%\" alt=\"icon\" /></i><span style=\"color: !important\">意见反馈</span></a></li>  </ul>  </div> </div>";

        //userinfo 参数：{mallID}
        const string _UserInfoHtml = "<div id=\"userInfoTop\" class=\"mine-topB \" data-userstyle=\"1\" data-hascardbg=\"false\" data-bgtype=\"0\" data-userbg=\"\" style=\"margin-top:0px;background-color: !important; color:; \"> <div class=\"circlebg\"></div> <div class=\"innercon\"><div class=\"head-icon\"> <a data-href=\"/a/user/{mallID}/Info\"><span id=\"imgAvatar\" style=\"\" alt=\"\" class=\"pic\"></span></a> <div class=\"infor\"> <dl class=\"inner\" id=\"userInfo\" style=\"display:none;\"> <dt> <span class=\"font20\" id=\"nickName\" style=\"color:!important\">读取中...</span> <span class=\"nicksex font20\" id=\"nicksex\" style=\"display:none;\"></span> </dt> <dd class=\"cor-66 font14\" id=\"cardMsg\" style=\"display:none;\"> <span id=\"cardTitle\" class=\"infor-tit\" style=\"color:!important\"></span> </dd> <dd class=\"mart10\" id=\"cardMsg1\" style=\"display:none;\"> <div class=\"inner-inte font14\" id=\"pointMine\" style=\"color:!important\"> <em id=\"bonus\">--</em>积分 </div> <i class=\"Sicon-refresh2\" id=\"refreshMember\"></i> </dd> </dl> <dl class=\"inner\" id=\"notLogin\" style=\"display:none;\"> <dt><button class=\"not-online\" id=\"gotoLogin\">立即登录</button></dt> </dl> </div> </div>  <div class=\"slef-card\" style=\"background-color: !important; color:;\"> <div class=\"mine-hd\"> <a data-href=\"/a/home/{mallID}/Shop/FavouriteList?\"><em id=\"favoriteCount\" class=\"font20 fc_default\">--</em><span class=\"font14\">收藏店铺</span></a> <a data-href=\"/a/user/{mallID}/Notice/List\" id=\"center_notice_count\"><em id=\"noticeCount\" class=\"font20 fc_default\">--</em><span class=\"font14\">新消息<i class=\"newtip\"></i></span></a> <a id=\"checkIn\" data-theme-hide=\"10131\"><em id=\"checkinCount\" class=\"font20 fc_default\">--</em><span class=\"font14\" id=\"checkinSpan\"></span></a> </div> </div> </div> </div>";
        //参数 {evFlag}
        const string _UserCardHtml = "<div id=\"card_style_box\" style='display:;' data-cardstyle=\"1\"> <div style=\"margin-top:0px;\" data-theme-hide=\"10119\">  <div id=\"gradeRaidersBox\"> </div> </div> <div style=\"overflow: hidden; height: 0px;\" id=\"newerAward\"> <div class=\"giftentry taL font14\"> <i class=\"Sicon-gift marr10\"></i><span id=\"gotoAward\">您有一个新人大礼包，请点击领取！</span><span class=\"delbtn\" id=\"delBtn\">×</span> </div> </div>  <div>  <div id=\"div_notexis\" class=\"card-index\" style=\"background-color: !important; display: none;\"> <div class=\"pic\"> <p class=\"pic-title font20\">未开通会员卡</p> <p class=\"pic-des font14 cor-99\">开通会员卡可享受商场折扣与积分特权</p> <div class=\"op-card-btns\"> <button class=\"font16\" id=\"op-card\">开通会员卡</button>  </div> </div> </div>  <div id=\"div_progressing\" class=\"card-index\" style=\"background-color: !important; display: none;\"> <div class=\"pic\"> <p class=\"pic-title font20\">会员卡开通中</p> <p class=\"pic-des font14 cor-99\">会员系统正在为您开卡，预计10分钟内开卡完成，请耐心等待</p> <div class=\"op-card-btns\"> <button class=\"font16\" id=\"refres\">刷新</button> </div> </div> </div> <div id=\"div_success\" class=\"op-card-index font16\" style=\"background-color: !important;display: none;\">   <div class=\"publicarea\" style=\"overflow: hidden;height: 0px;display:none;\"> <a href=\"javascript:void(0);\" id=\"link_aliCard\"><img src=\"http://m{evFlag}.mallcoo.cn/a/user/assets/images/koubei.png\" width=\"100%\"></a> <span class=\"delbtn\" id='link_aliCard_delbtn'>关闭</span> </div>  <div class=\"pic\"> <div id=\"cardPhotoD\" style=\"background: url(http://res{evFlag}.mallcoo.net/mobile/css/1.0.0/images/bt_loading.gif) no-repeat 50% 50% / 80px;padding:32%;\"></div> <img id=\"cardPhoto\" src=\"\" alt=\"\" width=\"100%\"> </div>  <p class=\"op-card-tit font16\" style=\"color:\" id=\"cardNo\"></p> <div class=\"op-card-btns\" id=\"div_success_use\"> <button class=\"font16\" id=\"use_card\">使用会员卡</button> <button class=\"font16\" id=\"unbind_card\" style=\"display:none\">换卡</button> </div> <p class=\"op-card-des font16 cor-66\" id=\"cardusedesc\">凭此会员卡可在猫酷商场店铺或服务台积分</p>  </div>  <div id=\"div_fail\" class=\"card-index\" style=\"background-color: !important;display: none;\"> <div class=\"pic\"> <p class=\"pic-title font20\">会员卡开通失败</p> <p class=\"pic-des font14 cor-99\" id=\"div_fail_msg\">会员卡开通失败,请联系商场服务人员进行处理</p> <div class=\"op-card-btns\"> <button class=\"font16\" id=\"reopen_card\">重新开卡</button> </div> </div> </div> </div>  </div>";
        //_UcMenu1 参数：{mallID}
        const string _UcMenu1 = "<div class=\"mine-kinds\">  <div class=\"mine-box \" style=\"margin-top:0px;background-color: !important; color:; border-bottom:0px\">  <div class=\"name\"> <s class=\"mbc-icon\"><img src=\"//i1.mallcoo.cn/sp_mall/e3ff8df0-d6a4-47c9-a5bf-f5beb662cb3a_92x92_3_0_80.jpg\" alt=\"\" width=\"100%\"></s> <span class=\"font14\">会员中心</span> </div>  <div class=\"con\">   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/user/{mallID}/Point/List\" id=\"#u74\"><a><span class=\"font16\" style=\"color:;\">积分查询</span><i class=\"icon-arrow-r\"></i></a></div>   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/user/{mallID}/Right/Privilege\" id=\"#u143\"><a><span class=\"font16\" style=\"color:;\">会员权益</span><i class=\"icon-arrow-r\"></i></a></div>   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Feedback/List\" id=\"#u124\"><a><span class=\"font16\" style=\"color:;\">意见反馈</span><i class=\"icon-arrow-r\"></i></a></div>  </div> </div>  </div> ";
        //_UcMenu2 参数：{mallID}
        const string _UcMenu2 = "<div class=\"mine-kinds\">  <div class=\"mine-box padtb10\" style=\"margin-top:0px;background-color: !important; color:; border-bottom:0px\">  <div class=\"name\"> <s class=\"mbc-icon\"><img src=\"//i1.mallcoo.cn/sp_mall/4ed28bdb-e2ba-450c-bf78-2956c95c0220_92x92_3_0_80.jpg\" alt=\"\" width=\"100%\"></s> <span class=\"font14\">我的卡券</span> </div>  <div class=\"con\">   <div class=\"count\" data-href=\"//m-t.mallcoo.cn/a/home/{mallID}/Coupon/Index\" id=\"#u142\"><a><span class=\"font16\" style=\"color:;\">我的券包</span><i class=\"icon-arrow-r\"></i></a></div>  </div> </div></div>";
        #endregion

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        /// <summary>
        /// 新建组件数据
        /// </summary>
        public static List<BasePageItem> GetNewTmplDatas(long mallID, PlatForm platForm, PageType pageType)
        {
            var pageItemList = new List<BasePageItem>();

            //navi
            //fp
            var fp = new FocusPhotosDraft() { FocusPhotoStyle = PageFocusPhotoStyle.BannerNarrow, PhotoInfoList = new List<PhotoInfo>() };
            for (var i = 1; i <= 4; i++)
            {
                fp.PhotoInfoList.Add(new PhotoInfo() { Name = "选项" + i });
            }

            //menu
            var menu = new IndexMenu() { IndexMenuStyle = IndexMenuStyle.Five, MenuItemList = new List<MenuItem>() };
            for (var i = 1; i <= 5; i++)
            {
                menu.MenuItemList.Add(new MenuItem() { Name = "选项" + i });
            }

            //menu for usercenter
            var ucMenu = new IndexMenu()
            {
                IndexMenuStyle = IndexMenuStyle.OneLevel_NRows,
                MarginTop = 10,

                Name = "标题",
                MenuItemList = new List<MenuItem>()
            };
            for (var i = 1; i <= 4; i++)
            {
                ucMenu.MenuItemList.Add(new MenuItem() { Name = "选项" + i });
            }

            //row
            //bottom menu
            var bottomMenu = new BottomMenu() { ItemList = new List<BottomMenu>() };
            for (var i = 1; i <= 5; i++)
            {
                bottomMenu.ItemList.Add(new BottomMenu() { Name = "选项" + i });
            }

            //article
            var article = new ArticlePageItem();
            //custom
            var custom = new CustomPageItem();
            //empty
            var emptyPageItem = new EmptyPageItem();

            var activity = new FlowPageItem(PageAsse.Activity);
            var discount = new FlowPageItem(PageAsse.Discount);
            var integral = new FlowPageItem(PageAsse.Integral);
            var member = new FlowPageItem(PageAsse.Member);
            var dyLongGraph = new FlowPageItem(PageAsse.DyLongGraph);
            var goodsFlow = new FlowPageItem(PageAsse.GoodsFlow);
            //userinfo
            var userInfo = new UserInfoPageItem()
            {
                UserInfoStyle = 1,
                HasCardBg = false,
                ButtonList = new List<UserInfoButton>()
                {
                new UserInfoButton() { ButtonType = UserInfoButtonType.FavorShop, Display = true },
                new UserInfoButton() { ButtonType = UserInfoButtonType.Message, Display = true },
                new UserInfoButton() { ButtonType = UserInfoButtonType.CheckIn, Display = true },
                 new UserInfoButton() { ButtonType = UserInfoButtonType.Integral, Display = true }
                },
                SeniorMember = new PaidMemberInfo()
                {
                    Content = new List<TitleContent> {
                        new TitleContent(),
                        new TitleContent()
                    }
                }
            };

            //usercard
            var userCard = new UserCardPageItem() { UserCardStyle = 1 };

            //usercardplus
            var userCardPlus = new UserCardPlusPageItem();

            pageItemList.Add(fp);
            pageItemList.Add(menu);
            pageItemList.Add(ucMenu);
            pageItemList.Add(bottomMenu);
            pageItemList.Add(article);
            pageItemList.Add(custom);
            pageItemList.Add(emptyPageItem);
            pageItemList.Add(userInfo);
            pageItemList.Add(userCard);
            pageItemList.Add(userCardPlus);
            pageItemList.Add(activity);
            pageItemList.Add(discount);
            pageItemList.Add(integral);
            pageItemList.Add(member);
            pageItemList.Add(dyLongGraph);
            pageItemList.Add(goodsFlow);
            foreach (var pageItem in pageItemList)
            {
                pageItem.MallID = mallID;
                pageItem.PlatForm = platForm;
                pageItem.PageType = pageType;
            }

            return pageItemList;
        }

        #region 模板数据
        /// <summary>
        /// 整体模板数据
        /// </summary>
        public static async Task<List<object>> GetPageTemplateDataList(long mallID, PlatForm platForm, PageType? pageType)
        {
            var objList = new List<object>();

            if (!pageType.HasValue || pageType == PageType.IndexPage)
            {
                var mall = await mallRepo.GetAsync(mallID);

                // 小程序首页模板
                if (platForm == PlatForm.WeixinMini)
                {
                    objList = PageTemplateDataHelperExt.GetMiniIndexPageTemplates(mall);
                }

                objList.Add(GetIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm));
                objList.Add(GetIndexPageTemplateData(mall, PageTemplateStyle.SideBar, platForm));
                objList.Add(GetIndexPageTemplateData(mall, PageTemplateStyle.FullScreen, platForm));
                objList.Add(GetIndexPageTemplateData(mall, PageTemplateStyle.ThirdIndex, platForm));

                objList.Add(GetShoppingTemplateData(mall: mall, templateStyle: PageTemplateStyle.ShoppingIndexTemplate1, platForm: platForm));

            }
            if (!pageType.HasValue || pageType == PageType.UCPage)
            {
                objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm));
                objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc2, platForm));
                objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc3, platForm));
                objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc4, platForm));
                objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.UcThirdIndex, platForm));
            }

            return objList;
        }

        /// <summary>
        /// 模板数据
        /// </summary>
        private static object GetIndexPageTemplateData(Entity.Mall mall, PageTemplateStyle templateStyle, PlatForm platForm = PlatForm.WeiXin)
        {
            var resList = new List<SysfunctionRes>();
            var exPageItemList = new List<IPageItem>();

            var mallID = mall.ID;
            string mallLogo = mall.Logo;
            string mallName = mall.Name;
            if (mallName.Length > 20)
            {
                mallName = mallName.Substring(0, 20);// + "...";
            }

            var page = new IndexPageDraft() { MallID = mallID, PageTemplateStyle = templateStyle, PlatForm = platForm, PageType = PageType.IndexPage };
            var navi = new IndexNavigatorDraft() { MallID = mallID, PlatForm = platForm };
            var fp = new FocusPhotosDraft() { MallID = mallID, PlatForm = platForm };
            IndexMenu menu = null;

            if (templateStyle != PageTemplateStyle.FullScreen)
            {
                menu = new IndexMenu()
                {
                    MallID = mallID,
                    PlatForm = platForm,
                    IndexMenuStyle = IndexMenuStyle.Four,
                    MenuItemList = new List<MenuItem>()
                    {
                        new MenuItem() { Name = "商户列表", Photo = "sp_mall/b6/f4/24/5e-709a-47af-b89d-28d3ecd027ff.png", ResDesc = "商户列表" },
                        new MenuItem() { Name = "商场简介", Photo = "sp_mall/08/2f/34/91-1757-45c5-941b-f3a351c37282.png", ResDesc = "商场简介" },
                        new MenuItem() { Name = "个人中心", Photo = "sp_mall/80/6f/97/1d-bc8b-4e64-94d1-38a667571f6f.png", ResDesc = "个人中心>会员首页" },
                        new MenuItem() { Name = "意见反馈", Photo = "sp_mall/c3/5b/6c/32-b02e-44dc-86d6-a2bded6d88ec.png", ResDesc = "意见反馈" }
                    }
                };
            }
            //资源
            resList = GetIndexPageResList(mallID);


            switch (templateStyle)
            {
                case PageTemplateStyle.Normal:
                    //导航
                    navi.NaviLeftStyle = PageNaviLeftStyle.PhotoArticle;
                    navi.NaviLeftAlign = 1;
                    navi.NaviLeftPhoto = mallLogo;//商场Logo
                    navi.NaviLeftText = mallName;//商场名称

                    navi.NaviRightStyle = PageNaviRightStyle.CustomerButton;
                    navi.NaviRightCustomerButton = 1;//扫一扫
                    navi.IsNaviFloat = false;

                    //侧边栏
                    navi.HasSideBar = false;

                    //滚屏
                    fp.FocusPhotoStyle = PageFocusPhotoStyle.BannerNarrow;
                    fp.DisplayWidth = 750;
                    fp.DisplayHeight = 320;
                    fp.IsBow = false;
                    fp.PhotoInfoList = new List<PhotoInfo>() {
                        new PhotoInfo() { Name = "图1", Photo= "sp_mall/e8/82/05/77-62c4-4a67-bf4a-6fd6905a2392.png" },
                    };

                    //功能按钮
                    break;

                case PageTemplateStyle.SideBar:
                    //导航
                    navi.NaviLeftStyle = PageNaviLeftStyle.PhotoArticle;
                    navi.NaviLeftAlign = 2;
                    navi.NaviLeftText = mallName;//商场名称

                    navi.NaviRightStyle = PageNaviRightStyle.CustomerButton;
                    navi.NaviRightCustomerButton = 1;//扫一扫
                    navi.IsNaviFloat = true;

                    //侧边栏
                    navi.HasSideBar = true;
                    navi.SideBar = PageSideBar.DrawerBar;
                    navi.SideBarTopStyle = PageSideBarTopStyle.Photo;
                    navi.SideBarTopPhoto = mallLogo;
                    navi.SideBarButtonStyle = PageSideBarButtonStyle.Icon_TextTitle;
                    navi.SideBarButtonList = new List<FunctionButton>() {
                        new FunctionButton() {  Name="选项1", Photo = "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"},//优质店铺图标
                        new FunctionButton() {  Name="选项2", Photo = "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"},//优惠券图标
                        new FunctionButton() {  Name="选项3", Photo = "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"},//特卖抢购图标
                        new FunctionButton() {  Name="选项4", Photo = "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"},//礼品图标
                        new FunctionButton() {  Name="选项5", Photo = "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"},//停车缴费
                        new FunctionButton() {  Name="选项6", Photo = "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"},//积分商城
                    };
                    navi.SideBarContent = "";

                    //滚屏
                    fp.FocusPhotoStyle = PageFocusPhotoStyle.BannerWide;
                    fp.DisplayWidth = 750;
                    fp.DisplayHeight = 440;
                    fp.IsBow = true;
                    fp.PhotoInfoList = new List<PhotoInfo>() {
                        new PhotoInfo() { Name = "图1", Photo= "sp_mall/8a/34/ec/1f-e7fe-4fc4-acd3-4a3bd0ffd116.png" },//宽图
                    };

                    //功能按钮
                    break;


                case PageTemplateStyle.FullScreen:
                    //导航
                    navi.NaviLeftStyle = PageNaviLeftStyle.None;
                    navi.NaviRightStyle = PageNaviRightStyle.None;
                    navi.IsNaviFloat = false;

                    //侧边栏
                    navi.HasSideBar = true;
                    navi.SideBar = PageSideBar.FloatBar;
                    navi.SideBarTopStyle = PageSideBarTopStyle.Photo;
                    navi.SideBarButtonStyle = PageSideBarButtonStyle.Icon_TextTitle;
                    navi.SideBarButtonList = new List<FunctionButton>() {
                        new FunctionButton() {  Name="选项1", Photo = "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"},//优质店铺图标
                        new FunctionButton() {  Name="选项2", Photo = "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"},//优惠券图标
                        new FunctionButton() {  Name="选项3", Photo = "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"},//特卖抢购图标
                        new FunctionButton() {  Name="选项4", Photo = "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"},//礼品图标
                        new FunctionButton() {  Name="选项5", Photo = "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"},//停车缴费
                        new FunctionButton() {  Name="选项6", Photo = "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"},//积分商城
                    };
                    navi.SideBarContent = "";
                    //滚屏
                    fp.FocusPhotoStyle = PageFocusPhotoStyle.BannerFullScreen;
                    fp.DisplayWidth = 750;
                    fp.DisplayHeight = 1334;
                    fp.IsBow = false;
                    fp.PhotoInfoList = new List<PhotoInfo>() {
                        new PhotoInfo() { Name = "图1", Photo= "sp_mall/b6/69/58/70-d0be-485a-b436-7710000cbd97.png" },//全屏图
                    };

                    //功能按钮
                    break;
                default:
                    break;
            }

            //set itemlist
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Navigator });
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.FocusPhotos });
            if (menu != null)
            {
                page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
            }

            exPageItemList.Add(navi);
            exPageItemList.Add(fp);
            if (menu != null)
            {
                exPageItemList.Add(menu);
            }

            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object obj = new
            {
                VPage = vPage,
                ResList = resList
            };

            return obj;
        }

        /// <summary>
        /// 个人中心模板数据
        /// </summary>
        private static object GetUcTemplateData(long mallID, PageTemplateStyle templateStyle, PlatForm platForm)
        {
            var resList = new List<SysfunctionRes>();
            var exPageItemList = new List<IPageItem>();

            #region 整体信息
            var page = new IndexPageDraft();
            page.GlobalSetting = new PageGlobalSetting();
            page.MallID = mallID;
            page.PlatForm = PlatForm.WeiXin;
            page.PageType = PageType.UCPage;
            page.PageSettingName = "默认配置";
            page.PageTemplateStyle = templateStyle;

            int userInfoStyle = 0;
            int userCardStyle = 0;
            string userInfoBgPhoto = "";
            string defBgPhoto = "sp_mall/c1/6f/f1/5b-0466-4030-893b-a19b3f56690f.png";
            bool cardBg = false;
            string fontColor = null;
            switch (templateStyle)
            {
                case PageTemplateStyle.Uc1:
                    userInfoStyle = 1;
                    userCardStyle = 1;
                    break;

                case PageTemplateStyle.Uc2:
                    userInfoStyle = 2;
                    userInfoBgPhoto = defBgPhoto;
                    userCardStyle = 1;
                    break;

                case PageTemplateStyle.Uc3:
                    userInfoStyle = 1;//原为3，现将1和3两种会员信息样式合并为1
                    userInfoBgPhoto = defBgPhoto;
                    fontColor = "#FFFFFF";
                    userCardStyle = 2;
                    break;

                case PageTemplateStyle.Uc4:
                    userInfoStyle = 1;
                    userInfoBgPhoto = defBgPhoto;
                    fontColor = "#FFFFFF";
                    cardBg = true;
                    userCardStyle = 2;
                    break;

                case PageTemplateStyle.Uc5:
                    userInfoStyle = 5;
                    fontColor = "rgba(255,255,254,1)";
                    defBgPhoto = "sp_mall/6d/g5/63/14-7120-407a-a17b-7fd2cc16c332.png";
                    userInfoBgPhoto = defBgPhoto;//背景图片
                    cardBg = false;                   
                    break;


                case PageTemplateStyle.UcThirdIndex:
                    var tObj = new
                    {
                        VPage = new VPageDraft(page, exPageItemList, mallID, 0, ""),
                        ResList = resList
                    };
                    return tObj;

                default:
                    return null;
            }
            #endregion

            #region 会员信息

            page.UserInfo = new UserInfoPageItem() { UserInfoStyle = userInfoStyle, UserInfoBgPhoto = userInfoBgPhoto, HasCardBg = cardBg, FontColor = fontColor};

            #region 个人中心样式5会议信息增加了付费会员
            if (templateStyle == PageTemplateStyle.Uc5)
            {
                #region 收藏店铺等等按钮
                var buttonList = new List<UserInfoButton>();

                #region 收藏店铺
                var userInfoButton = new UserInfoButton();
                userInfoButton.ButtonType = UserInfoButtonType.FavorShop;
                userInfoButton.Display = true;
                buttonList.Add(userInfoButton);
                #endregion

                #region 新消息
                userInfoButton = new UserInfoButton();
                userInfoButton.ButtonType = UserInfoButtonType.Message;
                userInfoButton.Display = true;
                buttonList.Add(userInfoButton);
                #endregion

                #region 签到
                userInfoButton = new UserInfoButton();
                userInfoButton.ButtonType = UserInfoButtonType.CheckIn;
                userInfoButton.Display = true;
                buttonList.Add(userInfoButton);
                #endregion

                #region 积分
                userInfoButton = new UserInfoButton();
                userInfoButton.ButtonType = UserInfoButtonType.Integral;
                userInfoButton.Display = true;
                buttonList.Add(userInfoButton);
                #endregion

                page.UserInfo.ButtonList = buttonList;
                #endregion

                page.UserInfo.SubFontColor = "rgba(255,255,255,1)";
                page.UserInfo.SetUpIcon = "sp_mall/6e/ga/63/d1-2ede-42b4-8c72-c977d9f82760.png";
                page.UserInfo.CardIcon = "sp_mall/6a/g5/65/b0-7cd8-4f59-be23-8c22e50b28e2.png";
                page.UserInfo.IsSeniorMember = true;
                page.UserInfo.SeniorMember = new PaidMemberInfo()
                {
                    BgPhoto = "sp_mall/67/gd/66/52-4e88-4a41-aa4f-9f18fb7b10d7.png",
                    BgColor = "",
                    LeftIcon = "sp_mall/65/gd/65/4a-bc45-40c7-85e7-bcf90267ccf5.png?w=60&amp;h=50"
                };
                var titleContent = new TitleContent();
                #region 未开通会员

                titleContent.Title = "加入超级会员";
                titleContent.SubTitle = "每月领100元优惠券，每年约省1200元";

                #region 主标题属性
                var attributeList = new List<Entity.PageBuild.Attribute>();
                var attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "font-size";
                attributeEn.Value = "16px";
                attributeList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "color";
                attributeEn.Value = "#ffffff";
                attributeList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "text-align";
                attributeEn.Value = "left";
                attributeList.Add(attributeEn);
                titleContent.Attributes = attributeList;
                #endregion

                #region 副标题属性
                var subAttributesList = new List<Entity.PageBuild.Attribute>();
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "font-size";
                attributeEn.Value = "12px";
                subAttributesList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "color";
                attributeEn.Value = "#919191";
                subAttributesList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "text-align";
                attributeEn.Value = "left";
                subAttributesList.Add(attributeEn);
                titleContent.SubAttributes = subAttributesList;
                #endregion

                titleContent.Icon = "sp_mall/62/g2/64/06-3cc2-44f7-aa27-8d301011f291.png?w=158&amp;h=50";
                titleContent.LinkType = 1;

                page.UserInfo.SeniorMember.Content.Add(titleContent);

                #endregion

                #region 已开通会员
                titleContent = new TitleContent();
                titleContent.Title = "尊敬的超级会员";
                titleContent.SubTitle = "花小积分兑大权益";

                #region 主标题属性
                attributeList = new List<Entity.PageBuild.Attribute>();
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "font-size";
                attributeEn.Value = "16px";
                attributeList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "color";
                attributeEn.Value = "#ffffff";
                attributeList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "text-align";
                attributeEn.Value = "left";
                attributeList.Add(attributeEn);
                titleContent.Attributes = attributeList;
                #endregion

                #region 副标题属性
                subAttributesList = new List<Entity.PageBuild.Attribute>();
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "font-size";
                attributeEn.Value = "12px";
                subAttributesList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "color";
                attributeEn.Value = "#919191";
                subAttributesList.Add(attributeEn);
                attributeEn = new Entity.PageBuild.Attribute();
                attributeEn.Name = "text-align";
                attributeEn.Value = "left";
                subAttributesList.Add(attributeEn);
                titleContent.SubAttributes = subAttributesList;
                #endregion

                titleContent.Icon = "sp_mall/6b/ge/6d/01-253e-4c56-bbc4-22303ed7be0d.png?w=158&amp;h=50";
                titleContent.LinkType = 1;

                page.UserInfo.SeniorMember.Content.Add(titleContent);
                #endregion
            }
            #endregion
            else
            {
                page.UserInfo.ButtonList = GetUserInfoButtons_Def();
            }
            #endregion

            #region 会员卡 个人中心样式5 不需要
            if (templateStyle != PageTemplateStyle.Uc5)
            {
                page.UserCard = new UserCardPageItem() { UserCardStyle = userCardStyle };
            }
            #endregion

            #region 功能模块组件
            //默认功能内容 左右结构：会员中心{积分查询/会员权益/意见反馈},我的卡券{我的券包}
            var menu1 = new IndexMenuDraft()
            {
                IndexMenuStyle = IndexMenuStyle.TwoLevel_LeftRight,
                Name = "会员中心",
                Photo = "sp_mall/e3/ff/8d/f0-d6a4-47c9-a5bf-f5beb662cb3a.png",
                MenuItemList = new List<MenuItem>()
                {
                    new MenuItem() { Name = "积分查询", Photo = "", ResDesc = "个人中心>积分查询" },
                    new MenuItem() { Name = "会员权益", Photo = "", ResDesc = "个人中心>会员权益" },
                    new MenuItem() { Name = "意见反馈", Photo = "", ResDesc = "意见反馈" }
                }
            };

            var menu2 = new IndexMenuDraft()
            {
                IndexMenuStyle = IndexMenuStyle.TwoLevel_LeftRight,
                Name = "我的卡券",
                Photo = "sp_mall/4e/d2/8b/db-e2ba-450c-bf78-2956c95c0220.png",
                MenuItemList = new List<MenuItem>()
                {
                    new MenuItem() { Name = "我的券包", Photo = "", ResDesc = "个人中心>我的券包" }
                }
            };

            #region  个人中心模板5独有 新增

            var menu3 = new IndexMenuDraft()
            {
                IndexMenuStyle = IndexMenuStyle.OneLevel_NRows,
                Name="",
                MenuItemList=new List<MenuItem>()
                {
                    new MenuItem(){Name="我的收藏",Photo="sp_mall/69/q7/g1/3c-b07c-46a5-8972-9b1abd8604b8.png",ResDesc=""},
                    new MenuItem(){Name="停车缴费",Photo="sp_mall/6b/q1/gc/34-83dd-4cec-a131-af8a9c175c54.png",ResDesc=""},
                    new MenuItem(){Name="我的团购",Photo="sp_mall/61/q7/ga/77-ba13-44a8-90fe-4ea488b2cc45.png",ResDesc=""},
                    new MenuItem(){Name="报名活动",Photo="sp_mall/61/q1/g6/eb-da2c-41bd-b69e-9dc6138158bb.png",ResDesc=""},
                    new MenuItem(){Name="优惠订单",Photo="sp_mall/60/qf/ga/26-d95a-4ec8-8b76-b66a20743ae3.png",ResDesc=""},
                    new MenuItem(){Name="积分换礼",Photo="sp_mall/6c/qe/g4/65-0b38-4730-8833-0e3a3e667431.png",ResDesc=""},
                }
            };

            #endregion

            #endregion

            //set itemlist
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.UC_UserInfo });
            exPageItemList.Add(page.UserInfo);

            // 个人中心模板5不要会员卡信息
            if (templateStyle != PageTemplateStyle.Uc5)
            {
                resList = GetUcResList(mallID);
                page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.UC_UserCard });
                exPageItemList.Add(page.UserCard);
                page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
                exPageItemList.Add(menu1);
                page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
                exPageItemList.Add(menu2);
            }else
            {
                page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
                exPageItemList.Add(menu3);
            }



            foreach (var pageItem in exPageItemList)
            {
                var basePageItem = pageItem as BasePageItem;
                basePageItem.MallID = mallID;
                basePageItem.PlatForm = platForm;
                basePageItem.PageType = PageType.UCPage;
            }

            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object obj = new
            {
                VPage = vPage,
                ResList = resList
            };

            return obj;
        }

        /// <summary>
        /// 电商首页
        /// </summary>
        /// <param name="mall"></param>
        /// <param name="templateStyle"></param>
        /// <param name="platForm"></param>
        /// <returns></returns>
        private static object GetShoppingTemplateData(Entity.Mall mall, PageTemplateStyle templateStyle, PlatForm platForm)
        {
            var resList = new List<SysfunctionRes>();
            var exPageItemList = new List<IPageItem>();

            var mallID = mall.ID;
            string mallLogo = mall.Logo;
            string mallName = mall.Name;
            if (mallName.Length > 20)
            {
                mallName = mallName.Substring(0, 20);// + "...";
            }

            var page = new IndexPageDraft() { MallID = mallID, PageTemplateStyle = templateStyle, PlatForm = platForm, PageType = PageType.IndexPage };
            //var navi = new IndexNavigatorDraft() { MallID = mallID, PlatForm = platForm };
            var fp = new FocusPhotosDraft() { MallID = mallID, PlatForm = platForm };
            IndexMenu menu = null;

            if (templateStyle == PageTemplateStyle.ShoppingIndexTemplate1)
            {
                menu = new IndexMenu()
                {
                    MallID = mallID,
                    PlatForm = platForm,
                    IndexMenuStyle = IndexMenuStyle.Four,
                    RevealEffect = 2,
                    RevealRows = 2,
                    MenuItemList = new List<MenuItem>()
                    {
                        new MenuItem() { Name = "居家用品", Photo = "sp_mall/62/t7/s3/b7-448d-46df-808f-cd89ce6f00fc.png", ResDesc = "居家用品" },
                        new MenuItem() { Name = "手机配件", Photo = "sp_mall/68/t5/s8/6b-81ff-465a-9e71-4f06335d20fb.png", ResDesc = "手机配件" },
                        new MenuItem() { Name = "电器用品", Photo = "sp_mall/69/td/sb/a8-5a8d-413c-a523-6b6b02b5da12.png", ResDesc = "电器用品" },
                        new MenuItem() { Name = "出行用品", Photo = "sp_mall/60/t5/s3/d3-9f86-4525-b1b3-336a7342b253.png", ResDesc = "出行用品" },

                        new MenuItem() { Name = "鞋配", Photo = "sp_mall/6f/t4/s7/fc-198b-4326-950a-67120c14719c.png", ResDesc = "鞋配" },
                        new MenuItem() { Name = "男/女服装", Photo = "sp_mall/64/t8/s8/1c-f0e0-46df-abb2-3d35ad786f5a.png", ResDesc = "男/女服装" },
                        new MenuItem() { Name = "纸品", Photo = "sp_mall/6b/tc/s4/4d-af75-45ba-b250-e38542da1a40.png", ResDesc = "纸品" },
                        new MenuItem() { Name = "活动用品", Photo = "sp_mall/6a/t2/s2/f8-4c35-4841-acba-4ff9943ad64b.png", ResDesc = "活动用品" }
                    }
                };
            }
            //资源
            //resList = GetShoppingIndexPageResList(mallID);


            switch (templateStyle)
            {
                case PageTemplateStyle.ShoppingIndexTemplate1:
                    //导航
                    //navi.NaviLeftStyle = PageNaviLeftStyle.PhotoArticle;
                    //navi.NaviLeftAlign = 2;
                    ////navi.NaviLeftPhoto = mallLogo;//商场Logo
                    //navi.NaviLeftText = mallName;//商场名称

                    //navi.NaviRightStyle = PageNaviRightStyle.CustomerButton;
                    //navi.NaviRightCustomerButton = 2;//扫一扫
                    //navi.IsNaviFloat = false;

                    ////侧边栏
                    //navi.HasSideBar = false;

                    //滚屏
                    fp.FocusPhotoStyle = PageFocusPhotoStyle.BannerNarrow;
                    fp.DisplayWidth = 750;
                    fp.DisplayHeight = 320;
                    fp.IsBow = true;
                    fp.PhotoInfoList = new List<PhotoInfo>() {
                        new PhotoInfo() { Name = "图1", Photo= "sp_mall/6a/tb/sc/69-e006-4e6c-8719-391013ff4ab8.png" },
                        new PhotoInfo() { Name = "图1", Photo= "sp_mall/63/tc/sf/1a-5c2a-4e89-805c-d3b8b2e63131.png" },
                    };

                    //功能按钮
                    break;                
                default:
                    break;
            }

            //set itemlist
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Navigator });
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.FocusPhotos });
            if (menu != null)
            {
                page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
            }

            //exPageItemList.Add(navi);
            exPageItemList.Add(fp);
            if (menu != null)
            {
                exPageItemList.Add(menu);
            }

            #region 团购
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Tuan_Seckill });
            TuanSeckillPageItem tuanSeckillPageItem = new TuanSeckillPageItem()
            {
                MallID = mallID,
                PlatForm = platForm
            };
            exPageItemList.Add(tuanSeckillPageItem);
            #endregion

            #region 商户列表
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Merchant_List });
            MerchantPageItem merchantPageItem = new MerchantPageItem()
            {
                MallID = mallID,
                PlatForm = platForm
            };
            exPageItemList.Add(merchantPageItem);
            #endregion

            #region 商品1
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.GoodsFlow });
            FlowPageItem flowPageItem = new FlowPageItem(pageAsse: PageAsse.GoodsFlow)
            {
                MallID = mallID,
                PlatForm = platForm,
                Attributes =new List<Entity.PageBuild.Attribute>()
                {
                    new Entity.PageBuild.Attribute()
                    {
                        Name="margin-top",
                        Value="0px"
                    }
                },
                ProductDisplayStyle=2,
                ProductDataSource=2,
                ProductShowType=3,
                ShoppingChoiseClassify=""
            };
            exPageItemList.Add(flowPageItem);
            #endregion

            #region 商品1
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.GoodsFlow });
            FlowPageItem flowPageItem1 = new FlowPageItem(pageAsse: PageAsse.GoodsFlow)
            {
                MallID = mallID,
                PlatForm = platForm,
                Attributes = new List<Entity.PageBuild.Attribute>()
                {
                    new Entity.PageBuild.Attribute()
                    {
                        Name="margin-top",
                        Value="0px"
                    }
                },
                ProductDisplayStyle = 2,
                ProductDataSource=2,
                ProductShowType = 3,
                ShoppingChoiseClassify = ""
            };
            exPageItemList.Add(flowPageItem1);

            #endregion



            #region 固底菜单
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.BottomMenu });
            BottomMenu bottomMenu = new BottomMenu()
            {
                PageAsse=PageAsse.BottomMenu,
                MallID=mallID,
                PlatForm=platForm,
                ItemList=new List<BottomMenu>()
                {
                    new BottomMenu(){Name="首页",Photo="sp_mall/68/t9/sf/47-3000-4b9b-b577-6b242d1ee159.png",ResDesc="",PhotoWidth=40,PhotoHeight=40},
                    new BottomMenu(){Name="分类",Photo="sp_mall/6a/te/s3/66-0725-4c09-a446-36aa068056dc.png",ResDesc="",PhotoWidth=40,PhotoHeight=40},
                    new BottomMenu(){Name="购物车",Photo="sp_mall/69/ta/sb/0e-9397-4861-923a-123424a4aedb.png",ResDesc="",PhotoWidth=40,PhotoHeight=40},
                    new BottomMenu(){Name="我的订单",Photo="sp_mall/69/t4/se/53-6e6e-4e95-89f7-06089b372264.png",ResDesc="",PhotoWidth=40,PhotoHeight=40},
                    new BottomMenu(){Name="个人中心",Photo="sp_mall/61/ta/s4/70-eaae-498c-9cf8-54553dc66d2e.png",ResDesc="",PhotoWidth=40,PhotoHeight=40}
                }
            };
            page.BottomMenu = bottomMenu;
            //exPageItemList.Add(bottomMenu);
            //resList = GetShoppingIndexPageResList(mallID);
            #endregion

            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object obj = new
            {
                VPage = vPage,
                ResList = resList
            };

            return obj;
        }

        /// <summary>
        /// 获取会员信息的默认全部按钮
        /// </summary>
        /// <returns></returns>
        private static List<UserInfoButton> GetUserInfoButtons_Def()
        {
            var btnList = new List<UserInfoButton>();
            btnList.Add(new UserInfoButton() { ButtonType = UserInfoButtonType.FavorShop, Display = true });
            btnList.Add(new UserInfoButton() { ButtonType = UserInfoButtonType.Message, Display = true });
            btnList.Add(new UserInfoButton() { ButtonType = UserInfoButtonType.CheckIn, Display = true });
            return btnList;
        }
        #endregion

        #region 默认配置数据
        /// <summary>
        /// 默认配置数据
        /// </summary>
        public static async Task<object> GetPageDataDefault(long mallID, PlatForm platForm, PageType pageType)
        {
            object obj = null;
            if (pageType == PageType.IndexPage)
            {
                var mall = await mallRepo.GetAsync(mallID);
                obj = GetIndexPageDataDefault(mall, platForm);
            }
            else if (pageType == PageType.UCPage)
            {
                obj = GetUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm);
            }

            return obj;
        }

        /// <summary>
        /// 默认配置数据
        /// </summary>
        private static object GetIndexPageDataDefault(Entity.Mall mall, PlatForm platForm)
        {
            dynamic templateData = GetIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm);
            object obj = templateData;

            VPageDraft vPage = templateData.VPage;
            vPage.Page.PageSettingName = "默认配置";
            var fp = vPage.ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.FocusPhotos) as FocusPhotosDraft;
            if (fp != null)
            {
                //滚屏图片默认数据
                fp.PhotoInfoList = new List<PhotoInfo>()
                {
                    new PhotoInfo() { Name = "图1",Photo = "sp_mall/c6/08/79/e9-778e-4d17-be76-b64770abedcd.jpg" },
                    new PhotoInfo() { Name = "图2",Photo = "sp_mall/24/9b/35/1f-7cff-4c06-add9-4432675ea297.jpg" },
                    new PhotoInfo() { Name = "图3",Photo = "sp_mall/4e/54/ca/b4-0ca3-46f9-9215-09d335c2b876.jpg" },
                    new PhotoInfo() { Name = "图4",Photo = "sp_mall/8f/86/02/5b-a3a4-4362-a67c-bc22778da469.jpg" },
                    new PhotoInfo() { Name = "图5",Photo = "sp_mall/42/b1/31/21-070a-46a7-a0f0-2177ed0e9c1c.jpg" },
                };
            }

            return obj;
        }
        #endregion

        #region 新商场初始化
        /// <summary>
        /// 新商场初始化
        /// </summary>
        public static async Task InitMallPage(PlatForm platForm, PageType pageType, string environmentType, long mallID, string mallName, string logoSrc, long userID, string userName, ViewModel.PageJsonSettings settings)
        {
            var templateDataList = await GetPageTemplateDataList(mallID, platForm, pageType);
            dynamic templateData = templateDataList[0];
            var vpage = templateData.VPage as VPage;

            #region 新版本配置
            var pageApplyPlatformList = new List<PageApplyPlatform>();
            pageApplyPlatformList.Add(new PageApplyPlatform()
            {
                AppID = "",
                GUID = Mc.Util.GUDIHelper.GetBy16(),
                OperateTime = DateTime.Now,
                Operator = "",
                OperatorID = 0,
                PageStatus = 0,
                PageType = pageType,
                PlatForm = platForm
            });
            vpage.Page.PageApplyPlatformList = pageApplyPlatformList;
            vpage.Page.PageType = pageType;
            vpage.Page.PlatForm = platForm;
            #endregion

            var resList = templateData.ResList as List<SysfunctionRes>;
            if (pageType == PageType.IndexPage)
            {
                var fixResList = new List<SysfunctionRes>() { null, null };
                fixResList.AddRange(resList);
                resList = fixResList;
            }

            vpage.Page.PageSettingName = "默认配置";
            var pageData = JsonConvert.SerializeObject(vpage.Page);
            var strPageItemList = JsonConvert.SerializeObject(vpage.ExItemList);
            var resListData = JsonConvert.SerializeObject(resList);
            var htmlList = GetInitMallHtmls(mallID, mallName, logoSrc, platForm, pageType, environmentType);

            var pageBuilder = new PageBuilder(mallID, userID, userName, settings);
            await pageBuilder.SaveAndPublish(pageData, strPageItemList, resListData, "[]", "[]", "[]", htmlList, "", false,isAddMall:true);
        }

        private static List<string> GetInitMallHtmls(long mallID, string mallName, string logoSrc, PlatForm platForm, PageType pageType, string environmentType)
        {
            var htmlList = new List<string>();

            var evFlag = "-t";
            if (environmentType == "1")
            {
                evFlag = "-p";
            }
            else if (environmentType == "2")
            {
                evFlag = "";
            }
            var mEvFlag = string.Format("m{0}.mallcoo.cn", evFlag);

            if (pageType == PageType.IndexPage)
            {
                var logImgHtml = "";
                if (!string.IsNullOrWhiteSpace(logoSrc))
                {
                    logImgHtml = _LogoImgHtml.Replace("{logo}", logoSrc);
                }
                var naviHtml = _NaviHtml.Replace("{logoImg}", logImgHtml);

                htmlList.Add(naviHtml);
                htmlList.Add(_FpHtml);
                htmlList.Add(_MenuHtml);
            }
            else if (pageType == PageType.UCPage)
            {
                htmlList.Add(_UserInfoHtml);
                htmlList.Add(_UserCardHtml);
                htmlList.Add(_UcMenu1);
                htmlList.Add(_UcMenu2);
            }

            for (var i = 0; i < htmlList.Count; i++)
            {
                htmlList[i] = htmlList[i].Replace("{mallID}", mallID.ToString());
                htmlList[i] = htmlList[i].Replace("{mallName}", mallName);
                htmlList[i] = htmlList[i].Replace("m-t.mallcoo.cn", mEvFlag);
                htmlList[i] = htmlList[i].Replace("{evFlag}", evFlag);
            }

            return htmlList;
        }
        #endregion

        #region 资源
        private static List<SysfunctionRes> GetShoppingIndexPageResList(long mallID)
        {
            var resList = new List<SysfunctionRes>();
            resList.Add(new SysfunctionRes() { MallID = mallID, Usage = SysfuncUsage.WeixinMenu, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.UserCenter, OptionLevel2 = MSysfunctionList.UserCenterIndex, ResDesc = "个人中心>会员首页" });//会员首页
            resList.Add(new SysfunctionRes() { MallID = mallID, Usage = SysfuncUsage.WeixinMenu, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Shopping, OptionLevel2 = MSysfunctionList.ProductCategory, ResDesc = "电商>分类" });//分类
            resList.Add(new SysfunctionRes() { MallID = mallID, Usage = SysfuncUsage.WeixinMenu, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Shopping, OptionLevel2 = MSysfunctionList.ProductShoppingCar, ResDesc = "电商>购物车" });//购物车
            resList.Add(new SysfunctionRes() { MallID = mallID, Usage = SysfuncUsage.WeixinMenu, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Shopping, OptionLevel2 = MSysfunctionList.ProductOrder, ResDesc = "电商>我的订单" });//我的订单
            resList.Add(new SysfunctionRes() { MallID = mallID, Usage = SysfuncUsage.WeixinMenu, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.UserCenter, OptionLevel2 = MSysfunctionList.UserCenterIndex, ResDesc = "个人中心>个人中心" });//个人中心

            return resList;
        }

        private static List<SysfunctionRes> GetIndexPageResList(long mallID)
        {
            var resList = new List<SysfunctionRes>();
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.CustomUrl, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Shop, OptionLevel2 = MSysfunctionList.ShopList, ResDesc = "商户>商户列表" });//商户列表
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Application, OptionLevel2 = MSysfunctionList.MallIntro, ResDesc = "应用功能>商场简介" });//商场简介
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.UserCenter, OptionLevel2 = MSysfunctionList.UserCenterIndex, ResDesc = "个人中心>会员首页" });//个人中心
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Application, OptionLevel2 = MSysfunctionList.Feedback, ResDesc = "意见反馈" });//意见反馈

            return resList;
        }
        private static List<SysfunctionRes> GetUcResList(long mallID)
        {
            var resList = new List<SysfunctionRes>();
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.UserCenter, OptionLevel2 = MSysfunctionList.BonusSearch, ResDesc = "个人中心>积分查询" });
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.UserCenter, OptionLevel2 = MSysfunctionList.MemberBenefits, ResDesc = "个人中心>会员权益" });
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Application, OptionLevel2 = MSysfunctionList.Feedback, ResDesc = "意见反馈" });
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.UserCenter, OptionLevel2 = MSysfunctionList.CouponIndex, ResDesc = "个人中心>我的券包" });

            return resList;
        }
        #endregion


        #region 新方法

        /// <summary>
        /// 新建组件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static List<BasePageItem> GetNewTemplate(long mallID)
        {
            var pageItemList = new List<BasePageItem>();

            //navi
            //fp
            var fp = new FocusPhotosDraft() { FocusPhotoStyle = PageFocusPhotoStyle.BannerNarrow, PhotoInfoList = new List<PhotoInfo>() };
            for (var i = 1; i <= 4; i++)
            {
                fp.PhotoInfoList.Add(new PhotoInfo() { Name = "选项" + i });
            }

            //menu
            var menu = new IndexMenu() { IndexMenuStyle = IndexMenuStyle.Five, MenuItemList = new List<MenuItem>() };
            for (var i = 1; i <= 5; i++)
            {
                menu.MenuItemList.Add(new MenuItem() { Name = "选项" + i });
            }

            //menu for usercenter
            var ucMenu = new IndexMenu()
            {
                IndexMenuStyle = IndexMenuStyle.OneLevel_NRows,
                MarginTop = 10,

                Name = "标题",
                MenuItemList = new List<MenuItem>()
            };
            for (var i = 1; i <= 4; i++)
            {
                ucMenu.MenuItemList.Add(new MenuItem() { Name = "选项" + i });
            }

            //row
            //bottom menu
            var bottomMenu = new BottomMenu() { ItemList = new List<BottomMenu>() };
            for (var i = 1; i <= 5; i++)
            {
                bottomMenu.ItemList.Add(new BottomMenu() { Name = "选项" + i });
            }

            //article
            var article = new ArticlePageItem();
            //custom
            var custom = new CustomPageItem();
            //empty
            var emptyPageItem = new EmptyPageItem();

            var activity = new FlowPageItem(PageAsse.Activity);
            var discount = new FlowPageItem(PageAsse.Discount);
            var integral = new FlowPageItem(PageAsse.Integral);
            var member = new FlowPageItem(PageAsse.Member);
            var dyLongGraph = new FlowPageItem(PageAsse.DyLongGraph);
            var goodsFlow = new FlowPageItem(PageAsse.GoodsFlow);
            //userinfo
            var userInfo = new UserInfoPageItem()
            {
                UserInfoStyle = 1,
                HasCardBg = false,
                ButtonList = new List<UserInfoButton>()
                {
                new UserInfoButton() { ButtonType = UserInfoButtonType.FavorShop, Display = true },
                new UserInfoButton() { ButtonType = UserInfoButtonType.Message, Display = true },
                new UserInfoButton() { ButtonType = UserInfoButtonType.CheckIn, Display = true },
                 new UserInfoButton() { ButtonType = UserInfoButtonType.Integral, Display = true }
                },
                SeniorMember = new PaidMemberInfo()
                {
                    Content = new List<TitleContent> {
                        new TitleContent(),
                        new TitleContent()
                    }
                }
            };

            //usercard
            var userCard = new UserCardPageItem() { UserCardStyle = 1 };

            //usercardplus
            var userCardPlus = new UserCardPlusPageItem();
            //usercardplus
            var ecommerce = new ECommercePageItem();
            var tuanseckill = new TuanSeckillPageItem();
            var seckill = new SeckillPageItem();
            var generalseckill = new GeneralSeckillPageItem();
            var buoy = new BuoyPageItem();
            var merchant = new MerchantPageItem();
            var shopgoods = new ShopGoodsPageItem();
            var alipayMember = new AlipayMemberPageItem();
            var vipmember = new VipMemberPageItem();
            var vipMemberBottomMenu = new VipMemberBottomMenuPageItem();
            var vipInterestsPageItem = new VipInterestsPageItem();
            var wechatAdPageItem = new WeChatAdPageItem();
            var medalPageItem = new MedalPageItem();

            pageItemList.Add(fp);
            pageItemList.Add(menu);
            pageItemList.Add(ucMenu);
            pageItemList.Add(bottomMenu);
            pageItemList.Add(article);
            pageItemList.Add(custom);
            pageItemList.Add(emptyPageItem);
            pageItemList.Add(userInfo);
            pageItemList.Add(userCard);
            pageItemList.Add(userCardPlus);
            pageItemList.Add(ecommerce);
            pageItemList.Add(tuanseckill);
            pageItemList.Add(seckill);
            pageItemList.Add(generalseckill);
            pageItemList.Add(buoy);
            pageItemList.Add(merchant);
            pageItemList.Add(shopgoods);
            pageItemList.Add(alipayMember);
            pageItemList.Add(vipmember);
            pageItemList.Add(vipMemberBottomMenu);
            pageItemList.Add(vipInterestsPageItem);
            pageItemList.Add(wechatAdPageItem);
            pageItemList.Add(medalPageItem);
            pageItemList.Add(activity);
            pageItemList.Add(discount);
            pageItemList.Add(integral);
            pageItemList.Add(member);
            pageItemList.Add(dyLongGraph);
            pageItemList.Add(goodsFlow);
            foreach (var pageItem in pageItemList)
            {
                pageItem.MallID = mallID;
                //pageItem.PlatForm = platForm;
                //pageItem.PageType = pageType;
            }

            return pageItemList;
        }


        /// <summary>
        /// 整体模板数据
        /// </summary>
        public static async Task<List<object>> GetNewPageTemplateDataList(long mallID, PlatForm platForm = PlatForm.WeixinMini)
        {
            var objList = new List<object>();


            var mall = await mallRepo.GetAsync(mallID);

            // 小程序首页模板
            if (platForm == PlatForm.WeixinMini)
            {
                objList = PageTemplateDataHelperExt.GetMiniIndexPageTemplates(mall);
            }

            objList.Add(GetIndexPageTemplateData(mall, PageTemplateStyle.Normal, platForm));
            objList.Add(GetIndexPageTemplateData(mall, PageTemplateStyle.SideBar, platForm));
            objList.Add(GetIndexPageTemplateData(mall, PageTemplateStyle.FullScreen, platForm));
            objList.Add(GetIndexPageTemplateDataV2(mall, PageTemplateStyle.ThirdIndex, platForm));

            objList.Add(GetShoppingTemplateData(mall: mall, templateStyle: PageTemplateStyle.ShoppingIndexTemplate1, platForm: platForm));

            objList.Add(GetVipMemberTemplateData(mall: mall, templateStyle: PageTemplateStyle.VipMemberTemplate1, platForm: platForm));
            objList.Add(GetVipMemberTemplateData2(mall: mall, templateStyle: PageTemplateStyle.VipMemberTemplate2, platForm: platForm));

            objList.Add(GetEquityTemplateData(mall:mall,templateStyle:PageTemplateStyle.MemberEquityTemplate1,platForm:platForm));

            objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc1, platForm));
            objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc2, platForm));
            objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc3, platForm));
            objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc4, platForm));
            objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.Uc5, platForm));
            objList.Add(GetUcTemplateData(mallID, PageTemplateStyle.UcThirdIndex, platForm));


            return objList;
        }

        private static object GetIndexPageTemplateDataV2(Entity.Mall mall, PageTemplateStyle templateStyle, PlatForm platForm = PlatForm.WeiXin)
        {
            var resList = new List<SysfunctionRes>();
            var exPageItemList = new List<IPageItem>();

            var mallID = mall.ID;
            string mallLogo = mall.Logo;
            string mallName = mall.Name;
            if (mallName.Length > 20)
            {
                mallName = mallName.Substring(0, 20);// + "...";
            }

            var page = new IndexPageDraft() { MallID = mallID, PageTemplateStyle = templateStyle, PlatForm = platForm, PageType = PageType.IndexPage };
            var navi = new IndexNavigatorDraft() { MallID = mallID, PlatForm = platForm };
            var fp = new FocusPhotosDraft() { MallID = mallID, PlatForm = platForm };
            
            switch (templateStyle)
            {
                case PageTemplateStyle.Normal:
                    //导航
                    navi.NaviLeftStyle = PageNaviLeftStyle.PhotoArticle;
                    navi.NaviLeftAlign = 1;
                    navi.NaviLeftPhoto = mallLogo;//商场Logo
                    navi.NaviLeftText = mallName;//商场名称

                    navi.NaviRightStyle = PageNaviRightStyle.CustomerButton;
                    navi.NaviRightCustomerButton = 1;//扫一扫
                    navi.IsNaviFloat = false;

                    //功能按钮
                    break;

                case PageTemplateStyle.SideBar:
                    //导航
                    navi.NaviLeftStyle = PageNaviLeftStyle.PhotoArticle;
                    navi.NaviLeftAlign = 2;
                    navi.NaviLeftText = mallName;//商场名称

                    navi.NaviRightStyle = PageNaviRightStyle.CustomerButton;
                    navi.NaviRightCustomerButton = 1;//扫一扫
                    navi.IsNaviFloat = true;

                    //侧边栏
                    navi.HasSideBar = true;
                    navi.SideBar = PageSideBar.DrawerBar;
                    navi.SideBarTopStyle = PageSideBarTopStyle.Photo;
                    navi.SideBarTopPhoto = mallLogo;
                    navi.SideBarButtonStyle = PageSideBarButtonStyle.Icon_TextTitle;
                    navi.SideBarButtonList = new List<FunctionButton>() {
                        new FunctionButton() {  Name="选项1", Photo = "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"},//优质店铺图标
                        new FunctionButton() {  Name="选项2", Photo = "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"},//优惠券图标
                        new FunctionButton() {  Name="选项3", Photo = "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"},//特卖抢购图标
                        new FunctionButton() {  Name="选项4", Photo = "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"},//礼品图标
                        new FunctionButton() {  Name="选项5", Photo = "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"},//停车缴费
                        new FunctionButton() {  Name="选项6", Photo = "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"},//积分商城
                    };
                    navi.SideBarContent = "";

                    //滚屏
                    fp.FocusPhotoStyle = PageFocusPhotoStyle.BannerWide;
                    fp.DisplayWidth = 750;
                    fp.DisplayHeight = 440;
                    fp.IsBow = true;
                    fp.PhotoInfoList = new List<PhotoInfo>() {
                        new PhotoInfo() { Name = "图1", Photo= "sp_mall/8a/34/ec/1f-e7fe-4fc4-acd3-4a3bd0ffd116.png" },//宽图
                    };

                    //功能按钮
                    break;


                case PageTemplateStyle.FullScreen:
                    //导航
                    navi.NaviLeftStyle = PageNaviLeftStyle.None;
                    navi.NaviRightStyle = PageNaviRightStyle.None;
                    navi.IsNaviFloat = false;

                    //侧边栏
                    navi.HasSideBar = true;
                    navi.SideBar = PageSideBar.FloatBar;
                    navi.SideBarTopStyle = PageSideBarTopStyle.Photo;
                    navi.SideBarButtonStyle = PageSideBarButtonStyle.Icon_TextTitle;
                    navi.SideBarButtonList = new List<FunctionButton>() {
                        new FunctionButton() {  Name="选项1", Photo = "sp_mall/7b/e3/41/92-b922-447a-b3b8-3bbff6e9376d.png"},//优质店铺图标
                        new FunctionButton() {  Name="选项2", Photo = "sp_mall/08/44/b8/a7-8363-4928-86de-ff0d210e5205.png"},//优惠券图标
                        new FunctionButton() {  Name="选项3", Photo = "sp_mall/f4/37/dc/48-1f57-4088-a4fc-9a0c4483acf3.png"},//特卖抢购图标
                        new FunctionButton() {  Name="选项4", Photo = "sp_mall/bb/ec/db/3b-3a5c-4ce0-96cd-612e9acf9141.png"},//礼品图标
                        new FunctionButton() {  Name="选项5", Photo = "sp_mall/e8/0d/f7/33-ef74-4a7e-8dc7-f8ec0d24cdbd.png"},//停车缴费
                        new FunctionButton() {  Name="选项6", Photo = "sp_mall/24/6b/80/d7-0f7d-4221-ae64-2e292cb68aee.png"},//积分商城
                    };
                    navi.SideBarContent = "";
                    //滚屏
                    fp.FocusPhotoStyle = PageFocusPhotoStyle.BannerFullScreen;
                    fp.DisplayWidth = 750;
                    fp.DisplayHeight = 1334;
                    fp.IsBow = false;
                    fp.PhotoInfoList = new List<PhotoInfo>() {
                        new PhotoInfo() { Name = "图1", Photo= "sp_mall/b6/69/58/70-d0be-485a-b436-7710000cbd97.png" },//全屏图
                    };

                    //功能按钮
                    break;
                default:
                    break;
            }

            exPageItemList.Add(navi);

            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object obj = new
            {
                VPage = vPage,
                ResList = resList
            };

            return obj;
        }

        #endregion

        #region 付费会员模板
        /// <summary>
        /// 电商首页
        /// </summary>
        /// <param name="mall"></param>
        /// <param name="templateStyle"></param>
        /// <param name="platForm"></param>
        /// <returns></returns>
        private static object GetVipMemberTemplateData(Entity.Mall mall, PageTemplateStyle templateStyle, PlatForm platForm)
        {
            var resList = new List<SysfunctionRes>();
            var exPageItemList = new List<IPageItem>();

            var mallID = mall.ID;
            string mallLogo = mall.Logo;
            string mallName = mall.Name;
            if (mallName.Length > 20)
            {
                mallName = mallName.Substring(0, 20);// + "...";
            }

            var page = new IndexPageDraft() { MallID = mallID, PageTemplateStyle = templateStyle, PlatForm = platForm, PageType = PageType.IndexPage };
            // 付费会员卡片  图文导航  图文模板-单图 付费会员权益 付费会员底图
            #region 付费会员卡片
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.VipMember });
            page.GlobalSetting = new PageGlobalSetting
            {
                BgColor = "",
                BgPhoto = "sp_mall/7f/70/s6/4d-fd5f-4b3b-85eb-211c3b3ad843.png",
                IsCollect = false,
                IsGrayTheme = false,
                IsTurnOnHomeBtn = 1
            };
            VipMemberPageItem vipMemberPageItem = new VipMemberPageItem()
            {
                MallID = mallID,
                PlatForm = platForm,
                ChoiseStyle = 1,
                TitleColor = "1",
                TitleColorStyle=1,
                FontColor = "#E3C092",
                PriceColor = "#E3C092",
                BtnBgColor = "#FFC798",
                BtnFontColor = "#000000",
                InterestsImg = "sp_mall/7a/51/h7/0b-7ca0-4a8d-ac81-88a6086b23ed.png",
            };
            exPageItemList.Add(vipMemberPageItem);
            #endregion
            #region 图文导航
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
            IndexMenu menu = new IndexMenu()
            {
                MallID = mallID,
                PlatForm = platForm,
                IndexMenuStyle = IndexMenuStyle.Four,
                RevealEffect = 1,
                RevealRows = 2,
                BgChoise = 2,
                MenuItemList = new List<MenuItem>()
                {
                    new MenuItem() { Name = "会员专属券", Photo = "sp_mall/78/58/i9/ad-7615-48a0-aa08-2ec5aa0f2539.png", ResDesc = "" },
                    new MenuItem() { Name = "我的券包", Photo = "sp_mall/7f/57/i7/42-33ff-4e7f-b045-da6a55075c0c.png", ResDesc = "" },
                    new MenuItem() { Name = "我的券码", Photo = "sp_mall/72/5e/i1/e2-12bc-4d7a-af03-fd9b61c6d4e9.png", ResDesc = "" },
                    new MenuItem() { Name = "自助积分", Photo = "sp_mall/71/55/i1/89-57cb-4a2d-a6d9-f6784d125198.png", ResDesc = "" },
                }
            };
            exPageItemList.Add(menu);
            #endregion
            #region 图文模板-单图
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() { 
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "10px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "16px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "16px" } ,
                },
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 200,
                                    DisplayWidth = 750,
                                    DisplayHeight = 300,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7f/58/i6/49-0606-4dd7-ba9f-4fcb2609aaa8.png",
                                Width = 750,
                                Height = 200,
                                DisplayWidth = 750,
                                DisplayHeight = 300,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.VipMember,
                Status = Status.Normal
            };
            exPageItemList.Add(row);
            #endregion
            #region 付费会员权益
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.VipMemberInterests });
            VipInterestsPageItem vipInterestsPageItem = new VipInterestsPageItem()
            {
                MallID = mallID,
                PlatForm = platForm,
                MemberCardStyle = 2,
                MarginTop = 0,
                TitleStyle = 1,
                TitleColer = "#000000",
                NameColor = "#333333",
                DescColor = "#999999",
                SplitLineColor = "#F5F5F5"
            };
            exPageItemList.Add(vipInterestsPageItem);
            #endregion
            #region 付费会员底图
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.VipMemberBottomMenu });
            VipMemberBottomMenuPageItem vipMemberBottomMenuPageItem = new VipMemberBottomMenuPageItem()
            {
                MallID = mallID,
                PlatForm = platForm,
                CardStyle = 1,
                LeftBtnBGColor = "#242225",
                LeftBtnFontColor = "#E3C092",
                BtnBGColor = "#FFC798",
                BtnFontColor = "#000000",
                BottomColor = "#FFFFFF",
                ShareBtnImg = "sp_mall/76/7e/xa/87-85f8-4a39-bde6-daf29fe152a8.png",
                ExchangeBtnImg = "sp_mall/78/7e/xf/8e-dfce-4ba2-a943-c3a699bbca13.png",
                ShareImg = "sp_mall/7b/59/ib/a9-56e8-4b78-b5e7-d0f35e9bafa6.png",
                ShareContent = "快来一起解锁特权吧~"
            };
            exPageItemList.Add(vipMemberBottomMenuPageItem);
            #endregion


            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object obj = new
            {
                VPage = vPage,
                ResList = resList
            };

            return obj;
        }

        /// <summary>
        /// 电商首页
        /// </summary>
        /// <param name="mall"></param>
        /// <param name="templateStyle"></param>
        /// <param name="platForm"></param>
        /// <returns></returns>
        private static object GetVipMemberTemplateData2(Entity.Mall mall, PageTemplateStyle templateStyle, PlatForm platForm)
        {
            var resList = new List<SysfunctionRes>();
            var exPageItemList = new List<IPageItem>();

            var mallID = mall.ID;
            string mallLogo = mall.Logo;
            string mallName = mall.Name;
            if (mallName.Length > 20)
            {
                mallName = mallName.Substring(0, 20);// + "...";
            }

            var page = new IndexPageDraft() { MallID = mallID, PageTemplateStyle = templateStyle, PlatForm = platForm, PageType = PageType.IndexPage };
            page.GlobalSetting = new PageGlobalSetting
            {
                BgColor = "",
                BgPhoto = "sp_mall/77/78/s8/13-cc75-45d3-8173-8119dfe7c1aa.png",
                IsCollect = false,
                IsGrayTheme = false,
                IsTurnOnHomeBtn = 1
            };
            // 付费会员卡片  图文导航  图文模板-单图 付费会员权益 付费会员底图
            #region 付费会员卡片
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.VipMember });
            VipMemberPageItem vipMemberPageItem = new VipMemberPageItem()
            {
                MallID = mallID,
                PlatForm = platForm,
                ChoiseStyle = 2,
                TitleColor = "2",
                TitleColorStyle = 2,
                MemberFontColor = "#E3C092",
                FontColor = "#E3C092",
                PriceColor = "#FFFFFF",
                BtnBgColor = "#A48EE6 ",
                BtnFontColor = "#FFFFFF",
                InterestsImg = "",
            };
            exPageItemList.Add(vipMemberPageItem);
            #endregion
            #region 图文导航
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
            IndexMenu menu = new IndexMenu()
            {
                MallID = mallID,
                PlatForm = platForm,
                IndexMenuStyle = IndexMenuStyle.Four,
                RevealEffect = 1,
                RevealRows = 2,
                BgChoise = 2,
                MenuItemList = new List<MenuItem>()
                {
                    new MenuItem() { Name = "会员专属券", Photo = "sp_mall/7a/5f/i3/a9-c504-4df3-94fd-4f701dbd2e71.png", ResDesc = "" },
                    new MenuItem() { Name = "我的券包", Photo = "sp_mall/70/55/i3/d4-31e1-4cae-be34-37f6875599e7.png", ResDesc = "" },
                    new MenuItem() { Name = "我的券码", Photo = "sp_mall/7d/56/i4/f9-e9eb-4c19-88ae-78f5262de2ef.png", ResDesc = "" },
                    new MenuItem() { Name = "自助积分", Photo = "sp_mall/74/51/if/b4-9e35-4b1c-b6a5-f4f6cbbadc41.png", ResDesc = "" },
                }
            };
            exPageItemList.Add(menu);
            #endregion
            #region 图文模板-单图
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                },
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 200,
                                    DisplayWidth = 750,
                                    DisplayHeight = 300,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7f/58/i6/49-0606-4dd7-ba9f-4fcb2609aaa8.png",
                                Width = 750,
                                Height = 200,
                                DisplayWidth = 750,
                                DisplayHeight = 300,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.VipMember,
                Status = Status.Normal
            };
            exPageItemList.Add(row);
            #endregion
            #region 付费会员权益
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.VipMemberInterests });
            VipInterestsPageItem vipInterestsPageItem = new VipInterestsPageItem()
            {
                MallID = mallID,
                PlatForm = platForm,
                MemberCardStyle = 1,
                ShowCountByLine = 3,
                Showeffect = 1,
                MarginTop = 0,
                TitleStyle = 2,
                TitleColer = "",
                NameColor = "#FFD6AB",
                DescColor = "",
                SplitLineColor = "",
                TitleImg = "sp_mall/7b/5e/id/f6-b880-4e17-a86c-dd33c02062b2.png"
            };
            exPageItemList.Add(vipInterestsPageItem);
            #endregion
            #region 付费会员底图
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.VipMemberBottomMenu });
            VipMemberBottomMenuPageItem vipMemberBottomMenuPageItem = new VipMemberBottomMenuPageItem()
            {
                MallID = mallID,
                PlatForm = platForm,
                CardStyle = 2,
                LeftBtnBGColor = "",
                LeftBtnFontColor = "",
                BtnBGColor = "#625686",
                BtnFontColor = "#E3C092",
                BottomColor = "#202020",
                ShareBtnImg = "sp_mall/72/7a/xc/92-f22b-4140-b0a0-725ecd358019.png",
                ExchangeBtnImg = "",
                ShareImg = "sp_mall/7b/59/ib/a9-56e8-4b78-b5e7-d0f35e9bafa6.png",
                ShareContent = "快来一起解锁特权吧~"
            };
            exPageItemList.Add(vipMemberBottomMenuPageItem);
            #endregion


            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object obj = new
            {
                VPage = vPage,
                ResList = resList
            };

            return obj;
        }

        #endregion

        #region 会员权益模板
        /// <summary>
        /// 会员权益模板1
        /// </summary>
        /// <param name="mall"></param>
        /// <param name="templateStyle"></param>
        /// <param name="platForm"></param>
        /// <returns></returns>
        private static object GetEquityTemplateData(Entity.Mall mall, PageTemplateStyle templateStyle, PlatForm platForm)
        {
            var resList = new List<SysfunctionRes>();
            var exPageItemList = new List<IPageItem>();

            var mallID = mall.ID;
            string mallLogo = mall.Logo;
            string mallName = mall.Name;
            if (mallName.Length > 20)
            {
                mallName = mallName.Substring(0, 20);// + "...";
            }

            var page = new IndexPageDraft() { MallID = mallID, PageTemplateStyle = templateStyle, PlatForm = platForm, PageType = PageType.MemberEquity };
            #region 滚屏
            var fp = new FocusPhotosDraft() { MallID = mallID, PlatForm = platForm };
            fp.FocusPhotoStyle = PageFocusPhotoStyle.BannerNarrow;
            fp.DisplayWidth = 750;
            fp.DisplayHeight = 320;
            fp.IsBow = false;

            fp.Attributes = new List<Entity.PageBuild.Attribute>()
                    {
                        new Entity.PageBuild.Attribute(){Name="margin-left",Value = "0" },
                        new Entity.PageBuild.Attribute(){Name="margin-right",Value = "0" },
                    };
            fp.PhotoInfoList = new List<PhotoInfo>() {
                        new PhotoInfo() { Name = "选项1", Photo= "sp_mall/7d/m5/02/99-2cdf-4f4c-a93f-fc7095fd36d0.png" },
                    };
            exPageItemList.Add(fp);
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.FocusPhotos });
            #endregion

            #region 图文导航1
            var menu = new IndexMenu()
            {
                MallID = mallID,
                PlatForm = platForm,
                IndexMenuStyle = IndexMenuStyle.Four,
                RevealEffect = 1,
                //RevealRows = 2,
                MenuItemList = new List<MenuItem>()
                    {
                        new MenuItem() { Name = "快递", Photo = "sp_mall/74/m4/04/4a-c40e-4549-b1c9-373eb41277b1.png", ResDesc = "" },
                        new MenuItem() { Name = "阅读", Photo = "sp_mall/7d/m2/0e/e8-a1c6-468f-9a39-61d62a8e5dfc.png", ResDesc = "" },
                        new MenuItem() { Name = "会员礼", Photo = "sp_mall/75/md/00/e8-65a9-42ae-be13-7413be1147af.png", ResDesc = "" },
                        new MenuItem() { Name = "积分", Photo = "sp_mall/7a/me/02/c0-81bd-4bf1-b314-ef5323c973f8.png", ResDesc = "" }
                    }
            };
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
            exPageItemList.Add(menu);
            #endregion

            #region 图文导航2
            var menu2 = new IndexMenu()
            {
                MallID = mallID,
                PlatForm = platForm,
                IndexMenuStyle = IndexMenuStyle.Four,
                RevealEffect = 1,
                //RevealRows = 2,
                MenuItemList = new List<MenuItem>()
                    {
                        new MenuItem() { Name = "同城配送", Photo = "sp_mall/7b/m5/0c/ca-1605-4510-b439-4163636ce94b.png", ResDesc = "" },
                        new MenuItem() { Name = "外卖", Photo = "sp_mall/72/ma/08/c4-ebc6-4a58-a160-df5e08d48ae6.png", ResDesc = "" },
                        new MenuItem() { Name = "快餐", Photo = "sp_mall/7d/m5/0a/a8-498c-4d8a-8434-c34955237f9a.png", ResDesc = "" },
                        new MenuItem() { Name = "咖啡", Photo = "sp_mall/74/n5/b7/db-78eb-4d69-b341-f41e45716b1b.png", ResDesc = "" }
                    }
            };
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
            exPageItemList.Add(menu2);
            #endregion

            #region 图文模板-单图1
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                },
                TempHeight = 630,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 300,
                                    DisplayWidth = 750,
                                    DisplayHeight = 400,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/74/m7/0a/e0-f309-44f6-8fe4-e1cbecf3f71e.png",
                                Width = 750,
                                Height = 630,
                                DisplayWidth = 750,
                                DisplayHeight = 400,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row);
            #endregion
            #region 图文模板-单图2
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row2 = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                },
                TempHeight = 678,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 300,
                                    DisplayWidth = 750,
                                    DisplayHeight = 400,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7d/n2/cc/be-d61e-4806-893f-82af7dda2409.png",
                                Width = 750,
                                Height = 678,
                                DisplayWidth = 750,
                                DisplayHeight = 400,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row2);
            #endregion
            #region 图文模板-单图3
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row3 = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                },
                TempHeight = 126,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 300,
                                    DisplayWidth = 750,
                                    DisplayHeight = 400,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/72/m1/0a/0e-c0a0-4a41-91cc-78c79ca8dba9.png",
                                Width = 750,
                                Height = 126,
                                DisplayWidth = 750,
                                DisplayHeight = 400,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row3);
            #endregion

            #region 图文模板-双图模板1
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row21 = new Entity.PageBuild.Row()
            {
                TemplateID = 112,
                TmplClass = "temp14",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "margin-between",Value = "" } ,
                },
                TempHeight = 368,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7a/nc/bc/d3-cac9-475d-bfa0-64aaf76bad47.jpg",
                                Width = 375,
                                Height = 368,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    },
                    //
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7e/m7/03/22-d6d2-4f39-8357-9b76d539a21b.png",
                                Width = 375,
                                Height = 368,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row21);
            #endregion

            #region 图文模板-单图4
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row4 = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                },
                TempHeight = 682,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 300,
                                    DisplayWidth = 750,
                                    DisplayHeight = 400,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7e/m7/0e/27-2650-4377-b509-76bf115106c4.png",
                                Width = 750,
                                Height = 682,
                                DisplayWidth = 750,
                                DisplayHeight = 400,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row4);
            #endregion
            #region 图文模板-单图5
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row5 = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                },
                TempHeight = 104,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 300,
                                    DisplayWidth = 750,
                                    DisplayHeight = 400,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/74/mb/01/09-4a8e-4133-8ffa-ffd33a221b1f.png",
                                Width = 750,
                                Height = 104,
                                DisplayWidth = 750,
                                DisplayHeight = 400,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row5);
            #endregion

            #region 图文模板-双图模板2
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row22 = new Entity.PageBuild.Row()
            {
                TemplateID = 112,
                TmplClass = "temp14",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "margin-between",Value = "" } ,
                },
                TempHeight = 343,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/74/m4/01/d2-5154-4bdd-8e9d-1f060e6c4c02.png",
                                Width = 375,
                                Height = 343,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    },
                    //
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/75/ne/bc/54-8570-464f-8891-2a2aafafa90f.jpg",
                                Width = 375,
                                Height = 343,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row22);
            #endregion
            #region 图文模板-双图模板3
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row23 = new Entity.PageBuild.Row()
            {
                TemplateID = 112,
                TmplClass = "temp14",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "margin-between",Value = "" } ,
                },
                TempHeight = 343,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7d/mc/0c/4c-623d-42ee-b768-4b77e1f7acc6.png",
                                Width = 375,
                                Height = 343,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    },
                    //
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7d/mb/03/e8-8a7e-4c97-ae49-560596ba8f11.png",
                                Width = 375,
                                Height = 343,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row23);
            #endregion
            #region 图文模板-双图模板4
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row24 = new Entity.PageBuild.Row()
            {
                TemplateID = 112,
                TmplClass = "temp14",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "margin-between",Value = "" } ,
                },
                TempHeight = 343,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/72/ma/03/e1-3b7a-45aa-9abb-cbe2902ecad7.png",
                                Width = 375,
                                Height = 343,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    },
                    //
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7c/m7/0d/65-f78f-488a-a285-3404dece28b4.png",
                                Width = 375,
                                Height = 343,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row24);
            #endregion

            #region 图文模板-单图6
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row6 = new Entity.PageBuild.Row()
            {
                TemplateID = 107,
                TmplClass = "temp7",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                },
                TempHeight = 156,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 750,
                                    Height= 0,
                                    SugWidth = 750,
                                    SugHeight = 300,
                                    DisplayWidth = 750,
                                    DisplayHeight = 400,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/71/m1/04/8d-7c62-4374-9760-4c5d83fe8984.png",
                                Width = 750,
                                Height = 156,
                                DisplayWidth = 750,
                                DisplayHeight = 400,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row6);
            #endregion

            #region 图文模板-双图模板5
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row25 = new Entity.PageBuild.Row()
            {
                TemplateID = 112,
                TmplClass = "temp14",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "margin-between",Value = "" } ,
                },
                TempHeight = 344,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/70/m9/00/63-047e-4cf2-b3df-72e39f350f83.png",
                                Width = 375,
                                Height = 344,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    },
                    //
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/7e/m7/00/3d-c67b-4597-8502-321610026c9d.png",
                                Width = 375,
                                Height = 344,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row25);
            #endregion
            #region 图文模板-双图模板6
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Row });
            Mc.Mall.Entity.PageBuild.Row row26 = new Entity.PageBuild.Row()
            {
                TemplateID = 112,
                TmplClass = "temp14",
                Attributes = new List<Entity.PageBuild.Attribute>() {
                    new Entity.PageBuild.Attribute() {Name = "margin-top",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-left",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "padding-right",Value = "0px" } ,
                    new Entity.PageBuild.Attribute() {Name = "margin-between",Value = "" } ,
                },
                TempHeight = 439,
                Blocks = new List<Entity.PageBuild.Block>()
                {
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/71/m2/02/d5-b883-4b95-a9dd-fb197972f205.png",
                                Width = 375,
                                Height = 439,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    },
                    //
                    new Entity.PageBuild.Block()
                    {
                        Variables = new List<Entity.PageBuild.Variable>()
                        {
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Photo,
                                ImgConstraint = new Entity.PageBuild.ImgConstraint()
                                {
                                    WhType = ImgWhType.Width,
                                    Width = 375,
                                    Height= 0,
                                    SugWidth = 375,
                                    SugHeight = 200,
                                    DisplayWidth = 375,
                                    DisplayHeight = 180,
                                    Size = 4,

                                }
                            },
                            new Entity.PageBuild.Variable()
                            {
                                VarType = VariableType.Url,
                            }
                        },
                        BlockType = BlockType.Normal,
                        Contents = new List<Entity.PageBuild.Content>()
                        {
                            new Entity.PageBuild.Content()
                            {
                                Photo = "sp_mall/73/m3/02/9a-7ff3-46a4-b475-70b8967e856e.png",
                                Width = 375,
                                Height = 439,
                                DisplayWidth = 375,
                                DisplayHeight = 180,
                                SysfunctionResID = 0,
                                Url = ""
                            }
                        }
                    }
                },
                PageAsse = PageAsse.Row,
                PlatForm = PlatForm.WeixinMini,
                PageType = PageType.MemberEquity,
                Status = Status.Normal
            };
            exPageItemList.Add(row26);
            #endregion

            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object obj = new
            {
                VPage = vPage,
                ResList = resList
            };

            return obj;
        }

        #endregion
    }
}
