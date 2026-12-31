using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.Repository;
using Mc.Mall.Repository.PageBuild;
using Mc.Mall.Service.ContractModel;
using Mc.Util;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 首页管理
    /// </summary>
    public class PageService
    {
        #region 仓储
        private static PageJsonRepo pageJsonRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PageJsonRepo>(); }
        }
        private static PageJsonDraftRepo pageDraftJsonRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PageJsonDraftRepo>(); }
        }
        private static IndexPageRepo indexPageRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<IndexPageRepo>(); }
        }
        private static IndexPageDraftRepo indexPageDraftRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<IndexPageDraftRepo>(); }
        }
        private static IndexNavigatorRepo indexNavigatorRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<IndexNavigatorRepo>(); }
        }
        private static IndexNavigatorDraftRepo indexNavigatorDraftRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<IndexNavigatorDraftRepo>(); }
        }
        private static CustomPageItemRepo customPageItemRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<CustomPageItemRepo>();
            }
        }
        private static RowHtmlRepo rowHtmlRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<RowHtmlRepo>();
            }
        }
        private static MallRepo mallRepo = new MallRepo();
        /// <summary>
        /// 主题色
        /// </summary>
        private static ThemeConfigRepository themeConfigRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ThemeConfigRepository>();
            }
        }
        #endregion

        public static async Task<Tuple<string, string>> GetPageJson(GetPageJsonRequest request)
        {
            var timing = "";
            var begin = DateTime.Now;
            //getcache
            var cacheET = await Cache.IndexPageJsonCache.Instance.GetAsync(request.MallID, request.Platform, request.PageType, request.AppId);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (cacheET != null && !string.IsNullOrEmpty(cacheET.Json))
            {
                return new Tuple<string, string>(cacheET.Json, timing);
            }

            //setdb
            var model = await pageJsonRepo.Get(request.MallID, request.PageType, request.Platform, request.AppId);
            timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (model != null && !string.IsNullOrEmpty(model.Json))
            {
                //setcache
                var newCacheET = Mc.Util.ModelConverter.ConvertObject<Entity.PageBuild.PageJson, CacheEntity.Page.PageJson_CE>(model);
                await Cache.IndexPageJsonCache.Instance.SetAsync(newCacheET);
                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                begin = DateTime.Now;

                return new Tuple<string, string>(model.Json, timing);
            }

            return null;
        }

        #region 获取通用json数据
        /// <summary>
        /// 获取通用json数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<string, string>> GetPageJsonV2(long mallID, long pageID)
        {
            var timing = "";
            var begin = DateTime.Now;
            //getcache
            string key = $"getPattern{mallID}_{pageID}";
            var cacheET = await Cache.IndexPageJsonCache.Instance.GetAsync(key: key);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (cacheET != null && !string.IsNullOrEmpty(cacheET.Json))
            {
                return new Tuple<string, string>(cacheET.Json, timing);
            }

            //setdb
            var model = await pageDraftJsonRepo.Get(mallID, pageID);
            timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (model != null && !string.IsNullOrEmpty(model.Json))
            {
                //setcache
                var newCacheET = Mc.Util.ModelConverter.ConvertObject<Entity.PageBuild.PageJson, CacheEntity.Page.PageJson_CE>(model);
                await Cache.IndexPageJsonCache.Instance.SetAsync(newCacheET, key: key);
                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                begin = DateTime.Now;

                return new Tuple<string, string>(model.Json, timing);
            }

            return null;
        }
        #endregion

        #region 获取电商json数据
        /// <summary>
        /// 获取通用json数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<string, string>> GetShoppingMallPageJsonV2(long mallID)
        {
            var timing = "";
            var begin = DateTime.Now;
            var cacheET = await Cache.IndexPageJsonCache.Instance.GetAsync(mallID, PlatForm.None,PageType.ShoppingIndex);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (cacheET != null && !string.IsNullOrEmpty(cacheET.Json))
            {
                return new Tuple<string, string>(cacheET.Json, timing);
            }

            //setdb
            var model = await pageJsonRepo.Get(mallID, PageType.ShoppingIndex, PlatForm.None, "");
            timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (model != null && !string.IsNullOrEmpty(model.Json))
            {
                //setcache
                var newCacheET = Mc.Util.ModelConverter.ConvertObject<Entity.PageBuild.PageJson, CacheEntity.Page.PageJson_CE>(model);
                await Cache.IndexPageJsonCache.Instance.SetAsync(newCacheET);
                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                begin = DateTime.Now;

                return new Tuple<string, string>(model.Json, timing);
            }

            return null;
        }

        public static async Task<Tuple<string,string>> GetShoppingDefaultPageJson(long mallID,string defaultJson)
        {
            var timing = "";
            var begin = DateTime.Now;
            var cacheET = await Cache.IndexPageJsonCache.Instance.GetAsync(mallID, PlatForm.None, PageType.ShoppingIndex,appId:"shoppingdefault");
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (cacheET != null && !string.IsNullOrEmpty(cacheET.Json))
            {
                return new Tuple<string, string>(cacheET.Json, timing);
            }

            if (!string.IsNullOrEmpty(defaultJson))
            {
                //setcache
                var newCacheET = new CacheEntity.Page.PageJson_CE()
                {
                    AppId = "shoppingdefault",
                    PageType = PageType.ShoppingIndex,
                    PlatForm = PlatForm.None,
                    MallID = mallID,
                    Json = defaultJson
                };
                await Cache.IndexPageJsonCache.Instance.SetAsync(newCacheET);
                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                begin = DateTime.Now;

                return new Tuple<string, string>(defaultJson, timing);
            }

            return null;
        }

        #endregion

        #region 获取付费会员JSON数据
        /// <summary>
        /// 获取通用json数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<string, string>> GetVipMemberPageJsonV2(long mallID)
        {
            var timing = "";
            var begin = DateTime.Now;
            var cacheET = await Cache.IndexPageJsonCache.Instance.GetAsync(mallID, PlatForm.None, PageType.VipMember);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (cacheET != null && !string.IsNullOrEmpty(cacheET.Json))
            {
                return new Tuple<string, string>(cacheET.Json, timing);
            }

            //setdb
            var model = await pageJsonRepo.Get(mallID, PageType.VipMember, PlatForm.None, "");
            timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (model != null && !string.IsNullOrEmpty(model.Json))
            {
                //setcache
                var newCacheET = Mc.Util.ModelConverter.ConvertObject<Entity.PageBuild.PageJson, CacheEntity.Page.PageJson_CE>(model);
                await Cache.IndexPageJsonCache.Instance.SetAsync(newCacheET);
                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                begin = DateTime.Now;

                return new Tuple<string, string>(model.Json, timing);
            }

            return null;
        }

        #endregion

        /// <summary>
        /// 获取页面数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<HomeModel>> GetPage(GetPageJsonRequest request)
        {
            ResponseModel<HomeModel> response = new ResponseModel<HomeModel>();
            response.Data = new HomeModel();
            IndexPage indexPage = await indexPageRepo.GetByMallID(request.MallID, request.Platform, request.PageType);
            if (indexPage == null)
            {
                response.Code = -1;
                response.Message="找不到页面数据，请检查是否已配置页面数据";
                return response;
            }
            response.Data.IndexPage = ModelConverter.ConvertObject<IndexPage, IndexPageModel>(indexPage);

            var customHtml = await GetCustomHtmls(indexPage);
            var rowHtml = await GetRowHtmls(indexPage);
            var bottomHtml = await GetBottomMenuHtmls(indexPage);
            response.Data.HtmlList = GetAllItemHtmlList(indexPage, rowHtml, customHtml, bottomHtml);

            if (response.Code == Convert.ToInt32(Code.CodeEnum.Success))
            {
                //indexPage 获取商场名称
                if (response.Data.IndexPage == null)
                {
                    response.Code = Convert.ToInt32(Code.CodeEnum.MallNotExistOrNormal);
                    response.Message = "商场不存在或已被冻结";
                }
                var mallName = response.Data.IndexPage.MallName;
                if (string.IsNullOrWhiteSpace(mallName))
                {
                    var mall = await mallRepo.GetAsync(x => x.ID == request.MallID && x.Status == Enum.Status.Normal);
                    if (mall != null)
                    {
                        response.Data.IndexPage.MallName = mall.Name;
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// 自定义组件 Html
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private static async Task<Dictionary<long, string>> GetCustomHtmls(IndexPage page)
        {
            var idList = page.PageItemList.Where(t => t.PageAsse == PageAsse.Custom).Select(t => t.PageAsseID).ToList();
            var htmlList = await customPageItemRepo.GetListAsync(t => t.MallID == page.MallID && (t.UsedForType == 0 || t.UsedForType == (int)page.PageType) && idList.Contains(t.ID) && t.Status != Status.Deleted);
            var htmlDic = htmlList.ToDictionary(k => k.ID, v => v.Css + v.Html + v.Js);
            return htmlDic;
        }
        /// <summary>
        /// 根据mid 、平台ID（阿里、非阿里）、页面类型（首页、个人中心）查找 rowList
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private static async Task<List<Entity.PageBuild.RowHtml>> GetRowHtmls(IndexPage page)
        {
            var rowList = await rowHtmlRepo.GetListAsync(t => t.MallID == page.MallID && t.PlatForm == page.PlatForm && t.PageType == page.PageType && t.Status != Status.Deleted);
            return rowList;
        }

        /// <summary>
        /// 获取底部菜单的Html
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        //private async Task<List<string>> GetBottomMenuHtmls(long mallID, PlatForm platForm = PlatForm.WeiXin, PageType pt = PageType.IndexPage)
        private static async Task<List<string>> GetBottomMenuHtmls(IndexPage page)
        {
            if (page.BottomMenu == null)
            {
                return new List<string>();
            }
            //var idList = page.PageItemList.Where(t => t.PageAsse == PageAsse.Custom).Select(t => t.PageAsseID).ToList();
            var rowList = await rowHtmlRepo.GetListAsync(t => t.MallID == page.MallID && t.PlatForm == page.PlatForm && t.PageType == page.PageType && t.PageAsse == PageAsse.BottomMenu && page.BottomMenu.PageAsseID == t.PageAsseID && t.Status == Status.Normal);
            var htmlList = rowList.Select(x => x.HtmlCode).ToList();
            return htmlList;
        }

        /// <summary>
        /// 获取所有组件的Html
        /// </summary>
        /// <param name="page"></param>
        /// <param name="itemHtmlList"></param>
        /// <param name="cusHtmlDic"></param>
        /// <returns></returns>
        private static List<string> GetAllItemHtmlList(IndexPage page, List<Entity.PageBuild.RowHtml> rowHtmlList, Dictionary<long, string> cusHtmlDic, List<string> bottomHtmlList)
        {
            var index = 0;
            var allHtmlList = new List<string>();
            if (page.PageItemList != null && page.PageItemList.Count > 0)
            {
                foreach (var pageItem in page.PageItemList)
                {
                    if (pageItem.PageAsse == PageAsse.Custom)
                    {
                        if (cusHtmlDic.ContainsKey(pageItem.PageAsseID))
                        {
                            allHtmlList.Add(cusHtmlDic[pageItem.PageAsseID]);
                        }
                    }
                    else
                    {
                        Entity.PageBuild.RowHtml rowHtml = rowHtmlList.FirstOrDefault(x => x.PageAsse == pageItem.PageAsse && x.PageAsseID == pageItem.PageAsseID);
                        if (rowHtml != null && !string.IsNullOrWhiteSpace(rowHtml.HtmlCode))
                        {
                            allHtmlList.Add(rowHtml.HtmlCode);
                        }
                    }
                }
            }

            if (bottomHtmlList != null && bottomHtmlList.Count > 0)
            {
                foreach (var bottom in bottomHtmlList)
                {
                    if (!string.IsNullOrWhiteSpace(bottom))
                    {
                        allHtmlList.Add(bottom);
                    }
                }
            }

            return allHtmlList;
        }


        #region 获取侧边栏配置的商场定位数据
        /// <summary>
        /// 获取侧边栏配置的商场定位数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> GetNavigatorJson(GetPageJsonRequest request)
        {
            var result = new ResponseModel<string>();
            #region 只有首页与自定义才会有配置侧边栏
            if (request.PageID.HasValue && request.PageID.Value>0)
            {
                // 查看缓存中是否存在，存在则直接取缓存  不存在则查数据库 然后存缓存
                var jsonResult = await GetMallListJsonByPageID(mallID: request.MallID, pageID: request.PageID.Value);
                if(jsonResult!=null)
                {
                    if(jsonResult.Item1.Equals("2"))
                    {
                        result.Code = 0;
                        result.Message = jsonResult.Item2;
                        return result;
                    }
                    result.Data = jsonResult.Item1;
                    return result;
                }
                return result;
            }
            else
            {
                if(request.PageType == PageType.IndexPage)
                {
                    // 查看缓存中是否存在，存在则直接取缓存  不存在则查数据库 然后存缓存

                    #region 如果是首页且包含商场侧边栏,则取出商场定位相关信息
                    var jsonResult = await GetMallListJson(request: request);
                    if(jsonResult==null)
                    {
                        #region 等于null 说明后台没有配置参数的数据 暂不支持支付宝
                        if (!string.IsNullOrEmpty(request.AppId))
                        {
                            request.AppId = "";
                            jsonResult = await GetMallListJson(request: request);
                            if (jsonResult.Item1.Equals("2"))
                            {
                                result.Code = 0;
                                result.Message = jsonResult.Item2;
                                return result;
                            }
                            result.Data = jsonResult.Item1;
                            return result;
                        }
                        #endregion
                    }
                    else
                    {
                        if (jsonResult.Item1.Equals("2"))
                        {
                            result.Code = 0;
                            result.Message = jsonResult.Item2;
                            return result;
                        }
                        result.Data = jsonResult.Item1;
                        return result;
                    }
                    #endregion
                }
            }
            #endregion

            return result;
        }
        #endregion

        #region 转换为需要的数据
        /// <summary>
        /// 转换为需要的数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="navigatorStr">配置的商场信息</param>
        /// <returns></returns>

        private static async Task<ResponseModel<List<PageLocation>>> ChangeContent(long mallID,string navigatorStr)
        {
            var result = new ResponseModel<List<PageLocation>>();
            try
            {
                var mallIDList = new List<long>();
                var sideBarContentList = JsonConvert.DeserializeObject<List<PageLocation>>(navigatorStr);
                if(sideBarContentList!=null && sideBarContentList.Count>0)
                {
                    foreach(var item in sideBarContentList)
                    {
                        mallIDList.AddRange(item.Mall.Select(o => o.MallId).ToList());
                    }
                }
                if(!mallIDList.Contains(mallID))
                {
                    #region 配置的商场不包含当前商场，所以需要查询当前商场信息
                    var mallEn = await mallRepo.GetMallByID(mallID: mallID);
                    if(mallEn!=null && mallEn.ID>0)
                    {
                        #region 拼接当前商场定位信息
                        var mallLocationEn = new MallLocation();
                        mallLocationEn.IsShow = false;
                        mallLocationEn.Location = new LocationModel() { Latitude = mallEn.Location.latitude, Longitude = mallEn.Location.longitude };
                        mallLocationEn.MallId = mallEn.ID;
                        mallLocationEn.MallName = mallEn.Name;
                        var mallLocationList = new List<MallLocation>();
                        mallLocationList.Add(mallLocationEn);
                        #endregion

                        var cityMallEn=sideBarContentList.Find(x => x.City == mallEn.City);
                        if(cityMallEn==null)
                        {
                            sideBarContentList.Add(new PageLocation()
                            {
                                City= mallEn.City,
                                Mall= mallLocationList
                            });
                        }
                        else
                        {
                            cityMallEn.Mall.Add(mallLocationEn);
                        }
                    }
                    #endregion
                }
                result.Data = sideBarContentList;
                result.Code = 1;
            }
            catch
            {
                result.Code = 2;
                result.Message = "侧边栏商场ID配置异常,请联系管理员";
            }
            return result;

        }

        #endregion

        #region 获取通用PageID得到的json数据
        /// <summary>
        /// 获取通用json数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<Tuple<string, string>> GetMallListJsonByPageID(long mallID, long pageID)
        {
            var timing = "";
            var begin = DateTime.Now;
            //getcache
            string key = $"getMallNavigator{mallID}_{pageID}";
            var cacheValueStr = await Cache.IndexPageJsonCache.Instance.GetMallListJson(key: key);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (!string.IsNullOrEmpty(cacheValueStr))
            {
                return new Tuple<string, string>(cacheValueStr, timing);
            }

            #region 查询数据库取
            var navigatorID = await indexPageDraftRepo.GetNavigatorID(mallID: mallID, pageID: pageID);
            if (navigatorID > 0)
            {
                #region 查询导航栏设置
                var navigatorEn = await indexNavigatorDraftRepo.GetByID(id: navigatorID);
                if (navigatorEn != null)
                {
                    if (navigatorEn.SideBar.HasValue)
                    {
                        var sideBarContent = "";
                        if (navigatorEn.SideBar.Value == PageSideBar.Style3)
                        {
                            sideBarContent = navigatorEn.SideBarContent;
                        }
                        else if (navigatorEn.SideBar.Value == PageSideBar.Style4)
                        {
                            sideBarContent = navigatorEn.SideBarStyle4Content;
                        }
                        if (!string.IsNullOrEmpty(sideBarContent))
                        {
                            #region 转换并得到坐标
                            var pageMallLocationResult= await ChangeContent(mallID: mallID, navigatorStr: sideBarContent);

                            timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
                            begin = DateTime.Now;//
                            if (pageMallLocationResult.Code==1 && pageMallLocationResult.Data!=null && pageMallLocationResult.Data.Count>0)
                            {
                                await Cache.IndexPageJsonCache.Instance.SetMallListJson(pageMallLocationResult.Data.ToJson(), key: key);
                                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                                begin = DateTime.Now;
                                return new Tuple<string, string>(pageMallLocationResult.Data.ToJson(), timing);
                            }
                            if(pageMallLocationResult.Code ==2)
                            {
                                return new Tuple<string, string>("2", pageMallLocationResult.Message);
                            }
                            #endregion
                        }
                    }
                }
                #endregion
            }
            #endregion

            return null;
        }
        #endregion

        #region 获取通过传入的参数得到的Json数据
        /// <summary>
        /// 获取通过传入的参数得到的Json数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        private static async Task<Tuple<string, string>> GetMallListJson(GetPageJsonRequest request)
        {
            #region 先查询Cache
            var timing = "";
            var begin = DateTime.Now;
            //getcache  
            var key = Cache.IndexPageJsonCache.Instance.GetMallJsonKey(mallId: request.MallID, platForm: request.Platform,
                                                                       pageType: request.PageType, appId: request.AppId);
            var cacheValueStr = await Cache.IndexPageJsonCache.Instance.GetMallListJson(key: key);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (!string.IsNullOrEmpty(cacheValueStr))
            {
                return new Tuple<string, string>(cacheValueStr, timing);
            }
            #endregion

            #region Cache中不存在

            #region 查发布的PageJson数据
            var pageJsonEn = await pageJsonRepo.GetEntityBy(mallID: request.MallID, pageType: request.PageType, 
                                                             platForm: request.Platform, appId: request.AppId);
            if(pageJsonEn == null || pageJsonEn.ID < 1)
            {
                // 没找到说明 没有配置此参数的页面数据
                return null;
            }
            #endregion

            #region 去找对应页面配置数据
            string mallJson = "";
            var indexPageEn = await indexPageRepo.GetPage(pageID: pageJsonEn.PageID);
            if(indexPageEn != null && indexPageEn.PageItemList!=null && indexPageEn.PageItemList.Count>0)
            {
                var pageItemEn = indexPageEn.PageItemList.Find(x => x.PageAsse == PageAsse.Navigator);
                if(pageItemEn!=null)
                {
                    var navigatorID = pageItemEn.PageAsseID;
                    if(navigatorID>0)
                    {
                        var navigatorEn = await indexNavigatorRepo.GetByID(id: navigatorID);
                        if(navigatorEn!=null)
                        {
                            if (navigatorEn.SideBar.HasValue)
                            {
                                var sideBarContent = "";
                                if (navigatorEn.SideBar.Value == PageSideBar.Style3)
                                {
                                    sideBarContent = navigatorEn.SideBarContent;
                                }
                                else if (navigatorEn.SideBar.Value == PageSideBar.Style4)
                                {
                                    sideBarContent = navigatorEn.SideBarStyle4Content;
                                }
                                if (!string.IsNullOrEmpty(sideBarContent))
                                {
                                    #region 转换并得到坐标
                                    var pageMallLocationResult = await ChangeContent(mallID: request.MallID, navigatorStr: sideBarContent);

                                    timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
                                    begin = DateTime.Now;//
                                    if (pageMallLocationResult.Code == 1 && pageMallLocationResult.Data != null && pageMallLocationResult.Data.Count > 0)
                                    {
                                        mallJson = pageMallLocationResult.Data.ToJson();                                        
                                    }
                                    if (pageMallLocationResult.Code == 2)
                                    {
                                        return new Tuple<string, string>("2", pageMallLocationResult.Message);
                                    }
                                    #endregion
                                }
                            }
                        }
                    }
                }
            }

            await Cache.IndexPageJsonCache.Instance.SetMallListJson(mallJson, key: key);
            timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
            begin = DateTime.Now;
            return new Tuple<string, string>(mallJson, timing);
            #endregion

            #endregion

        }
        #endregion

        #region 获取全局配置

        #region 通过ID获取数据
        /// <summary>
        /// 通过ID获取数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageID">草稿箱ID</param>
        /// <returns></returns>
        public static async Task<Tuple<string, string>> GetGlobalJsonByPageID(long mallID, long pageID)
        {
            var timing = "";
            var begin = DateTime.Now;
            //getcache
            string key = $"indexglobaljson:{mallID}_{pageID}";
            var cacheET = await Cache.IndexPageJsonCache.Instance.GetAsync(key: key);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (cacheET != null && !string.IsNullOrEmpty(cacheET.Json))
            {
                return new Tuple<string, string>(cacheET.Json, timing);
            }
            var timeFormat = new Newtonsoft.Json.Converters.IsoDateTimeConverter();
            timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            //setdb
            var model = await indexPageDraftRepo.GetGlobalJson(mallID, pageID);
            timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (model != null)
            {
                var modelJson = JsonConvert.SerializeObject(model, timeFormat);
                //setcache
                var newCacheET = new CacheEntity.Page.PageJson_CE()
                {
                    PageID = pageID,
                    MallID = mallID,
                    Json = modelJson
                };
                    //Mc.Util.ModelConverter.ConvertObject<Entity.PageBuild.PageJson, CacheEntity.Page.PageJson_CE>(model);

                await Cache.IndexPageJsonCache.Instance.SetAsync(newCacheET, key: key);
                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                begin = DateTime.Now;

                return new Tuple<string, string>(modelJson, timing);
            }

            return null;
        }
        #endregion

        #region 通过平台以及各个参数查询
        /// <summary>
        /// 通过平台以及各个参数查询
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public static async Task<Tuple<string, string>> GetGlobalJsonBySomeID(GetPageJsonRequest request)
        {
            #region 如果是电商 平台默认无，appID也无
            if(request.PageType == PageType.ShoppingIndex)
            {
                request.Platform = PlatForm.None;
                request.AppId = "";
            }
            #endregion
            #region 如果是云闪付 H5 口碑H5
            if (request.Platform == Enum.PlatForm.YunShanFuMini || 
                request.Platform == Enum.PlatForm.Ali || 
                request.Platform == Enum.PlatForm.WeiXin)
            {
                request.AppId = "";
            }
            #endregion
            #region 
            
            #endregion

            var timing = "";
            var begin = DateTime.Now;
            var key = Cache.IndexPageJsonCache.Instance.GetGlobalJsonKey(mallId: request.MallID, platForm: request.Platform, pageType: request.PageType, appId: request.AppId);
            var cacheET = await Cache.IndexPageJsonCache.Instance.GetAsync(key: key);
            timing += $"getcache:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (cacheET != null && !string.IsNullOrEmpty(cacheET.Json))
            {
                return new Tuple<string, string>(cacheET.Json, timing);
            }
            var timeFormat = new Newtonsoft.Json.Converters.IsoDateTimeConverter();
            timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            //setdb
            var model = await indexPageRepo.GetGlobalJson(mallID: request.MallID, platForm: request.Platform,
                                                          pageType: request.PageType, appId: request.AppId);
            timing += $"getdb:{(DateTime.Now - begin).TotalMilliseconds:N0}, ";
            begin = DateTime.Now;
            if (model != null)
            {
                var modelJson = JsonConvert.SerializeObject(model, timeFormat);
                //setcache
                var newCacheET = new CacheEntity.Page.PageJson_CE()
                {
                    PageID = request.PageID.HasValue ? request.PageID.Value : 0,
                    MallID = request.MallID,
                    PageType = request.PageType,
                    PlatForm = request.Platform,
                    AppId = request.AppId,
                    Json = modelJson
                };
                await Cache.IndexPageJsonCache.Instance.SetAsync(newCacheET, key: key);
                timing += $"setcache:{(DateTime.Now - begin).TotalMilliseconds:N0}";
                begin = DateTime.Now;

                return new Tuple<string, string>(modelJson, timing);
            }

            return null;

        }
        #endregion

        #endregion

        #region 获取主题色配置
        /// <summary>
        /// 获取主题色配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public static async Task<string> getThemeConfig(long mallID)
        {
            var themeKey = $"indexthemejson:{mallID}";
            var themeJson = await Cache.IndexPageJsonCache.Instance.GetThemeAsync(key: themeKey);
            if(!string.IsNullOrEmpty(themeJson))
            {
                return themeJson;
            }
            var themeConfig =await themeConfigRep.GetByMallID(mallID);
            if(themeConfig == null || themeConfig.ID<1)
            {
                return "";
            }
            var mallThemeJson = JsonConvert.SerializeObject(themeConfig);
            TimeSpan ts = TimeSpan.FromMinutes(5);
            await Cache.IndexPageJsonCache.Instance.SetMallThemeJson(mallThemeJson, themeKey, ts);
            return mallThemeJson;
        }
        #endregion
    }
}
