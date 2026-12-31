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

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class AgreementController : BaseController
    {
        #region 仓储
        private static UserAgreementConfigRepo userAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfigRepo>();
            }
        }
        private static UserAgreementRepo userAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementRepo>();
            }
        }
        private static UserAgreementConfirmationRepo userAgreementConfirmationRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserAgreementConfirmationRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static GroupUserAgreementConfigRepo groupUserAgreementConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementConfigRepo>();
            }
        }
        private static GroupUserAgreementRepo groupUserAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GroupUserAgreementRepo>();
            }
        }
        private static CustomAgreementRepo customAgreementRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomAgreementRepo>();
            }
        }
        private static PrivacyAgreementAuthHistoryRepo privacyAgreementAuthHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PrivacyAgreementAuthHistoryRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 用户协议管理
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<ActionResult> UserAgreementConfig(long mallId)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == mallId && t.Status == Status.Normal);
            if (mall == null)
            {
                return View();
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == mallId && t.Status == Status.Normal);
            if (userAgreementConfig != null)
            {
                //若集团层用户协议开启后，需要显示集团层用户协议内容
                if (userAgreementConfig.IsUseGroupUserAgreement)
                {
                    var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID.Value && t.IsEnable && t.Status == Status.Normal);
                    UserAgreement userAgreement = new UserAgreement();
                    userAgreement.ID = groupUserAgreement.ID;
                    userAgreement.MallID = mallId;
                    userAgreement.AgreementName = groupUserAgreement.AgreementName;
                    userAgreement.AgreementVersionName = groupUserAgreement.AgreementVersionName;
                    userAgreement.AgreementShowType = groupUserAgreement.AgreementShowType;
                    userAgreement.AgreementContent = groupUserAgreement.AgreementContent;
                    userAgreement.IsEnable = groupUserAgreement.IsEnable;
                    userAgreement.AgreementDiyContent = groupUserAgreement.AgreementDiyContent;
                    userAgreement.IsForcedConfirmation = groupUserAgreement.IsForcedConfirmation;
                    userAgreement.IsDefultChecked = groupUserAgreement.IsDefultChecked;
                    userAgreement.PrivacyAgreementName = groupUserAgreement.PrivacyAgreementName;
                    userAgreement.PrivacyAgreementContent = groupUserAgreement.PrivacyAgreementContent;
                    userAgreement.CreatorID = groupUserAgreement.CreatorID;
                    userAgreement.Creator = groupUserAgreement.Creator;
                    userAgreement.CreateTime = groupUserAgreement.CreateTime;
                    userAgreement.UpdatorID = groupUserAgreement.UpdatorID;
                    userAgreement.Updator = groupUserAgreement.Updator;
                    userAgreement.UpdateTime = groupUserAgreement.UpdateTime;

                    ViewBag.CurUserAgreement = userAgreement;
                    ViewBag.UserAgreementConfig = userAgreementConfig;
                    ViewBag.MallID = mallId;
                    ViewBag.GroupID = mall.GroupID;
                    return View();
                }
            }

            var curUserAgreement = await userAgreementRepo.GetAsync(t => t.MallID == mallId && t.IsEnable && t.Status == Status.Normal);
            ViewBag.CurUserAgreement = curUserAgreement;
            ViewBag.UserAgreementConfig = userAgreementConfig;
            ViewBag.MallID = mallId;
            ViewBag.GroupID = mall.GroupID;
            return View();
        }

        /// <summary>
        /// 用户协议列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<ActionResult> UserAgreementListView(long mallId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var userAgreementList = await userAgreementRepo.GetList(mallId, pageIndex, pageSize);
            long count = await userAgreementRepo.GetCount(mallId);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.UserAgreementList = userAgreementList;
            ViewBag.pager = pager;

            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<JsonResult> DoUserAgreementConfigSave(string postData, long mgroupID)
        {
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<UserAgreementConfig>(postData, settings);
                    if (model.IsUseGroupUserAgreement)
                    {
                        //判断集团用户协议是否开启
                        bool isOpenGroup = await groupUserAgreementConfigRepo.ExistsAsync(t => t.GroupID == mgroupID && t.IsOpenUserAgreement && t.Status == Status.Normal);
                        if (!isOpenGroup)
                        {
                            return Json(new { success = false, code = -1, err = "集团用户协议未开启，请同集团确认后，使用该功能" });
                        }
                    }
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
                        if (entity != null)
                        {
                            var oldomcc = entity.ToBsonDocument();
                            entity.IsOpenUserAgreement = model.IsOpenUserAgreement;
                            entity.IsUseGroupUserAgreement = model.IsUseGroupUserAgreement;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdateTime = DateTime.Now;
                            await userAgreementConfigRepo.UpdateAsync(t => t.ID == model.ID, entity, oldomcc);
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
                    var model = JsonConvert.DeserializeObject<UserAgreement>(postData, settings);
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    model.UpdateTime = DateTime.Now;
                    if (model.ID == 0)
                    {
                        var temp = await userAgreementRepo.GetAsync(x => x.MallID == model.MallID && x.AgreementVersionName == model.AgreementVersionName && x.Status == Status.Normal);
                        if (temp != null)
                        {
                            return Json(new { success = flag, err = "协议版本名称已存在！" });
                        }

                        await userAgreementRepo.UpdateManyAsync(x => x.MallID == model.MallID && x.Status == Status.Normal && x.IsEnable == true
                        , UserAgreementRepo.Update.Set(t => t.IsEnable, false)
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
                            List<CustomAgreement> customList = new List<CustomAgreement>();
                            var customAgreementList = JsonConvert.DeserializeObject<List<CustomAgreement>>(customAgreementData, settings);
                            if (customAgreementList?.Count > 0)
                            {
                                //customAgreementList.ForEach(t =>
                                //{
                                //    t.AgreementVersionID = model.ID;
                                //    t.CreatorID = t.UpdatorID = Identity.CMSUser.ID;
                                //    t.Creator = t.Updator = Identity.CMSUser.Name;
                                //});
                                customAgreementList.ForEach(t => customList.Add(new CustomAgreement()
                                {
                                    MallID = t.MallID,
                                    AgreementVersionID = model.ID,
                                    AgreementName = t.AgreementName,
                                    AgreementContent = t.AgreementContent,
                                    TipsCopywritingPrefix = t.TipsCopywritingPrefix,
                                    IsAgreementContent = t.IsAgreementContent,
                                    IsForcedConfirmation = t.IsForcedConfirmation,
                                    IsDefultChecked = t.IsDefultChecked,
                                    IsPrivacy=t.IsPrivacy,
                                    IsSmsAgreement=t.IsSmsAgreement,
                                    Weight=t.Weight,
                                    CreatorID = Identity.CMSUser.ID,
                                    Creator = Identity.CMSUser.Name,
                                    UpdatorID = Identity.CMSUser.ID,
                                    Updator = Identity.CMSUser.Name,
                                }));
                                await customAgreementRepo.InsertBatchAsync(customList);
                            }
                        }
                    }
                    else
                    {
                        return Json(new { success = flag, err = "协议不支持修改！" });
                    }
                    //else
                    //{
                    //    var temp = await userAgreementRepo.GetAsync(x => x.MallID == model.MallID && x.AgreementVersionName == model.AgreementVersionName && x.Status == Status.Normal && x.ID != model.ID);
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
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AgreementConfirmList)]
        public ActionResult AgreementConfirmList(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 用户协议列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AgreementConfirmList)]
        public async Task<ActionResult> AgreementConfirmListView(long mallId, long? userID, long? userAgreementID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var userAgreementCList = await userAgreementConfirmationRepo.GetList(mallId, userID, userAgreementID, pageIndex, pageSize);
            long count = await userAgreementConfirmationRepo.GetCount(mallId, userID, userAgreementID);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            if (userAgreementCList?.Count > 0)
            {
                var agreementIDList = userAgreementCList.Select(t => t.UserAgreementID).ToList();
                var userAgreementList = await userAgreementRepo.GetListAsync(t => agreementIDList.Contains(t.ID) && t.Status == Status.Normal);

                List<AgreementConfirmViewModel> acvList = new List<AgreementConfirmViewModel>();
                foreach (var item in userAgreementCList)
                {
                    AgreementConfirmViewModel acvModel = new AgreementConfirmViewModel()
                    {
                        ID = item.ID,
                        MallID = item.MallID,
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
        /// 在商场层查询启用的集团用户协议
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetGroupUserAgreementConfig(long mallID)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                return Json(new { success = false, err = "商场不存在" });
            }

            var userAgreementConfig = await userAgreementConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);

            //若集团层用户协议开启后，需要显示集团层用户协议内容
            if (userAgreementConfig.IsUseGroupUserAgreement)
            {
                var groupUserAgreement = await groupUserAgreementRepo.GetAsync(t => t.GroupID == mall.GroupID.Value && t.IsEnable && t.Status == Status.Normal);
                UserAgreement userAgreement = new UserAgreement();
                userAgreement.ID = groupUserAgreement.ID;
                userAgreement.MallID = mallID;
                userAgreement.AgreementName = groupUserAgreement.AgreementName;
                userAgreement.AgreementVersionName = groupUserAgreement.AgreementVersionName;
                userAgreement.AgreementShowType = groupUserAgreement.AgreementShowType;
                userAgreement.AgreementContent = groupUserAgreement.AgreementContent;
                userAgreement.IsEnable = groupUserAgreement.IsEnable;
                userAgreement.AgreementDiyContent = groupUserAgreement.AgreementDiyContent;
                userAgreement.IsForcedConfirmation = groupUserAgreement.IsForcedConfirmation;
                userAgreement.IsDefultChecked = groupUserAgreement.IsDefultChecked;
                userAgreement.PrivacyAgreementName = groupUserAgreement.PrivacyAgreementName;
                userAgreement.PrivacyAgreementContent = groupUserAgreement.PrivacyAgreementContent;
                userAgreement.CreatorID = groupUserAgreement.CreatorID;
                userAgreement.Creator = groupUserAgreement.Creator;
                userAgreement.CreateTime = groupUserAgreement.CreateTime;
                userAgreement.UpdatorID = groupUserAgreement.UpdatorID;
                userAgreement.Updator = groupUserAgreement.Updator;
                userAgreement.UpdateTime = groupUserAgreement.UpdateTime;

                return Json(new { success = true, data = userAgreement });
            }


            return Json(new { success = false, err = "商场未启用集团用户协议" });
        }

        /// <summary>
        /// 用户协议编辑
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.UserAgreementConfig)]
        public async Task<ActionResult> UserAgreementEdit(long? id, bool isCopy = false,bool readOnly = false)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == Identity.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                return View();
            }

            if (id.HasValue && id.Value > 0)
            {
                var userAgreement = await userAgreementRepo.GetAsync(t => t.ID == id.Value && t.MallID == Identity.MallID && t.Status == Status.Normal);
                //协议自定义2.0
                if (userAgreement != null && userAgreement.AgreementShowType == 2)
                {
                    var customList = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreement.ID && t.Status == Status.Normal, sortExp: t => t.ID, sortType: SortType.Ascending);
                    ViewBag.CustomAgreementList = customList;
                }

                if (isCopy && userAgreement != null)
                {
                    userAgreement.ID = 0;
                }
                ViewBag.UserAgreement = userAgreement;
            }

            ViewBag.HandleUser = Identity.CMSUser.Name;
            ViewBag.MallID = Identity.MallID;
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

            var list = await customAgreementRepo.GetListAsync(t => t.AgreementVersionID == userAgreementConfirmation.UserAgreementID, sortExp: t => t.ID, sortType: SortType.Ascending);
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
        /// 用户协议列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PrivacyAgreementAuthList)]
        public ActionResult PrivacyAgreementAuthList(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }

        /// <summary>
        /// 用户协议列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PrivacyAgreementAuthList)]
        public async Task<ActionResult> PrivacyAgreementAuthListView(long mallId, long? userID, long? userAgreementID, string lightUserID, DateTime authTimeStart, DateTime authTimeEnd, DataSource? authDataSource, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            // 验证时间参数，如果验证失败则返回空数据
            if (authTimeStart > authTimeEnd)
            {
                ViewBag.PrivacyAgreementAuthList = new List<object>();
                ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                return View();
            }

            // 验证时间差不超过7天，如果超过则返回空数据
            var timeDifference = authTimeEnd - authTimeStart;
            if (timeDifference.TotalDays > 7)
            {
                ViewBag.PrivacyAgreementAuthList = new List<object>();
                ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                return View();
            }

            var list = await privacyAgreementAuthHistoryRepo.GetList(mallId, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource, pageIndex, pageSize);
            long count = await privacyAgreementAuthHistoryRepo.GetCount(mallId, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource);
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.PrivacyAgreementAuthList = list;
            ViewBag.pager = pager;

            return View();
        }

    }
}