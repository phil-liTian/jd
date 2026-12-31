using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Common;
using Mc.CardVoucher.MP.Service.Group;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using mallServiceModel = Mc.Mall.Service.ContractModel;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 集团券模板Controller
    /// </summary>
    public class GroupRuleController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static readonly CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static readonly CMSService cmsService = new CMSService();

        #endregion

        #region 集团券模板列表 相关

        #region 券模板列表页面
        /// <summary>
        /// 券模板列表页面
        /// 注：可以跟商场券公用一个View的，但时间有限，来不及写通用View，就只好先单独加
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponList)]
        public ActionResult CardVoucherList()
        {
            ViewBag.Title = "券模板管理";
            ViewBag.cvTypeID = Request.Query["cvTypeID"];
            ViewBag.IsWXCoupon = false;
            return View();
        }
        #endregion

        #region 模板分页查询
        /// <summary>
        /// 模板分页查询
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponList)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherPage(CardVoucherRule cvr, int pageIndex, int pageSize, bool isPWDVer = false, bool isThirdVCode = false, bool isStock = false, DateTime? createTimeBegin = null, DateTime? createTimeEnd = null, DateTime? updateTimeBegin = null, DateTime? updateTimeEnd = null)
        {
            cvr.State = State.Normal;
            if (createTimeEnd != null)
            {
                //给结束时间加上23:59:59
                createTimeEnd = createTimeEnd.Value.Date.AddDays(1).AddSeconds(-1);
            }
            if (updateTimeEnd != null)
            {
                //给结束时间加上23:59:59
                updateTimeEnd = updateTimeEnd.Value.Date.AddDays(1).AddSeconds(-1);
            }
            var data = await cvrService.GetPageList3(cvr, createTimeBegin ?? DateTime.MinValue, createTimeEnd ?? DateTime.MinValue, pageSize: pageSize, pageIndex: pageIndex, isPWDVer: isPWDVer, isThirdVCode: isThirdVCode, isStock: isStock, blevelType: ContractModel.BlevelType.Group, updateTimeBegin: updateTimeBegin ?? DateTime.MinValue, updateTimeEnd: updateTimeEnd ?? DateTime.MinValue);
            data.Page = new Pager().GetJumperForAjax(pageIndex, pageSize, data.Count, "CVL.PageSelect({0})");
            return Json(data);
        }
        #endregion

        #region 券模板删除
        /// <summary>
        /// 券模板删除
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherDelete(long id)
        {
            var result = await cvrService.DeleteGroupCouponRule(id, currentUser.ID, currentUser.Name, MGroupID);
            return Json(result);
        }
        #endregion

        #region 券模板复制
        /// <summary>
        /// 券模板复制
        /// </summary>
        /// <param name="id">卡券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherCopy(long id)
        {
            //获取选择的券模板数据
            Result<CardVoucherRule> cvrResult = await cvrService.GetByCVRIDAndMallID(id, 0, MGroupID);
            if (cvrResult.Code != Code.Success) { return Json(cvrResult); }

            CardVoucherRule cvr = cvrResult.Data;

            cvr.LevelType = LevelType.Group;
            cvr.CreateLevelType = CreateLevelType.OneSelf;
            Result result = await cvrService.Add(cvr, 2, currentUser.ID, currentUser.Name);

            return Json(result);
        }
        #endregion

        #region 操作券模板库存

        /// <summary>
        /// 操作券模板库存
        /// </summary>
        /// <param name="id">券模板ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="storeCount">库存</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> OperatingCouponRuleStoreCount(long id, long groupID, int storeCount)
        {
            var cvr = await cvrService.OperatingStoreCount(id, storeCount, 0, groupID, currentUser.ID, currentUser.Name);
            Result result = new Result();
            result.Code = cvr == null ? Code.Failure : Code.Success;
            result.Message = result.Code.Description();
            return Json(result);
        }

        #endregion

        #endregion

        #region 集团券模板查看页面
        /// <summary>
        /// 集团券模板查看页面
        /// </summary>
        /// <param name="cvrid">券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponList)]
        public async Task<ActionResult> CardVoucherView(long cvrid, int cvTypeID)
        {
            ViewBag.Title = "券管理";
            ViewBag.KLHX = false;
            ViewBag.Type = cvTypeID;

            ViewBag.BSList = null;

            var mallList = await cmsService.GetMallBaseInfoList(MGroupID, 0);
            ViewBag.Mall = new ContractModel.DTO.MP.Rule.MallBaseInfoModel();
            ViewBag.MallList = JsonConvert.SerializeObject(mallList);

            var shopList = await cmsService.GetShopVerifyAndHasPwd(MGroupID, 0);
            ViewBag.ShopList = JsonConvert.SerializeObject(shopList);

            var rs = await cvrService.GetByCVRIDAndMallID(cvrid, 0, MGroupID);
            ViewBag.isPutIn = RuleHandle.IsPutIn(rs.Data);//此处判断是否进行投放过
            ViewBag.CVRModel = rs.Data;
            ViewBag.Data = JsonConvert.SerializeObject(rs);

            //是否为查看（true：查看）
            ViewBag.IsInfo = true;

            return View("~/Views/CardVoucher/CardVoucherEdit.cshtml");
        }
        #endregion

        #region 集团券模板编辑页面

        /// <summary>
        /// 集团券模板管理页面
        /// </summary>
        /// <param name="cvrid">券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponEdit)]
        public async Task<ActionResult> CardVoucherEdit(long cvrid, int cvTypeID)
        {
            ViewBag.Title = "券管理";
            ViewBag.KLHX = false;
            ViewBag.Type = cvTypeID;

            ViewBag.BSList = null;

            var mallList = await cmsService.GetMallBaseInfoList(MGroupID, 0);
            ViewBag.Mall = new ContractModel.DTO.MP.Rule.MallBaseInfoModel();
            ViewBag.MallList = JsonConvert.SerializeObject(mallList);

            var shopList = await cmsService.GetShopVerifyAndHasPwd(MGroupID, 0);
            ViewBag.ShopList = JsonConvert.SerializeObject(shopList);
            ViewBag.Data = null;
            //判断是新增还是修改
            if (cvrid > 0)
            {
                var rs = await cvrService.GetByCVRIDAndMallID(cvrid, 0, MGroupID);
                ViewBag.isPutIn = RuleHandle.IsPutIn(rs.Data);//此处判断是否进行投放过
                ViewBag.CVRModel = rs.Data;
                ViewBag.Data = JsonConvert.SerializeObject(rs);
            }

            return View("~/Views/CardVoucher/CardVoucherEdit.cshtml");
        }

        #endregion

        #region 券模板新增

        /// <summary>
        /// 券模板新增
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="isJoinShopApply">核销方应用配置</param>
        /// <param name="sysResInfo">跳转按钮的系统配置</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherAdd(CardVoucherRule cvr, bool isJoinShopApply, mallServiceModel.SysfunctionResModel sysResInfo)
        {
            #region XSS验证
            if (!RuleHandle.XSSValidate(cvr))
            {
                return Json(new Result() { Code = Code.Failure, Message = "提交失败，请勿输入html标签或JS脚本！" });
            }
            #endregion

            cvr.LevelType = LevelType.Group;
            cvr.CreateLevelType = CreateLevelType.OneSelf;
            Result result = await cvrService.Add(cvr, 2, currentUser.ID, currentUser.Name, sysResInfo);

            return Json(result);
        }
        #endregion

        #region 券模板修改

        /// <summary>
        /// 券模板修改
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="isJoinShopApply">核销方应用配置</param>
        /// <param name="sysResInfo">跳转按钮的系统配置</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> CardVoucherModify(CardVoucherRule cvr, bool isJoinShopApply, mallServiceModel.SysfunctionResModel sysResInfo)
        {
            #region XSS验证

            if (!RuleHandle.XSSValidate(cvr))
            {
                return Json(new Result() { Code = Code.Failure, Message = "提交失败，请勿输入html标签或JS脚本！" });
            }
            #endregion

            var result = await cvrService.GroupModify(cvr, isJoinShopApply, currentUser.ID, currentUser.Name, WebConfig.Max_GroupRule_Edit_JoinMall_SendCoupon_Count, sysResInfo);

            return Json(result);
        }

        #endregion

        #region  获取券模板对应的已发券数量
        /// <summary>
        /// 获取券模板对应的已发券数量
        /// </summary>
        /// <param name="cvrid">券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> IsJoinMallCanUpdate(long cvrid)
        {
            var result = await GroupRuleService.GetInstance.IsJoinMallCanUpdate(MGroupID, cvrid, WebConfig.Max_GroupRule_Edit_JoinMall_SendCoupon_Count);
            return Json(result);
        }
        #endregion
    }
}