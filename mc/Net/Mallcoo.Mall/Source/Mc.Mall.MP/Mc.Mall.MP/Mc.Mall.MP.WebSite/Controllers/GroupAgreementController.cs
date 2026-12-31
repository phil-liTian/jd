using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using System.Web.Mvc;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.MP.Repository;
using Mc.Mall.Enum;
using Mc.Mall.ViewModel;
using Mallcoo.PMS.Client;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class GroupAgreementController : BaseController
    {
        #region 仓储
        private static UserAgreementConfigRepo mallUserAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfigRepo>();
            }
        }
        private static GroupUserAgreementConfigRepo userAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfigRepo>();
            }
        }
        private static GroupUserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementRepo>();
            }
        }
        private static GroupUserAgreementConfirmationRepo userAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfirmationRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static GroupCustomAgreementRepo groupCustomAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupCustomAgreementRepo>();
            }
        }
        private static GroupPrivacyAgreementAuthHistoryRepo groupPrivacyAgreementAuthHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupPrivacyAgreementAuthHistoryRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 用户协议管理
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<ActionResult> GroupUserAgreementConfig(long mgroupID)
        {
            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.GroupID == mgroupID && t.Status == Status.Normal);
            var curUserAgreement = await userAgreementRepo.GetAsync(t => t.GroupID == mgroupID && t.IsEnable && t.Status == Status.Normal);
            ViewBag.UserAgreementConfig = userAgreementConfig;
            ViewBag.CurUserAgreement = curUserAgreement;

            ViewBag.GroupID = mgroupID;
            return View();
        }

        /// <summary>
        /// 用户协议列表
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<ActionResult> GroupUserAgreementListView(long mgroupID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var userAgreementList = await userAgreementRepo.GetList(mgroupID, pageIndex, pageSize);
            long count = await userAgreementRepo.GetCount(mgroupID);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.UserAgreementList = userAgreementList;
            ViewBag.pager = pager;

            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<JsonResult> DoUserAgreementConfigSave(string postData)
        {
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<GroupUserAgreementConfig>(postData, settings);
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdateTime = DateTime.Now;
                    if (model.ID == 0)
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.CreateTime = DateTime.Now;
                        await userAgreementConfigRepo.InsertAsync(model);
                    }
                    else
                    {
                        var entity = await userAgreementConfigRepo.GetAsync(model.ID);
                        bool updateMallUserAgreement = !model.IsOpenUserAgreement && entity.IsOpenUserAgreement;
                        if (entity != null)
                        {
                            var oldomcc = entity.ToBsonDocument();
                            entity.IsOpenUserAgreement = model.IsOpenUserAgreement;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdateTime = DateTime.Now;
                            await userAgreementConfigRepo.UpdateAsync(t => t.ID == model.ID, entity, oldomcc);
                        }
                        if (updateMallUserAgreement)
                        {
                            var mallList = await mallRepo.GetListAsync(t => t.GroupID == model.GroupID && t.Status == Status.Normal);
                            if (mallList != null && mallList.Count > 0)
                            {
                                var mallIDList = mallList.Select(t => t.ID).ToList();
                                await mallUserAgreementConfigRepo.UpdateManyAsync(t => t.IsUseGroupUserAgreement && t.Status == Status.Normal && mallIDList.Contains(t.MallID),
                                    t => t.Set(p => p.IsUseGroupUserAgreement, false));
                            }
                        }
                    }

                    //成功
                    flag = true;
                    return Json(new { success = flag });
                }
                else
                {
                    return Json(new { success = flag, err = "数据错误，请重试！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

        }


        [HttpPost]
        [ValidateInput(false)]
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<JsonResult> DoUserAgreementSave(string postData, string agreementContent, string agreementDiyContent, string privacyAgreementContent, string customAgreementData)
        {
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<GroupUserAgreement>(postData, settings);
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdateTime = DateTime.Now;
                    if (model.ID == 0)
                    {
                        var temp = await userAgreementRepo.GetAsync(x => x.GroupID == model.GroupID && x.AgreementVersionName == model.AgreementVersionName && x.Status == Status.Normal);
                        if (temp != null)
                        {
                            return Json(new { success = flag, err = "协议版本名称已存在！" });
                        }

                        await userAgreementRepo.UpdateManyAsync(x => x.GroupID == model.GroupID && x.Status == Status.Normal && x.IsEnable == true
                        , GroupUserAgreementRepo.Update.Set(t => t.IsEnable, false)
                        .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                        .Set(t => t.Updator, Identity.CMSUser.Name)
                        .Set(t => t.UpdateTime, DateTime.Now));

                        model.IsEnable = true;
                        model.AgreementContent = agreementContent;
                        model.PrivacyAgreementContent = privacyAgreementContent;
                        model.AgreementDiyContent = agreementDiyContent;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.CreateTime = DateTime.Now;
                        await userAgreementRepo.InsertAsync(model);

                        //自定义协议2.0写入
                        if (model.AgreementShowType == 2)
                        {
                            List<GroupCustomAgreement> customList = new List<GroupCustomAgreement>();
                            var customAgreementList = JsonConvert.DeserializeObject<List<GroupCustomAgreement>>(customAgreementData, settings);
                            if (customAgreementList?.Count > 0)
                            {
                                customAgreementList.ForEach(t => customList.Add(new GroupCustomAgreement()
                                {
                                    GroupID= model.GroupID,
                                    AgreementVersionID = model.ID,
                                    AgreementName = t.AgreementName,
                                    AgreementContent = t.AgreementContent,
                                    TipsCopywritingPrefix = t.TipsCopywritingPrefix,
                                    IsAgreementContent = t.IsAgreementContent,
                                    IsForcedConfirmation = t.IsForcedConfirmation,
                                    IsDefultChecked = t.IsDefultChecked,
                                    IsPrivacy=t.IsPrivacy,
                                    Weight=t.Weight,
                                    CreatorID = Identity.CMSUser.ID,
                                    Creator = Identity.CMSUser.Name,
                                    UpdatorID = Identity.CMSUser.ID,
                                    Updator = Identity.CMSUser.Name,
                                }));
                                await groupCustomAgreementRepo.InsertBatchAsync(customList);
                            }
                        }
                    }
                    else
                    {
                        return Json(new { success = flag, err = "协议不支持修改！" });
                    }
                    //else
                    //{
                    //    var temp = await userAgreementRepo.GetAsync(x => x.GroupID == model.GroupID && x.AgreementVersionName == model.AgreementVersionName && x.Status == Status.Normal && x.ID != model.ID);
                    //    if (temp != null)
                    //    {
                    //        return Json(new { success = flag, err = "协议版本名称已存在！" });
                    //    }

                    //    var entity = await userAgreementRepo.GetAsync(model.ID);
                    //    if (entity != null)
                    //    {
                    //        var oldomcc = entity.ToBsonDocument();

                    //        entity.IsForcedConfirmation = model.IsForcedConfirmation;
                    //        entity.IsDefultChecked = model.IsDefultChecked;
                    //        entity.IsPrivacy = model.IsPrivacy;
                    //        entity.AgreementName = model.AgreementName;
                    //        entity.AgreementVersionName = model.AgreementVersionName;
                    //        entity.AgreementShowType = model.AgreementShowType;
                    //        entity.AgreementContent = agreementContent;
                    //        entity.AgreementDiyContent = agreementDiyContent;
                    //        entity.PrivacyAgreementName = model.PrivacyAgreementName;
                    //        entity.PrivacyAgreementContent = privacyAgreementContent;
                    //        entity.UpdatorID = Identity.CMSUser.ID;
                    //        entity.Updator = Identity.CMSUser.Name;
                    //        entity.UpdateTime = DateTime.Now;
                    //        await userAgreementRepo.UpdateAsync(t => t.ID == model.ID, entity, oldomcc);
                    //    }

                    //}

                    //成功
                    flag = true;
                    return Json(new { success = flag });
                }
                else
                {
                    return Json(new { success = flag, err = "数据错误，请重试！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

        }

        /// <summary>
        /// 用户协议列表
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AgreementConfirmList)]
        public ActionResult GroupAgreementConfirmList(long mgroupID)
        {
            ViewBag.GroupID = mgroupID;
            return View();
        }

        /// <summary>
        /// 用户协议列表
        /// </summary>
        /// <param name="mgroupID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AgreementConfirmList)]
        public async Task<ActionResult> GroupAgreementConfirmListView(long mgroupID, long? userID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var userAgreementCList = await userAgreementConfirmationRepo.GetList(mgroupID, userID, pageIndex, pageSize);
            long count = await userAgreementConfirmationRepo.GetCount(mgroupID, userID);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            if (userAgreementCList?.Count > 0)
            {
                var agreementIDList = userAgreementCList.Select(t => t.UserAgreementID).ToList();
                var userAgreementList = await userAgreementRepo.GetListAsync(t => agreementIDList.Contains(t.ID) && t.Status == Status.Normal);

                List<GroupAgreementConfirmViewModel> acvList = new List<GroupAgreementConfirmViewModel>();
                foreach (var item in userAgreementCList)
                {
                    GroupAgreementConfirmViewModel acvModel = new GroupAgreementConfirmViewModel()
                    {
                        ID = item.ID,
                        GroupID = item.GroupID,
                        UserID = item.UserID,
                        UserAgreementID = item.UserAgreementID,
                        CreateTime = item.CreateTime,
                        UpdateTime = item.UpdateTime,
                        AgreementType = item.AgreementType
                    };

                    var userAgreement = userAgreementList.FirstOrDefault(t => t.ID == item.UserAgreementID);
                    if (userAgreement != null)
                    {
                        acvModel.AgreementVersionName = userAgreement.AgreementVersionName;
                    }

                    acvList.Add(acvModel);
                }

                ViewBag.AgreementConfirmList = acvList;
            }

            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 用户协议编辑
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<ActionResult> GroupUserAgreementEdit(long? id, bool isCopy = false, bool readOnly = false)
        {
            if (id.HasValue && id.Value > 0)
            {
                var userAgreement = await userAgreementRepo.GetAsync(t => t.ID == id.Value && t.GroupID == Identity.GroupID && t.Status == Status.Normal);
                //协议自定义2.0
                if (userAgreement != null && userAgreement.AgreementShowType == 2)
                {
                    var customList = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending);
                    ViewBag.GroupCustomAgreementList = customList;
                }

                if (isCopy && userAgreement != null)
                {
                    userAgreement.ID = 0;
                }
                ViewBag.UserAgreement = userAgreement;
            }

            ViewBag.HandleUser = Identity.CMSUser.Name;
            ViewBag.GroupID = Identity.GroupID;
            ViewBag.ReadOnly = readOnly;
            return View();
        }

        /// <summary>
        /// 用户自定义协议2.0确认详情
        /// </summary>
        /// <param name="taskID"></param>
        /// <returns></returns>
        public async Task<ActionResult> CustomAgreementConfirmDetail(long userAgreementCID)
        {
            var userAgreementConfirmation = await userAgreementConfirmationRepo.GetAsync(t => t.ID == userAgreementCID);
            if (userAgreementConfirmation == null)
            {
                return View();
            }

            var list = await groupCustomAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreementConfirmation.UserAgreementID, sortExp: t => t.ID, sortType: SortType.Ascending);
            if (list == null || list.Count == 0)
            {
                return View();
            }

            List<CustomAgreementViewModel> customAgreementList = new List<CustomAgreementViewModel>();
            foreach (var item in list)
            {
                CustomAgreementViewModel custom = new CustomAgreementViewModel();
                custom.ID = item.ID;
                custom.IsForcedConfirmation = item.IsForcedConfirmation;
                
                var tipsCopywriting = !string.IsNullOrWhiteSpace(item.TipsCopywritingPrefix) ? item.TipsCopywritingPrefix : "";
                if (!string.IsNullOrWhiteSpace(item.AgreementName))
                {
                    tipsCopywriting += string.Format("《{0}》", item.AgreementName);
                }
                custom.TipsCopywriting = tipsCopywriting;

                if (userAgreementConfirmation.CustomAgreementIDList?.Count > 0)
                {
                    custom.IsConfirmation = userAgreementConfirmation.CustomAgreementIDList.Contains(item.ID);
                }
                customAgreementList.Add(custom);
            }

            ViewBag.CustomAgreementList = customAgreementList;
            return View();
        }

        /// <summary>
        /// 用户隐私协议授权列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PrivacyAgreementAuthList)]
        public ActionResult GroupPrivacyAgreementAuthList(long mgroupID)
        {
            ViewBag.GroupID = mgroupID;
            return View();
        }

        /// <summary>
        /// 用户隐私协议授权列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PrivacyAgreementAuthList)]
        public async Task<ActionResult> GroupPrivacyAgreementAuthListView(long mgroupID, long? userID, long? userAgreementID, string lightUserID, DateTime authTimeStart, DateTime authTimeEnd, DataSource? authDataSource, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            // 验证时间参数：两个参数必须有值，时间差不能超过7天
            if (authTimeStart == default(DateTime) || authTimeEnd == default(DateTime))
            {
                // 返回默认值
                ViewBag.PrivacyAgreementAuthList = new List<PrivacyAgreementAuthHistory>();
                ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                return View();
            }

            // 验证时间差不超过7天
            var timeDiff = authTimeEnd - authTimeStart;
            if (timeDiff.TotalDays > 7)
            {
                // 返回默认值
                ViewBag.PrivacyAgreementAuthList = new List<PrivacyAgreementAuthHistory>();
                ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                return View();
            }

            // 验证开始时间不能大于结束时间
            if (authTimeStart > authTimeEnd)
            {
                // 返回默认值
                ViewBag.PrivacyAgreementAuthList = new List<PrivacyAgreementAuthHistory>();
                ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                return View();
            }

            var list = await groupPrivacyAgreementAuthHistoryRepo.GetList(mgroupID, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource, pageIndex, pageSize);
            long count = await groupPrivacyAgreementAuthHistoryRepo.GetCount(mgroupID, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.PrivacyAgreementAuthList = list;
            ViewBag.pager = pager;

            return View();
        }
    }
}