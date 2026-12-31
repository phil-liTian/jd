using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Service;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Filters;
using Mc.MemberPro.MP.WebSite.Util;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Formatting;
using System.Threading.Tasks;
using System.Web;
using Mc.MemberPro.Entity;
using Mc.MemberPro.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public class MemberPlusRedeemCodeController : BaseController
    {
        #region 初始化

        private readonly RedeemCodeRepo redeemCodeRepo;

        private readonly RedeemCodeGenerateTaskRepo redeemCodeGenerateTaskRepo;

        private readonly PriceSpecRepo priceSpecRepo;

        private readonly CardLevelRepo cardLevelRepo;

        private readonly RedeemCodeDetailExportService redeemCodeDetailExportService;

        private readonly PriceSpecService priceSpecService;


        public MemberPlusRedeemCodeController(RedeemCodeRepo redeemCodeRepo, RedeemCodeGenerateTaskRepo redeemCodeGenerateTaskRepo
            , PriceSpecRepo priceSpecRepo, CardLevelRepo cardLevelRepo, RedeemCodeDetailExportService redeemCodeDetailExportService
            , PriceSpecService priceSpecService)
        {
            this.redeemCodeRepo = redeemCodeRepo;
            this.redeemCodeGenerateTaskRepo = redeemCodeGenerateTaskRepo;
            this.priceSpecRepo = priceSpecRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.redeemCodeDetailExportService = redeemCodeDetailExportService;
            this.priceSpecService = priceSpecService;
        }
        #endregion

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusRedeemCodeList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 列表详情页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusRedeemCodeList)]
        public async Task<ActionResult> ListView(long mallID, string keyword, DateTime? startenableTime, DateTime? endenableTime,
            long cardLevelID, long skuID, long autoSkuID,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                //获取卡级对应的规格ID集合
                List<long> skuIDList = await priceSpecService.GetIDsByCardLevel(mallID, cardLevelID);

                var list = await redeemCodeRepo.GetList(mallID, keyword, startenableTime, endenableTime, skuIDList, skuID, autoSkuID, pageIndex, pageSize);

                long count = await redeemCodeRepo.GetCount(mallID, keyword, startenableTime, endenableTime, skuIDList, skuID, autoSkuID);

                List<long> skuIDs = list.Select(x => x.SkuID).Distinct().ToList();
                var PriceSpecList = await priceSpecRepo.GetByIDs(mallID, skuIDs);

                var cardLevelIDs = PriceSpecList.Select(A => A.CardLevelID).Distinct().ToList();
                var cardLevels = await cardLevelRepo.GetListAsync(A => cardLevelIDs.Contains(A.ID) && A.MallID == mallID);

                ViewBag.priceSpecList = PriceSpecList;
                ViewBag.cardLevels = cardLevels;
                ViewBag.list = list;
                ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

                return View();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }


        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusRedeemCodeList)]
        public async Task<ActionResult> Info(long ID, long mallID)
        {
            var model = await redeemCodeRepo.GetAsync(t => t.ID == ID && t.MallID == mallID);

            var priceSpec = model != null ? await priceSpecRepo.GetByID(mallID, model.SkuID) : null;

            var cardLevel = priceSpec != null ? await cardLevelRepo.GetByID(mallID, priceSpec.CardLevelID) : null;

            ViewBag.cardLevel = cardLevel;
            ViewBag.priceSpec = priceSpec;
            ViewBag.model = model;

            return View();
        }

        /// <summary>
        /// 新增兑换码
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusRedeemCodeEdit)]
        public async Task<ActionResult> Edit(long mallID)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }
            var cardLevelList = await cardLevelRepo.GetListAsync(A => A.MallID == MallID && A.Del == false && A.Status == 1);

            ViewBag.model = cardLevelList;

            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusRedeemCodeEdit)]
        //[ValidateInput(false)]
        public async Task<JsonResult> DoSave(RedeemCode model, long MallID)
        {
            bool flag = false;
            string err = string.Empty;

            try
            {
                Valid(model);

                #region 生成兑换码记录

                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;

                model.MallID = MallID;
                model.EnableTime = DateTime.Now;
                model.CreateDetailStatus = CreateDetailStatus.NotStart;
                model.UpdatorID = userID;
                model.Updator = userName;
                model.CreatorID = userID;
                model.Creator = userName;

                await redeemCodeRepo.InsertAsync(model);

                #endregion

                #region 创建兑换码生成任务

                RedeemCodeGenerateTask redeemCodeGenerateTask = new RedeemCodeGenerateTask();
                redeemCodeGenerateTask.MallID = MallID;
                redeemCodeGenerateTask.RedeemCodeID = model.ID;
                await redeemCodeGenerateTaskRepo.InsertAsync(redeemCodeGenerateTask);

                #endregion


                long redeemCodeID = model.ID;
                flag = true;

                return Json(new { success = flag, err = err, id = redeemCodeID });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        /// <summary>
        /// 校验表单数据有效性
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private bool Valid(RedeemCode model)
        {
            if (model == null)
            {
                throw new Exception("提交数据为空，请重试！");
            }
            if (string.IsNullOrWhiteSpace(model.Title) || model.Title.Trim().Length > 15)
            {
                throw new Exception("请填写兑换码标题！最多15个字");
            }
            if (model.Releaser != null && model.Releaser.Trim().Length > 10)
            {
                throw new Exception("发放人最多10个字");
            }
            if (model.ExpireTime == null)
            {
                throw new Exception("请选择过期时间！");
            }

            if (model.ExpireTime != null && model.ExpireTime < DateTime.Now)
            {
                throw new Exception("过期时间不得早于当前时间！");
            }

            if (model.Count < 1 || model.Count > 10000)
            {
                throw new Exception("请输入1-10000之间的整数数字");
            }

            return true;
        }

        /// <summary>
        /// 生成兑换码
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusRedeemCodeEdit)]
        public async Task<JsonResult> GenerateRedeemCode(long mallID, long ID)
        {
            bool success = false;
            string err = "错误，操作失败！";
            try
            {
                if (mallID <= 0)
                {
                    return Json(new { success = success, err = string.Format("参数有误，mallID:{0}", mallID) });
                }

                var obj = await redeemCodeGenerateTaskRepo.GetAsync(t => t.MallID == mallID && t.RedeemCodeID == ID);
                if (obj == null)
                {
                    return Json(new { success = success, err = string.Format("操作失败，找不到此数据mallID:{0} RedeemCodeID:{1}", mallID, ID) });
                }

                if (obj.GenerateStatus != GenerateStatus.NotActive)
                {
                    return Json(new { success = success, err = string.Format("操作失败，兑换码生成中， RedeemCodeID:{0}", ID) });
                }

                await redeemCodeRepo.UpdateOneAsync((A => A.MallID == mallID && A.ID == ID),
                    A => A.Set(R => R.CreateDetailStatus, CreateDetailStatus.OnProgress));

                await redeemCodeGenerateTaskRepo.UpdateOneAsync((A => A.MallID == mallID && A.RedeemCodeID == ID),
                    A => A.Set(R => R.GenerateStatus, GenerateStatus.Active));

                success = true;
                return Json(new { success = success, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = success, err = ex.Message });
            }
        }

        /// <summary>
        /// 导出兑换码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="redeemCodeID">兑换码明细RedeemCodeID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusRedeemCodeList)]
        public async Task<JsonResult> Export(long mallID, long redeemCodeID)
        {
            ResponseModel response = new ResponseModel();

            await redeemCodeDetailExportService.RedeemCodeDetailExport(mallID, base.CurrentUser.ID, redeemCodeID, WebConfig.Export_MaxCount);

            //RedeemCodeDetailExportService.GetInstance.RedeemCodeDetailExport(
            //    mallID, base.CurrentUser.ID, redeemCodeID, WebConfig.Export_MaxCount, WebConfig.UploadUrl, WebConfig.UploadBaseKey);

            response.Message = "文件导出中，请至下载中心查看";

            return Json(response);
        }
    }
}