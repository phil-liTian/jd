using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;
using Mc.MemberPro.Entity;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Filters;
using Mc.MemberPro.MP.WebSite.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public class MemberPlusPriceSpecController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 基础配置
        /// </summary>
        private readonly MemberPlusConfigRepo memberPlusConfigRepo;

        /// <summary>
        /// 限购次数表
        /// </summary>
        private readonly SaleCountLimitsRecordRepo saleCountLimitsRepo;

        /// <summary>
        /// 价格规格
        /// </summary>
        private readonly PriceSpecRepo priceSpecRepo;

        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;


        public MemberPlusPriceSpecController(MemberPlusConfigRepo memberPlusConfigRepo, SaleCountLimitsRecordRepo saleCountLimitsRecordRepo
            , PriceSpecRepo priceSpecRepo, CardLevelRepo cardLevelRepo)
        {
            this.memberPlusConfigRepo = memberPlusConfigRepo;
            this.saleCountLimitsRepo = saleCountLimitsRecordRepo;
            this.priceSpecRepo = priceSpecRepo;
            this.cardLevelRepo = cardLevelRepo;
        }

        #endregion

        #region 价格规格
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusPriceSpecList)]
        public ActionResult List()
        {
            //获取所有可用的

            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusPriceSpecList)]
        public async Task<ActionResult> ListView(long mallID,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }

            var list = await priceSpecRepo.GetAll(mallID);
            long count = list.Count;

            var cardLevelIDs = list.Select(A => A.CardLevelID).ToList();
            var cardLevels = await cardLevelRepo.GetListAsync(A => cardLevelIDs.Contains(A.ID) && A.MallID == MallID);

            var extStatusDict = list.ToDictionary(k => k.ID, v =>
            {
                return v.Del ? "已删除" : (v.Status == 1 ? "已启用" : "未启用");
            });
            ViewBag.extStatusDict = extStatusDict;

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.cardLevels = cardLevels;
            return View();
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusPriceSpecEdit)]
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

                if (status == -1)
                {
                    await priceSpecRepo.Del(ID, userID, userName);
                }
                else
                {
                    await priceSpecRepo.ChangeStatus(ID, status, userID, userName);
                }

                success = true;
                err = "";
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
            return Json(new { success = success, err = err });
        }

        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusPriceSpecEdit)]
        public async Task<IActionResult> EditSpec(long mallID, long SpecId)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }

            if (SpecId <= 0)
            {
                return Utils.GotoError(2, "SpecId参数有误");
            }

            PriceSpec model = null;
            model = await priceSpecRepo.GetByID(mallID, SpecId);
            if (model == null)
            {
                return Utils.GotoError(2, "id参数有误：" + mallID);
            }
            var rulesJson = model != null ? Newtonsoft.Json.JsonConvert.SerializeObject(model) : "";

            return Json(new { rulesJson });
        }
        [HttpPost]
        public async Task<IActionResult> GetSepsByCardLevel(long mallID, long cardLevelID)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }

            if (cardLevelID <= 0)
            {
                return Utils.GotoError(2, "CardLevelID参数有误");
            }

            List<PriceSpec> model = null;
            model = await priceSpecRepo.GetListByCardLevel(mallID, cardLevelID);
            if (model == null)
            {
                return Utils.GotoError(2, "id参数有误：" + mallID);
            }
            var rulesJson = model != null ? Newtonsoft.Json.JsonConvert.SerializeObject(model) : "";

            return Json(new { rulesJson });
        }

        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusPriceSpecEdit)]
        //[ValidateInput(false)]
        public async Task<JsonResult> DoSave(PriceSpec model, long MallID)
        {
            bool flag = false;
            string err = string.Empty;

            try
            {
                Valid(model);

                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;

                long specID = model.ID;
                model.Status = 0;//每次新增/编辑时，都置价格规格为未启用
                model.UpdateTime = DateTime.Now;
                model.Updator = userName;
                model.UpdatorID = userID;

                if (model.ID == 0)//新增规格值
                {
                    await priceSpecRepo.InsertAsync(model);

                    specID = model.ID;
                }
                else  //更新规格值
                {
                    var priceSpec = await priceSpecRepo.GetByID(MallID, model.ID);
                    if (priceSpec == null)
                    {
                        return Json(new { success = flag, err = "参数错误，数据不存在！ID:" + model.ID });
                    }

                    await priceSpecRepo.UpdateOneAsync(model);
                    flag = true;
                }

                flag = true;

                return Json(new { success = flag, err = err, id = specID });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        private bool Valid(PriceSpec model)
        {
            #region 基本数据
            if (model == null)
            {
                throw new Exception("提交数据为空，请重试！");
            }
            if (string.IsNullOrWhiteSpace(model.PriceSpecName) || model.PriceSpecName.Trim().Length > 10)
            {
                throw new Exception("请填写规格名称！最多10个字");
            }
            if (model.IndateType == IndateType.RelativeCycle)
            {
                if ((model.ValidDate.Year <= 0 && model.ValidDate.Month <= 0 && model.ValidDate.Quarter <= 0 && model.ValidDate.Day <= 0)
                    || model.ValidDate.Year > 99 || model.ValidDate.Month > 99 || model.ValidDate.Quarter > 99 || model.ValidDate.Day > 999999999)
                {
                    throw new Exception($"年月日时长必须大于等于1，小于等于{(model.ValidDate.Day > 0 ? "999999999" : "99")}！");
                }
            }
            else if (model.IndateType == IndateType.Fixed)
            {
                if (model.FixedDateBegin == DateTime.MinValue || model.FixedDateEnd == DateTime.MinValue)
                {
                    throw new Exception("请输入正常可用的有效期时间范围");
                }
            }

            if (model.OriginalPrice <= 0)
            {
                throw new Exception("请填写规格价格！");
            }
            if (model.Active_StartTime == null || model.Active_EndTime == null)
            {
                throw new Exception("请选择可购买时间！");
            }
            #endregion

            return true;
        }
        #endregion
    }
}