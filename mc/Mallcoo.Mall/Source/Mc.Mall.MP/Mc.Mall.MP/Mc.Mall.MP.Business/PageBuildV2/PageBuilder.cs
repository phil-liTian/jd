/*----------------------------------------------------------------
    说明：生成页面builder2.0 by xiongyongchen 2020-08    
----------------------------------------------------------------*/

using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Business.PageBuildV2.ViewModel;
using Mc.Mall.MP.Repository;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class PageBuilder
    {
        private long MallID { get; set; }
        private long UserID { get; set; }
        private string UserName { get; set; }

        private ViewModel.PageJsonSettings settings;

        private string AppId { get; set; }//关联小程序AppId

        private static IndexPageRepo PageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageRepo>();
            }
        }

        /// <summary>
        /// 草稿页面数据
        /// </summary>
        private static IndexPageDraftRepo draftPageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageDraftRepo>();
            }
        }
        /// <summary>
        /// 商场
        /// </summary>
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        public PageBuilder(long mallID, long userID, string userName, ViewModel.PageJsonSettings settings, string appId = "")
        {
            UserID = userID;
            UserName = userName;
            MallID = mallID;
            this.settings = settings;
            this.AppId = appId;
        }

        public async Task<VPageDraft> SaveDraft(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, bool isPublish = false, bool isNew = false, bool isAddMall = false)
        {
            var vPageDraft = await PreparePageDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, isPublish, isAddMall: isAddMall);
            await vPageDraft.Save();
            if (isPublish)
            {
                await vPageDraft.SetActive(vPageDraft.Page.MallID, vPageDraft.Page.ID, vPageDraft.Page.PlatForm, vPageDraft.Page.PageType, null, this.AppId);
            }

            return vPageDraft;
        }
        private List<PageAsse> PageAsseList = new List<PageAsse> {
            PageAsse.Member,
            PageAsse.LongGraph,
            PageAsse.DyLongGraph,
            PageAsse.Integral,
            PageAsse.Discount,
            PageAsse.Activity,
            PageAsse.GoodsFlow
        };
        public async Task<Dictionary<PlatForm, long>> CopyAndSaveDraft(long mallID, long pageDraftID, string settingName, List<PlatForm> platForms)
        {
            //getdraft
            var aVPageDraft = await PreparePageDraft(mallID, pageDraftID);
            var vPageDraft = aVPageDraft as VPageDraft;
            var copyIdDict = new Dictionary<PlatForm, long>();
            foreach (var platForm in platForms)
            {
                //copy
                Copy(vPageDraft, settingName, platForm);

                //savedraft
                await vPageDraft.Save(true);

                copyIdDict.Add(platForm, vPageDraft.Page.ID);
            }
            return copyIdDict;
        }

        public async Task<VPageDraft> CopyAndSaveDraftExt(long mallID, long pageDraftID, string settingName, PlatForm platForm)
        {
            //getdraft
            var aVPageDraft = await PreparePageDraft(mallID, pageDraftID);
            var vPageDraft = aVPageDraft as VPageDraft;
            if (vPageDraft.Page.PlatForm == PlatForm.WeixinMini && vPageDraft.Page.PageType == PageType.IndexPage)
            {
                ///删除小程序新增的组件
                var delExItemList = new List<IPageItem>();
                foreach (var item in aVPageDraft.ExItemList)
                {
                    if (PageAsseList.Contains(item.PageAsse))
                    {
                        delExItemList.Add(item);
                    }
                }
                if (delExItemList.Count > 0)
                {
                    aVPageDraft.ExItemList.RemoveAll(o => delExItemList.Contains(o));
                }
            }
            //copy
            Copy(vPageDraft, settingName, platForm);

            //savedraft
            await vPageDraft.Save(true);

            return vPageDraft;
        }

        /// <summary>
        /// 复制草稿。重新分配id、settingName、platForm
        /// </summary>
        private void Copy(VPageDraft vPage, string settingName, PlatForm platForm)
        {
            var page = vPage.Page;
            page.ID = 0;
            page.PlatForm = platForm;
            page.PageItemList = new List<PageItem>();
            page.PageSettingName = settingName;
            page.PublishState = 0;
            page.IsActive = false;
            page.AppId = this.AppId;
            if (page.BottomMenu != null)
            {
                page.BottomMenu.ID = 0;
                page.BottomMenu.PageAsseID = 0;
            }

            var exItemList = vPage.ExItemList;
            if (exItemList == null)
            {
                return;
            }
            foreach (var exItem in exItemList)
            {
                if (exItem.PageAsse == PageAsse.Custom)
                {
                    continue;
                }

                exItem.PageAsseID = 0;

                var item = exItem as BasePageItem;
                if (item != null)
                {
                    item.ID = 0;
                    item.PlatForm = platForm;
                }
            }

        }

        public async Task<VPage> SaveAndPublish(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, List<string> htmlList, string remark, bool bLog = true, bool isAddMall = false)
        {
            //draft PreparePage();
            //draft VPage.Save();
            //PreparePage();
            //VPage.Save();
            //save html
            //set cache

            bool isPublish = true;
            var vPageDraft = await SaveDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, isPublish, isAddMall: isAddMall);

            var vPage = await PreparePage(vPageDraft);
            await vPage.Save();

            //log
            if (bLog)
            {
                await vPage.AddPageLog(vPage.Page, remark);
            }

            var publishBuilder = new PublishBuilder();
            await publishBuilder.Publish(vPage, htmlList, settings, UserID, UserName, this.AppId);

            #region 保存草稿PageJson记录

            try
            {
                #region 保存草稿的PageJson数据
                var publishBuilder1 = new PublishBuilder();
                await publishBuilder1.SaveDraftPlusPageJsonV2(vPage: vPageDraft, settings: settings, userID: UserID, userName: UserName, appId: this.AppId);
                #endregion
            }
            catch
            {

            }

            #endregion


            return vPage;
        }

        public async Task Publish(long mallID, long pageDraftID, List<string> htmlList, string remark, PlatForm? syncPlatForm = null, string syncName = null, bool bLog = true)
        {
            //PreparePage();
            //SetActive
            //VPage.Save();
            //save html
            //set cache

            //var vPageDraft = new VPageDraft(null, null, MallID, UserID, UserName);
            //get pagedraft and setactive
            var aVPageDraft = await PreparePageDraft(mallID, pageDraftID);
            var vPageDraft = aVPageDraft as VPageDraft;
            if (syncPlatForm.HasValue)
            {
                vPageDraft.Page.PlatForm = syncPlatForm.Value;
            }
            var platForm = vPageDraft.Page.PlatForm;
            var platType = vPageDraft.Page.PageType;
            await vPageDraft.SetActive(mallID, pageDraftID, platForm, platType, syncName, this.AppId);// set draft active state

            //save pub
            var vPage = await PreparePage(vPageDraft);
            await vPage.Save();

            //log
            if (bLog)
            {
                await vPage.AddPageLog(vPage.Page, remark);
            }

            var publishBuilder = new PublishBuilder();
            await publishBuilder.Publish(vPage, htmlList, settings, UserID, UserName, this.AppId);
        }

        public async Task Publish(long mallID, VPageDraft vPageDraft, List<string> htmlList, string remark, PlatForm? syncPlatForm = null, string syncName = null, bool bLog = true)
        {
            if (syncPlatForm.HasValue)
            {
                vPageDraft.Page.PlatForm = syncPlatForm.Value;
            }
            var platForm = vPageDraft.Page.PlatForm;
            var platType = vPageDraft.Page.PageType;
            await vPageDraft.SetActive(mallID, vPageDraft.Page.ID, platForm, platType, syncName, this.AppId);// set draft active state

            //save pub
            var vPage = await PreparePage(vPageDraft);

            await vPage.Save();

            //log
            if (bLog)
            {
                await vPage.AddPageLog(vPage.Page, remark);
            }

            var publishBuilder = new PublishBuilder();
            await publishBuilder.Publish(vPage, htmlList, settings, UserID, UserName, this.AppId);
        }

        #region PreparePage
        private void SetPageAsseID(List<IPageItem> exPageItemList)
        {
            if (exPageItemList == null)
            {
                return;
            }
            var index = 0;
            foreach (var pageItem in exPageItemList)
            {
                index++;
                if (pageItem is BasePageItem == false)
                {
                    continue;
                }
                var item = pageItem as BasePageItem;
                if (item != null)
                {
                    //if (item.PageAsse == PageAsse.Shop_Goods || item.PageAsse== PageAsse.Tuan_Seckill)
                    //{
                    //    item.PageAsseID = index;
                    //}
                    //else
                    //{
                        item.PageAsseID = item.ID;
                    //}
                }
            }

        }
        private void FixPage(IndexPage page, List<IPageItem> exPageItemList, bool isNew = false)
        {
            if (page != null && page.BottomMenu != null && page.BottomMenu.PageAsse == 0)
            {
                page.BottomMenu.PageAsse = PageAsse.BottomMenu;
            }
            if (page != null && page.PageType == PageType.UCPage && page.UserInfo != null && (page.UserInfo.ButtonList == null || page.UserInfo.ButtonList.Count == 0))
            {
                page.UserInfo.ButtonList = new List<UserInfoButton>()
                {
                    new UserInfoButton() { ButtonType = UserInfoButtonType.FavorShop, Display = true },
                    new UserInfoButton() { ButtonType = UserInfoButtonType.Message, Display = true },
                    new UserInfoButton() { ButtonType = UserInfoButtonType.CheckIn, Display = true }
                };
            }
            if (!isNew)
            {
                foreach (var pageItem in exPageItemList)
                {
                    var basePageItem = pageItem as BasePageItem;
                    basePageItem.PlatForm = page.PlatForm;
                    basePageItem.PageType = page.PageType;
                }
            }
        }
        private void ValidData(IndexPage page)
        {
            if (page == null)
            {
                throw new Exception("提交数据有误！(page null)");
            }
            if (page.MallID <= 0)
            {
                throw new Exception("提交数据有误！(mallID)");
            }
            //if (page.PlatForm == 0)
            //{
            //    throw new Exception("提交数据有误！(platform)");
            //}
            //if (page.PageType == 0)
            //{
            //    throw new Exception("提交数据有误！(pageType)");
            //}
        }
        private async Task<VPageDraft> PreparePageDraft(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, bool isPublish, bool isNew = false, bool isAddMall = false,long page_id=0,long buoy_sysid=0)
        {
            var pageDraft = JsonConvert.DeserializeObject<IndexPageDraft>(pageData);

            if (pageDraft.Buoy != null && pageDraft.Buoy.BuoyMenuItem != null && pageDraft.Buoy.BuoyMenuItem.SysfunctionResID < 1)
            {
                pageDraft.Buoy.BuoyMenuItem.SysfunctionResID = buoy_sysid;
            }

            pageDraft.Verson = 2;
            if (pageDraft.ID < 1)
            {
                // 如果是新建商场时 则不用更改页面类型数据
                if (!isAddMall)
                {
                    pageDraft.PageType = PageType.None;
                }
                pageDraft.IsActive = false;
            }
            if (pageDraft.ID < 1)
            {
                pageDraft.ID = page_id;
            }
            pageDraft.PublishState = isPublish ? 1 : 0;
            pageDraft.DraftID = pageDraft.ID;
            var exPageItemList = await DeserializePageItemList(strPageItemList, buoy_sysid: buoy_sysid);


            ValidData(pageDraft);

            SetPageAsseID(exPageItemList);
            FixPage(pageDraft, exPageItemList, isNew);


            var vPage = new VPageDraft(pageDraft, exPageItemList, MallID, UserID, UserName);
            vPage.InitRes(resListData, rowResListData, bottomResListData, userInfoResListData);

            return vPage;
        }
        public async Task<VPage> PreparePageDraft(long mallID, long pageID)
        {
            var vp = new VPageDraft(null, null, mallID, UserID, UserName);
            var vPage = await vp.GetVPage(mallID, pageID);
            return vPage;
        }
        private async Task<VPage> PreparePage(VPageDraft vPageDraft)
        {
            var delPageItemList = new List<IPageItem>();
            var page = await ReUsePageItemID(vPageDraft, delPageItemList, this.AppId);
            var vPage = new VPage(page, vPageDraft.ExItemList, MallID, UserID, UserName);

            return vPage;
        }
        public async Task<VPage> PreparePage(long mallID, PlatForm platForm, PageType pageType)
        {
            var vp = new VPage(null, null, mallID, UserID, UserName);
            var vPage = await vp.GetVPage(mallID, platForm, pageType);
            return vPage;
        }

        /// <summary>
        /// 复用原有线上ID
        /// </summary>
        private async Task<IndexPage> ReUsePageItemID(VPageDraft vPageDraft, List<IPageItem> delPageItemList, string appId = "")
        {
            var exItemList = vPageDraft.ExItemList;
            var newPubPage = JsonConvert.DeserializeObject<IndexPage>(JsonConvert.SerializeObject(vPageDraft.Page));
            newPubPage.ID = 0;
            newPubPage.PageItemList.ForEach(t => t.PageAsseID = 0);
            exItemList.ForEach(t =>
            {
                if (t.PageAsse != PageAsse.Custom)
                {
                    t.PageAsseID = 0;
                }
            });

            var pubModel = await PageRepo.GetAsync(newPubPage.MallID, newPubPage.PlatForm, newPubPage.PageType, appId);
            if (pubModel != null)
            {
                newPubPage.ID = pubModel.ID;
                if (pubModel.PageItemList == null)
                {
                    return newPubPage;
                }

                //取得线上已有组件id
                var pubList = new List<IPageItem>();
                pubList.AddRange(pubModel.PageItemList);
                foreach (var newOne in exItemList)
                {
                    if (pubList.Count == 0)
                    {
                        break;
                    }
                    if (newOne.PageAsse == PageAsse.Custom)
                    {
                        continue;
                    }
                    var pubOne = pubList.FirstOrDefault(t => t.PageAsse == newOne.PageAsse);
                    if (pubOne == null)
                    {
                        continue;
                    }
                    if (pubOne.PageAsseID > 0)
                    {
                        newOne.PageAsseID = pubOne.PageAsseID;
                    }
                    pubList.Remove(pubOne);
                }
                delPageItemList.AddRange(pubList);
            }

            newPubPage.PageItemList = exItemList.Select(t => new PageItem() { PageAsse = t.PageAsse, PageAsseID = t.PageAsseID }).ToList();
            exItemList.ForEach(t =>
            {
                if (t is BasePageItem)
                {
                    var item = t as BasePageItem;
                    if (item != null)
                    {
                        item.ID = item.PageAsseID;
                    }
                }
            });
            return newPubPage;
        }

        #region 如果选择的是样式4 则查询商场相关信息
        /// <summary>
        /// 如果选择的是样式4 则查询商场相关信息
        /// </summary>
        /// <param name="mallIdList">商场列表</param>
        /// <returns></returns>
        private async Task<string> GetMallByIDList(List<long> mallIdList)
        {
            var result = new List<NaviStyle4Model>();
            var mallList = await mallRepo.GetListByMallIDList(mallIdList: mallIdList);
            if (mallList != null && mallList.Count > 0)
            {
                NaviStyle4Model cityMall;
                var mallGroupList = mallList.GroupBy(x => x.City).ToList();
                #region 拼接数据展示返回值
                foreach (IGrouping<string, Entity.Mall> item in mallGroupList)
                {
                    cityMall = new NaviStyle4Model();
                    cityMall.City = item.Key;
                    List<NaviStyle4MallModel> mallModelList = new List<NaviStyle4MallModel>();
                    var mallInCityGroupList = item.OrderBy(x => x.ID).ToList();
                    NaviStyle4MallModel mallModel;
                    foreach (var mallItem in mallInCityGroupList)
                    {
                        mallModel = new NaviStyle4MallModel();
                        mallModel.MallId = (int)mallItem.ID;
                        mallModel.MallName = mallItem.Name;
                        mallModel.Location = new NaviStyle4LocModel();
                        if (mallItem.Location != null)
                        {
                            mallModel.Location.Latitude = mallItem.Location.latitude;
                            mallModel.Location.Longitude = mallItem.Location.longitude;
                        }
                        mallModel.MallAddress = $"{mallItem.City}{mallItem.District}{mallItem.Address}";
                        mallModelList.Add(mallModel);
                    }
                    cityMall.Mall = mallModelList;
                    result.Add(cityMall);
                }
                #endregion
            }
            return result.ToJson();
        }

        #endregion

        #region 如果选择的是样式3  去掉了经纬度配置
        //为兼容老版本，则需要先查询配置了哪些商场，然后通过商场ID查询商场的经纬度信息，再配置替换到相同的位置
        private async Task<string> GetMallByIDListV2(string style3Content)
        {
            var result = new List<NaviStyle4Model>();

            try
            {
                var mallIdList = new List<long>();
                var sideBarContentEn = JsonConvert.DeserializeObject<List<NaviStyle4Model>>(style3Content);
                foreach(var item in sideBarContentEn)
                {
                    mallIdList.AddRange(item.Mall.Select(o =>Convert.ToInt64(o.MallId)).ToList());
                }
                var mallList = await mallRepo.GetListByMallIDList(mallIdList: mallIdList);
                foreach (var item in sideBarContentEn)
                {
                    var style3Style = new NaviStyle4Model();
                    style3Style.City = item.City;
                    style3Style.Mall = new List<NaviStyle4MallModel>();
                    foreach(var childItem in item.Mall)
                    {
                       var findMallEn= mallList.Find(x => x.ID == childItem.MallId);
                        if(findMallEn!=null)
                        {
                            style3Style.Mall.Add(new NaviStyle4MallModel() { 
                                MallId=childItem.MallId,
                                MallName=childItem.MallName,
                                Location= new NaviStyle4LocModel()
                                {
                                    Latitude= findMallEn.Location == null ? 0: findMallEn.Location.latitude,
                                    Longitude= findMallEn.Location == null ? 0 : findMallEn.Location.longitude
                                },
                                MallAddress = $"{findMallEn.City}{findMallEn.District}{findMallEn.Address}"
                        });
                        }
                        else
                        {
                            style3Style.Mall.Add(childItem);
                        }
                    }
                    result.Add(style3Style);
                }
            }
            catch
            {
                result=new List<NaviStyle4Model>();
            }
            return result.ToJson();
        }
        #endregion

        private async Task<List<IPageItem>> DeserializePageItemList(string strPageItemList,long buoy_sysid = 0)
        {
            var pageItemList = new List<IPageItem>();
            try
            {
                var jArray = JArray.Parse(strPageItemList);
                foreach (var jToken in jArray)
                {
                    IPageItem pageItem = null;

                    var pageAsse = (PageAsse)System.Enum.Parse(typeof(PageAsse), jToken["PageAsse"].ToString());
                    switch (pageAsse)
                    {
                        case PageAsse.Navigator:
                            //pageItem = JsonConvert.DeserializeObject<IndexNavigatorDraft>(jToken.ToString());
                            IndexNavigatorDraft indexNavigatorDraft = JsonConvert.DeserializeObject<IndexNavigatorDraft>(jToken.ToString());
                            if (indexNavigatorDraft.HasSideBar && indexNavigatorDraft.SideBar == PageSideBar.Style4)
                            {
                                indexNavigatorDraft.SideBarStyle4Content = await GetMallByIDList(indexNavigatorDraft.MallIDList);
                                indexNavigatorDraft.SideBarContent = "";
                            }
                            else if (indexNavigatorDraft.HasSideBar && indexNavigatorDraft.SideBar == PageSideBar.Style3)
                            {
                                // 先通过SideBarContent 转为需要的格式 取出商场ID
                                indexNavigatorDraft.SideBarStyle4Content = "";
                                indexNavigatorDraft.MallIDList = new List<long>();
                                indexNavigatorDraft.SideBarContent = await GetMallByIDListV2(indexNavigatorDraft.SideBarContent);
                            }
                            pageItem = indexNavigatorDraft;
                            break;

                        case PageAsse.FocusPhotos:
                            pageItem = JsonConvert.DeserializeObject<FocusPhotosDraft>(jToken.ToString());
                            break;

                        case PageAsse.Menu:
                            pageItem = JsonConvert.DeserializeObject<IndexMenuDraft>(jToken.ToString());
                            break;

                        case PageAsse.Row:
                        case PageAsse.LongGraph:
                            pageItem = JsonConvert.DeserializeObject<RowDraft>(jToken.ToString());
                            if (pageAsse == PageAsse.Row)
                            {
                                var rowPageItem = JsonConvert.DeserializeObject<RowDraft>(jToken.ToString());
                                if (rowPageItem.TemplateID == 122)
                                {
                                    rowPageItem.Attributes.ForEach(item =>
                                   {
                                       if (item.Name.ToLower().Equals("padding-left"))
                                       {
                                           item.Value = "0px";
                                       }
                                       else if (item.Name.ToLower().Equals("padding-right"))
                                       {
                                           item.Value = "0px";
                                       }
                                   });
                                }
                                pageItem = rowPageItem;
                            }
                            break;

                        case PageAsse.Article:
                            pageItem = JsonConvert.DeserializeObject<ArticlePageItemDraft>(jToken.ToString());
                            break;

                        case PageAsse.Activity:
                        case PageAsse.Discount:
                        case PageAsse.Integral:
                        case PageAsse.Member:
                        case PageAsse.DyLongGraph:
                        case PageAsse.GoodsFlow:
                            var pageItem1 = JsonConvert.DeserializeObject<FlowPageItemDraft>(jToken.ToString());
                            if (pageAsse == PageAsse.GoodsFlow && pageItem1.ProductDisplayStyle == 0)
                            {
                                pageItem1.ProductDisplayStyle = 2;
                            }
                            if (pageAsse == PageAsse.GoodsFlow && pageItem1.ProductShowType == 0)
                            {
                                pageItem1.ProductShowType = 2;
                            }
                            if (pageAsse == PageAsse.GoodsFlow && pageItem1.ProductDataSource == 0)
                            {
                                pageItem1.ProductDataSource = 2;
                            }
                            pageItem = pageItem1;
                            break;

                        case PageAsse.Custom:
                            pageItem = JsonConvert.DeserializeObject<CustomPageItem>(jToken.ToString());
                            break;

                        case PageAsse.UC_UserInfo:
                            pageItem = JsonConvert.DeserializeObject<UserInfoPageItem>(jToken.ToString());
                            break;

                        case PageAsse.UC_UserCard:
                            pageItem = JsonConvert.DeserializeObject<UserCardPageItem>(jToken.ToString());
                            break;

                        case PageAsse.UC_UserCardPlus:
                            pageItem = JsonConvert.DeserializeObject<UserCardPlusPageItem>(jToken.ToString());
                            break;

                        case PageAsse.UC_ECommerce:
                            pageItem = JsonConvert.DeserializeObject<ECommercePageItem>(jToken.ToString());
                            break;

                        case PageAsse.Tuan_Seckill:
                            pageItem = JsonConvert.DeserializeObject<TuanSeckillPageItem>(jToken.ToString());
                            break;

                        case PageAsse.Seckill:
                            pageItem = JsonConvert.DeserializeObject<SeckillPageItem>(jToken.ToString());
                            break;

                        case PageAsse.General_Seckill:
                            pageItem = JsonConvert.DeserializeObject<GeneralSeckillPageItem>(jToken.ToString());
                            break;

                        case PageAsse.Buoy:
                            var buoyEn= JsonConvert.DeserializeObject<BuoyPageItem>(jToken.ToString());
                            /* if(buoy_sysid > 0)
                             {
                                 buoyEn.BuoyMenuItem.SysfunctionResID = buoy_sysid;
                             }*/
                            buoyEn.BuoyMenuItem.SysfunctionResID = buoy_sysid;
                            if (buoy_sysid < 1)
                            {
                                buoyEn.BuoyMenuItem.Url = null;
                            }
                                pageItem = buoyEn;
                            break;
                        case PageAsse.Shop_Goods:
                            pageItem = JsonConvert.DeserializeObject<ShopGoodsPageItem>(jToken.ToString());
                            break;
                        case PageAsse.AlipayMember:
                            pageItem = JsonConvert.DeserializeObject<AlipayMemberPageItem>(jToken.ToString());
                            break;
                        case PageAsse.Merchant_List:
                            pageItem = JsonConvert.DeserializeObject<MerchantPageItem>(jToken.ToString());
                            break;
                        case PageAsse.VipMember:
                            pageItem = JsonConvert.DeserializeObject<VipMemberPageItem>(jToken.ToString());
                            break;
                        case PageAsse.VipMemberBottomMenu:
                            pageItem = JsonConvert.DeserializeObject<VipMemberBottomMenuPageItem>(jToken.ToString());
                            break;
                        case PageAsse.VipMemberInterests:
                            pageItem = JsonConvert.DeserializeObject<VipInterestsPageItem>(jToken.ToString());
                            break;
                        case PageAsse.WechatAd:
                            pageItem = JsonConvert.DeserializeObject<WeChatAdPageItem>(jToken.ToString());
                            break;
                        case PageAsse.Medal:
                            pageItem = JsonConvert.DeserializeObject<MedalPageItem>(jToken.ToString());
                            break;

                        case PageAsse.Empty:
                            pageItem = JsonConvert.DeserializeObject<EmptyPageItem>(jToken.ToString());
                            break;

                        default:
                            continue;
                    }

                    pageItemList.Add(pageItem);
                }
            }
            catch (Exception ex)
            {
                return new List<IPageItem>();
            }

            return pageItemList;
        }

        #region 获取瀑布流商品展示数量
        /// <summary>
        /// 获取瀑布流商品展示数量
        /// </summary>
        /// <param name="strPageItemList"></param>
        /// <returns></returns>
        public Tuple<int, bool> DeclareShopWaterfallFlowCount(string strPageItemList)
        {
            var count = 0;
            // 是否有未填写的精选商品信息
            var isChoiseGoods = true;
            try
            {
                var jArray = JArray.Parse(strPageItemList);
                foreach (var jToken in jArray)
                {
                    var pageAsse = (PageAsse)System.Enum.Parse(typeof(PageAsse), jToken["PageAsse"].ToString());
                    switch (pageAsse)
                    {
                        case PageAsse.DyLongGraph:
                            count++;
                            break;
                        case PageAsse.GoodsFlow:
                            var pageItem1 = JsonConvert.DeserializeObject<FlowPageItemDraft>(jToken.ToString());
                            if (pageAsse == PageAsse.GoodsFlow && pageItem1.ProductDisplayStyle == 0)
                            {
                                pageItem1.ProductDisplayStyle = 2;
                            }
                            if (pageAsse == PageAsse.GoodsFlow && pageItem1.ProductDataSource == 0)
                            {
                                pageItem1.ProductDataSource = 2;
                            }
                            if (pageAsse == PageAsse.GoodsFlow && pageItem1.ProductShowType == 0)
                            {
                                pageItem1.ProductShowType = 2;
                            }
                            if(pageItem1.ProductShowType!=3)
                            {
                                count++;
                            }
                            else
                            {
                                if(string.IsNullOrEmpty(pageItem1.ShoppingChoiseClassify))
                                {
                                    isChoiseGoods = false;
                                }
                            }

                            break;

                        default:
                            continue;
                    }

                }
            }
            catch (Exception ex)
            {
                return new Tuple<int, bool>(count, isChoiseGoods);
            }

            return new Tuple<int, bool>(count, isChoiseGoods);
        }
        #endregion

        #endregion

        #region v2首页方法

        #region 复制，新版的复制后Version等于2
        public async Task<Dictionary<PlatForm, long>> NewVersionCopyAndSaveDraft(long mallID, long pageDraftID, string settingName, List<PlatForm> platForms, List<string> guidList = null)
        {
            //getdraft
            var aVPageDraft = await CopyPreparePageDraftV2(mallID, pageDraftID, guidList: guidList);

            var vPageDraft = aVPageDraft as VPageDraft;
            var copyIdDict = new Dictionary<PlatForm, long>();
            foreach (var platForm in platForms)
            {
                //copy
                Copy(vPageDraft, settingName, platForm);

                //savedraft
                await vPageDraft.Save(true);

                #region 保存草稿的PageJson数据
                var publishBuilder = new PublishBuilder();
                await publishBuilder.SaveDraftPlusPageJsonV2(vPage: vPageDraft, settings: settings, userID: UserID, userName: UserName, appId: this.AppId);
                #endregion

                copyIdDict.Add(platForm, vPageDraft.Page.ID);
            }
            return copyIdDict;
        }

        /// <summary>
        /// 复制数据时，应用到数据去掉
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageID"></param>
        /// <param name="pageGuid"></param>
        /// <returns></returns>
        public async Task<VPage> CopyPreparePageDraftV2(long mallID, long pageID, string pageGuid = "", List<string> guidList = null)
        {
            var vp = new VPageDraft(null, null, mallID, UserID, UserName);
            var vPage = await vp.CopyNewVPage(mallID, pageID, pageGuid, guidList: guidList);
            return vPage;
        }


        #endregion

        #region 
        public async Task<VPage> PreparePageDraftV2(long mallID, long pageID, string pageGuid = "",bool isPublish=false)
        {
            var vp = new VPageDraft(null, null, mallID, UserID, UserName);
            var vPage = await vp.GetNewVPage(mallID, pageID, pageGuid,isPublish:isPublish);
            return vPage;
        }
        #endregion

        #region 发布
        public async Task PublishV2(long mallID, long pageDraftID, List<string> htmlList, string remark, PageType syncPageType, PlatForm syncPlatForm, string syncName = null, bool bLog = true, string pageGuid = "",bool isPublish=false)
        {
            var aVPageDraft = await PreparePageDraftV2(mallID, pageDraftID, pageGuid,isPublish:isPublish);
            var vPageDraft = aVPageDraft as VPageDraft;

            var platForm = syncPlatForm;// vPageDraft.Page.PlatForm;
            var platType = syncPageType;// vPageDraft.Page.PageType;
            await vPageDraft.SetActiveV2(mallID, pageDraftID, platForm, platType, syncName, this.AppId);// set draft active state

            //save pub
            var vPage = await PreparePage(vPageDraft);
            await vPage.Save();

            //log
            if (bLog)
            {
                await vPage.AddPageLog(vPage.Page, remark);
            }

            var publishBuilder = new PublishBuilder();
            await publishBuilder.Publish(vPage, htmlList, settings, UserID, UserName, this.AppId);
            #region 删除已有Cache配置
            var key = Cache.IndexPageJsonCache.Instance.GetMallJsonKey(mallId: mallID, platForm: platForm, pageType: platType, appId: this.AppId);
            Cache.IndexPageCache.Instance.DelCache(key: key);

            var globalKey = Cache.IndexPageJsonCache.Instance.GetGlobalJsonKey(mallId: mallID, platForm: platForm, pageType: platType, appId: this.AppId);
            Cache.IndexPageCache.Instance.DelCache(key: globalKey);
            string pageIdkey = $"indexglobaljson:{mallID}_{pageDraftID}";
            Cache.IndexPageCache.Instance.DelCache(key: pageIdkey);
            #endregion
        }
        #endregion

        #region 保存草稿
        /// <summary>
        /// 保存草稿
        /// </summary>
        /// <param name="pageData"></param>
        /// <param name="strPageItemList"></param>
        /// <param name="resListData"></param>
        /// <param name="rowResListData"></param>
        /// <param name="bottomResListData"></param>
        /// <param name="userInfoResListData"></param>
        /// <param name="isPublish"></param>
        /// <param name="isNew"></param>
        /// <returns></returns>
        public async Task<VPageDraft> SaveDraftV2(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, List<string> htmlList, bool isPublish = false, bool isNew = false,long page_id=0,long buoy_sysid = 0)
        {
            var vPageDraft = await PreparePageDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, isPublish, page_id: page_id, buoy_sysid: buoy_sysid);
            
            await vPageDraft.Save();

            try
            {
                #region 保存草稿的PageJson数据
                var publishBuilder = new PublishBuilder();
                await publishBuilder.SaveDraftPlusPageJsonV2(vPage: vPageDraft, settings: settings, userID: UserID, userName: UserName, appId: this.AppId);
                #endregion

                #region 删除草稿的PageJson
                string key = $"getMallNavigator{vPageDraft.Page.MallID}_{vPageDraft.Page.ID}";
                Cache.IndexPageCache.Instance.DelCache(key: key);
                string globalKey = $"indexglobaljson:{vPageDraft.Page.MallID}_{vPageDraft.Page.ID}";
                Cache.IndexPageCache.Instance.DelCache(key: globalKey);
                #endregion

            }
            catch
            {

            }

            if (isPublish)
            {
                await vPageDraft.SetActive(vPageDraft.Page.MallID, vPageDraft.Page.ID, vPageDraft.Page.PlatForm, vPageDraft.Page.PageType, null, this.AppId);
            }


            return vPageDraft;
        }
        #endregion

        #region 转换Json数据
        private async Task<VPage> PreparePageV2(VPageDraft vPageDraft)
        {
            var delPageItemList = new List<IPageItem>();
            var page = await ReUsePageItemID(vPageDraft, delPageItemList, this.AppId);
            var vPage = new VPage(page, vPageDraft.ExItemList, MallID, UserID, UserName);

            return vPage;
        }

        #endregion

        #region 保存并发布
        public async Task<VPage> SaveAndPublishV2(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, List<string> htmlList, string remark, bool bLog = true)
        {
            bool isPublish = true;
            var vPageDraft = await SaveDraftV2(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, htmlList, isPublish);

            var vPage = await PreparePage(vPageDraft);
            await vPage.Save();

            //log
            if (bLog)
            {
                await vPage.AddPageLog(vPage.Page, remark);
            }

            var publishBuilder = new PublishBuilder();
            await publishBuilder.Publish(vPage, htmlList, settings, UserID, UserName, this.AppId);

            return vPage;
        }
        #endregion

        #endregion

    }

}
