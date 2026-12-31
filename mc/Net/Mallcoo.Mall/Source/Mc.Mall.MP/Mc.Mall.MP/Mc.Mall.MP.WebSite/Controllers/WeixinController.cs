using Mc.Mall.Entity;
using Mc.Mall.Entity.Common;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OPContractModel = Mc.OPService.ContractModel;
using OPCodeEnum = Mc.OPService.Code.CodeEnum;
using Mc.Mall.MP.Repository;
using Mc.Web.Util;
using MongoDB.Repository;
using Mc.Mall.Enum;
using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class WeixinController : BaseController
    {
        #region 初始化

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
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

        private WeixinPayMpRepo weixinPayMpRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinPayMpRepo>();
            }
        }

        private WeixinSalutatorysInfoRepo weixinSalutatorysInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinSalutatorysInfoRepo>();
            }
        }

        private WeixinArticleTemplateRepo weixinArticleTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinArticleTemplateRepo>();
            }
        }

        private WeixinMenuRepo weixinMenuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinMenuRepo>();
            }
        }

        private WeixinTextRepo weixinTextRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinTextRepo>();
            }
        }

        private WeixinKeywordsInfoRepo weixinKeywordsInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinKeywordsInfoRepo>();
            }
        }

        private WeixinDefaultReplyInfoRepo weixinDefaultReplyInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WeixinDefaultReplyInfoRepo>();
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

        #region 微信菜单

        #region 菜单列表
        /// <summary>
        /// 微信菜单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinMenuList)]
        public ActionResult MenuList()
        {
            return View();
        }

        /// <summary>
        /// 菜单列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinMenuList)]
        public async Task<ActionResult> MenuListView(long mallId, string name, WeixinMenuPubStatus? pubStatus, DateTime? pubStartTime, DateTime? pubEndTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            long count = 0;

            ViewBag.WeixinMenuList = await weixinMenuRepo.GetList(mallId, name, pubStatus, pubStartTime, pubEndTime, pageIndex, pageSize);
            count = await weixinMenuRepo.GetCount(mallId, name, pubStatus, pubStartTime, pubEndTime);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View();
        }
        #endregion

        #region 编辑菜单
        /// <summary>
        /// 微信3x5菜单管理
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinMenuEdit)]
        public async Task<ActionResult> MenuEdit(long? menuID, long? mallID, long? shopID)
        {
            if (mallID.HasValue == false)
            {
                Util.CommonBLL.GotoError(1, "mallID参数为空");
                return null;
            }

            WeixinMenu menu = null;
            if (menuID.HasValue)
            {
                menu = await weixinMenuRepo.Get(menuID.Value);

            }
            else
            {
                menu = new WeixinMenu() { MallID = mallID.Value };
            }

            TransferMiniprogram(menu);

            ViewBag.WeixinMenu = menu;

            //获取小程序列表
            ViewBag.MallMiniprograms = GetMallMiniprograms(mallID.Value);

            return View();
        }

        /// <summary>
        /// 获取小程序列表
        /// </summary>
        private List<Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel> GetMallMiniprograms(long mallID)
        {
            var list = new List<Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppModel>();
            var req = new Mallcoo.LiteApp.Service.ContractModel.DTO.GetWxMiniAppRequest
            {
                MallID = mallID
            };
            var result = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(req);
            if (result.Code == Mallcoo.LiteApp.Code.ApiReponseCode.Success)
            {
                list = result.Data;
            }
            return list;
        }

        private void TransferMiniprogram(WeixinMenu menu)
        {
            if (menu == null || menu.ButtonList == null)
            {
                return;
            }

            foreach (var button in menu.ButtonList)
            {
                //一级菜单
                if (button.CmsType == "miniprogram" && button.Miniprogram == null && (button.sub_button == null || button.sub_button.Count == 0))
                {
                    button.Miniprogram = new MiniprogramWeixinButton()
                    {
                        IsThird = true,
                    };
                }

                //二级菜单
                if (button.sub_button != null && button.sub_button.Count > 0)
                {
                    foreach (var subButton in button.sub_button)
                    {
                        if (subButton.CmsType == "miniprogram" && subButton.Miniprogram == null)
                        {
                            subButton.Miniprogram = new MiniprogramWeixinButton()
                            {
                                IsThird = true,
                            };
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 根据按钮Type构造微信菜单按钮
        /// </summary>
        /// <param name="button"></param>
        private void UpdateMenuButtonCmsType(WeixinButton button)
        {
            switch (button.Type)
            {
                case "view":
                    button.CmsType = "url";
                    break;
                case "click":
                    if (button.Key.StartsWith("text|"))
                    {
                        button.RefID = long.Parse(button.Key.Replace("text|", ""));
                        button.CmsType = "text";
                    }
                    else if (button.Key.StartsWith("article|"))
                    {
                        button.RefID = long.Parse(button.Key.Replace("article|", ""));
                        button.CmsType = "article";
                    }
                    else if (button.Key.StartsWith("material|"))
                    {
                        button.RefID = long.Parse(button.Key.Replace("material|", ""));
                        button.CmsType = "image";
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 从微信api获取当前菜单
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private List<WeixinButton> GetMenuFromMP(long mallID, long? shopID)
        {
            var req = new OPService.ContractModel.GetMenuRequest()
            {
                MallID = mallID
            };
            var res = Mc.OPService.Client.APIClient.GetInstance.GetMenu(req);

            List<WeixinButton> buttonList = new List<WeixinButton>();
            if (res != null && res.Code == OPCodeEnum.Success)
            {
                if (res.Data == null)
                {
                    return null;
                }
                buttonList = JsonConvert.DeserializeObject<List<WeixinButton>>(JsonConvert.SerializeObject(res.Data));
            }
            if (buttonList != null)
            {
                foreach (var item in buttonList)
                {
                    UpdateMenuButtonCmsType(item);
                    item.MenuStatus = 1;
                    if (item.sub_button != null)
                    {
                        foreach (var subitem in item.sub_button)
                        {
                            UpdateMenuButtonCmsType(subitem);
                            subitem.MenuStatus = 1;
                        }
                    }
                }
            }
            return buttonList;
        }

        /// <summary>
        /// 检查菜单输入项
        /// </summary>
        private bool ValidMenu(List<WeixinButton> list, out string err, int menuLevel = 1)
        {
            var flag = true;
            err = "";

            var dict = new Dictionary<string, string>() {
                {"list","列表" },
                {"detail","详情" },
                {"url","无效URL" },
                {"sysfunc","系统功能" },
                {"text","文本消息" },
                {"article","图文消息" },
                {"custom","事件类型" },
                {"miniprogram","小程序" },
            };

            foreach (var button in list)
            {
                switch (button.CmsType)
                {
                    case "list"://列表
                        flag = button.ActivityType.HasValue;
                        break;

                    case "detail"://详情
                        flag = button.ActivityType.HasValue;
                        if (flag && button.RefID == 0)
                        {
                            err = "请选择活动/优惠等详情！";
                            flag = false;
                        }
                        break;

                    case "url"://链接
                        flag = IsURL(button.Url);
                        err = $"无效URL！";
                        break;

                    case "sysfunc"://系统功能
                        flag = button.ActivityType.HasValue;
                        break;

                    case "text"://文本
                        flag = !string.IsNullOrWhiteSpace(button.Text);
                        err = $"请填写文本消息！";
                        break;

                    case "article"://图文
                        flag = (button.RefID > 0);
                        break;

                    case "image"://图片
                        flag = (button.RefID > 0);
                        break;

                    case "custom"://事件
                        flag = !string.IsNullOrWhiteSpace(button.Type);
                        break;

                    case "miniprogram"://小程序
                        var mini = button.Miniprogram;
                        if (mini == null)
                        {
                            flag = false;
                            err = "小程序参数有误！";
                        }
                        else if (mini.IsThird)
                        {
                            //第三方小程序
                            if (string.IsNullOrEmpty(button.appid))
                            {
                                flag = false;
                                err = "请输入小程序appid！";
                            }
                            else if (string.IsNullOrEmpty(button.pagepath))
                            {
                                flag = false;
                                err = "请输入小程序路径！";
                            }
                            else if (!IsURL(button.Url))
                            {
                                flag = false;
                                err = "小程序备用网址无效URL！";
                            }
                        }
                        else
                        {
                            //本商场小程序
                            if (mini.LinkType == 1 && mini.ActivityType == null)
                            {
                                flag = false;
                                err = "请选择小程序的功能！";
                            }
                            else if (mini.LinkType == 2 && (!IsURL(mini.InnerUrl) || !mini.InnerUrl.ToLower().StartsWith("https")))
                            {
                                flag = false;
                                err = "小程序的自定义链接无效！";
                            }
                        }
                        break;

                    default:
                        flag = false;
                        err = "请选择按钮响应方式";
                        break;
                }


                if (!flag)
                {
                    var prefix = (menuLevel == 2) ? "二级菜单" : "菜单";
                    err += $"{prefix}：{button.Name}";
                    break;
                }
            }

            return flag;
        }

        /// <summary>
        /// 保存按钮
        /// </summary>
        /// <param name="menuID"></param>
        /// <param name="buttonList">菜单集合</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.WeixinMenuEdit)]
        [ValidateInput(false)]
        public async Task<ActionResult> DoMenuSave(long? menuID, long? mallID, string buttonList)
        {
            var flag = false;
            var err = "";
            dynamic data = null;
            try
            {
                var list = JsonConvert.DeserializeObject<List<WeixinButton>>(buttonList);
                if (list == null)
                {
                    list = new List<WeixinButton>();
                }

                //检查一级菜单
                var listLevel1 = list.Where(t => (t.sub_button == null || t.sub_button.Count == 0)).ToList();
                if (!ValidMenu(listLevel1, out err))
                {
                    return Json(new { success = false, err = err });
                }

                //检查二级菜单
                foreach (var button in list)
                {
                    if (!ValidMenu(button.sub_button, out err))
                    {
                        return Json(new { success = false, err = err });
                    }
                }

                //构造微信菜单按钮及保存文本
                foreach (var item in list)
                {
                    if (item.sub_button != null && item.sub_button.Count > 0)
                    {
                        UpdateMenuButtonType(item);
                        await SaveWeixinText(item);
                        foreach (var subItem in item.sub_button)
                        {
                            UpdateMenuButtonType(subItem);
                            await SaveWeixinText(subItem);
                        }
                    }
                    else
                    {
                        UpdateMenuButtonType(item);
                        await SaveWeixinText(item);
                    }
                }


                //保存
                var isAdd = !menuID.HasValue || menuID == 0;
                WeixinMenu menu = new WeixinMenu() { MallID = mallID.Value, Name = "微信3x5菜单" };
                BsonDocument oldomcc = null;
                if (!isAdd)
                {
                    menu = await weixinMenuRepo.Get(menuID.Value);
                    oldomcc = menu.ToBsonDocument();
                }
                menu.ButtonList = list;
                SetWeixinMenuURL(menu);
                SetWeixinMenuPagepath(menu);
                menu.UpdateTime = DateTime.Now;
                menu.UpdatorID = Identity.CMSUser.ID;
                menu.Updator = Identity.CMSUser.Name;
                if (isAdd)
                {
                    await weixinMenuRepo.InsertAsync(menu);
                }
                else
                {
                    await weixinMenuRepo.UpdateAsync(x => x.ID == menuID.Value, menu, oldomcc);
                }


                flag = true;
                data = menu;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, data = data });
        }

        private void SetWeixinMenuPagepath(WeixinMenu menu)
        {
            foreach (var button in menu.ButtonList)
            {
                //一级菜单
                if ((button.sub_button == null || button.sub_button.Count == 0) && button.CmsType == "miniprogram")
                {
                    SetButtonPagepath(button);
                    continue;
                }

                //二级菜单
                foreach (var sub in button.sub_button)
                {
                    if (sub.CmsType == "miniprogram")
                    {
                        SetButtonPagepath(sub);
                    }
                }
            }
        }
        /// <summary>
        /// 设置小程序 pagepath，本商场小程序pagepath规则为 pages/index/index?q=encode(url)，其中url是备用网址
        /// </summary>
        /// <param name="button"></param>
        private void SetButtonPagepath(WeixinButton button)
        {
            if (button.Miniprogram != null && !button.Miniprogram.IsThird)
            {
                var encodeUrl = HttpUtility.UrlEncode(button.Url);
                button.pagepath = $"pages/index/index?q={encodeUrl}";
            }
        }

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
        /// 保存并发布菜单到微信
        /// </summary>
        /// <param name="menuID"></param>
        /// <param name="buttonList"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DoMenuPub(long menuID)
        {
            var flag = true;
            string err = "";
            try
            {
                var menu = await weixinMenuRepo.Get(menuID);
                var oldEntity = menu.ToBsonDocument();

                if (await weixinMpConfigRepo.GetByMallID(menu.MallID, menu.ShopID) == null)
                {
                    throw new Exception("发布失败,请先配置公共账号,再发布菜单");
                }
                var list = new List<OPContractModel.MenuButton>();

                //从菜单中查所有开启的按钮
                if (menu.ButtonList == null || menu.ButtonList.Count(t => t.MenuStatus == 1) == 0)
                {
                    return Json(new { success = false, err = "发布失败,没有任何开启的按钮，请确认" });
                }

                var buttonListFor = menu.ButtonList.Where(m => m.MenuStatus == 1).ToList();
                foreach (var item in buttonListFor)
                {
                    if (item.MenuStatus == 1)
                    {
                        var newSub = item.sub_button.Where(m => m.MenuStatus == 1).ToList();
                        item.sub_button = newSub;
                        var itemStr = Newtonsoft.Json.JsonConvert.SerializeObject(item);
                        list.Add(Newtonsoft.Json.JsonConvert.DeserializeObject<OPContractModel.MenuButton>(itemStr));
                    }
                }
                //发布到微信
                var req = new OPContractModel.PublishMenuRequest()
                {
                    MallID = menu.MallID,
                    buttonList = list
                };
                var res = Mc.OPService.Client.APIClient.GetInstance.PublishMenu(req);
                if (res == null || res.Code != OPCodeEnum.Success)
                {
                    flag = false;
                    err = res.Message + ";" + res.Code;
                }
                else
                {//发布成功
                    await weixinMenuRepo.SetMenuPublish(menuID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = flag, err = err });
        }

        #region 微信菜单 系统功能url处理

        /// <summary>
        /// 微信菜单 系统功能url处理
        /// </summary>
        private bool SetWeixinMenuURL(WeixinMenu menu)
        {
            if (menu.ButtonList == null)
            {
                return true;
            }

            var buttonList = menu.ButtonList.Where(t => (t.sub_button == null || t.sub_button.Count == 0))
                .Where(t => t.ActivityType.HasValue || (t.CmsType == "miniprogram" && !t.Miniprogram.IsThird)).ToList();
            foreach (var button in buttonList)
            {
                SetButtonUrl(menu.MallID, button);
            }

            var buttonListWithSub = menu.ButtonList.Where(t => t.sub_button != null).ToList();
            foreach (var button in buttonListWithSub)
            {
                var subList = button.sub_button.Where(s => s.ActivityType.HasValue || (s.CmsType == "miniprogram" && !s.Miniprogram.IsThird)).ToList();
                foreach (var sub in subList)
                {
                    SetButtonUrl(menu.MallID, sub, 2);
                }
            }

            return true;
        }

        private void SetButtonUrl(long mallID, WeixinButton button, int level = 1)
        {
            string url = null;

            switch (button.CmsType)
            {
                case "sysfunc":
                    url = GetSysFuncURL(mallID, button.ActivityType.Value);
                    break;

                case "list":
                    url = UrlCompile_SP(button.ActivityType.Value, TargetPageType.List, mallID, CategoryID: button.CategoryID, SubCategoryID: button.SubCategoryID);
                    break;

                case "detail":
                    url = UrlCompile_SP(button.ActivityType.Value, TargetPageType.Detail, mallID, refID: button.RefID);
                    break;

                case "miniprogram":
                    if (button.Miniprogram != null && !button.Miniprogram.IsThird)
                    {
                        if (button.Miniprogram.LinkType == 1)
                        {
                            url = GetSysFuncURL(mallID, button.Miniprogram.ActivityType.Value);
                        }
                        else if (button.Miniprogram.LinkType == 2)
                        {
                            url = button.Miniprogram.InnerUrl;
                        }
                    }
                    break;

                default:
                    return;
            }

            if (!string.IsNullOrWhiteSpace(url))
            {
                button.Url = url;
            }
            else
            {
                var tag = level == 2 ? "二级菜单" : "菜单";
                throw new Exception($"无法转换为有效URL！{tag}：{button.Name}");
            }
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

        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="menuID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.WeixinMenuEdit)]
        public async Task<ActionResult> DoMenuDel(long menuID, long mallID)
        {
            var flag = true;
            string err = "";
            try
            {
                var entity = await weixinMenuRepo.GetAsync(menuID);
                if (entity != null)
                {
                    await weixinMenuRepo.DeleteAsync(menuID, entity);
                }
                else
                {
                    flag = false;
                    return Json(new { success = flag, err = "数据不存在！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = flag, err = err });
        }

        #endregion

        #region 编辑菜单V2（使用系统功能组件）

        /// <summary>
        /// 微信3x5菜单管理
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinMenuEdit)]
        public async Task<ActionResult> MenuEditV2(long? menuID, long? mallID, long? shopID)
        {
            if (mallID.HasValue == false)
            {
                Util.CommonBLL.GotoError(1, "mallID参数为空");
                return null;
            }

            WeixinMenu menu = null;
            if (menuID.HasValue)
            {
                menu = await weixinMenuRepo.Get(menuID.Value);
            }
            else
            {
                //var buttonList = GetMenuFromMP(mallID.Value, shopID);
                //menu = new WeixinMenu() { MallID = mallID.Value, ButtonList = buttonList };
                menu = new WeixinMenu() { MallID = mallID.Value };
            }
            ViewBag.WeixinMenu = menu;
            return View();
        }

        public async Task<ActionResult> MenuCopyV2(long copyMenuID)
        {
            var menu = await weixinMenuRepo.Get(copyMenuID);
            WeixinMenu newMenu = new WeixinMenu();
            newMenu.ButtonList = JsonConvert.DeserializeObject<List<WeixinButton>>(JsonConvert.SerializeObject(menu.ButtonList));
            ViewBag.WeixinMenu = newMenu;
            return View("MenuEditV2");
        }

        #endregion

        #region 复制菜单

        public async Task<ActionResult> MenuCopy(long copyMenuID)
        {
            var menu = await weixinMenuRepo.Get(copyMenuID);
            WeixinMenu newMenu = new WeixinMenu();
            newMenu.ButtonList = JsonConvert.DeserializeObject<List<WeixinButton>>(JsonConvert.SerializeObject(menu.ButtonList));

            TransferMiniprogram(newMenu);
            ViewBag.WeixinMenu = newMenu;

            //获取小程序列表
            ViewBag.MallMiniprograms = GetMallMiniprograms(menu.MallID);
            return View("MenuEdit");
        }

        /// <summary>
        /// 保存按钮
        /// </summary>
        /// <param name="menuID"></param>
        /// <param name="buttonList">菜单集合</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.WeixinMenuEdit)]
        public async Task<ActionResult> DoMenuSaveV2(long? menuID, long? mallID, string buttonList)
        {
            var flag = false;
            dynamic data = null;
            try
            {
                var list = JsonConvert.DeserializeObject<List<WeixinButton>>(buttonList);

                if (list != null && list.Count > 0)
                {
                    //检查一级菜单
                    var emptyList = list.Where(t => string.IsNullOrWhiteSpace(t.CmsType) && (t.sub_button == null || t.sub_button.Count == 0)).ToList();
                    if (emptyList.Count > 0)
                    {
                        return Json(new { success = flag, err = "请选择按钮响应方式！菜单：" + emptyList[0].Name });
                    }
                    //系统功能
                    var noATypeList = list.Where(t => t.CmsType == "sysfunc" && t.ActivityType.HasValue == false && (t.sub_button == null || t.sub_button.Count == 0)).ToList();
                    if (noATypeList.Count > 0)
                    {
                        return Json(new { success = flag, err = "请选择系统功能！菜单：" + noATypeList[0].Name });
                    }
                    //文本
                    var noTextList = list.Where(t => t.CmsType == "text" && string.IsNullOrWhiteSpace(t.Text) && (t.sub_button == null || t.sub_button.Count == 0)).ToList();
                    if (noTextList.Count > 0)
                    {
                        return Json(new { success = flag, err = "请填写文本消息！菜单：" + noTextList[0].Name });
                    }
                    //图文
                    var noArticleList = list.Where(t => t.CmsType == "article" && t.RefID == 0 && (t.sub_button == null || t.sub_button.Count == 0)).ToList();
                    if (noArticleList.Count > 0)
                    {
                        return Json(new { success = flag, err = "请选择图文消息！菜单：" + noArticleList[0].Name });
                    }
                    //事件
                    var noEventList = list.Where(t => t.CmsType == "custom" && string.IsNullOrWhiteSpace(t.Type) && (t.sub_button == null || t.sub_button.Count == 0)).ToList();
                    if (noEventList.Count > 0)
                    {
                        return Json(new { success = flag, err = "请选择事件类型！菜单：" + noEventList[0].Name });
                    }


                    //检查二级菜单
                    foreach (var item in list)
                    {
                        foreach (var subItem in item.sub_button)
                        {
                            if (string.IsNullOrWhiteSpace(subItem.CmsType))
                            {
                                return Json(new { success = flag, err = "请选择按钮响应方式！二级菜单：" + subItem.Name });
                            }
                            //列表
                            else if (subItem.CmsType == "list" && subItem.ActivityType.HasValue == false)
                            {
                                return Json(new { success = flag, err = "请选择列表！二级菜单：" + subItem.Name });
                            }
                            //详情
                            else if (subItem.CmsType == "detail" && subItem.ActivityType.HasValue == false)
                            {
                                return Json(new { success = flag, err = "请选择详情！二级菜单：" + subItem.Name });
                            }
                            //活动优惠详情
                            else if (subItem.CmsType == "detail" && subItem.RefID == 0)
                            {
                                return Json(new { success = flag, err = "请选择活动/优惠！二级菜单：" + subItem.Name });
                            }
                            //链接
                            else if (subItem.CmsType == "url" && IsURL(subItem.Url) == false)
                            {
                                return Json(new { success = flag, err = "无效URL！二级菜单：" + subItem.Name });
                            }
                            //系统功能
                            else if (subItem.CmsType == "sysfunc" && subItem.ActivityType.HasValue == false)
                            {
                                return Json(new { success = flag, err = "请选择系统功能！二级菜单：" + subItem.Name });
                            }
                            //文本
                            else if (subItem.CmsType == "text" && string.IsNullOrWhiteSpace(subItem.Text))
                            {
                                return Json(new { success = flag, err = "请选择文本消息！二级菜单：" + subItem.Name });
                            }
                            //图文
                            else if (subItem.CmsType == "article" && subItem.RefID == 0)
                            {
                                return Json(new { success = flag, err = "请选择图文消息！二级菜单：" + subItem.Name });
                            }
                            //事件
                            else if (subItem.CmsType == "custom" && string.IsNullOrWhiteSpace(subItem.Type))
                            {
                                return Json(new { success = flag, err = "请选择事件类型！二级菜单：" + subItem.Name });
                            }

                        }
                    }


                    foreach (var item in list)
                    {
                        if (item.sub_button != null && item.sub_button.Count > 0)
                        {
                            UpdateMenuButtonType(item);
                            await SaveWeixinText(item);
                            foreach (var subItem in item.sub_button)
                            {
                                UpdateMenuButtonType(subItem);
                                await SaveWeixinText(subItem);
                            }
                        }
                        else
                        {
                            UpdateMenuButtonType(item);
                            await SaveWeixinText(item);
                        }
                    }
                }

                var isAdd = !menuID.HasValue || menuID == 0;
                WeixinMenu menu = null;
                if (isAdd)
                {
                    menu = new WeixinMenu() { MallID = mallID.Value, Name = "微信3x5菜单" };
                    menu.ButtonList = list;
                    //系统功能菜单处理
                    SetWeixinMenuURL(menu);

                    menu.UpdatorID = Identity.CMSUser.ID;
                    menu.Updator = Identity.CMSUser.Name;
                    await weixinMenuRepo.InsertAsync(menu);
                }
                else
                {
                    menu = await weixinMenuRepo.Get(menuID.Value);
                    var oldomcc = menu.ToBsonDocument();

                    menu.ButtonList = list;
                    //系统功能菜单处理
                    SetWeixinMenuURL(menu);

                    menu.UpdateTime = DateTime.Now;
                    menu.UpdatorID = Identity.CMSUser.ID;
                    menu.Updator = Identity.CMSUser.Name;
                    await weixinMenuRepo.UpdateAsync(x => x.ID == menuID.Value, menu, oldomcc);
                }

                flag = true;
                data = menu;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, data = data });
        }
        #endregion

        /// <summary>
        /// 菜单回复内容预览
        /// </summary>
        /// <param name="cmsType">text or article</param>
        /// <param name="text">文本内容</param>
        /// <param name="refID">多图文id</param>
        /// <returns></returns>
        public async Task<ActionResult> ContentPreview(string cmsType, string text, long? refID)
        {
            ViewBag.CmsType = cmsType;
            if (cmsType == "article")
            {
                ViewBag.List = (await weixinArticleTemplateRepo.Get(refID.Value)).ArticleList;
            }
            else if (cmsType == "image")
            {
                ViewBag.WeixinMaterial = await weixinMaterialRepo.GetAsync(t => t.ID == refID.Value && t.Status == Status.Normal);
            }
            else if (cmsType == "text")
            {
                ViewBag.Text = text;
            }
            return View();
        }

        /// <summary>
        /// 预览
        /// </summary>
        /// <param name="menuID"></param>
        /// <param name="buttonList"></param>
        /// <returns></returns>
        public async Task<ActionResult> MenuPreview(long? menuID, string buttonList)
        {

            WeixinMenu menu = null;
            if (!string.IsNullOrEmpty(buttonList))
            {
                menu = new WeixinMenu() { Name = "微信菜单" };
                var list = JsonConvert.DeserializeObject<List<WeixinButton>>(buttonList);
                foreach (var item in list)
                {
                    UpdateMenuButtonType(item);
                    foreach (var subItem in item.sub_button)
                    {
                        UpdateMenuButtonType(subItem);
                    }
                }
                menu.ButtonList = list;
            }
            else if (menuID.HasValue && menuID > 0)
            {
                menu = await weixinMenuRepo.Get(menuID.Value);
            }
            ViewBag.WeixinMenu = menu;
            return View();
        }

        /// <summary>
        /// 根据按钮CmsType构造微信菜单按钮
        /// </summary>
        /// <param name="button"></param>
        private void UpdateMenuButtonType(WeixinButton button)
        {
            switch (button.CmsType)
            {
                case "url":
                case "sysfunc":
                case "list":
                case "detail":
                    button.Type = "view";
                    break;
                case "text":
                    button.Key = "text|" + button.RefID;
                    button.Type = "click";
                    button.Url = null;
                    break;
                case "article":
                    button.Key = "article|" + button.RefID;
                    button.Type = "click";
                    button.Url = null;
                    break;
                case "image":
                    button.Key = "material|" + button.RefID;
                    button.Type = "click";
                    button.Url = null;
                    break;
                case "custom":
                    button.Key = button.Type.ToLower();
                    break;
                case "miniprogram":
                    button.Type = "miniprogram";
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 更新或添加按钮返回的文本消息
        /// </summary>
        /// <param name="button"></param>
        private async Task SaveWeixinText(WeixinButton button)
        {

            switch (button.CmsType)
            {
                case "text":
                    {
                        //TODO:文本修改时会增加一条记录,需要删除策略 
                        WeixinText text = new WeixinText { Content = button.Text };
                        await weixinTextRepo.InsertAsync(text);
                        button.RefID = text.ID;
                        button.Key = "text|" + button.RefID;
                    }
                    break;

                default:
                    break;
            }
        }

        #endregion

        #region 微信关键字

        /// <summary>
        /// 关键字列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsList)]
        public ActionResult KeywordsList(long mallID)
        {
            return View();
        }

        /// <summary>
        /// 关键字列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsList)]
        public async Task<ActionResult> KeywordsListView(long mallId, DateTime? startTime, DateTime? endTime, Enum.Status? status, string keyword, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            var weixinKeywordsListList = await weixinKeywordsInfoRepo.GetList(mallId, startTime, endTime, status, keyword, pageIndex, pageSize);
            count = await weixinKeywordsInfoRepo.GetCount(mallId, startTime, endTime, status, keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.WeixinKeywordsListList = weixinKeywordsListList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 关键字新增/编辑-页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsEdit)]
        public async Task<ActionResult> KeywordsEdit(long mallID, long? id)
        {
            WeixinKeywordsInfo model = null;
            if (id.HasValue)//新增
            {
                model = await weixinKeywordsInfoRepo.GetAsync(id.Value);
            }
            ViewBag.Model = model ?? new WeixinKeywordsInfo();

            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="keywords">关键字,使用“,”间隔</param>
        /// <param name="cmsType"></param>
        /// <param name="refID"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsEdit)]
        [HttpPost]
        public async Task<ActionResult> DoKeywordsSave(long mallID, long? id, string keywords, string cmsType, long? refID, string text, string siglephototext)
        {
            var flag = false;
            dynamic data = null;
            try
            {
                var isAdd = !id.HasValue || id == 0;
                WeixinKeywordsInfo model = null;
                if (isAdd)
                {
                    model = new WeixinKeywordsInfo() { MallID = mallID };
                    await weixinKeywordsInfoRepo.InsertAsync(model);
                }
                else
                {
                    model = await weixinKeywordsInfoRepo.GetAsync(id.Value);
                }
                var oldomcc = model.ToBsonDocument();

                if (!string.IsNullOrEmpty(keywords))
                {
                    keywords = keywords.Replace('，', ',');
                    model.Keywords = keywords;
                    model.KeyWordsSplit = keywords.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                }


                model.CmsType = cmsType;
                model.Text = HttpUtility.UrlDecode(text);
                model.RefID = refID;
                //added by guojun at 20150428 增加单图文的摘要内容描述信息保存
                model.SiglePhotoText = HttpUtility.UrlDecode(siglephototext);

                await weixinKeywordsInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                flag = true;
                data = model;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, data = data });
        }

        /// <summary>
        /// 修改状态（正常，删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsEdit)]
        public async Task<ActionResult> KeywordsChangeStatus(long id, Enum.Status status)
        {
            var flag = false;

            try
            {
                var model = await weixinKeywordsInfoRepo.GetAsync(id);

                if (model != null)
                {
                    var oldomcc = model.ToBsonDocument();
                    model.Status = status;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await weixinKeywordsInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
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

        #region 微信默认回复

        /// <summary>
        /// 默认回复列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinDefaultReply)]
        public ActionResult DefaultReplyList(long mallID)
        {
            return View();
        }

        /// <summary>
        /// 默认回复列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinDefaultReply)]
        public async Task<ActionResult> DefaultReplyListView(long mallId, DateTime? startTime, DateTime? endTime, Enum.Status status, string keyword, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            var weixinDefaultReplyList = await weixinDefaultReplyInfoRepo.GetList(mallId, startTime, endTime, status, keyword, pageIndex, pageSize);
            count = await weixinDefaultReplyInfoRepo.GetCount(mallId, startTime, endTime, status, keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.WeixinDefaultReplyList = weixinDefaultReplyList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 默认回复新增/编辑-页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinDefaultReply)]
        public async Task<ActionResult> DefaultReplyEdit(long mallID, long? id)
        {
            WeixinDefaultReplyInfo model = await weixinDefaultReplyInfoRepo.GetDefaultReplyByMallID(mallID);
            ViewBag.Model = model ?? new WeixinDefaultReplyInfo();

            return View();
        }


        /// <summary>
        /// 保存默认回复
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="keywords">默认回复,使用“,”间隔</param>
        /// <param name="cmsType"></param>
        /// <param name="refID"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinDefaultReplyEdit)]
        [HttpPost]
        public async Task<ActionResult> DoDefaultReplySave(long mallID, long? id, string keywords, string cmsType, long? refID, string text, int status)
        {
            var flag = false;
            dynamic data = null;
            try
            {
                var isAdd = !id.HasValue || id == 0;
                WeixinDefaultReplyInfo model = null;
                if (isAdd)
                {
                    model = new WeixinDefaultReplyInfo() { MallID = mallID };
                    await weixinDefaultReplyInfoRepo.InsertAsync(model);
                }
                else
                {
                    model = await weixinDefaultReplyInfoRepo.GetAsync(id.Value);
                }
                var oldomcc = model.ToBsonDocument();

                if (!string.IsNullOrEmpty(keywords))
                {
                    keywords = keywords.Replace('，', ',');
                    model.DefaultReply = keywords;
                    model.DefaultReplySplit = keywords.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                }


                model.CmsType = cmsType;
                model.Text = HttpUtility.UrlDecode(text);
                model.RefID = refID;
                model.Status = (Enum.Status)status;


                await weixinDefaultReplyInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                flag = true;
                data = model;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, data = data });
        }

        /// <summary>
        /// 默认回复修改状态（正常，删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinDefaultReplyEdit)]
        public async Task<ActionResult> DefaultReplyChangeStatus(long id, Enum.Status status)
        {
            var flag = false;

            try
            {
                var model = await weixinDefaultReplyInfoRepo.GetAsync(id);
                var oldomcc = model.ToBsonDocument();

                if (model != null)
                {
                    model.Status = status;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await weixinDefaultReplyInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 微信欢迎词

        /// <summary>
        /// 欢迎词新增/编辑-页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinSalutatorys)]
        public async Task<ActionResult> SalutatorysEdit(long mallID, long? id)
        {
            WeixinSalutatorysInfo model = await weixinSalutatorysInfoRepo.GetSalutatorysByMallID(mallID);
            //if (id.HasValue)//新增
            //{
            //    model = WeixinSalutatorysBLL.Get(id.Value);
            //}
            ViewBag.Model = model ?? new WeixinSalutatorysInfo() { CmsType = "text" };

            Mc.Mall.Entity.Mall mall = await mallRepo.GetAsync(mallID);
            ViewBag.mall = mall;
            return View();
        }


        /// <summary>
        /// 保存欢迎词
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="keywords">欢迎词,使用“,”间隔</param>
        /// <param name="cmsType"></param>
        /// <param name="refID"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinSalutatorysEdit)]
        [HttpPost]
        public async Task<ActionResult> DoSalutatorysSave(long mallID, long? id, string keywords, string cmsType, long? refID, string text)
        {
            var flag = false;
            dynamic data = null;
            try
            {
                var isAdd = !id.HasValue || id == 0;
                WeixinSalutatorysInfo model = null;
                if (isAdd)
                {
                    model = new WeixinSalutatorysInfo() { MallID = mallID };
                }
                else
                {
                    model = await weixinSalutatorysInfoRepo.Get(id.Value);
                }
                var oldomcc = model.ToBsonDocument();

                if (!string.IsNullOrEmpty(keywords))
                {
                    keywords = keywords.Replace('，', ',');
                    model.Salutatorys = keywords;
                    model.SalutatorysSplit = keywords.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                }

                model.CmsType = cmsType;
                model.Text = HttpUtility.UrlDecode(text);
                model.RefID = refID;

                if (isAdd)
                {
                    await weixinSalutatorysInfoRepo.InsertAsync(model);
                }
                else
                {
                    await weixinSalutatorysInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                }
                flag = true;
                data = model;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag, data = data });
        }

        /// <summary>
        /// 删除欢迎词
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinSalutatorysEdit)]
        [HttpPost]
        public async Task<ActionResult> DelSalutatorys(long id)
        {
            var flag = false;
            try
            {
                var entity = await weixinSalutatorysInfoRepo.GetAsync(x => x.ID == id);
                if (entity != null)
                {
                    await weixinSalutatorysInfoRepo.DeleteAsync(id, entity);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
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

        #region 微信授权

        /// <summary>
        /// 微信回调view
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinMpConfigEdit)]
        public async Task<ActionResult> WeixinEmpower()
        {
            long mallID = long.Parse(string.IsNullOrEmpty(Request["mallID"]) ? "0" : Request["mallID"].ToString().Trim());
            if (mallID <= 0)
            {
                Util.CommonBLL.GotoError(1, "mallID参数为空");
                return null;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                Util.CommonBLL.GotoError(1, "此商场不存在或已冻结");
                return null;
            }
            var mallLogo = mall.Logo;

            #region Authrize
            var msg = "";
            string state = Request["state"];
            string auth_code = Request["auth_code"];

            //weixin auth
            if (state != MeituanController.StateKey && !string.IsNullOrWhiteSpace(auth_code))
            {
                msg = AuthrizeWeixin(mallID, auth_code);
            }

            //meituan auth
            if (state == MeituanController.StateKey)
            {
                msg = MeituanController.AuthrizeMeituan(mallID, this);
            }
            //taobao auth
            string taobaoAuthSuccess = Request["taobaoAuthSuccess"];
            if (!string.IsNullOrEmpty(taobaoAuthSuccess))
            {
                msg = taobaoAuthSuccess;
            }


            ViewBag.success = msg;
            #endregion

            #region Info
            //商场头像
            var defaultSrcPhoto = WebConfig.DefaultSrcFullAddr;
            var srcPhoto = ImageUtility.GetPhotoByUrl(mallLogo, 300, 1, PhotoResizeTypeEnum.WidthBase);
            srcPhoto = string.IsNullOrEmpty(srcPhoto) ? defaultSrcPhoto : srcPhoto;
            ViewBag.srcPhoto = srcPhoto;

            //共用公众号所在商场
            ViewBag.AppMallString = await WeixinShareAppBusiness.GetAppMallString(mallID);


            //微信授权信息
            var weixinMpConfig = await weixinMpConfigRepo.GetByMallID(mallID);
            ViewBag.WeixinMpConfig = weixinMpConfig ?? new WeixinMpConfig() { MallID = mallID };

            //美团授权信息
            ViewBag.meituanAuthInfoViewModel = await MeituanController.GetAuthInfo(mallID);

            //淘宝授权信息
            ViewBag.TaobaoAuthInfoViewModel = TaobaoController.GetAuthInfo(mallID);

            //招商银行授权信息
            ViewBag.CmbchinaAuthInfoViewModel = await CmbchinaController.GetAuthInfo(mallID); //new Models.CmbchinaAuthInfoViewModel(); //
            #endregion

            return View(); //授权成功 
        }

        /// <summary>
        /// 根据authcode获取授权
        /// </summary>
        private string AuthrizeWeixin(long mallID, string auth_code)
        {
            string msg = "";
            var req = new OPContractModel.GetAuthRequest()
            {
                MallID = Identity.MallID,
                authorization_code = auth_code,
                userID = Identity.CMSUser.ID,
                userName = Identity.CMSUser.Name
            };
            //授权成功将会更新WeixinMpConfig表
            var res = Mc.OPService.Client.APIClient.GetInstance.GetAccessTokenByAuthCode(req);
            if (res.Code != OPCodeEnum.Success)
            {
                msg = res.Message;
            }
            else
            {
                Response.Redirect("~/Weixin/WeixinEmpower/?mallID=" + mallID.ToString() + "&groupID=4");
            }
            return msg;
        }

        /// <summary>
        /// 添加公众号
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinMpConfigEdit)]
        public JsonResult AddEmpower(long mallID)
        {
            var redirect_uri = HttpUtility.UrlEncode($"{Request.Url.Scheme}://{Request.Url.Host}/Weixin/WeixinEmpower/?mallID={mallID}&groupID=4");
            string urlFormat = "https://mp.weixin.qq.com/cgi-bin/componentloginpage?component_appid={0}&pre_auth_code={1}&auth_type=1&redirect_uri=" + redirect_uri;
            string url = string.Empty;
            try
            {
                #region 获取预授权码pre_auth_code及第三方平台appid
                var res = Mc.OPService.Client.APIClient.GetInstance.GetPreAuthcode(new OPContractModel.GetPreAuthcodeRequest
                {
                    MallID = mallID
                });
                if (res.Code == OPCodeEnum.Success)
                {
                    //引导进入授权页面
                    url = string.Format(urlFormat, res.Data.OpenAppID, res.Data.pre_auth_code);
                }
                else
                {
                    return Json(new { success = false, err = res.Message });
                }
                #endregion
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true, url = url });
        }

        #region 支付公众号授权
        /// <summary>
        /// 添加支付公众号
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinPayMpEdit)]
        public JsonResult AddPayEmpower()
        {
            var redirect_uri = HttpUtility.UrlEncode($"{Request.Url.Scheme}://{Request.Url.Host}/Weixin/WeixinPayMPList/");
            string urlFormat = "https://mp.weixin.qq.com/cgi-bin/componentloginpage?component_appid={0}&pre_auth_code={1}&redirect_uri=" + redirect_uri;
            string url = string.Empty;
            try
            {
                #region 获取预授权码pre_auth_code及第三方平台appid
                var req = new OPContractModel.GetPreAuthcodeRequest();
                var res = Mc.OPService.Client.APIClient.GetInstance.GetPreAuthcode(req);
                if (res.Code == OPCodeEnum.Success)
                {
                    //引导进入授权页面
                    url = string.Format(urlFormat, res.Data.OpenAppID, res.Data.pre_auth_code, WebConfig.SiteDomain_Current);
                }
                else
                {
                    return Json(new { success = false, err = res.Message });
                }
                #endregion
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true, url = url });
        }


        /// <summary>
        /// 微信支付第三方授权列表，含回调处理
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinPayMpEdit)]
        public ActionResult WeixinPayMPList()
        {
            string authorization_code = Request["auth_code"];

            #region 授权后回调URI，得到授权码和过期时间
            string msg = "";
            if (!string.IsNullOrEmpty(authorization_code))
            {
                var req = new OPContractModel.GetPayAuthRequest()
                {
                    AuthorizationCode = authorization_code,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name
                };
                //授权成功将会更新WeixinMpConfig表
                var res = Mc.OPService.Client.APIClient.GetInstance.GetPayAccessTokenByAuthCode(req);
                if (res.Code != OPCodeEnum.Success)
                {
                    msg = res.Message;
                }
                else
                {
                    Response.Redirect("~/Weixin/WeixinPayMPList/");
                    return null;
                }
            }
            #endregion

            ViewBag.success = msg;
            return View();
        }


        /// <summary>
        /// 活动列表页面分页查询
        /// </summary>
        [CheckPermission(PermissionList.WeixinPayMpEdit)]
        public async Task<ActionResult> WeixinPayMPListView(Mc.Mall.Enum.Status? status, string appID, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;

            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            int isAuthorized = 1;

            ViewBag.SortFiled = sf;
            ViewBag.SortDirection = sd;
            ViewBag.List = await weixinPayMpRepo.GetList(status, appID, isAuthorized, sf, sd, pageIndex, pageSize);
            count = await weixinPayMpRepo.GetCount(status, appID, isAuthorized);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View();
        }

        #endregion

        #endregion

        #region 微信关键词回复

        /// <summary>
        /// 启用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeEnabledStatus(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await weixinKeywordsInfoRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();

                    model.Status = Mc.Mall.Enum.Status.Normal;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await weixinKeywordsInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 禁用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeDisabledStatus(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await weixinKeywordsInfoRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();

                    model.Status = Mc.Mall.Enum.Status.Freezed;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await weixinKeywordsInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// -删除
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.WeixinKeywordsEdit)]
        [HttpPost]
        public async Task<ActionResult> DeleteKeyWord(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await weixinKeywordsInfoRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();

                    model.Status = Mc.Mall.Enum.Status.Deleted;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await weixinKeywordsInfoRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        #endregion
    }
}