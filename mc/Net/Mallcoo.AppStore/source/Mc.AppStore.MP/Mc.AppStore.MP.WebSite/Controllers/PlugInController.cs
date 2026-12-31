using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;
using Mc.AppStore.Code;
using Mc.AppStore.MP.WebSite.Filters;
using Mc.AppStore.MP.WebSite.Util;
using Mc.AppStore.MP.Business;
using Mc.AppStore.Entity;
using Newtonsoft.Json;
using Mc.Mall.Code;
using Mc.Mall.MP.Business;
using Mc.AppStore.Enum;
using System.Text.RegularExpressions;
using System.IO;
using System.Drawing;
using Gma.QrCodeNet.Encoding;
using Mc.AppStore.MP.Repository;
using Mc.CardVoucher.Enum;

namespace Mc.AppStore.MP.WebSite.Controllers
{
    /// <summary>
    /// 插件管理
    /// </summary>
    public class PlugInController : BaseController
    {
        public  PlugInRepository plugInRepo = MongoDB.Repository.RepositoryContainer.Resolve<PlugInRepository>();

        #region 插件列表
        /// <summary>
        /// 插件列表（运营层）
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInList)]
        public async Task<ActionResult> List()
        {
            var config = await BasicConfigBusiness.GetFirst();
            ViewBag.PluginTypeList = config.PluginTypeList ?? new List<PluginType>();
            return View();
        }

        /// <summary>
        /// 插件列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<ActionResult> ListView(string name,string pluginTypeID, string twoPluginTypeID, PlugInStatus? status,string sortBy,string sortDir, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var result = await PlugInBusiness.GetPluginList(twoPluginTypeID, name, status, pluginTypeID,sortBy, sortDir, pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item1, jsFunc + "({0})");
            return View(result.Item2);
        }
        #endregion

        #region 插件关联操作
        /// <summary>
        /// 修改权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInEdit)]
        public async Task<JsonResult> UpdateRank(long id, int rank)
        {
            var plugIn = await PlugInBusiness.GetModelByID(id);
            if (plugIn == null)
            {
                return Json(new { success = false, message = "应用信息不存在" });
            }
            await PlugInBusiness.UpdatePlugInRank(id, rank);
            return Json(new { success = true });
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInEdit)]
        public async Task<JsonResult> UpdateStatus(long id, PlugInStatus status,string remark)
        {
            var plugIn = await PlugInBusiness.GetModelByID(id);
            if (plugIn == null)
            {
                return Json(new { success = false, message = "应用信息不存在" });
            }
            // 已有商场正在使用某插件，那该插件不能被禁用或删除,可下架,可启用
            if(status != PlugInStatus.OffLine && status != PlugInStatus.Normal)
            {
                if (await MallPlugInBusiness.PluginIsUsed(id))
                {
                    return Json(new { success = false, message = "操作失败，已有商场使用此应用！" });
                }
            }

            #region 添加修改日志
            var apLogs = new List<AppStoreOpLog>();
            apLogs.Add(new AppStoreOpLog
            {
                Field = nameof(plugIn.Status),
                FieldName = AppStoreOperatorField.PlugInStatus.GetDesc(),
                NewValue = status.GetDesc(),
                OldValue = plugIn.Status.GetDesc(),
                OperateTime = DateTime.Now,
                Operator = Identity.CMSUser.Name,
                OperatorID = Identity.CMSUser.ID,
                RefID = id,
                Module = AppStoreOperatorModule.Plugin
            });
            if (remark != plugIn.Remark)
            {
                apLogs.Add(new AppStoreOpLog
                {
                    Field = nameof(plugIn.Remark),
                    FieldName = AppStoreOperatorField.Remark.GetDesc(),
                    NewValue = remark,
                    OldValue = plugIn.Remark,
                    OperateTime = DateTime.Now,
                    Operator = Identity.CMSUser.Name,
                    OperatorID = Identity.CMSUser.ID,
                    RefID = id,
                    Module = AppStoreOperatorModule.Plugin
                });
            }

            await AppStoreOpLogBusiness.AddBatchAsync(apLogs);
            #endregion

            await PlugInBusiness.UpdatePlugInStatus(id, status,remark);
            
            return Json(new { success = true });
        }

        /// <summary>
        /// 批量变更应用状态
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<JsonResult> BatchUpdateStatus(List<long> ids, PlugInStatus status) {

            if (ids.Count>0) {
                foreach (var item in ids)
                {
                    await PlugInBusiness.UpdatePlugInStatus(item, status,"");
                }
            }
            return Json(new { success = true });
        }
        /// <summary>
        /// 插件新增/编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInEdit)]
        public async Task<ActionResult> Edit(long? id)
        {
            var config = await BasicConfigBusiness.GetFirst();
            var plugIn = new Plugin { Rank = 1, BuyDesc = config?.BuyToolTip ?? "请联系商务进行购买（400-620-3769）" };
            // 编辑
            if (id.HasValue)
            {
                plugIn = await PlugInBusiness.GetModelByID(id.Value);
            }
            //获取一级分类
            ViewBag.PluginTypeList = config.PluginTypeList.Where(x=>x.ParentID==null).ToList() ?? new List<PluginType>();
            return View(plugIn);
        }

        /// <summary>
        /// 获取二级分类
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInEdit)]
        public async Task<JsonResult> TwoPluginTypeList(string Id) 
        {
            var config = await BasicConfigBusiness.GetFirst();
            if (config == null)
            {
                return Json(new { code=-1,msg="配置不存在" });
            }
            var  d= config.PluginTypeList.Where(x => x.ParentID == Id).OrderBy(x=>x.Sort).ToList();
            return Json(new { code = 1,data=d,  msg = "ok" });
        }


        /// <summary>
        /// 插件添加或编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<JsonResult> DoSave(string postData, string desc)
        {

            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var apLogs = new List<AppStoreOpLog>();
                var opLog = new AppStoreOpLog() {
                    OperateTime = DateTime.Now,
                    Operator = Identity.CMSUser.Name,
                    OperatorID = Identity.CMSUser.ID,
                    Module = AppStoreOperatorModule.Plugin
                };

                var model = JsonConvert.DeserializeObject<Plugin>(postData);

                model.Description = desc;
                opLog.NewValue = JsonConvert.SerializeObject(model);
                Plugin plugIn = model;
                //if (model.ID > 0)
                //{
                //    plugIn = await PlugInBusiness.GetModelByID(model.ID);
                //    opLog.OldValue = JsonConvert.SerializeObject(plugIn);
                //    if(string.IsNullOrEmpty(plugIn.SerialNo))
                //    {
                //        plugIn.SerialNo = Guid.NewGuid().ToString().Replace("-", "");//刷数据
                //    }
                //}

                

                if (model.ID > 0)// 编辑
                {
                    plugIn = await PlugInBusiness.GetModelByID(model.ID);
                    if (string.IsNullOrEmpty(plugIn.SerialNo))
                    {
                        plugIn.SerialNo = Guid.NewGuid().ToString().Replace("-", "");//刷数据
                    }
                    opLog.OldValue = JsonConvert.SerializeObject(plugIn);

                    plugIn.PluginTypeName = model.PluginTypeName;
                    plugIn.PluginTypeID = model.PluginTypeID;
                    plugIn.Introduction = model.Introduction;
                    plugIn.BuyDesc = model.BuyDesc;
                    plugIn.PluginDeveloper = model.PluginDeveloper;
                    plugIn.FreeDays = model.FreeDays;
                    plugIn.Description = model.Description;
                    plugIn.Name = model.Name;
                    plugIn.Photo = model.Photo;
                    plugIn.Rank = model.Rank;
                    plugIn.Price = model.Price;
                    plugIn.RenewalPrice = model.RenewalPrice;
                    plugIn.SubPluginTypeID = model.SubPluginTypeID;
                    plugIn.SubPluginTypeName = model.SubPluginTypeName;
                    plugIn.PricingPattern = model.PricingPattern;
                    plugIn.QuantityUnit = model.QuantityUnit;
                    plugIn.RenewalQuantityUnit = model.RenewalQuantityUnit;
                    if (model.PricingPattern== AppStorePricingPattern.Interview) {
                        plugIn.Price = 0;
                        plugIn.RenewalPrice = 0;
                        plugIn.QuantityUnit = 0;
                        plugIn.RenewalQuantityUnit = 0;
                    }

                    // url变更需要同步更新商场已添加插件
                    if (plugIn.Url != model.Url)
                    {
                        var nurl = model.Url + (model.Url.Contains("?") ? "&" : "?") + "pluginID=" + model.ID;
                        if(nurl.ToLower().Contains("{mallid}"))
                        {
                            // 更新插件的url
                            var mallPluginList = await MallPlugInBusiness.GetMallPlugInListByPID(model.ID);
                            foreach (var mallPlugin in mallPluginList)
                            {
                                var newurl = Regex.Replace(nurl, "{mallid}", mallPlugin.MallID.ToString(), RegexOptions.IgnoreCase);
                                await MallPlugInBusiness.UpdateMallPlugInUrl(model.ID, newurl, mallPlugin.MallID);
                            }
                        }
                        else
                        {
                            await MallPlugInBusiness.UpdateMallPlugInUrl(model.ID, nurl);
                        }
                        #region 添加修改日志
                        
                        apLogs.Add(new AppStoreOpLog
                        {
                            Field = nameof(plugIn.Url),
                            FieldName = AppStoreOperatorField.MallPlugInStatus.GetDesc(),
                            NewValue = nurl,
                            OldValue = plugIn.Url + (plugIn.Url.Contains("?") ? "&" : "?") + "pluginID=" + model.ID,
                            OperateTime = DateTime.Now,
                            Operator = Identity.CMSUser.Name,
                            OperatorID = Identity.CMSUser.ID,
                            RefID = model.ID,
                            Module = AppStoreOperatorModule.Plugin
                        });
                        
                        #endregion
                    }
                    plugIn.IsExperienceQRCode = model.IsExperienceQRCode;
                    plugIn.ExperienceType = model.ExperienceType;
                    plugIn.AppletsAppID = model.AppletsAppID;
                    plugIn.AppletsAccountID = model.AppletsAccountID;
                    plugIn.AppletsUrl = model.AppletsUrl;
                    plugIn.CUrl = model.CUrl;
                    plugIn.Url = model.Url;
                    plugIn.AppletType = model.AppletType;
                    plugIn.ManualTitle = model.ManualTitle;
                    plugIn.ManualVersionTime = model.ManualVersionTime;
                    plugIn.ManualContent = model.ManualContent;
                    plugIn.UpdatorID = Identity.CMSUser.ID;
                    plugIn.Updator = Identity.CMSUser.Name;
                    plugIn.UpdateTime = DateTime.Now;
                    await PlugInBusiness.AddOrUpdate(plugIn, false);
                    opLog.RefID = plugIn.ID;
                    opLog.Field = "编辑应用";
                    apLogs.Add(opLog);
                }
                else
                {
                    plugIn.SerialNo = Guid.NewGuid().ToString().Replace("-", "");
                    plugIn.Status = PlugInStatus.Normal;
                    plugIn.Creator = Identity.CMSUser.Name;
                    plugIn.CreatorID = Identity.CMSUser.ID;
                    plugIn.CreateTime = DateTime.Now;
                    plugIn.UpdatorID = Identity.CMSUser.ID;
                    plugIn.Updator = Identity.CMSUser.Name;
                    plugIn.UpdateTime = DateTime.Now;
                    plugIn.PricingPattern = model.PricingPattern;
                    plugIn.QuantityUnit = model.QuantityUnit;
                    plugIn.RenewalQuantityUnit = model.RenewalQuantityUnit;
                    if (model.PricingPattern == AppStorePricingPattern.Interview)
                    {
                        plugIn.Price = 0;
                        plugIn.RenewalPrice = 0;
                        plugIn.QuantityUnit = 0;
                        plugIn.RenewalQuantityUnit = 0;
                    }
                    await PlugInBusiness.AddOrUpdate(plugIn);

                    opLog.Field = "新增应用";
                    opLog.FieldName = "";
                    opLog.RefID = plugIn.ID;
                    apLogs.Add(opLog);

                }
                await AppStoreOpLogBusiness.AddBatchAsync(apLogs);
                return Json(new { success = true, ID = plugIn.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region 搜索开发者
        /// <summary>
        /// 搜索开发者
        /// </summary>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        public async Task<JsonResult> SearchDeveloper(string searchKey)
        {

            var searchResult = await DeveloperInfoBusiness.GetDeveloperList(searchKey);
            return JsonResult(new
            {
                d = searchResult
            });
        }
        #endregion

        #region 插件展示
        /// <summary>
        /// 插件详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInDetail)]
        public async Task<ViewResult> Detail(long? mallID,long id = 31)
        {
            var plugIn = await PlugInBusiness.GetModelByID(id);
            return View(plugIn);
        }

        /// <summary>
        /// 插件市场
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PlugInManagementList)]
        public async Task<ActionResult> ManagementList()
        {
            var plugList = await PlugInBusiness.GetList();
            return View(plugList);
        }
        #endregion

        #region 申请信息
        [CheckPermission(PermissionList.ApplyList)]
        public ActionResult ApplyList()
        {
            return View();
        }

        public  async Task<ActionResult> ApplyListView(string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var applyList = await PlugInBusiness.GetAppInfoList(pageIndex, pageSize);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)applyList.Item1, jsFunc + "({0})");
            return View(applyList.Item2);
        }
        #endregion

        /// <summary>
        /// 下载二维码
        /// </summary>
        /// <param name="pluginID"></param>
        /// <param name="pluginName"></param>
        /// <param name="url"></param>
        /// <param name="width"></param>
        /// <returns></returns>
        public async Task<ActionResult> DownLoadImg(long pluginID,string pluginName,string url, int width=750)
        {
           
            try
            {
                var plugin = await plugInRepo.GetAsync(t=>t.ID == pluginID);
                if (plugin != null)
                {
                    var contentUrl = "";
                    if (plugin.ExperienceType == ExperienceType.H5 && plugin.CUrl != "")
                    {
                        contentUrl = plugin.CUrl;
                    }
                    else if (plugin.ExperienceType == ExperienceType.Applets && plugin.AppletsUrl != "")
                    {
                        contentUrl = WebConfig.SiteDomain_MP + "m/appstore/home/experience?id=" + pluginID;
                    }
                    else 
                    {
                        CommonBLL.GotoError(1, "体验码下载失败，该应用后台参数错误；请重新配置");
                        return null;
                    }
                    var directory = Server.MapPath(string.Format("~/plugin/{0}_{1}", Identity.CMSUser.ID, pluginID));
                    CreateDirectory(directory);
                    var codePhotoPath = string.Format("{0}\\{1}.png", directory, pluginName);
                    SaveFile(contentUrl, codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);

                    return File(codePhotoPath, "image/png", string.Format("{0}", pluginName) + ".png");

                }
                else 
                {
                    CommonBLL.GotoError(1, "体验码下载失败，该应用不存在");
                    return null;

                }
                
            }
            catch (Exception e)
            {
                CommonBLL.GotoError(1, "二维码下载失败，" + e.Message + e.StackTrace);
                return null;
            }
        }
        /// <summary>
        /// 应用操作手册
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Manual(long? id)
        {
            var config = await BasicConfigBusiness.GetFirst();
            var plugIn = new Plugin(); 
            // 编辑
            if (id.HasValue)
            {
                plugIn = await PlugInBusiness.GetModelByID(id.Value);
            }
           
            return View(plugIn);
        }

        private static void CreateDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                foreach (var item in Directory.GetFileSystemEntries(directory))
                {
                    System.IO.File.Delete(item);
                }
            }
            else
            {
                Directory.CreateDirectory(directory);
            }
        }

        private static void SaveFile(string qrContent, string fileName, Point? point = default(Point?), ErrorCorrectionLevel level = ErrorCorrectionLevel.H)
        {
            using (MemoryStream strem = Web.Util.QRCode.CreateQrStream(qrContent, point, level))
            {
                using (var fs = new FileStream(fileName, FileMode.OpenOrCreate))
                {
                    BinaryWriter w = new BinaryWriter(fs);
                    w.Write(strem.ToArray());
                }
            }
        }
       
    }
}