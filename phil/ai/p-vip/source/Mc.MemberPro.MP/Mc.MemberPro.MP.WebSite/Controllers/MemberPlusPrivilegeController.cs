using Mc.MemberPro.Business;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Service;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public class MemberPlusPrivilegeController : BaseController
    {
        #region 初始化
        private readonly MemberPlusPrivilegeRepo memberPlusPrivilegeRepo;
        private readonly PrivilegeRecordRepo privilegeRecordRepo;
        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        private readonly UserService userService;


        public MemberPlusPrivilegeController(MemberPlusPrivilegeRepo memberPlusPrivilegeRepo, PrivilegeRecordRepo privilegeRecordRepo
            , CardLevelRepo cardLevelRepo, UserService userService)
        {
            this.memberPlusPrivilegeRepo = memberPlusPrivilegeRepo;
            this.privilegeRecordRepo = privilegeRecordRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.userService = userService;
        }

        #endregion

        #region 权益
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusPrivilegeList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusPrivilegeList)]
        public async Task<ActionResult> ListView(long mallID,
            string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await memberPlusPrivilegeRepo.GetList(mallID, sf, sd, pageIndex, pageSize);
            long count = await memberPlusPrivilegeRepo.GetCount(mallID);

            var extStatusDict = list.ToDictionary(k => k.ID, v =>
            {
                return v.Del ? "已删除" : (v.Status == 1 ? "已启用" : "未启用");
            });
            ViewBag.extStatusDict = extStatusDict;

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            return View();
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusPrivilegeEdit)]
        public async Task<JsonResult> ChangeStatus(long mallID, int ID, int status)
        {
            bool success = false;
            string err = "";

            try
            {
                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;
                var now = DateTime.Now;

                if (status != -1 && status != 0 && status != 1)
                {
                    throw new Exception("参数有误，status：" + status);
                }

                var model = await memberPlusPrivilegeRepo.GetAsync(t => t.MallID == mallID && t.ID == ID && t.Del == false);
                if (model == null)
                {
                    throw new Exception("找不到数据，id：" + ID);
                }
                if (status == 1)
                {//启用时，检查营销规则是否重复
                    var otherEnabledList = await memberPlusPrivilegeRepo.GetListAsync(t => t.MallID == mallID && t.Del == false && t.Status == 1 && t.ID != ID && t.AutoMarketingRules != null);
                    ValidDuplication_MarketingRule(model, otherEnabledList);
                }

                var oldomcc = model.ToBsonDocument();
                model.UpdatorID = userID;
                model.Updator = userName;
                model.UpdateTime = DateTime.Now;
                if (status == -1)
                {
                    model.Del = true;
                }
                else
                {
                    model.Status = status;
                }
                await memberPlusPrivilegeRepo.UpdateAsync(x => x.ID == model.ID, model, oldomcc, userID, userName);

                var aUpdate = MemberPlusPrivilegeRepo.Update.Set("UpdatorID", userID)
                    .Set("Updator", userName)
                    .Set("UpdateTime", now);
                aUpdate = status == -1 ? aUpdate.Set("Del", true) : aUpdate.Set("Status", status);
                await memberPlusPrivilegeRepo.FindOneAndUpdateAsync(x => x.ID == ID && x.Del == false, aUpdate, 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
                err = "";
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
            return Json(new { success = success, err = err });
        }


        [CheckPermission(PermissionList.MemberPlusPrivilegeEdit)]
        [Obsolete("废弃掉，转由VUE来实现")]
        public async Task<ActionResult> Edit(long? id, bool isDel = false)
        {
            var mallID = MallID;
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }
            MemberPlusPrivilege model = null;
            var rulesJson = "";
            if (id.HasValue)
            {
                model = await memberPlusPrivilegeRepo.GetAsync(t => t.MallID == mallID && t.ID == id && t.Del == isDel);
                if (model == null)
                {
                    return Utils.GotoError(2, "id参数有误：" + id);
                }
            }

            //获取所有可用卡级信息
            var CardLevelList = await cardLevelRepo.GetListAsync(A => A.Del == false && A.Status == 1 && A.MallID == mallID);


            rulesJson = model != null && model.AutoMarketingRules != null ? Newtonsoft.Json.JsonConvert.SerializeObject(model.AutoMarketingRules) : "";
            ViewBag.model = model != null ? model : new MemberPlusPrivilege();
            ViewBag.rulesJson = rulesJson;
            ViewBag.cardLevelList = CardLevelList;
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusPrivilegeEdit)]
        //[ValidateInput(false)]
        [Obsolete("废弃掉，转由VUE来实现")]
        public async Task<JsonResult> DoSave(MemberPlusPrivilege model)
        {
            bool flag = false;
            string err = string.Empty;

            try
            {
                Valid(model);
                AdjustData(model);

                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;

                long returnID = model.ID;
                if (model.ID == 0)
                {
                    model.Status = 0;
                    await memberPlusPrivilegeRepo.InsertAsync(model, userID, userName);
                    returnID = model.ID;
                    flag = true;
                }
                else
                {
                    var originModel = await memberPlusPrivilegeRepo.GetAsync(x => x.ID == model.ID && x.Del == false);
                    if (originModel == null)
                    {
                        return Json(new { success = flag, err = "参数错误，数据不存在！ID:" + model.ID });
                    }

                    var oldomcc = originModel.ToBsonDocument();
                    var originMallID = originModel.MallID;
                    var originCreatorID = originModel.CreatorID;
                    var originCreator = originModel.Creator;
                    var originCreateTime = originModel.CreateTime;

                    originModel = model;
                    originModel.MallID = originMallID;
                    originModel.CreatorID = originCreatorID;
                    originModel.Creator = originCreator;
                    originModel.CreateTime = originCreateTime;
                    originModel.Status = 0;
                    await memberPlusPrivilegeRepo.UpdateAsync(x => x.ID == originModel.ID, originModel, oldomcc, userID, userName);
                    flag = true;
                }

                return Json(new { success = flag, err = err, id = returnID });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        private bool Valid(MemberPlusPrivilege model)
        {
            #region 基本数据
            if (model == null)
            {
                throw new Exception("提交数据为空，请重试！");
            }
            if (string.IsNullOrWhiteSpace(model.Name) || model.Name.Trim().Length > 7)
            {
                throw new Exception("请填写权益名称！最多7个字");
            }
            if (!string.IsNullOrWhiteSpace(model.SubName) && model.SubName.Trim().Length > 15)
            {
                throw new Exception("副标题最多15个字！");
            }
            if (string.IsNullOrWhiteSpace(model.Photo))
            {
                throw new Exception("请上传权益图标！");
            }
            if (model.PrivilegeType == 0)
            {
                throw new Exception("请选择权益类型！");
            }
            #endregion

            if ((model.PrivilegeType == PrivilegeType.ShowOnly || model.PrivilegeType == PrivilegeType.Third_Party) && model.PageType == 0)
            {
                throw new Exception("请选择权益点击跳转页面！");
            }

            var bItems = GetNeedItems(model);
            var i = 0;
            var bPagetype = bItems[i++];
            var bContent = bItems[i++];
            var bProcessbar = bItems[i++];
            var bBottommenu = bItems[i++];
            var bThirdpageurl = bItems[i++];
            var bAutomarketing = bItems[i++];

            if (bContent && string.IsNullOrWhiteSpace(model.Content))
            {
                throw new Exception("请填写权益详情！");
            }
            //if(bProcessbar && model.ProgressBarVisible && (model.ProgressBarCount <= 0 || model.ProgressBarCount > 999))
            //{
            //    throw new Exception("进度条权益总次数 填写有误！请输入正整数，不超过999");
            //}
            if (bBottommenu && model.BottomMenuVisible)
            {
                if (string.IsNullOrWhiteSpace(model.BottomMenuName) || model.BottomMenuName.Trim().Length > 15)
                {
                    throw new Exception("请填写底部按钮名称！最多15个字");
                }
                if (string.IsNullOrWhiteSpace(model.BottomMenuUrl) || !Utils.IsURL(model.BottomMenuUrl))
                {
                    throw new Exception("底部按钮跳转地址 填写有误！请检查");
                }
            }
            if (bThirdpageurl && (string.IsNullOrWhiteSpace(model.ThirdPageUrl) || !Utils.IsURL(model.ThirdPageUrl)))
            {
                throw new Exception("外部页面地址 填写有误！请检查");
            }
            if (bAutomarketing)
            {
                if (model.AutoMarketingRules == null || model.AutoMarketingRules.Count == 0)
                {
                    throw new Exception("请填写营销规则！");
                }
                if (model.AutoMarketingRules.Exists(t => t.Cost != 0 && (t.Cost <= 0 || t.Cost > 99999.99 || Utils.GetDigitCount(t.Cost) > 2) || Utils.ContainEScientific(t.Cost)))
                {
                    throw new Exception("营销规则的发放内容对应价值 填写有误！请输入正数，小数点后最多两位，不超过9999.99");
                }

                var array = model.AutoMarketingRules.GroupBy(t => t.RuleID).Select(t => new { t.Key, Count = t.Count() }).Where(t => t.Count > 1).Select(t => t.Key).ToArray();
                if (array.Length > 0)
                {
                    throw new Exception("营销规则列表中的营销规则id有重复，请检查！");
                }
            }

            return true;
        }

        /// <summary>
        /// 开启时验证：自动化营销的规则id与现有已生效的权益是否有重复的
        /// </summary>
        private bool ValidDuplication_MarketingRule(MemberPlusPrivilege target, List<MemberPlusPrivilege> enabledList)
        {
            if (target.AutoMarketingRules == null || enabledList == null || enabledList.Count == 0)
            {
                return true;
            }

            var bDup = false;
            foreach (var rule in target.AutoMarketingRules)
            {
                bDup = enabledList.Exists(t => t.AutoMarketingRules.Exists(x => x.RuleID == rule.RuleID));
                if (bDup)
                {
                    throw new Exception(string.Format("该权益营销规则id与其他生效中的权益重复，无法生效。重复权益id：{0}", rule.RuleID));
                }
            }
            return !bDup;
        }

        private void AdjustData(MemberPlusPrivilege model)
        {
            model.Name = model.Name.Trim();
            model.SubName = model.SubName?.Trim();
            model.Content = model.Content?.Trim();
            model.BottomMenuUrl = model.BottomMenuUrl?.Trim();
            model.ThirdPageUrl = model.ThirdPageUrl?.Trim();

            var bItems = GetNeedItems(model);
            var i = 0;
            var bPagetype = bItems[i++];
            var bContent = bItems[i++];
            var bProcessbar = bItems[i++];
            var bBottommenu = bItems[i++];
            var bThirdpageurl = bItems[i++];
            var bAutomarketing = bItems[i++];

            if (!bPagetype)
            {
                model.PageType = 0;
            }
            if (!bContent)
            {
                model.Content = "";
            }
            if (!bProcessbar)
            {
                model.ProgressBarVisible = false;
            }
            if (!bProcessbar || !model.ProgressBarVisible)
            {
                model.ProgressBarCount = 0;
            }
            if (!bBottommenu)
            {
                model.BottomMenuVisible = false;
            }
            if (!bBottommenu || !model.BottomMenuVisible)
            {
                model.BottomMenuName = "";
                model.BottomMenuUrl = "";
            }
            if (!bThirdpageurl)
            {
                model.ThirdPageUrl = "";
            }
            if (!bAutomarketing)
            {
                model.AutoMarketingRules = null;
            }

            if (!string.IsNullOrWhiteSpace(model.Content))
            {
                model.Content = HttpUtility.UrlDecode(model.Content);
            }
        }
        private bool[] GetNeedItems(MemberPlusPrivilege model)
        {
            var rightType = model.PrivilegeType;
            var pageType = model.PageType;

            var bPagetype = false;
            var bContent = false;
            var bProcessbar = false;
            var bBottommenu = false;
            var bThirdpageurl = false;
            var bAutomarketing = false;

            bPagetype = true;
            bContent = true;
            bBottommenu = true;
            bProcessbar = true;
            switch (rightType)
            {
                case PrivilegeType.ShowOnly://只展示
                    if (pageType == PlusPrivilegePageType.Url3rd)
                    {
                        bContent = true;
                        bBottommenu = false;
                        bThirdpageurl = true;
                    }
                    bProcessbar = false;
                    break;

                case PrivilegeType.Third_Party://第三方权益
                    if (pageType == PlusPrivilegePageType.Url3rd)
                    {
                        bContent = true;
                        bBottommenu = false;
                        bThirdpageurl = true;
                        bProcessbar = false;
                    }
                    break;

                case PrivilegeType.Marketing_Automation://智能营销
                    bPagetype = false;
                    bAutomarketing = true;
                    break;

                default:
                    break;
            }

            return new bool[] { bPagetype, bContent, bProcessbar, bBottommenu, bThirdpageurl, bAutomarketing };
        }
        #endregion

        #region 权益发放记录
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PrivilegeGrantRecord)]
        public ActionResult GrantRecordList()
        {
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.PrivilegeGrantRecord)]
        public async Task<ActionResult> GrantRecordListView(long mallID, string cardNo, string mobile, DateTime? startCreateTime, DateTime? endCreateTime, PrivilegeGrantChannel? useChannel, PrivilegeType? privilegeType,
            string sf, string sd, string jsFunc, PrivilegeGrantType privilegeGrantType, long privilegeID, int pageIndex = 1, int pageSize = 10)
        {
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            long getUserID = await userService.GetUserIDByCardOrMobile(mallID, 0, mobile, cardNo);
            var list = await privilegeRecordRepo.GetList(mallID, getUserID, cardNo, mobile, startCreateTime, endCreateTime, useChannel, privilegeType, sf, sd, privilegeGrantType, privilegeID, pageIndex, pageSize);
            await userService.PrivilegeRecordUserInfo(mallID, list);
            long count = await privilegeRecordRepo.GetCount(mallID, getUserID, cardNo, mobile, startCreateTime, endCreateTime, useChannel, privilegeType, privilegeGrantType, privilegeID);

            Tuple<string, string> tuple;
            foreach (var t in list)
            {
                tuple = PrivilegeRecordBusiness.GetInstance.GetGrantContent(t, true);
                if (tuple != null)
                {
                    t.GrantContent = tuple.Item1 + tuple.Item2;
                }

                #region 敏感数据处理
                t.Mobile = PrivacyDataBusiness.ReplaceMobile(base.CurrentUser, t.Mobile, DataPermissionType.Query);
                #endregion
            }

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            return View();
        }
        #endregion
    }
}