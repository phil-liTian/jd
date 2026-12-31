using Mc.Mall.Entity;
using Mc.Mall.Entity.Common;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using OPContractModel = Mc.OPService.ContractModel;
using OPCodeEnum = Mc.OPService.Code.CodeEnum;
using Mc.Mall.MP.Repository;
using Mc.Web.Util;

using Mc.Mall.Enum;
using System.Text.RegularExpressions;
using MongoDB.Driver;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class WeixinController : BaseController
    {
        #region 初始化

        private WeixinShareAppRepo weixinShareAppRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinShareAppRepo>();
            }
        }
        private WeixinMpConfigRepo weixinMpConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinMpConfigRepo>();
            }
        }

        private WeixinArticleTemplateRepo weixinArticleTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinArticleTemplateRepo>();
            }
        }

        private WeixinMaterialRepo weixinMaterialRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinMaterialRepo>();
            }
        }

        #endregion

        #region 系统功能url处理
        /// <summary>
        /// 是否有效url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        private bool IsURL(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }
            string checkUrl = @"((http|ftp|https)://)(([a-zA-Z0-9\._-]+\.[a-zA-Z]{2,6})|([0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}))(:[0-9]{1,4})*(/[a-zA-Z0-9\&%_\./-~-]*)?";
            var RegUrl = new Regex(checkUrl);
            return RegUrl.IsMatch(url);
        }

        /// <summary>
        /// 根据系统功能获得url
        /// </summary>
        /// <returns></returns>
        private string GetSysFuncURL(long mallID, ActivityType activityType)
        {
            string url = "";
            if (activityType == ActivityType.Mine)
            {
                url = WebConfig.SiteDomain_UserCenter + mallID + "/center";
            }
            else if (activityType == ActivityType.Map)
            {
                //url = Util.Common.SiteDomain_Lapp_Standard + "shop/map_p0?" + parasStandard + "&_activityName=" + Uri.EscapeDataString(ActivityType.Park.GetDesc() + "" + TargetPageType.Detail.GetDesc());
            }
            else if (activityType == ActivityType.BonusSearch)
            {
                url = WebConfig.SiteDomain_UserCenter + mallID + "/Point/List";
            }
            else if (activityType == ActivityType.MemberBenefits)
            {
                url = WebConfig.SiteDomain_UserCenter + mallID + "/Right/Privilege";
            }
            else if (activityType == ActivityType.CheckIn)
            {
                url = WebConfig.SiteDomain_UserCenter + mallID + "/Checkin/Detail";
            }
            else if (activityType == ActivityType.Notice)
            {
                url = WebConfig.SiteDomain_UserCenter + mallID + "/Notice/List";
            }
            else if (activityType == ActivityType.Park)
            {
                url = WebConfig.SiteDomain_Park + mallID;
            }
            else if (activityType == ActivityType.Wait)
            {
                url = WebConfig.SiteDomain_SPLapp + mallID + "/other/comingsoon";
            }
            else if (activityType == ActivityType.SelfIntegral)
            {
                url = WebConfig.SiteDomain_UserCenter + mallID + "/SelfIntegral";
            }
            return url;
        }

        ///根据页面类型获取url 
        private static string UrlCompile_SP(ActivityType type, TargetPageType viewType, long mallID, long? refID = null, string url = "", long? CategoryID = null, long? SubCategoryID = null)
        {
            var link = "javascript:void(0);";
            long cateID = CategoryID.HasValue ? CategoryID.Value : -1;
            long subCateID = SubCategoryID.HasValue ? SubCategoryID.Value : -1;

            string activityIndexUrl = WebConfig.SiteDomain_SPLapp + "{0}/promotion/index?t=1&orderF=5&IsNew=true";//活动根分类 0:mid
            string activityListUrl = WebConfig.SiteDomain_SPLapp + "{0}/promotion/list?t=1&cateID={1}&subCateID={2}&orderF=5&IsNew=true";//活动列表 0:mid
            string activityDetailUrl = WebConfig.SiteDomain_SPLapp + "{0}/activity/detail?id={1}";//活动详情
            string promotionIndexUrl = WebConfig.SiteDomain_SPLapp + "{0}/promotion/index?t=2&orderF=5&IsNew=true";//优惠根分类
            string promotionListUrl = WebConfig.SiteDomain_SPLapp + "{0}/promotion/list?t=2&cateID={1}&subCateID={2}&orderF=5&IsNew=true";//优惠列表
            string promotionDetailUrl = WebConfig.SiteDomain_SPLapp + "{0}/promotion/detail?id={1}";//优惠详情
            string shopListUrl = WebConfig.SiteDomain_SPLapp + "{0}/shop/list";//商户列表
            string shopDetailUrl = WebConfig.SiteDomain_SPLapp + "{0}/shop/detail?id={1}&_st_type={1}";//商户详情
            string resShopListUrl = WebConfig.SiteDomain_SPLapp + "{0}/food/list";//餐饮商户列表
            string tuanIndexUrl = WebConfig.SiteDomain_SPLappTuan + "{0}/tuan/index";
            string tuanListUrl = WebConfig.SiteDomain_SPLappTuan + "{0}/tuan/index?cid={1}";
            string tuanDetailUrl = WebConfig.SiteDomain_SPLappTuan + "{0}/tuan/detail?tid={1}";
            string movieListUrl = WebConfig.SiteDomain_SPLappMovie + "{0}";
            string movieDetailUrl = WebConfig.SiteDomain_SPLappMovie + "{0}/Movie/MovieShopDetail?shopID={1}";

            if (viewType == TargetPageType.List)
            {
                switch (type)
                {
                    case ActivityType.Activity:
                        if (cateID == -1)
                        {//根分类
                            link = string.Format(activityIndexUrl, mallID);
                        }
                        else
                        {
                            link = string.Format(activityListUrl, mallID, cateID, subCateID);
                        }
                        break;
                    case ActivityType.Promotion:
                        if (cateID == -1)
                        {//根分类
                            link = string.Format(promotionIndexUrl, mallID);
                        }
                        else
                        {
                            link = string.Format(promotionListUrl, mallID, cateID, subCateID);
                        }
                        break;
                    case ActivityType.Shop:
                        link = string.Format(shopListUrl, mallID);
                        break;
                    case ActivityType.ResShop:
                        link = string.Format(resShopListUrl, mallID);
                        break;
                    case ActivityType.MallGroupon://团购
                        if (cateID == -1)
                        {//根分类
                            link = string.Format(tuanIndexUrl, mallID);
                        }
                        else
                        {
                            link = string.Format(tuanListUrl, mallID, cateID);
                        }
                        break;
                    case ActivityType.Movie:
                        link = string.Format(movieListUrl, mallID, cateID);
                        break;
                    default:
                        break;
                }
            }
            else if (viewType == TargetPageType.Detail)
            {
                switch (type)
                {
                    case ActivityType.Activity:
                        link = string.Format(activityDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.Promotion:
                        link = string.Format(promotionDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.Shop:
                        link = string.Format(shopDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.ResShop:
                        link = string.Format(shopDetailUrl, mallID);
                        break;
                    case ActivityType.MallGroupon:
                        link = string.Format(tuanDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.Movie:
                        link = string.Format(movieDetailUrl, mallID, refID.Value);

                        break;
                    default:
                        break;
                }
            }
            else if (viewType == TargetPageType.WebView)
            {
                link = url;
            }
            else if (viewType == TargetPageType.Link)
            {
                link = url;
            }
            return link;
        }

        #endregion

        #region 图文素材管理

        /// <summary>
        /// 素材列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinTemplateList)]
        public async Task<ActionResult> ArticleTemplateList(long mallID, string jsFunc, int pn = 1, int pageSize = 10)
        {
            var count = await weixinArticleTemplateRepo.GetCount(mallID);
            var list = await weixinArticleTemplateRepo.GetList(mallID, pn, pageSize);
            ViewBag.List = list;
            ViewBag.Count = count;

            var pager = new Pager().GetJumper(pn, pageSize, (int)count, "pagination");
            ViewBag.pager = pager;

            return View();
        }

        [CheckPermission(PermissionList.WeixinTemplateList)]
        public async Task<ActionResult> ArticleTemplateModal(long mallID, string jsFunc, int pn = 1, int pageSize = 10)
        {
            var count = await weixinArticleTemplateRepo.GetCount(mallID);
            ViewBag.List = await weixinArticleTemplateRepo.GetList(mallID, pageIndex: pn, pageSize: pageSize);
            ViewBag.Count = count;
            var pager = new Pager().GetJumper(pn, pageSize, (int)count, "pagination");
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 编辑素材
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinTemplateEdit)]
        public async Task<ActionResult> ArticleTemplateEdit(long mallID, long? id, bool? isFromMenuEdit, bool? isBack = false)
        {
            WeixinArticleTemplate model = null;
            if (id.HasValue)
            {
                model = await weixinArticleTemplateRepo.Get(id.Value);
            }
            ViewBag.Model = model ?? new WeixinArticleTemplate { MallID = mallID };

            if (isFromMenuEdit == null)
            {
                ViewBag.isFromMenuEdit = false;
            }
            else
            {
                ViewBag.isFromMenuEdit = isFromMenuEdit;
            }
            ViewBag.isBack = isBack;
            return View();
        }

        /// <summary>
        /// 保存素材
        /// </summary>
        /// <param name="menuID"></param>
        /// <param name="colIndex">列序号，起始为0</param>
        /// <param name="rowIndex">行序号，如果为null则按钮为主菜单按钮,否则为子菜单按钮</param>
        /// <param name="button"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.WeixinTemplateEdit)]
        public async Task<ActionResult> DoArticleTemplateSave(long? id, long? mallID, string articleList)
        {
            var flag = false;
            dynamic data = null;
            try
            {
                var articles = MakeWeixinArticlesByArticleString(mallID, articleList);

                ValidateDoArticleTemplateSave(mallID, id, articles);

                await ValidateWeixinAuthorizerStatus(mallID);

                var model = new WeixinArticleTemplate()
                {
                    MallID = mallID.Value,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name,
                    ArticleList = articles
                };

                //上传图文素材到微信公众号
                var wxArticlePublishModel = UploadArticleTemplateToWeixin(model);

                // 设置发布结果信息
                SetArticlePublishResultInfo(model, wxArticlePublishModel);

                // 保存到db
                await weixinArticleTemplateRepo.InsertAsync(model);

                flag = true;
                data = model;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, data = data });
        }

        private List<WeixinArticle> MakeWeixinArticlesByArticleString(long? mallID, string articleString)
        {
            var weixinArticles = JsonConvert.DeserializeObject<List<WeixinArticle>>(articleString);

            // url及title处理
            foreach (var t in weixinArticles)
            {
                if (t.TargetPageType == TargetPageType.Link)
                {
                    t.Url = GetSysFuncURL(mallID.Value, t.Type);
                }

                if (t.Title != null)
                {
                    t.Title = t.Title.Replace("\n", "").Replace("\r", "");
                }
            }

            return weixinArticles;
        }

        private void ValidateDoArticleTemplateSave(long? mallID, long? id, List<WeixinArticle> list)
        {
            if (!mallID.HasValue)
            {
                throw new ArgumentException("缺少mallID参数");
            }

            if (id.HasValue && id.Value > 0)
            {
                throw new ArgumentException("不支持修改操作");
            }

            if (!list.Any())
            {
                throw new ArgumentException("保存失败，至少需要添加一条图文消息");
            }

            foreach (var article in list)
            {
                if (article.TargetPageType == TargetPageType.WebView && !IsURL(article.Url))
                {
                    throw new ArgumentException("无效url，标题：" + article.Title);
                }
            }
        }

        private async Task ValidateWeixinAuthorizerStatus(long? mallID)
        {
            long masterMallID = await weixinShareAppRepo.GetMasterMallID(mallID.Value);
            var authorizerStatus = await weixinMpConfigRepo.GetAuthorizerStatus(masterMallID);
            if (authorizerStatus == 0)
            {
                throw new Exception("未配置微信公众账号");
            }
        }

        private OPContractModel.WxArticlePublishModel UploadArticleTemplateToWeixin(WeixinArticleTemplate model)
        {
            var articles = MakeWeixinArticlesByEntity(model);
            var request = new OPContractModel.UploadNewsRequest()
            {
                MallID = model.MallID,
                ArticleList = articles,
                TimeOut = 20000
            };
            var wxArticlePublishResponse = Mc.OPService.Client.APIClient.GetInstance.CreateDraftAndPublishArticle(request);

            // 失败则直接返回
            if (wxArticlePublishResponse.Code != OPCodeEnum.Success)
            {
                throw new Exception(wxArticlePublishResponse.Message);
            }

            return wxArticlePublishResponse.Data;
        }

        private List<OPContractModel.Article> MakeWeixinArticlesByEntity(WeixinArticleTemplate model)
        {
            if (model.ArticleList.Exists(t => string.IsNullOrWhiteSpace(t.Thumb)))
            {
                throw new Exception("请上传图片");
            }

            var wxArticles = new List<OPContractModel.Article>() { };
            model.ArticleList.ForEach(t =>
            {
                var src = ImageUtility.GetPhotoByUrl(t.Thumb);
                var url = UrlCompile_SP(t.Type, t.TargetPageType, model.MallID, t.RefID, url: t.Url, CategoryID: t.CategoryID, SubCategoryID: t.SubCategoryID);

                wxArticles.Add(new OPContractModel.Article()
                {
                    Title = t.Title,
                    Url = url,
                    PicUrl = src,
                    Description = t.Abstract
                });
            });

            return wxArticles;
        }

        private void SetArticlePublishResultInfo(WeixinArticleTemplate model, OPContractModel.WxArticlePublishModel wxArticlePublishModel)
        {
            if (wxArticlePublishModel == null)
            {
                return;
            }

            model.DraftMediaID = wxArticlePublishModel.DraftMediaID;
            model.PublishID = wxArticlePublishModel.PublishID;
            model.PublishStatus = wxArticlePublishModel.PublishStatus;
            model.PublishResultTime = DateTime.Now;
            model.WxMediaID = wxArticlePublishModel.MediaID;
        }

        /// <summary>
        /// 删除素材
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.WeixinTemplateEdit)]
        public async Task<ActionResult> DoArticleTemplateDel(long? mallID, long id)
        {
            var flag = true;
            try
            {
                var entity = await weixinArticleTemplateRepo.GetAsync(id);
                if (entity == null)
                {
                    return Json(new { success = false, err = "数据不存在！" });
                }
                if (entity.PublishStatus == 1)
                {
                    return Json(new { success = false, err = "发布中无法删除！" });
                }

                await weixinArticleTemplateRepo.DeleteAsync(id, entity);

                if (!string.IsNullOrEmpty(entity.WxMediaID))
                {
                    //删除微信上的图文
                    var req = new OPContractModel.DeleteNewsRequest()
                    {
                        MallID = entity.MallID,
                        MediaID = entity.WxMediaID
                    };
                    Mc.OPService.Client.APIClient.GetInstance.DeleteArticle(req);
                }
            }
            catch (Exception ex)
            {
                flag = false;
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 获取一条多图文素材
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> DoArticleTemplateGet(long id)
        {
            var flag = true;
            dynamic data = null;
            try
            {
                var model = await weixinArticleTemplateRepo.Get(id);
                if (model != null && model.ArticleList != null)
                {
                    foreach (var item in model.ArticleList)
                    {
                        var src = ImageUtility.GetPhotoByUrl(item.Thumb, 300, 1, PhotoResizeTypeEnum.WidthBase);
                        item.Thumb = string.IsNullOrEmpty(src) ? WebConfig.DefaultSrcFullAddr : src;
                    }

                }
                data = model;
                return Json(new { success = flag, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        #region 微信素材管理

        /// <summary>
        /// 所有微信素材，整合了图文图片等种类素材
        /// </summary>
        [CheckPermission(PermissionList.WeixinTemplateList)]
        public ActionResult MaterialAllList()
        {
            return View();
        }

        [CheckPermission(PermissionList.WeixinTemplateList)]
        public async Task<ActionResult> WeixinMaterialModal(long mallID, string type, string jsFunc, string keyword = "", int pn = 1, int pageSize = 10)
        {
            long count;
            count = await weixinMaterialRepo.CountAsync(t => t.MallID == mallID && t.Type == type && t.Title.Contains(keyword) && t.Status == Status.Normal);
            var list = await weixinMaterialRepo.GetList(mallID, type, keyword, pn, pageSize);
            ViewBag.List = list;
            ViewBag.Count = count;
            ViewBag.keyword = keyword;

            var pager = new Pager().GetJumper(pn, pageSize, (int)count, "pagination");
            ViewBag.pager = pager;

            return View();
        }

        [HttpPost]
        public async Task<JsonResult> WeixinMaterialGet(long mallID, long id)
        {
            var flag = false;
            try
            {
                var model = await weixinMaterialRepo.GetAsync(mallID, id);
                if (model != null)
                {
                    flag = true;
                    model.SourceUrl = ImageUtility.GetPhotoByUrl(model.SourceUrl, 300, 1, PhotoResizeTypeEnum.WidthBase);
                }
                return Json(new { success = flag, data = model });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [CheckPermission(PermissionList.WeixinTemplateList)]
        public async Task<ActionResult> WeixinMaterialList(long mallID, string type, string jsFunc, int pn = 1, int pageSize = 10)
        {
            long count;
            count = await weixinMaterialRepo.CountAsync(t => t.MallID == mallID && t.Type == type && t.Status == Status.Normal);
            var list = await weixinMaterialRepo.GetList(mallID, type, "", pn, pageSize);
            ViewBag.List = list;
            ViewBag.Count = count;

            var pager = new Pager().GetJumper(pn, pageSize, (int)count, "pagination");
            ViewBag.pager = pager;

            return View();
        }

        [CheckPermission(PermissionList.WeixinTemplateEdit)]
        public async Task<ActionResult> WeixinMaterialEdit(long mallID, string type, long? id, bool? isFromMenuEdit, bool? isBack = false)
        {
            WeixinMaterial model = null;
            if (id.HasValue)
            {
                model = await weixinMaterialRepo.GetAsync(t => t.ID == id && t.Type == type && t.Status == Status.Normal);
            }
            ViewBag.Model = model ?? new WeixinMaterial { MallID = mallID, Type = type };

            if (isFromMenuEdit == null)
            {
                ViewBag.isFromMenuEdit = false;
            }
            else
            {
                ViewBag.isFromMenuEdit = isFromMenuEdit;
            }
            ViewBag.isBack = isBack;
            return View();
        }

        [CheckPermission(PermissionList.WeixinTemplateEdit)]
        public async Task<JsonResult> WeixinMaterialDoEdit(long MallID, string type, long ID, string title, string sourceUrl)
        {
            WeixinMaterial model = new WeixinMaterial
            {
                MallID = MallID,
                Type = type,
                ID = ID,
                Title = title,
                SourceUrl = sourceUrl
            };

            var types = new string[] { "image" };

            var err = "";
            var flag = false;
            dynamic data = null;
            try
            {
                #region check
                if (!types.Contains(type))
                {
                    throw new Exception("type参数有误：" + type);
                }
                if (string.IsNullOrEmpty(model.Title))
                {
                    throw new Exception("标题不能为空");
                }
                if (string.IsNullOrEmpty(model.SourceUrl))
                {
                    throw new Exception("请上传素材");
                }
                #endregion

                WeixinMaterial originModel = null;
                var mediaID_del = "";
                if (model.ID > 0)
                {
                    originModel = await weixinMaterialRepo.GetAsync(model.MallID, type, model.ID);
                    if (originModel == null)
                    {
                        throw new Exception($"找不到素材:{model.ID}");
                    }
                    mediaID_del = originModel.Media_id;
                }


                //上传到微信
                var fullSourceUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(model.SourceUrl);
                var wxRes = await UploadMaterialToWeixin(model.MallID, fullSourceUrl, mediaID_del);
                if (wxRes.Code != OPCodeEnum.Success)
                {
                    throw new Exception("上传到微信失败:" + wxRes.Message);
                }

                //保存
                var now = DateTime.Now;
                if (model.ID > 0)
                {
                    originModel.Title = model.Title;
                    originModel.SourceUrl = model.SourceUrl;
                    originModel.Media_id = wxRes.Data.MediaID;
                    originModel.Url = wxRes.Data.Url;

                    originModel.UpdateTime = now;
                    originModel.Updator = Identity.CMSUser.Name;
                    originModel.UpdatorID = Identity.CMSUser.ID;

                    await weixinMaterialRepo.UpdateOneAsync(t => t.ID == model.ID && t.Status == Status.Normal, originModel);
                }
                else
                {
                    model.Media_id = wxRes.Data.MediaID;
                    model.Url = wxRes.Data.Url;

                    model.CreateTime = now;
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.UpdateTime = now;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdatorID = Identity.CMSUser.ID;

                    await weixinMaterialRepo.InsertAsync(model);
                }


                flag = true;
                data = model;
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return Json(new { success = flag, data = data, err = err });
        }

        private async Task<OPContractModel.ResponseModel<OPContractModel.UploadForeverMediaModel>> UploadMaterialToWeixin(long mallID, string sourceUrl, string mediaID_Removed)
        {
            //删除旧素材
            if (!string.IsNullOrEmpty(mediaID_Removed))
            {
                var wxRes_Del = await Mc.OPService.Client.APIClient.GetInstance.DeleteForeverMediaAsync(new OPContractModel.DeleteForeverMediaRequest
                {
                    MallID = mallID,
                    MediaID = mediaID_Removed
                });
            }

            //上传新素材
            var wxRes = await Mc.OPService.Client.APIClient.GetInstance.UploadForeverMediaAsync(new OPContractModel.UploadForeverMediaRequest
            {
                MallID = mallID,
                FileURL = sourceUrl
            });

            return wxRes;
        }

        [HttpPost]
        [CheckPermission(PermissionList.WeixinTemplateEdit)]
        public async Task<ActionResult> WeixinMaterialDoDel(long mallID, long id)
        {
            var flag = false;
            var err = "";
            try
            {
                var entity = await weixinMaterialRepo.GetAsync(mallID, id);
                if (entity != null)
                {
                    await weixinMaterialRepo.DeleteAsync(id, entity);

                    //删除微信图文
                    var wxRes_Del = await Mc.OPService.Client.APIClient.GetInstance.DeleteForeverMediaAsync(new OPContractModel.DeleteForeverMediaRequest
                    {
                        MallID = entity.MallID,
                        MediaID = entity.Media_id
                    });
                    flag = true;
                }
                else
                {
                    err = "数据不存在！";
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
            return Json(new { success = flag, err = err });
        }

        #endregion

        #region  微信分享
        /// <summary>
        /// 获取微信分享
        /// </summary>
        /// <returns></returns>
        ////[CheckPermission(PermissionList.WeixinQRScanRecordList)]
        public ActionResult WeiXinShare(string weixinRelay)
        {

            WeixinRelay weixin = new WeixinRelay();
            if (!string.IsNullOrEmpty(weixinRelay))
            {
                weixin = JsonConvert.DeserializeObject<WeixinRelay>(weixinRelay, settings);
            }

            ViewBag.weixinRelay = weixin;

            return View();
        }

        #endregion
    }
}