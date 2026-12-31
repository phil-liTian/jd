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

namespace Mc.Mall.MP.Business.PageBuild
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
                    cardBg = true;
                    userCardStyle = 2;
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
            page.UserInfo = new UserInfoPageItem() { UserInfoStyle = userInfoStyle, UserInfoBgPhoto = userInfoBgPhoto, HasCardBg = cardBg, FontColor = fontColor };
            page.UserInfo.ButtonList = GetUserInfoButtons_Def();
            #endregion

            #region 会员卡
            page.UserCard = new UserCardPageItem() { UserCardStyle = userCardStyle };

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

            resList = GetUcResList(mallID);
            #endregion

            //set itemlist
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.UC_UserInfo });
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.UC_UserCard });
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });
            page.PageItemList.Add(new PageItem() { PageAsse = PageAsse.Menu });

            exPageItemList.Add(page.UserInfo);
            exPageItemList.Add(page.UserCard);
            exPageItemList.Add(menu1);
            exPageItemList.Add(menu2);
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
            await pageBuilder.SaveAndPublish(pageData, strPageItemList, resListData, "[]", "[]", "[]", htmlList, "", false);

            //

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
        private static List<SysfunctionRes> GetIndexPageResList(long mallID)
        {
            var resList = new List<SysfunctionRes>();
            resList.Add(new SysfunctionRes() { MallID = mallID, CmsType = CmsType.Sysfunc, OptionType = SysfuncOptionType.Url, OptionLevel1 = MSysfunctionList.Shop, OptionLevel2 = MSysfunctionList.ShopList, ResDesc = "商户>商户列表" });//商户列表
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

    }
}
