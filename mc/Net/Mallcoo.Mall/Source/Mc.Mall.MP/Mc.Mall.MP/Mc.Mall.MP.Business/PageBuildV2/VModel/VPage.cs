using Mc.Mall.Cache;
using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Business.PageBuildV2.ViewModel;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.PageBuild;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VPage
    {
        public IndexPage Page { get; set; }
        public List<IPageItem> ExItemList { get; set; }

        private long MallID { get; set; }
        private long UserID { get; set; }
        private string UserName { get; set; }
        private DateTime? UpdateTime { get; set; }
        public virtual bool GetIsPubModel()
        {
            return true;
        }

        public List<SysfunctionRes> SysResList { get; set; }
        public List<SysfunctionRes> RowResList { get; set; }
        public List<SysfunctionRes> BottomResList { get; set; }
        public List<SysfunctionRes> UserInfoResList { get; set; }


        #region 初始化
        protected IPageRepo PageRepo { get; set; }
        protected Dictionary<PageAsse, IBaseETRepo> ItemRepoDict { get; set; }

        private static IndexPageRepo _PageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageRepo>();
            }
        }
        private static RowRepo rowRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RowRepo>();
            }
        }
        private static IndexNavigatorRepo naviRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexNavigatorRepo>();
            }
        }

        private static FocusPhotosRepo fpRepo
        {
            get
            {
                return RepositoryContainer.Resolve<FocusPhotosRepo>();
            }
        }
        private static IndexMenuRepo menuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexMenuRepo>();
            }
        }

        private static ArticlePageItemRepo articlePageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ArticlePageItemRepo>();
            }
        }

        private static CustomPageItemRepo customPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomPageItemRepo>();
            }
        }

        private static FlowPageItemRepo flowPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<FlowPageItemRepo>();
            }
        }

        private static ShopGoodsPageItemRepo shopGoodsItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopGoodsPageItemRepo>();
            }
        }
        private static AlipayMemberPageItemRepo alipayMemberPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AlipayMemberPageItemRepo>();
            }
        }
        private static VipMemberPageItemRepo vipMemberPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<VipMemberPageItemRepo>();
            }
        }
        private static VipInterestsPageItemRepo vipInterestsPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<VipInterestsPageItemRepo>();
            }
        }
        private static VipMemberBottomMenuPageItemRepo vipMemberBottomMenuPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<VipMemberBottomMenuPageItemRepo>();
            }
        }
        private static WeChatAdPageItemRepo weChatAdPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeChatAdPageItemRepo>();
            }
        }
        private static MedalPageItemRepo medalPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MedalPageItemRepo>();
            }
        }

        private static Dictionary<PageAsse, IBaseETRepo> _ItemRepoDict = new Dictionary<PageAsse, IBaseETRepo>() {
            { PageAsse.Row, rowRepo },
            { PageAsse.Navigator, naviRepo },
            { PageAsse.FocusPhotos, fpRepo },
            { PageAsse.Menu, menuRepo },
            { PageAsse.Article, articlePageItemRepo },
            { PageAsse.Custom, customPageItemRepo },
            { PageAsse.Activity, flowPageItemRepo },
            { PageAsse.Discount, flowPageItemRepo },
            { PageAsse.Integral, flowPageItemRepo },
            { PageAsse.LongGraph, rowRepo },
            { PageAsse.Member, flowPageItemRepo },
            { PageAsse.DyLongGraph, flowPageItemRepo },
            { PageAsse.GoodsFlow, flowPageItemRepo },
            { PageAsse.Shop_Goods, shopGoodsItemRepo },
            { PageAsse.AlipayMember, alipayMemberPageItemRepo },
            { PageAsse.VipMember, vipMemberPageItemRepo },
            { PageAsse.VipMemberBottomMenu, vipMemberBottomMenuPageItemRepo },
            { PageAsse.VipMemberInterests, vipInterestsPageItemRepo },
            { PageAsse.WechatAd, weChatAdPageItemRepo },
            { PageAsse.Medal, medalPageItemRepo },
            //{ PageAsse.GoodsFlow, flowPageItemRepo },
        };

        private static IndexPageLogRepo pageLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageLogRepo>();
            }
        }
        #endregion


        public VPage(IndexPage page, List<IPageItem> pageItemList, long mallID, long userID, string userName, DateTime? updateTime = null)
        {
            Page = page;
            ExItemList = pageItemList;

            UserID = userID;
            UserName = userName;
            UpdateTime = updateTime;
            MallID = mallID;

            InitRepo();
        }

        public async Task<VPage> GetVPage(long mallID, long pageID)
        {
            var page = await PageRepo.GetOne(pageID);
            if (page.MallID != MallID)
            {
                return null;
            }
            var vPage = await GetVPage(page);
            return vPage;
        }

        public async Task<VPage> GetVPage(long mallID, PlatForm platForm, PageType pageType)
        {
            var page = await PageRepo.GetAsync(mallID, platForm, pageType);

            var vPage = await GetVPage(page);
            return vPage;
        }

        private void FixPage(IndexPage page)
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
        }
        private async Task<VPage> GetVPage(IndexPage page, bool isPublish = false)
        {
            var exPageItemList = new List<IPageItem>();
            if (page == null)
            {
                Page = page;
                ExItemList = exPageItemList;
                return this;
            }

            FixPage(page);
            var index = 0;
            foreach (var pageItem in page.PageItemList)
            {
                IPageItem iPageItem = null;
                if (pageItem.PageAsse == PageAsse.UC_UserInfo)
                {
                    iPageItem = page.UserInfo;
                }
                else if (pageItem.PageAsse == PageAsse.UC_UserCard)
                {
                    iPageItem = page.UserCard;
                }
                else if (pageItem.PageAsse == PageAsse.UC_UserCardPlus)
                {
                    iPageItem = page.UserCardPlus;
                }
                else if(pageItem.PageAsse == PageAsse.UC_ECommerce)
                {
                    iPageItem = page.ECommerce;
                }
                else if (pageItem.PageAsse == PageAsse.Tuan_Seckill)
                {
                    iPageItem = page.TuanSeckill;
                }
                else if (pageItem.PageAsse == PageAsse.Seckill)
                {
                    iPageItem = page.Seckill;
                }
                else if (pageItem.PageAsse == PageAsse.General_Seckill)
                {
                    iPageItem = page.GeneralSeckill;
                }
                else if (pageItem.PageAsse == PageAsse.Buoy)
                {
                    iPageItem = page.Buoy;
                }
                //else if (pageItem.PageAsse == PageAsse.Shop_Goods)
                //{
                //    iPageItem = page.ShopGoods[index];
                //    index++;
                //}
                else if (pageItem.PageAsse == PageAsse.Merchant_List)
                {
                    iPageItem = page.Merchant;
                }
                else if (pageItem.PageAsse == PageAsse.Empty)
                {
                    iPageItem = page.EmptyPageItems.FirstOrDefault(t => t.PageAsseID == pageItem.PageAsseID);
                }
                else
                {
                    var itemRepo = GetItemRepo(pageItem.PageAsse);
                    if (itemRepo == null || pageItem.PageAsseID <= 0)
                    {
                        continue;
                    }

                    var baseET = await itemRepo.GetOne(pageItem.PageAsseID);
                    #region 如果是导航栏 且选择的样式3
                    if (pageItem.PageAsse == PageAsse.Navigator)
                    {
                        if (!isPublish)
                        {
                            try
                            {
                                var navigationEn = baseET as IndexNavigator;
                                if (navigationEn.SideBar == PageSideBar.Style3)
                                {
                                    var sideBarContentEn = JsonConvert.DeserializeObject<List<NaviStyle4Model>>(navigationEn.SideBarContent);
                                    navigationEn.SideBarContent = Style3ToJson(sideBarContentEn);
                                }
                                iPageItem = navigationEn;
                            }
                            catch
                            {
                                iPageItem = baseET as IPageItem;
                            }
                        }
                        else
                        {
                            iPageItem = baseET as IPageItem;
                        }
                    }
                    else
                    {
                        iPageItem = baseET as IPageItem;
                    }
                    #endregion
                    if (iPageItem == null)
                    {
                        continue;
                    }
                    if (pageItem.PageAsse == PageAsse.Custom && iPageItem.PageAsseID == 0)
                    {
                        iPageItem.PageAsseID = pageItem.PageAsseID;
                    }
                }

                if (iPageItem == null)
                {
                    continue;
                }
                if (iPageItem.PageAsse == 0)
                {
                    iPageItem.PageAsse = pageItem.PageAsse;
                }
                exPageItemList.Add(iPageItem);
            }

            Page = page;
            ExItemList = exPageItemList;
            return this;
        }

        private string Style3ToJson(List<NaviStyle4Model> naviStyle4Models)
        {
            var result = new List<NaviStyle4ModelV2>();

            foreach(var item in naviStyle4Models)
            {
                var cityEn = new NaviStyle4ModelV2();
                cityEn.City = item.City;
                cityEn.Mall = new List<NaviStyle4MallModelV2>();
                foreach (var childItem in item.Mall)
                {
                    cityEn.Mall.Add(new NaviStyle4MallModelV2()
                    {
                        MallId = childItem.MallId,
                        MallName = childItem.MallName
                    });
                }
                result.Add(cityEn);
            }

            return result.ToJson();
        }

        public virtual async Task Save(bool isCopyDraft = false)
        {
            await UpdateItems(isCopyDraft);
            await UpdateBottomMenu(isCopyDraft);

            await SaveContainer();
        }

        /// <summary>
        /// 目前仅用于生成页面的ViewModel，以便实现C端
        /// </summary>
        /// <returns></returns>
        public void SetFinalUrl(Func<long, List<long>, Dictionary<long, Tuple<long, string, Enum.MSysfunctionList?>>> urlHandler)
        {
            var exPageItemList = ExItemList;

            var pageItemList = new List<PageItem>();
            foreach (var pageItem in exPageItemList)
            {
                var vPageItem = GetVPageItem(pageItem);
                if (vPageItem.PageItem == null || !(vPageItem.PageItem is BaseCommonEntity))
                {
                    continue;
                }
                vPageItem.SetFinalUrl(urlHandler);
            }
        }

        public Task AddPageLog(IndexPage page, string remark)
        {
            var modelLog = Mc.Util.ModelConverter.ConvertObject<IndexPage, IndexPageLog>(page);
            modelLog.ID = 0;
            modelLog.Remark = remark;

            return pageLogRepo.InsertAsync(modelLog);
        }


        protected virtual void InitRepo()
        {
            PageRepo = _PageRepo;
            ItemRepoDict = _ItemRepoDict;
        }
        public async Task SaveContainer()
        {
            BsonDocument bson = null;

            SetContainerEmptyPageItems();
            Page.UserInfo = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.UC_UserInfo) as UserInfoPageItem;
            Page.UserCard = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.UC_UserCard) as UserCardPageItem;
            Page.UserCardPlus = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.UC_UserCardPlus) as UserCardPlusPageItem;
            Page.ECommerce = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.UC_ECommerce) as ECommercePageItem;
            Page.TuanSeckill = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.Tuan_Seckill) as TuanSeckillPageItem;
            Page.Seckill = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.Seckill) as SeckillPageItem;
            Page.GeneralSeckill = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.General_Seckill) as GeneralSeckillPageItem;
            Page.Buoy = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.Buoy) as BuoyPageItem;
            //Page.ShopGoods =new List<ShopGoodsPageItem>() { ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.Shop_Goods) as ShopGoodsPageItem };
            Page.Merchant = ExItemList.FirstOrDefault(t => t.PageAsse == PageAsse.Merchant_List) as MerchantPageItem;
            if (Page.ID > 0)
            {
                var originModel = await PageRepo.GetOne(Page.ID);
                if (originModel == null)
                {
                    return;
                }
                bson = originModel.ToBsonDocument();
                SetContainerData(originModel);
            }

            await PageRepo.UpdateOne(Page, bson, UserID, UserName, UpdateTime, acknowledged: true);
        }

        public async Task UpdateItems(bool isCopyDraft = false)
        {
            var exPageItemList = ExItemList;

            var orgPage = await PageRepo.GetOne(Page.ID);
            var userInfoOrgPageItem = orgPage != null ? orgPage.UserInfo : null;

            var pageItemList = new List<PageItem>();
            foreach (var pageItem in exPageItemList)
            {
                var vPageItem = GetVPageItem(pageItem, isCopyDraft);
                if (vPageItem.PageItem == null || !(vPageItem.PageItem is BaseCommonEntity))
                {
                    continue;
                }
                if (pageItem.PageAsse == PageAsse.UC_UserInfo)
                {
                    (vPageItem as VUserInfo).SetOrgPageItem(userInfoOrgPageItem);
                }
                await vPageItem.Update();//发布时需将草稿sysRes复制到发布
                pageItemList.Add(new PageItem() { PageAsse = vPageItem.PageItem.PageAsse, PageAsseID = (vPageItem.PageItem as BaseCommonEntity).ID });
            }

            Page.PageItemList = pageItemList;
        }

        private async Task UpdateBottomMenu(bool isCopyDraft = false)
        {
            var pageItem = Page.BottomMenu;
            if (pageItem == null)
            {
                return;
            }
            var vPageItem = await GetVPageItem(pageItem, isCopyDraft);
            await vPageItem.Update();
        }


        private void SetContainerEmptyPageItems()
        {
            var page = Page;

            //page.EmptyPageItems
            var emptyPageItems = ExItemList.Where(t => t.PageAsse == PageAsse.Empty).ToList();
            page.EmptyPageItems = new List<EmptyPageItem>();
            foreach (var item in emptyPageItems)
            {
                page.EmptyPageItems.Add(item as EmptyPageItem);
                item.PageAsseID = page.EmptyPageItems.Count;
            }

            //PageItemList for empty
            var simpleEmptyItems = page.PageItemList.Where(t => t.PageAsse == PageAsse.Empty).ToList();
            var i = 0;
            foreach (var item in simpleEmptyItems)
            {
                item.PageAsseID = ++i;
            }
        }

        private void SetContainerData(IndexPage originModel)
        {
            var page = Page;

            //update
            originModel.PageTemplateStyle = page.PageTemplateStyle;
            originModel.PageSettingName = page.PageSettingName;
            originModel.GlobalSetting = page.GlobalSetting;

            originModel.ThirdIndexUrl = page.ThirdIndexUrl;
            originModel.PageItemList = page.PageItemList;
            originModel.BottomMenu =  page.BottomMenu;
            originModel.UserInfo = page.UserInfo;
            originModel.UserCard = page.UserCard;
            originModel.UserCardPlus = page.UserCardPlus;
            originModel.ECommerce = page.ECommerce;
            originModel.TuanSeckill = page.TuanSeckill;
            originModel.Seckill = page.Seckill;
            originModel.GeneralSeckill = page.GeneralSeckill;
            originModel.Buoy = page.Buoy;
            originModel.Merchant = page.Merchant;
            //originModel.ShopGoods = page.ShopGoods;
            originModel.EmptyPageItems = page.EmptyPageItems;

            originModel.PublishState = page.PublishState;
            if (page.PublishState == 1)
            {
                originModel.IsActive = true;
            }
            page = originModel;
        }

        private IBaseETRepo GetItemRepo(PageAsse pageAsse)
        {
            return ItemRepoDict.Keys.Contains(pageAsse) ? ItemRepoDict[pageAsse] : null;
        }

        private VPageItem GetVPageItem(IPageItem pageItem, bool isCopyDraft = false)
        {
            var isPubModel = GetIsPubModel();
            var repo = GetItemRepo(pageItem.PageAsse);

            var factory = new VPageItemFactory();
            var vPageItem = factory.GetVPageItem(pageItem, repo, SysResList, RowResList, BottomResList, UserInfoResList, MallID, UserID, UserName, isPubModel, isCopyDraft: isCopyDraft);
            return vPageItem;
        }
        private async Task<VPageItem> GetVPageItem(BottomMenu pageItem, bool isCopyDraft = false)
        {
            var orgPage = await PageRepo.GetOne(Page.ID);
            var orgPageItem = orgPage != null ? orgPage.BottomMenu : null;

            var isPubModel = GetIsPubModel();
            var repo = GetItemRepo(pageItem.PageAsse);
            var vPageItem = new VBottomMenu(pageItem, orgPageItem, BottomResList, repo, MallID, UserID, UserName, isPubModel, isCopyDraft: isCopyDraft);
            return vPageItem;
        }

        #region 新增方法V2
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageID"></param>
        /// <returns></returns>
        public async Task<VPage> GetNewVPage(long mallID, long pageID, string pageGuid = "", bool isPublish = false)
        {
            var page = await PageRepo.GetOne(pageID);
            if (page.MallID != MallID)
            {
                return null;
            }
            page.DraftID = pageID;
            page.Verson = 2;
            #region 2020-07-15 注释掉 因改动页面首先确认了页面位置
            //if(!string.IsNullOrEmpty(pageGuid) && page.PageApplyPlatformList!=null && page.PageApplyPlatformList.Count>0)
            //{
            //    var findApplyEn = page.PageApplyPlatformList.Find(x => x.GUID == pageGuid);
            //    if(findApplyEn!=null)
            //    {
            //        page.PageType = findApplyEn.PageType;
            //        page.PlatForm = findApplyEn.PlatForm;
            //    }
            //}
            page.PlatForm = PlatForm.None;
            #endregion
            if (page.PageApplyPlatformList == null || page.PageApplyPlatformList.Count < 1)
            {
                page.PageApplyPlatformList = new List<PageApplyPlatform>();
            }
            var vPage = await GetVPage(page,isPublish:isPublish);
            return vPage;
        }

        /// <summary>
        /// 复制首页数据主表中应用到数据需去除
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageID"></param>
        /// <param name="pageGuid"></param>
        /// <returns></returns>
        public async Task<VPage> CopyNewVPage(long mallID, long pageID, string pageGuid = "", List<string> guidList = null)
        {
            var page = await PageRepo.GetOne(pageID);
            if (page.MallID != MallID)
            {
                return null;
            }
            page.Verson = 2;
            if (guidList != null && guidList.Count > 0 && page.PageApplyPlatformList != null && page.PageApplyPlatformList.Count > 0)
            {
                var applyList = new List<PageApplyPlatform>();
                foreach (var item in page.PageApplyPlatformList)
                {
                    if (guidList.Contains(item.GUID))
                    {
                        item.PageStatus = 0;
                        applyList.Add(item);
                    }
                }
                page.PageApplyPlatformList = applyList;
            }
            else
            {
                page.PageApplyPlatformList = new List<PageApplyPlatform>();
            }

            var vPage = await GetVPage(page);
            return vPage;
        }

        #endregion
    }
}
