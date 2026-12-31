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
    public class MemberPlusCardLevelController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        public MemberPlusCardLevelController(CardLevelRepo cardLevelRepo)
        {
            this.cardLevelRepo = cardLevelRepo;
        }

        #endregion

        #region 卡级
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusCardLevelList)]
        public async Task<ActionResult> List()
        {
            //获取所有未删除的卡级，用于新增/编辑卡级时，配置可切换卡级列表
            var cardLevelList = await cardLevelRepo.GetListAsync(A => A.MallID == MallID && !A.Del);

            ViewBag.cardLevelList = cardLevelList;
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusCardLevelList)]
        public async Task<ActionResult> ListView(long mallID,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }

            var list = await cardLevelRepo.GetAll(mallID);
            long count = list.Count;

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
        [CheckPermission(PermissionList.MemberPlusCardLevelEdit)]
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
                    await cardLevelRepo.Del(ID, userID, userName);
                }
                else
                {
                    await cardLevelRepo.ChangeStatus(ID, status, userID, userName);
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
        [CheckPermission(PermissionList.MemberPlusCardLevelEdit)]
        public async Task<IActionResult> EditCardLevel(long mallID, long CardLevelId)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }

            if (CardLevelId <= 0)
            {
                return Utils.GotoError(2, "CardLevelId参数有误");
            }
            var model = await cardLevelRepo.GetByID(mallID, CardLevelId);
            var rulesJson = model != null ? Newtonsoft.Json.JsonConvert.SerializeObject(model) : "";

            var list = await cardLevelRepo.GetListAsync(A => A.ID != CardLevelId && A.MallID == MallID && A.Del == false);
            var cardLevels = list != null ? Newtonsoft.Json.JsonConvert.SerializeObject(list) : "";

            return Json(new { rulesJson, cardLevels });
        }
        /// <summary>
        /// 获取所有卡级，供卡级页面调用
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusCardLevelEdit)]
        public async Task<IActionResult> GetCardLevelByID(long mallID, long cardLevelID)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }

            if (cardLevelID <= 0)
            {
                return Utils.GotoError(2, "CardLevelID参数有误");
            }

            var cardLevel = await cardLevelRepo.GetAsync(A => A.MallID == MallID && A.ID == cardLevelID);

            var rulesJson = cardLevel != null ? Newtonsoft.Json.JsonConvert.SerializeObject(cardLevel) : "";

            return Json(new { model = rulesJson });
        }

        /// <summary>
        /// 获取所有启用，未删除的卡级信息，供其它页面调用
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAllActiveCardLevels(long mallID)
        {
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }

            var list = await cardLevelRepo.GetListAsync(A => A.MallID == MallID && A.Status == 1 && A.Del == false);

            var rulesJson = list != null ? Newtonsoft.Json.JsonConvert.SerializeObject(list) : "";

            return Json(new { model = rulesJson });
        }


        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusCardLevelEdit)]
        //[ValidateInput(false)]
        public async Task<JsonResult> DoSave(CardLevel model, long MallID)
        {
            bool flag = false;
            string err = string.Empty;

            try
            {
                Valid(model);

                long userID = Identity.CMSUser.ID;
                string userName = Identity.CMSUser.Name;

                long cardLevelID = model.ID;
                model.Status = 0;//每次新增/编辑时，都置卡级为未启用
                model.UpdateTime = DateTime.Now;
                model.Updator = userName;
                model.UpdatorID = userID;

                if (model.ID == 0)//新增卡级
                {
                    await cardLevelRepo.InsertAsync(model);
                }
                else  //更新卡级
                {
                    var cardLevel = await cardLevelRepo.GetByID(MallID, model.ID);
                    if (cardLevel == null)
                    {
                        return Json(new { success = flag, err = "参数错误，数据不存在！ID:" + model.ID });
                    }

                    await cardLevelRepo.UpdateOneAsync(model);
                    flag = true;
                }

                cardLevelID = model.ID;
                flag = true;

                return Json(new { success = flag, err = err, id = cardLevelID });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        private bool Valid(CardLevel model)
        {
            #region 基本数据
            if (model == null)
            {
                throw new Exception("提交数据为空，请重试！");
            }
            if (string.IsNullOrWhiteSpace(model.CardLevelName) || model.CardLevelName.Trim().Length > 14)
            {
                throw new Exception("请填写卡级名称！最多14个字");
            }
            #endregion

            return true;
        }
        #endregion
    }
}