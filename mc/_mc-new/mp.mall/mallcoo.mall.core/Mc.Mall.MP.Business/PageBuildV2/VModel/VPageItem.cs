using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public abstract class VPageItem
    {
        /// <summary>
        /// a draft repo or online repo
        /// </summary>
        protected IBaseETRepo Repo { get; set; }
        protected List<SysfunctionRes> SysResList = new List<SysfunctionRes>();
        protected bool IsPubModel { get; set; }
        public bool IsCopyDraft { get; set; }
        protected long MallID { get; set; }
        protected long UserID { get; set; }
        protected string UserName { get; set; }

        public IPageItem PageItem { get; set; }
        public VPageItem(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
        {
            PageItem = pageItem;

            Repo = repo;
            MallID = mallID;
            UserID = userID;
            UserName = userName;
            IsPubModel = isPubModel;

            InitSysResList(sysResList);
        }
        public virtual async Task Update()
        {
            var bson = await SetData();
            if (IsPubModel && PageItem is IDraft)
            {
                ConvertPubModel();
            }
            var model = PageItem as BaseCommonEntity;
            if (model == null)
            {
                return;
            }
            try
            {
                await Repo.UpdateOne(model, bson, UserID, UserName);
            }catch(Exception ex)
            {
                ;
            }
        }

        /// <summary>
        /// 防止db保存_t字段
        /// </summary>
        protected virtual void ConvertPubModel()
        {

        }

        protected virtual void InitSysResList(List<SysfunctionRes> sysResList)
        {
            if (sysResList == null || sysResList.Count == 0)
            {
                return;
            }

            var itemList = GetResList();
            var count = itemList != null ? itemList.Count : 0;
            if (count > sysResList.Count)
            {
                return;
            }

            SysResList.AddRange(sysResList.GetRange(0, count));
            sysResList.RemoveRange(0, count);
        }

        /// <summary>
        /// 返回变更后的原组件orgPageItem
        /// </summary>
        protected virtual IPageItem SetData(IPageItem orgPageItem)
        {
            return orgPageItem;
        }
        private IPageItem SetCommonData(IPageItem orgPageItem)
        {
            if(PageItem is BasePageItem == false || orgPageItem is BasePageItem == false)
            {
                return orgPageItem;
            }

            var basePageItem = PageItem as BasePageItem;
            var baseOrgPageItem = orgPageItem as BasePageItem;

            baseOrgPageItem.PageAsseID = basePageItem.PageAsseID;

            //style
            baseOrgPageItem.BgPhoto = basePageItem.BgPhoto;
            baseOrgPageItem.BgColor = basePageItem.BgColor;
            baseOrgPageItem.FontColor = basePageItem.FontColor;
            baseOrgPageItem.MarginTop = basePageItem.MarginTop;
            baseOrgPageItem.MarginLeft = basePageItem.MarginLeft;
            baseOrgPageItem.MarginRight = basePageItem.MarginRight;

            return orgPageItem;
        }

        protected virtual List<ISysfunctionRes> GetResList()
        {
            return null;
        }
        protected virtual List<long> GetOrgResIDList(IPageItem orgPageItem)
        {
            return null;
        }


        private async Task<BsonDocument> SetData()
        {
            BsonDocument bson = null;
            IPageItem orgPageItem = null;
            if (PageItem.PageAsseID > 0)
            {
                var originModel = await Repo.GetOne(PageItem.PageAsseID);
                orgPageItem = originModel as IPageItem;
                if(orgPageItem.PageAsse== PageAsse.Menu)
                {
                    ((IndexMenu)orgPageItem).RevealEffect = ((IndexMenu)PageItem).RevealEffect;
                    ((IndexMenu)orgPageItem).RevealRows = ((IndexMenu)PageItem).RevealRows;
                    ((IndexMenu)orgPageItem).BgChoise = ((IndexMenu)PageItem).BgChoise;
                    ((IndexMenu)orgPageItem).BgColor = ((IndexMenu)PageItem).BgColor;
                    if (((IndexMenu)PageItem).IndexMenuStyle== IndexMenuStyle.OneLevel_NRows ||
                       ((IndexMenu)PageItem).IndexMenuStyle == IndexMenuStyle.TwoLevel_LeftRight ||
                       ((IndexMenu)PageItem).IndexMenuStyle == IndexMenuStyle.TwoLevel_UpDown)
                    {
                        ((IndexMenu)orgPageItem).RevealEffect = 1;
                        ((IndexMenu)orgPageItem).RevealRows = 0;
                    }
                }
                if (orgPageItem == null)
                {
                    return bson;
                }
                bson = originModel.ToBsonDocument();

                await SetSysRes(orgPageItem);
                var chgOrgPageItem = SetData(orgPageItem);
                chgOrgPageItem = SetCommonData(chgOrgPageItem);

                PageItem = chgOrgPageItem;
            }
            else
            {
                await SetSysRes(null);
            }
            return bson;
        }

        #region SysRes
        private async Task UpdateSysRes()
        {
            var itemList = GetResList();
            await SysfuncBusiness.DealRes(MallID, itemList, SysResList, UserID, UserName);
        }
        /// <summary>
        /// 复制草稿中的资源进行发布
        /// </summary>
        private async Task CopySysRes(IPageItem orgPageItem)
        {
            var itemList = GetResList();
            var orgResIDList = GetOrgResIDList(orgPageItem);
            await SysfuncBusiness.CopyRes(itemList, orgResIDList, UserID, UserName);
        }

        /// <summary>
        /// 从草稿复制新草稿，将原资源复制新建一份（注意:新旧资源id不能一样）
        /// </summary>
        /// <returns></returns>
        private async Task CopyNewRes()
        {
            var itemList = GetResList();
            var srcResIDList = GetOrgResIDList(PageItem);
            await SysfuncBusiness.CopyNewRes(itemList, srcResIDList, UserID, UserName);//此处itemList提供数据仅接收新资源id
        }
        protected virtual async Task SetSysRes(IPageItem orgPageItem)
        {
            if (IsPubModel)
            {
                await CopySysRes(orgPageItem);
            }
            else
            {
                if (IsCopyDraft)//从草稿复制新草稿
                {
                    await CopyNewRes();
                }
                else
                {
                    await UpdateSysRes();
                }
            }
        }

        public void SetFinalUrl(Func<long, List<long>, Dictionary<long, Tuple<long, string, Enum.MSysfunctionList?>>> urlHandler)
        {
            var resList = GetResList();
            if (resList == null)
                return;

            var resIDs = resList.Where(t=>t.SysfunctionResID>0).Select(t => t.SysfunctionResID).Distinct().ToList();
            if (resIDs.Count == 0)
                return;
            var urlDict = urlHandler(MallID, resIDs);
            var i = 0;
            foreach(var res  in resList)
            {
                if (!urlDict.ContainsKey(res.SysfunctionResID))
                {
                    res.Url = "";
                    res.TarOption = null;
                    continue;
                }
                res.Url = urlDict[res.SysfunctionResID]?.Item2;
                res.TarOption = urlDict[res.SysfunctionResID]?.Item3;
                i++;
            }
        }
        #endregion

    }

}
