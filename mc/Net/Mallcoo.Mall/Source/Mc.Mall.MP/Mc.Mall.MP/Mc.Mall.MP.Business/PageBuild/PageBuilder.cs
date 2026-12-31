/*----------------------------------------------------------------
    说明：生成页面builder2.0 by liangjuntang 2017.11    
----------------------------------------------------------------*/

using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Business.PageBuild.ViewModel;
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

namespace Mc.Mall.MP.Business.PageBuild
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
        /// 商场
        /// </summary>
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        public PageBuilder(long mallID, long userID, string userName, ViewModel.PageJsonSettings settings,string appId="")
        {
            UserID = userID;
            UserName = userName;
            MallID = mallID;
            this.settings = settings;
            this.AppId = appId;
        }

        public async Task<VPageDraft> SaveDraft(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, bool isPublish = false)
        {
            var vPageDraft =await PreparePageDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, isPublish);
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
                    aVPageDraft.ExItemList.RemoveAll(o=> delExItemList.Contains(o));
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

        public async Task<VPage> SaveAndPublish(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, List<string> htmlList, string remark, bool bLog = true)
        {
            //draft PreparePage();
            //draft VPage.Save();
            //PreparePage();
            //VPage.Save();
            //save html
            //set cache

            bool isPublish = true;
            var vPageDraft = await SaveDraft(pageData, strPageItemList, resListData, rowResListData, bottomResListData, userInfoResListData, isPublish);

            var vPage = await PreparePage(vPageDraft);
            await vPage.Save();

            //log
            if (bLog)
            {
                await vPage.AddPageLog(vPage.Page, remark);
            }

            var publishBuilder = new PublishBuilder();
            await publishBuilder.Publish(vPage, htmlList, settings, UserID, UserName,this.AppId);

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
            await vPageDraft.SetActive(mallID, vPageDraft.Page.ID, platForm, platType, syncName,this.AppId);// set draft active state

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
            foreach (var pageItem in exPageItemList)
            {
                if (pageItem is BasePageItem == false)
                {
                    continue;
                }
                var item = pageItem as BasePageItem;
                if (item != null)
                {
                    item.PageAsseID = item.ID;
                }
            }

        }
        private void FixPage(IndexPage page, List<IPageItem> exPageItemList)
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

            foreach (var pageItem in exPageItemList)
            {
                var basePageItem = pageItem as BasePageItem;
                basePageItem.PlatForm = page.PlatForm;
                basePageItem.PageType = page.PageType;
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
            if (page.PlatForm == 0)
            {
                throw new Exception("提交数据有误！(platform)");
            }
            if (page.PageType == 0)
            {
                throw new Exception("提交数据有误！(pageType)");
            }
        }
        private async Task<VPageDraft> PreparePageDraft(string pageData, string strPageItemList, string resListData, string rowResListData, string bottomResListData, string userInfoResListData, bool isPublish)
        {
            var pageDraft = JsonConvert.DeserializeObject<IndexPageDraft>(pageData);
            pageDraft.PublishState = isPublish ? 1 : 0;
            var exPageItemList =await DeserializePageItemList(strPageItemList);
            ValidData(pageDraft);

            SetPageAsseID(exPageItemList);
            FixPage(pageDraft, exPageItemList);


            var vPage = new VPageDraft(pageDraft, exPageItemList, MallID, UserID, UserName);
            vPage.InitRes(resListData, rowResListData, bottomResListData, userInfoResListData);

            return vPage;
        }
        public async Task<VPage> PreparePageDraft(long mallID, long pageID, bool isCopyDraft = false)
        {
            var vp = new VPageDraft(null, null, mallID, UserID, UserName);
            var vPage = await vp.GetVPage(mallID, pageID);
            return vPage;
        }
        private async Task<VPage> PreparePage(VPageDraft vPageDraft)
        {
            var delPageItemList = new List<IPageItem>();
            var page = await ReUsePageItemID(vPageDraft, delPageItemList,this.AppId);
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
        private async Task<IndexPage> ReUsePageItemID(VPageDraft vPageDraft, List<IPageItem> delPageItemList,string appId="")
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

            var pubModel = await PageRepo.GetAsync(newPubPage.MallID, newPubPage.PlatForm, newPubPage.PageType,appId);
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
            if(mallList!=null && mallList.Count>0)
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
                        if(mallItem.Location!=null)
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

        private async Task<List<IPageItem>> DeserializePageItemList(string strPageItemList)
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
                            IndexNavigatorDraft indexNavigatorDraft= JsonConvert.DeserializeObject<IndexNavigatorDraft>(jToken.ToString());
                            if(indexNavigatorDraft.HasSideBar && indexNavigatorDraft.SideBar== PageSideBar.Style4)
                            {
                                indexNavigatorDraft.SideBarStyle4Content = await GetMallByIDList(indexNavigatorDraft.MallIDList);
                                indexNavigatorDraft.SideBarContent = "";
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
                            if(pageAsse== PageAsse.GoodsFlow && pageItem1.ProductDisplayStyle==0)
                            {
                                pageItem1.ProductDisplayStyle = 2;
                            }
                            if(pageAsse== PageAsse.GoodsFlow && pageItem1.ProductDataSource == 0)
                            {
                                pageItem1.ProductDataSource = 2;
                            }
                            if(pageAsse== PageAsse.GoodsFlow && pageItem1.ProductShowType==0)
                            {
                                pageItem1.ProductShowType = 2;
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

                        case PageAsse.Empty:
                            pageItem = JsonConvert.DeserializeObject<EmptyPageItem>(jToken.ToString());
                            break;

                        default:
                            continue;
                    }

                    pageItemList.Add(pageItem);
                }
            }
            catch(Exception ex)
            {
                return new List<IPageItem>();
            }

            return pageItemList;
        }
        #endregion
    }

}
