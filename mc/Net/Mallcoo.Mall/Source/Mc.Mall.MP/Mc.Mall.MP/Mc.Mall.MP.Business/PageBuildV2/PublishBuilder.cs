using Mc.Mall.Cache;
using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.PageBuild;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class PublishBuilder
    {
        #region 初始化
        private static RowHtmlRepo rowHtmlRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RowHtmlRepo>();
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

        private static PageJsonRepo pageFinalJsonRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageJsonRepo>();
            }
        }
        private static PageJsonDraftRepo pageDraftJsonRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PageJsonDraftRepo>();
            }
        }
        #endregion

        public virtual async Task Publish(VPage vPage, List<string> htmlList, ViewModel.PageJsonSettings settings, long userID, string userName, string appId = "")
        {
            var page = vPage.Page;
            page.PageApplyPlatformList = new List<PageApplyPlatform>();
            await this.SaveHtml(page, htmlList, userID, userName);
            if (page.PlatForm == PlatForm.Ali || page.PlatForm == PlatForm.WeiXin)
            {
                await this.SetPageCache(page, htmlList);
            }

            if (page.PageType == PageType.UCPage)
            {
                // 老版本 个人中心不区分 平台 兼容老版本,发布时，若为个人中心 平台都为微信
                if (page.PlatForm != PlatForm.AliPayMini)
                {
                    page.PlatForm = PlatForm.WeiXin;
                }
            }

            var ipageItemList = new List<IPageItem>();

            // 在这之前判断
            #region 判断模板
            if (vPage != null && vPage.ExItemList != null && vPage.ExItemList.Count > 0)
            {
                //判断图片模板
                var imgTempList = new List<long> { 107, 112, 105, 101, 125, 116, 109, 126, 119, 120, 121 };
                // 首页样式值
                var index_Page_StyleList = new List<int> { 3, 4, 5 };
                // 个人中心样式值
                var center_Page_StyleList = new List<int> { 101, 102, 103 };
                foreach (var item in vPage.ExItemList)
                {
                    if (item.PageAsse == PageAsse.Row)
                    {
                        try
                        {
                            var itemModel = Newtonsoft.Json.JsonConvert.DeserializeObject<RowDraft>(Newtonsoft.Json.JsonConvert.SerializeObject(item));
                            if (itemModel.Blocks != null && itemModel.Blocks.Count > 0 && imgTempList.Contains(itemModel.TemplateID))
                            {
                                foreach (var childItem in itemModel.Blocks)
                                {
                                    //childItem.Contents[0].Data_Title = childItem.Contents[0].Title;
                                    //childItem.Contents[0].Title = "";
                                    for (var ii = 0; ii < childItem.Contents.Count; ii++)
                                    {
                                        childItem.Contents[ii].Data_Title = childItem.Contents[ii].Title;
                                        childItem.Contents[ii].Title = "";
                                    }
                                }
                            }
                            ipageItemList.Add(itemModel);
                        }
                        catch
                        {
                            ipageItemList.Add(item);
                        }
                    }
                    else if (item.PageAsse == PageAsse.Menu)
                    {
                        #region 区分是首页的还是个人中心的
                        var pageMenuItem = JsonConvert.DeserializeObject<IndexMenuDraft>(Newtonsoft.Json.JsonConvert.SerializeObject(item));
                        if (pageMenuItem != null)
                        {
                            if (pageMenuItem.IndexMenuStyle.HasValue && index_Page_StyleList.Contains((int)pageMenuItem.IndexMenuStyle.Value))
                            {
                                pageMenuItem.IndexMenuType = 0;
                            }
                            else if (pageMenuItem.IndexMenuStyle.HasValue && center_Page_StyleList.Contains((int)pageMenuItem.IndexMenuStyle.Value))
                            {
                                pageMenuItem.IndexMenuType = 1;
                            }
                        }
                        #endregion
                        ipageItemList.Add(pageMenuItem);
                    }
                    else
                    {
                        ipageItemList.Add(item);
                    }
                }
                vPage.ExItemList = ipageItemList;
            }

            #endregion

            await this.SavePageJson(vPage, settings, userID, userName, appId);
        }

        protected virtual async Task SaveHtml(IndexPage page, List<string> htmlList, long userID, string userName)
        {
            if (htmlList == null)
            {
                return;
            }

            var index = 0;
            foreach (var pageItem in page.PageItemList)
            {
                if (index >= htmlList.Count || htmlList[index] == null)
                {
                    return;
                }
                if (pageItem.PageAsse == PageAsse.Custom)
                {
                    index++;
                    continue;
                }
                await SaveItemHtml(page.PlatForm, page.PageType, page.ID, pageItem.PageAsse, pageItem.PageAsseID, htmlList[index], page.MallID, userID, userName);
                index++;
            }

            if (page.BottomMenu != null && page.BottomMenu.ItemList != null && page.BottomMenu.ItemList.Count > 0
                && index < htmlList.Count && htmlList[index] != null)
            {
                await SaveItemHtml(page.PlatForm, page.PageType, page.ID, PageAsse.BottomMenu, page.BottomMenu.PageAsseID, htmlList[index], page.MallID, userID, userName);
            }
        }

        private async Task SaveItemHtml(PlatForm platForm, PageType pageType, long pageID, PageAsse pageAsse, long pageItemID, string htmlCode, long mallID, long userID, string userName)
        {
            RowHtml rowHtml = null;
            if (pageAsse == PageAsse.BottomMenu || pageAsse == PageAsse.UC_UserInfo || pageAsse == PageAsse.UC_UserCard)
            {//没有独立数据表
                rowHtml = await rowHtmlRepo.GetAsync(t => t.MallID == mallID && t.PageAsse == pageAsse && t.rowID == pageItemID && t.PlatForm == platForm && t.PageType == pageType && t.Status == Status.Normal);
            }
            else
            {
                rowHtml = await rowHtmlRepo.GetAsync(t => t.MallID == mallID && t.PageAsse == pageAsse && t.rowID == pageItemID && t.Status == Status.Normal);
            }
            BsonDocument bson = null;
            if (rowHtml == null)
            {
                rowHtml = new RowHtml();
            }
            else
            {
                bson = rowHtml.ToBsonDocument();
            }

            //赋值
            rowHtml.PlatForm = platForm;
            rowHtml.PageType = pageType;
            rowHtml.MallID = mallID;
            rowHtml.PageID = pageID;
            rowHtml.rowID = pageItemID;
            rowHtml.PageAsse = pageAsse;
            rowHtml.PageAsseID = pageItemID;
            rowHtml.HtmlCode = htmlCode;

            if (rowHtml.ID <= 0)
            {//新增
                await rowHtmlRepo.InsertAsync(rowHtml);
            }
            else
            {//修改
                await rowHtmlRepo.UpdateAsync(rowHtml, bson, userID, userName);
            }
        }


        private async Task<Dictionary<long, string>> GetCustomHtmls(IndexPage page)
        {
            var idList = page.PageItemList.Where(t => t.PageAsse == PageAsse.Custom).Select(t => t.PageAsseID).ToList();
            var htmlList = await customPageItemRepo.GetListAsync(t => t.MallID == page.MallID && (t.UsedForType == 0 || t.UsedForType == (int)page.PageType) && idList.Contains(t.ID) && t.Status == Status.Normal);
            var htmlDic = htmlList.ToDictionary(k => k.ID, v => v.Css + v.Html + v.Js);
            return htmlDic;
        }

        private List<string> GetAllItemHtmlList(IndexPage page, List<string> itemHtmlList, Dictionary<long, string> cusHtmlDic)
        {
            var index = 0;
            var allHtmlList = itemHtmlList != null ? itemHtmlList : new List<string>();
            foreach (var pageItem in page.PageItemList)
            {
                if (index >= allHtmlList.Count)
                {
                    break;
                }
                if (pageItem.PageAsse == PageAsse.Custom && cusHtmlDic.ContainsKey(pageItem.PageAsseID))
                {
                    if (!string.IsNullOrWhiteSpace(allHtmlList[index]))//custom占位为空字符串
                    {
                        continue;
                    }
                    var oneHtml = cusHtmlDic[pageItem.PageAsseID];
                    if (oneHtml != null)
                    {
                        allHtmlList[index] = oneHtml;
                    }
                }
                index++;
            }

            return allHtmlList;
        }

        protected virtual async Task SetPageCache(IndexPage page, List<string> htmlList)
        {
            var cusHtmlList = await GetCustomHtmls(page);
            var allItemHtmls = GetAllItemHtmlList(page, htmlList, cusHtmlList);

            var cacheET = new CacheEntity.IndexPageTotal_CE() { MallID = page.MallID, PlatForm = page.PlatForm, PageType = page.PageType, AppId = page.AppId };
            cacheET.IndexPage = Mc.Util.ModelConverter.ConvertObject<IndexPage, CacheEntity.IndexPage_CE>(page);
            cacheET.HtmlList = allItemHtmls;

            //保存到Cache
            try
            {
                IndexPageCache.Instance.SetJsonHome(cacheET);
            }catch(Exception ex)
            {
                ; ;
            }
        }

        private async Task<Dictionary<long, CustomPageItem>> GetCustoms(IndexPage page)
        {
            var idList = page.PageItemList.Where(t => t.PageAsse == PageAsse.Custom).Select(t => t.PageAsseID).ToList();
            var list = await customPageItemRepo.GetListAsync(t => t.MallID == page.MallID && (t.UsedForType == 0 || t.UsedForType == (int)page.PageType) && idList.Contains(t.ID) && t.Status == Status.Normal);
            var dict = list.ToDictionary(k => k.ID, v => v);
            return dict;
        }

        private async Task SetVPageCustoms(VPage vPage)
        {
            var customs = await GetCustoms(vPage.Page);
            CustomPageItem custom = null;
            var customPageItems = vPage.ExItemList.Where(t => t.PageAsse == PageAsse.Custom);
            CustomPageItem customPageItem = null;
            foreach (var item in customPageItems)
            {
                customPageItem = (item as CustomPageItem);
                if (customPageItem == null)
                {
                    continue;
                }
                if (!customs.ContainsKey(customPageItem.ID))
                {
                    continue;
                }
                custom = customs[customPageItem.ID];

                customPageItem.Name = custom.Name;
                customPageItem.Html = HttpUtility.HtmlEncode(custom.Html);
                customPageItem.Js = custom.Js;
                customPageItem.Css = custom.Css;

                if (string.IsNullOrWhiteSpace(customPageItem.Html))
                {

                }
            }
        }

        public async Task SavePageJson(VPage vPage, ViewModel.PageJsonSettings settings, long userID, string userName, string appId = "")
        {
            await SetVPageCustoms(vPage);

            var finalJson = PageCDataHelper.GetCDataJson(vPage, settings, false);
            var mallID = vPage.Page.MallID;
            var platForm = vPage.Page.PlatForm;
            var pageType = vPage.Page.PageType;
            PageJson model = await pageFinalJsonRepo.Get(mallID, pageType, platForm, appId);
            if (model == null)
            {
                model = new PageJson()
                {
                    MallID = mallID,
                    Json = finalJson,
                    PageID = vPage.Page.ID,
                    PlatForm = platForm,
                    PageType = pageType,
                    AppId = appId
                };
                await pageFinalJsonRepo.InsertAsync(model, userID, userName);
            }
            else
            {
                var bson = model.ToBsonDocument();
                model.Json = finalJson;
                model.PageID = vPage.Page.ID;
                model.AppId = appId;
                await pageFinalJsonRepo.UpdateOne(model, bson, userID, userName);
            }

            await SetPageJsonCache(model);
        }

        private Task SetPageJsonCache(PageJson pageJson)
        {
            var cacheET = Mc.Util.ModelConverter.ConvertObject<PageJson, CacheEntity.Page.PageJson_CE>(pageJson);
            return IndexPageJsonCache.Instance.SetAsync(cacheET);
        }

        #region 保存草稿新增PageJson数据
        public virtual async Task SaveDraftPlusPageJsonV2(VPageDraft vPage, ViewModel.PageJsonSettings settings, long userID, string userName, string appId = "")
        {
            var page = vPage.Page;
            page.PageApplyPlatformList = new List<PageApplyPlatform>();
            //await this.SaveHtml(page, htmlList, userID, userName);
            //if (page.PlatForm == PlatForm.Ali || page.PlatForm == PlatForm.WeiXin)
            //{
            //    await this.SetPageCache(page, htmlList);
            //}
            var ipageItemList = new List<IPageItem>();

            if (page.PageType == PageType.UCPage)
            {
                // 老版本 个人中心不区分 平台 兼容老版本,发布时，若为个人中心 平台都为微信
                if(page.PlatForm != PlatForm.AliPayMini)
                {
                    page.PlatForm = PlatForm.WeiXin;
                }
            }

            // 在这之前判断
            #region 判断模板
            //判断图片模板
            var imgTempList = new List<long> { 107, 112, 105, 101, 125, 116, 109, 126, 119, 120, 121 };
            // 首页样式值
            var index_Page_StyleList = new List<int> { 3, 4, 5 };
            // 个人中心样式值
            var center_Page_StyleList = new List<int> { 101, 102, 103 };
            if (vPage != null && vPage.ExItemList != null && vPage.ExItemList.Count > 0)
            {
                foreach (var item in vPage.ExItemList)
                {
                    if (item.PageAsse == PageAsse.Row)
                    {
                        try
                        {
                            var itemModel = Newtonsoft.Json.JsonConvert.DeserializeObject<RowDraft>(Newtonsoft.Json.JsonConvert.SerializeObject(item));
                            if (itemModel.Blocks != null && itemModel.Blocks.Count > 0 && imgTempList.Contains(itemModel.TemplateID))
                            {
                                foreach (var childItem in itemModel.Blocks)
                                {
                                    //childItem.Contents[0].Data_Title = childItem.Contents[0].Title;
                                    //childItem.Contents[0].Title = "";
                                    for (var ii = 0; ii < childItem.Contents.Count; ii++)
                                    {
                                        childItem.Contents[ii].Data_Title = childItem.Contents[ii].Title;
                                        childItem.Contents[ii].Title = "";
                                    }
                                }
                            }
                            ipageItemList.Add(itemModel);
                        }
                        catch
                        {
                            ipageItemList.Add(item);
                        }
                    }
                    else if (item.PageAsse == PageAsse.Menu)
                    {
                        #region 区分是首页的还是个人中心的
                        var pageMenuItem = JsonConvert.DeserializeObject<IndexMenuDraft>(Newtonsoft.Json.JsonConvert.SerializeObject(item));
                        if (pageMenuItem != null)
                        {
                            if (pageMenuItem.IndexMenuStyle.HasValue && index_Page_StyleList.Contains((int)pageMenuItem.IndexMenuStyle.Value))
                            {
                                pageMenuItem.IndexMenuType = 0;
                            }
                            else if (pageMenuItem.IndexMenuStyle.HasValue && center_Page_StyleList.Contains((int)pageMenuItem.IndexMenuStyle.Value))
                            {
                                pageMenuItem.IndexMenuType = 1;
                            }
                        }
                        #endregion
                        ipageItemList.Add(pageMenuItem);
                    }
                    else
                    {
                        ipageItemList.Add(item);
                    }
                }
                vPage.ExItemList = ipageItemList;
            }

            #endregion

            await SavePageJsonV2(vPage, settings, userID, userName, appId);
        }
        #endregion

        #region SavePageJsonDraft
        public async Task SavePageJsonV2(VPageDraft vPage, ViewModel.PageJsonSettings settings, long userID, string userName, string appId = "")
        {
            await SetVPageCustoms(vPage);

            var finalJson = PageCDataHelper.GetCDataJson(vPage, settings, false);
            var mallID = vPage.Page.MallID;
            var platForm = vPage.Page.PlatForm;
            var pageType = vPage.Page.PageType;
            PageJsonDraft model = await pageDraftJsonRepo.GetV2(mallID: mallID, pageId: vPage.Page.ID, pageType: pageType, platForm: platForm, appId: appId);
            if (model == null)
            {
                model = new PageJsonDraft()
                {
                    MallID = mallID,
                    Json = finalJson,
                    PageID = vPage.Page.ID,
                    PlatForm = PlatForm.None,
                    PageType = PageType.None,
                    AppId = appId
                };
                await pageDraftJsonRepo.InsertAsync(model, userID, userName);
            }
            else
            {
                var bson = model.ToBsonDocument();
                model.Json = finalJson;
                model.PageID = vPage.Page.ID;
                model.AppId = appId;
                model.UpdateTime = DateTime.Now;
                model.Updator = userName;
                model.UpdatorID = userID;
                await pageDraftJsonRepo.UpdateOne(model, bson, userID, userName);
            }

            await SetPageJsonCacheV2(model, mallID: mallID, pageID: vPage.Page.ID);
        }
        #endregion

        #region 更新json数据
        //更新草稿的json数据
        private Task SetPageJsonCacheV2(PageJsonDraft pageJson, long mallID, long pageID)
        {
            string key = $"getPattern{mallID}_{pageID}";
            var cacheET = Mc.Util.ModelConverter.ConvertObject<PageJsonDraft, CacheEntity.Page.PageJson_CE>(pageJson);
            return IndexPageJsonCache.Instance.SetAsync(cacheET, key: key);
        }
        #endregion

    }
}
