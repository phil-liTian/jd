using Mc.MemberPro.Business;
using Mc.MemberPro.ContractModel.MP.OrderRefund;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Service;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Filters;
using Mc.MemberPro.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public class MemberPlusController : BaseController
    {
        #region 初始化
        private readonly MemberPlusRepo memberPlusRepo;
        private readonly MemberPlusLifeCycleRepo memberPlusLifeCycleRepo;

        private readonly MemberPlusExportService memberPlusExportService;

        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        private readonly OrderRefundService orderRefundService;

        private readonly UserService userService;

        public MemberPlusController(MemberPlusRepo memberPlusRepo, MemberPlusLifeCycleRepo memberPlusLifeCycleRepo, CardLevelRepo cardLevelRepo
            , MemberPlusExportService memberPlusExportService, OrderRefundService orderRefundService, UserService userService)
        {
            this.memberPlusRepo = memberPlusRepo;
            this.memberPlusLifeCycleRepo = memberPlusLifeCycleRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.memberPlusExportService = memberPlusExportService;
            this.orderRefundService = orderRefundService;
            this.userService = userService;
        }
        #endregion

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusList)]
        public async Task<ActionResult> ListView(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startFirstBuyTime, DateTime? endFirstBuyTime, int? extStatus,
            DateTime? startEnableTime, DateTime? endEnableTime, long cardLevelID,
            string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = MemberPlusStatusHelper.GetPlusStatusPair(extStatus);
            var status = tuple.Item1;
            var memberProStatus = tuple.Item2;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            long getUserID = await userService.GetUserIDByCardOrMobile(mallID, Convert.ToInt64(userID), mobile, cardNo);
            userID = getUserID == 0 ? "" : getUserID.ToString();
            var list = await memberPlusRepo.GetList(mallID, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startFirstBuyTime, endFirstBuyTime, memberProStatus, status, startEnableTime, endEnableTime, cardLevelID, sf, sd, pageIndex, pageSize);
            await userService.MemberPlusUserInfo(mallID, list);
            long count = await memberPlusRepo.GetCount(mallID, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startFirstBuyTime, endFirstBuyTime, memberProStatus, status, startEnableTime, endEnableTime, cardLevelID);

            List<long> CardLevelIDs = list.Select(A => A.CardLevelID).Distinct().ToList();
            var cardLevels = await cardLevelRepo.GetListAsync(A => CardLevelIDs.Contains(A.ID) && A.MallID == mallID);

            #region 敏感数据处理
            if (list != null && list.Count > 0)
            {
                foreach (MemberPlus memberPlus in list)
                {
                    memberPlus.Mobile = PrivacyDataBusiness.ReplaceMobile(base.CurrentUser, memberPlus.Mobile, DataPermissionType.Query);
                    memberPlus.RealName = PrivacyDataBusiness.ReplaceName(base.CurrentUser, memberPlus.RealName, DataPermissionType.Query);
                    memberPlus.IDNumber = PrivacyDataBusiness.ReplaceIdCardNumber(base.CurrentUser, memberPlus.IDNumber, DataPermissionType.Query);
                }
            }
            #endregion

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.cardLevels = cardLevels;

            var extStatusDict = list.ToDictionary(k => k.ID, v => MemberPlusStatusHelper.GetExtStatusDesc(v.MemberPlusStatus, v.Status));
            ViewBag.extStatusDict = extStatusDict;
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusExport)]
        public async Task<JsonResult> Export(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startFirstBuyTime, DateTime? endFirstBuyTime, int? extStatus,
            DateTime? startEnableTime, DateTime? endEnableTime, long cardLevelID, string sf, string sd)
        {
            var tuple = MemberPlusStatusHelper.GetPlusStatusPair(extStatus);
            var status = tuple.Item1;
            var memberProStatus = tuple.Item2;

            long getUserID = await userService.GetUserIDByCardOrMobile(mallID, Convert.ToInt64(userID), keyword, cardNo);
            userID = getUserID == 0 ? "" : getUserID.ToString();
            var response = await memberPlusExportService.MemberPlusExport(mallID, base.CurrentUser, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startFirstBuyTime
                , endFirstBuyTime, memberProStatus, status, startEnableTime, endEnableTime, cardLevelID, sf, sd, WebConfig.Export_MaxCount);
            return Json(response);
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusEdit)]
        public async Task<JsonResult> ChangeStatus(int ID, int status, string desc)
        {
            bool success = false;
            string err = "错误，操作失败！";
            var mallID = MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            try
            {
                if (mallID <= 0)
                {
                    return Json(new { success = success, err = string.Format("参数有误，mallID:{0}", mallID) });
                }
                if (status != 0 && status != 1)
                {
                    return Json(new { success = success, err = string.Format("参数有误，status:{0}", status) });
                }

                var obj = await memberPlusRepo.GetAsync(t => t.MallID == mallID && t.ID == ID && t.Del == false);
                if (obj == null)
                {
                    return Json(new { success = success, err = string.Format("操作失败，找不到此数据mallID:{0} id:", mallID, ID) });
                }

                //调接口
                var res = await Mc.MemberPro.Service.Client.APIClient.GetInstance.FreezeAsync(new ContractModel.Service.V1.MemberPlus.FreezeRequest()
                {
                    MallID = mallID,
                    MemberPlusID = ID,
                    UserID = obj.UserID,
                    OperateID = userID,
                    OperateName = userName,
                    Desc = desc,
                    Freeze = status
                });
                success = true;
                return Json(new { success = success, err = "操作成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = success, err = ex.Message });
            }
        }


        /// <summary>
        /// 修改实名认证信息
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="realName"></param>
        /// <param name="idNumber"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusEdit)]
        public async Task<JsonResult> UpdateIdCard(int ID, string realName, string idNumber)
        {
            var mallID = MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            try
            {
                if (mallID <= 0 || string.IsNullOrWhiteSpace(realName) || string.IsNullOrWhiteSpace(idNumber))
                {
                    return Json(new { success = false, err = "参数有误" });
                }

                var memberPlus = await memberPlusRepo.GetByID(mallID, ID);
                if (memberPlus == null)
                {
                    return Json(new { success = false, err = string.Format("操作失败，找不到此数据mallID:{0} id:", mallID, ID) });
                }

                #region 调用实名认证
                var res = await Mc.MemberPro.Service.Client.APIClient.GetInstance.CheckIdCardAuthenticationAsync(new ContractModel.Service.V1.MemberPlus.CheckIdCardAuthenticationRequest()
                {
                    MallID = mallID,
                    UserID = memberPlus.UserID,
                    IDNumber = idNumber,
                    RealName = realName
                });
                if (res.Code != (int)Code.CodeEnum.Success)
                {
                    return Json(new { success = false, err = res.Message });
                }
                if (!res.Data.PassAuthentication)
                {
                    return Json(new { success = false, err = "新提交的实名认证信息未校验通过，请检查提交信息是否正确。" });
                }
                #endregion

                //确认提交的实名信息是否已经被其它付费会员绑定
                bool existsOther = await memberPlusRepo.ExistBindForOtherIdCard(mallID, memberPlus.UserID, realName, idNumber);
                if (existsOther)
                {
                    return Json(new { success = false, err = "新提交的实名认证信息已被其它用户认证绑定，请核对后操作。" });
                }

                //修改指定付费会员的实名认证信息
                await memberPlusRepo.UpdateIdCard(memberPlus.ID, realName, idNumber, userID, userName);

                return Json(new { success = true, err = "操作成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 删除实名认证信息
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="realName"></param>
        /// <param name="idNumber"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusEdit)]
        public async Task<JsonResult> DelIdCard(int ID)
        {
            var mallID = MallID;
            var userID = Identity.CMSUser.ID;
            var userName = Identity.CMSUser.Name;

            try
            {
                if (mallID <= 0)
                {
                    return Json(new { success = false, err = "参数有误" });
                }

                var memberPlus = await memberPlusRepo.GetByID(mallID, ID);
                if (memberPlus == null)
                {
                    return Json(new { success = false, err = string.Format("操作失败，找不到此数据mallID:{0} id:", mallID, ID) });
                }

                //删除指定付费会员的实名认证信息
                await memberPlusRepo.UpdateIdCard(memberPlus.ID, "", "", userID, userName);

                return Json(new { success = true, err = "操作成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }



        [CheckPermission(PermissionList.MemberPlusList)]
        public async Task<ActionResult> Info(long ID)
        {
            var model = await memberPlusRepo.GetAsync(t => t.ID == ID && t.Del == false);
            if (model == null)
            {
                throw new Exception("找不到付费会员数据，ID:" + ID);
            }
            var cardLevel = await cardLevelRepo.GetAsync(A => A.ID == model.CardLevelID);

            model.Mobile = PrivacyDataBusiness.ReplaceMobile(base.CurrentUser, model.Mobile, DataPermissionType.Query);
            model.RealName = PrivacyDataBusiness.ReplaceName(base.CurrentUser, model.RealName, DataPermissionType.Query);
            model.IDNumber = PrivacyDataBusiness.ReplaceIdCardNumber(base.CurrentUser, model.IDNumber, DataPermissionType.Query);

            ViewBag.model = model;
            ViewBag.cardLevel = cardLevel;
            ViewBag.extStatus = MemberPlusStatusHelper.GetExtStatusDesc(model.MemberPlusStatus, model.Status);
            return View();
        }

        /// <summary>
        /// 冻结恢复记录
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> EnableListView(long ID)
        {
            var list = await memberPlusLifeCycleRepo.GetListAsync(t => t.MemberPlusID == ID && (t.MemberPlusOperateType == MemberPlusOperateType.Freeze || t.MemberPlusOperateType == MemberPlusOperateType.UnFreeze));
            ViewBag.list = list;
            return View();
        }

        /// <summary>
        /// 退款记录
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<ActionResult> RefundListView(long userID)
        {
            var request = new GetRefundListByUserRequest()
            {
                MallID = MallID,
                UserID = userID
            };
            var response = await orderRefundService.GetRefundListByUser(request);
            ViewBag.list = response.Data != null ? response.Data : new List<GetRefundDetailModel>();
            return View();
        }
    }
}