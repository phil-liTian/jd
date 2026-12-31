using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Exceptions;
using Mc.MemberPro.MP.WebSite.Filters;
using Mc.MemberPro.MP.WebSite.Model;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public partial class MemberPlusConfigController : BaseController
    {
        #region 页面配置
        /// <summary>
        /// 页面配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusConfigEdit, PermissionList.MemberPlusConfigEditEx)]
        public async Task<ActionResult> EditPage()
        {
            var mallID = MallID;
            if (!CheckLoginUtil.IsHasPermission(PermissionList.MemberPlusConfigEdit))
            {
                Response.Redirect("EditEx?MallID=" + mallID, true);
            }
            if (mallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }
            var model = await memberPlusConfigRepo.GetAsync(t => t.MallID == mallID && t.Del == false);
            if (model == null) { model = new MemberPlusConfig(); }
           
            ViewBag.model = model;
            ViewBag.opType = model.ID == 0 ? 1 : 2;//1：新增，2：编辑
            //获取及拼接轮播图数据
            ViewBag.slideShowModelListJson = SlideShowGet(model.SlideShowList);
            ViewBag.pageMenuModelListJson = SlideShowGet(model.PageMenuList);
            return View();
        }

        #region 付费会员相关配置 保存前的数据校验
        /// <summary>
        /// 页面配置 保存前的数据校验
        /// </summary>
        /// <param name="model">付费会员相关配置实体</param>
        /// <param name="slideShowModelList">轮播图</param>
        /// <returns></returns>
        private bool ValidPage(MemberPlusConfig model, List<SlideShowModel> slideShowModelList, List<SlideShowModel> pageMenuModelList)
        {
            #region 基本校验
            if (model == null)
            {
                throw new Exception("提交数据为空，请重试！");
            }
            if (model.MallID <= 0)
            {
                throw new Exception("MallID参数有误！");
            }
            #endregion          

            #region url
            if (!string.IsNullOrWhiteSpace(model.DetailUrl) && !Utils.IsURL(model.DetailUrl))
            {
                throw new Exception("付费会员详细介绍URL 填写有误！请检查");
            }
            if (!string.IsNullOrWhiteSpace(model.PageBuyUrl) && !Utils.IsURL(model.PageBuyUrl))
            {
                throw new Exception("付费会员购买/续费页跳转链接 填写有误！请检查");
            }
            #endregion

            //轮播图数据校验
            SlideShowValid(slideShowModelList,5);
          
            //轮播图数据拼接
            SlideShowJoint(model, slideShowModelList);

            //首页菜单栏数据校验
            SlideShowValid(pageMenuModelList);

            //首页菜单栏数据拼接
            PageItemJoint(model, pageMenuModelList);

            return true;
        }
        #endregion

        #region 页面配置 保存数据
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusConfigEdit)]
        //[ValidateInput(false)]
        public async Task<JsonResult> DoSavePage(MemberPlusConfig model, List<SlideShowModel> slideShowModelList,List<SlideShowModel> pageMenuModelList)
        {
            bool flag = false;
            string err = string.Empty;

            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;
            var mallID = MallID;

            try
            {
                //验证
                ValidPage(model, slideShowModelList, pageMenuModelList);               

                if (model.ID == 0)
                {
                    await memberPlusConfigRepo.InsertAsync(model, userID, userName);
                }
                else
                {
                    var originModel = await memberPlusConfigRepo.GetAsync(x => x.ID == model.ID && x.Del == false);
                    if (originModel == null)
                    {
                        return Json(new { success = flag, err = "参数错误，数据不存在！ID:" + model.ID });
                    }
                    var oldomcc = originModel.ToBsonDocument();
                    //基本信息-首页
                    originModel.IsShowRedeemIndex = model.IsShowRedeemIndex;
                    originModel.DetailUrl = model.DetailUrl;
                    originModel.SlideShowList = model.SlideShowList;
                    originModel.PageMenuList = model.PageMenuList;

                    //购买/续费
                    originModel.PageBuyPhoto = model.PageBuyPhoto;
                    originModel.PageBuyUrl = model.PageBuyUrl;
                    originModel.IsShowRedeemConfirm = model.IsShowRedeemConfirm;

                    //权益详情页
                    originModel.IsShowCardLevelOnPrivilege = model.IsShowCardLevelOnPrivilege;
                   
                    await memberPlusConfigRepo.UpdateAsync(x => x.ID == originModel.ID, originModel, oldomcc, userID, userName);
                }

                flag = true;
                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }
        #endregion

        #endregion

        #region 高级配置
        private bool Valid(IdCardAppConfig model)
        {
            if (model == null)
            {
                throw new Exception("提交数据为空，请重试！");
            }
            if (model.MallID <= 0)
            {
                throw new Exception("MallID参数有误！");
            }

            return true;
        }

        [CheckPermission(PermissionList.MemberPlusConfigEditEx)]
        public async Task<ActionResult> EditEx()
        {
            if (MallID <= 0)
            {
                return Utils.GotoError(2, "MallID参数有误");
            }
            var model = await idCardAppConfigRepo.GetAsync(t => t.MallID == MallID && t.Del == false);
            ViewBag.model = model != null ? model : new IdCardAppConfig();
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusConfigEditEx)]
        public async Task<JsonResult> DoSaveEx(IdCardAppConfig model)
        {
            bool flag = false;
            string err = string.Empty;

            long userID = Identity.CMSUser.ID;
            string userName = Identity.CMSUser.Name;
            var mallID = MallID;

            try
            {
                //验证
                Valid(model);

                //Trim(model);

                if (model.ID == 0)
                {
                    await idCardAppConfigRepo.InsertAsync(model, userID, userName);
                    flag = true;
                }
                else
                {
                    var originModel = await idCardAppConfigRepo.GetAsync(x => x.ID == model.ID);
                    if (originModel != null)
                    {
                        var oldomcc = originModel.ToBsonDocument();
                        //高级配置
                        originModel.IncomeVisible = model.IncomeVisible;
                        originModel.IsCheckIdCard = model.IsCheckIdCard;
                        originModel.CheckIdCardType = model.CheckIdCardType;
                        originModel.DelayRenewInform = model.DelayRenewInform;
                        ////实名认证账号
                        //originModel.AppID = model.AppID;
                        //originModel.AppSecret = model.AppSecret;
                        //originModel.AppCode = model.AppCode;

                        await idCardAppConfigRepo.UpdateAsync(x => x.ID == originModel.ID, originModel, oldomcc, userID, userName);
                        flag = true;
                    }
                    else
                    {
                        return Json(new { success = flag, err = "参数错误，不存在该数据！" });
                    }
                }

                flag = true;
                return Json(new { success = flag, err = err });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }
        #endregion
    }
}