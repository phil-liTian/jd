using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.PageBuild;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VPageDraft : VPage
    {
        #region 初始化
        private static IndexPageDraftRepo _PageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageDraftRepo>();
            }
        }
        private static RowDraftRepo rowRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RowDraftRepo>();
            }
        }
        private static IndexNavigatorDraftRepo naviRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexNavigatorDraftRepo>();
            }
        }
        private static FocusPhotosDraftRepo fpRepo
        {
            get
            {
                return RepositoryContainer.Resolve<FocusPhotosDraftRepo>();
            }
        }
        private static IndexMenuDraftRepo menuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexMenuDraftRepo>();
            }
        }
        private static ArticlePageItemDraftRepo articlePageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ArticlePageItemDraftRepo>();
            }
        }

        private static CustomPageItemRepo customPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomPageItemRepo>();
            }
        }
        private static FlowPageItemDraftRepo flowPageItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<FlowPageItemDraftRepo>();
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
        };
        #endregion

        public VPageDraft(IndexPage page, List<IPageItem> pageItemList, long mallID, long userID, string userName, DateTime? updateTime = null)
            : base(page, pageItemList, mallID, userID, userName, updateTime)
        {
        }

        public void InitRes(string resListData, string rowResListData, string bottomResListData, string userInfoResListData)
        {
            SysResList = JsonConvert.DeserializeObject<List<SysfunctionRes>>(resListData);
            RowResList = JsonConvert.DeserializeObject<List<SysfunctionRes>>(rowResListData);
            BottomResList = JsonConvert.DeserializeObject<List<SysfunctionRes>>(bottomResListData);
            UserInfoResList = JsonConvert.DeserializeObject<List<SysfunctionRes>>(userInfoResListData);
        }

        public override bool GetIsPubModel()
        {
            return false;
        }
        protected override void InitRepo()
        {
            PageRepo = _PageRepo;
            ItemRepoDict = _ItemRepoDict;
        }

        public async Task SetActive(long mallID, long ID, PlatForm platForm, PageType pageType, string pageSettingName, string appId = "")
        {
            var pageRepo = PageRepo as IndexPageDraftRepo;
            await pageRepo.SetActive(mallID, ID, platForm, pageType, appId);

            Page.PublishState = 1;
            Page.IsActive = true;
            if (!string.IsNullOrEmpty(pageSettingName))
            {
                Page.PageSettingName = pageSettingName;
            }
            await SaveContainer();
        }

        #region 设置发布状态数据
        public async Task SetActiveV2(long mallID, long ID, PlatForm platForm, PageType pageType, string pageSettingName, string appId = "")
        {
            var pageRepo = PageRepo as IndexPageDraftRepo;
            // 主表状态在之前更改
            //await pageRepo.SetActive(mallID, ID, platForm, pageType, appId);
            Page.PageType = pageType;
            Page.PlatForm = platForm;
            Page.PublishState = 1;
            Page.IsActive = true;
            if (!string.IsNullOrEmpty(pageSettingName))
            {
                Page.PageSettingName = pageSettingName;
            }
            await SaveContainer();
        }

        #endregion

    }
}
