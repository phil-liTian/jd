using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Service;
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
        #region 初始化
        private readonly MemberPlusConfigRepo memberPlusConfigRepo;
        private readonly IdCardAppConfigRepo idCardAppConfigRepo;
        private readonly AutoIncrementedRepo autoIncrementedRepo;

        private readonly OrderRefundService orderRefundService;

        public MemberPlusConfigController(MemberPlusConfigRepo memberPlusConfigRepo, IdCardAppConfigRepo idCardAppConfigRepo
            , AutoIncrementedRepo autoIncrementedRepo, OrderRefundService orderRefundService)
        {
            this.memberPlusConfigRepo = memberPlusConfigRepo;
            this.idCardAppConfigRepo = idCardAppConfigRepo;
            this.autoIncrementedRepo = autoIncrementedRepo;
            this.orderRefundService = orderRefundService;
        }
        #endregion

        /// <summary>
        /// 付费会员相关配置 编辑页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusConfigEdit, PermissionList.MemberPlusConfigEditEx)]
        public async Task<ActionResult> Edit()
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

            var model = await GetConfigByEdit(mallID);
            ViewBag.model = model;
            ViewBag.opType = model.ID == 0 ? 1 : 2;//1：新增，2：编辑

            //待审核的退单总数量
            ViewBag.waitAuditCount = 0;
            if (ViewBag.opType == 2)
            {
                ViewBag.waitAuditCount = await orderRefundService.GetCountByWaitAudit(mallID);
            }

            return View();
        }

        private async Task<MemberPlusConfig> GetConfigByEdit(long mallID)
        {
            var model = await memberPlusConfigRepo.GetAsync(t => t.MallID == mallID && t.Del == false);
            if (model == null)
            {
                model = new MemberPlusConfig()
                {
                    AllowRenew = true, //默认开启
                    AllowCoupon=false //默认关闭
                };
            }
            if (model.DescType == ConfigDescType.None)
            {
                model.DescType = ConfigDescType.HomePage;
            }

            return model;
        }

        #region 付费会员相关配置 保存前的数据校验
        /// <summary>
        /// 付费会员相关配置 保存前的数据校验
        /// </summary>
        /// <param name="model">付费会员相关配置实体</param>
        /// <returns></returns>
        private bool Valid(MemberPlusConfig model)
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
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                throw new Exception("请填写 付费会员名称！");
            }
            if (string.IsNullOrWhiteSpace(model.SubTitle))
            {
                throw new Exception("请填写 付费会员简称！");
            }
            if (string.IsNullOrWhiteSpace(model.EnabledPhoto))
            {
                throw new Exception("请上传 生效中 付费会员图标！");
            }
            if (string.IsNullOrWhiteSpace(model.DisabledPhoto))
            {
                throw new Exception("请上传 未购买 付费会员图标！");
            }
            if (string.IsNullOrWhiteSpace(model.Label))
            {
                throw new Exception("请上传 付费会员标签！");
            }
            #endregion

            #region 个人中心付费会员入口校验
            if (string.IsNullOrWhiteSpace(model.Desc))
            {
                throw new ValidException("请填写 付费会员宣传文案！");
            }
            if (!System.Enum.IsDefined(typeof(ConfigDescType), model.DescType))
            {
                throw new ValidException("请选择正确的 未开通用户跳转链接类别！");
            }
            if (model.DescType == ConfigDescType.CustomLinks && string.IsNullOrWhiteSpace(model.DescUrl))
            {
                throw new ValidException("您选择了 未开通用户跳转链接类别为：“自定义链接”，请填写 链接地址");
            }
            if (model.DescType == ConfigDescType.HomePage)
            {
                model.DescUrl = string.Empty;
            }
            #endregion

            if (model.RebuyDayBeforeExpired <= 0 || model.RebuyDayBeforeExpired > 9999)
            {
                throw new Exception("续费时间 填写有误！请输入正整数，不超过9999");
            }
            if (model.CardSwitch && (model.ChangeCardAdvanceDay < 0 || model.ChangeCardAdvanceDay > 9999))
            {
                throw new Exception("变更卡级时间 填写有误！请输入正整数，不超过9999");
            }

            #region url
            if (!string.IsNullOrWhiteSpace(model.DetailUrl) && !Utils.IsURL(model.DetailUrl))
            {
                throw new Exception("付费会员详细介绍URL 填写有误！请检查");
            }
            if (!string.IsNullOrWhiteSpace(model.PageBuyUrl) && !Utils.IsURL(model.PageBuyUrl))
            {
                throw new Exception("付费会员购买/续费页跳转链接 填写有误！请检查");
            }
            //if (!string.IsNullOrWhiteSpace(model.PageDetailUrl) && !Utils.IsURL(model.PageDetailUrl))
            //{
            //    throw new Exception("付费会员详情页跳转链接 填写有误！请检查");
            //}
            #endregion

            if (string.IsNullOrWhiteSpace(model.AgreementName))
            {
                throw new Exception("请填写 购买协议显示名称！");
            }
            if (string.IsNullOrWhiteSpace(model.Agreement))
            {
                throw new Exception("请填写 购买协议内容！");
            }
            return true;
        }
        #endregion

        #region 付费会员相关配置 保存数据
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusConfigEdit)]
        //[ValidateInput(false)]
        public async Task<JsonResult> DoSave(MemberPlusConfig model)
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
                //解码
                model.Agreement = HttpUtility.UrlDecode(model.Agreement);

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

                    //从需要审核改为了无需审核
                    if (originModel.IsRefundAudit && !model.IsRefundAudit)
                    {
                        long auditCount = await orderRefundService.GetCountByWaitAudit(mallID);
                        if (auditCount > 0)
                        {
                            return Json(new { success = flag, err = $"目前存在 {auditCount} 笔待审核的退单，请处理后再进行操作" });
                        }
                    }

                    var oldomcc = originModel.ToBsonDocument();
                    //基本信息
                    originModel.Title = model.Title;
                    originModel.SubTitle = model.SubTitle;
                    originModel.EnabledPhoto = model.EnabledPhoto;
                    originModel.DisabledPhoto = model.DisabledPhoto;
                    originModel.Label = model.Label;
                    originModel.AllowRenew = model.AllowRenew;
                    originModel.AllowCoupon = model.AllowCoupon;
                    originModel.RebuyDayBeforeExpired = model.RebuyDayBeforeExpired;
                    originModel.CardSwitch = model.CardSwitch;
                    originModel.ChangeCardAdvanceDay = model.ChangeCardAdvanceDay;
                    #region 个人中心付费会员入口
                    originModel.Desc = model.Desc;
                    originModel.DescType = model.DescType;
                    originModel.DescUrl = model.DescUrl;
                    #endregion                   
                    //协议
                    originModel.AgreementSelected = model.AgreementSelected;
                    originModel.AgreementName = model.AgreementName;
                    originModel.Agreement = model.Agreement;

                    //兑换码总开关、分享入口开关
                    originModel.IsShowRedeem = model.IsShowRedeem;
                    originModel.IsShare = model.IsShare;

                    originModel.IsRefundAudit = model.IsRefundAudit;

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

        #region Common Methods

        #region 获取及拼接轮播图数据
        /// <summary>
        /// 获取及拼接轮播图数据
        /// </summary>
        /// <param name="model">付费会员相关配置实体</param>
        private string SlideShowGet(List<SlideShow> model)
        {
            if (model == null || model == null || model.Count == 0)
            {
                return string.Empty;
            }

            #region 调用接口获取信息
            var resIDList = model.Select(x => x.SysfunctionResID).ToList();
            var getSysResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Mall.Service.ContractModel.GetSysfunctionResListRequest()
            {
                ResIDList = resIDList
            });
            if (getSysResponse.Code != (int)Code.CodeEnum.Success || getSysResponse.Data == null || getSysResponse.Data.Count == 0)
            {
                Utils.GotoError(2, string.Format("获取轮播图的打开内容错误，{0}", getSysResponse.Message));
                return string.Empty;
            }
            #endregion

            #region 结果拼接
            List<SlideShowModel> slideShowModelList = new List<SlideShowModel>();
            foreach (var slideShow in model)
            {
                slideShowModelList.Add(new SlideShowModel()
                {
                    Name = slideShow.Name,
                    Photo = slideShow.PhotoUrl,
                    ResDesc = slideShow.ResDesc,
                    SysfunctionResID = slideShow.SysfunctionResID,
                    SysfunctionRes = getSysResponse.Data.FirstOrDefault(x => x.ID == slideShow.SysfunctionResID)
                });
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(slideShowModelList);
            #endregion
        }
        #endregion

        #region 轮播图处理
        /// <summary>
        /// 轮播图实体拼接
        /// </summary>
        /// <param name="model">付费会员相关配置实体</param>
        /// <param name="slideShowModelList">轮播图</param>
        private void SlideShowJoint(MemberPlusConfig model, List<SlideShowModel> slideShowModelList)
        {
            if (model == null || slideShowModelList == null || slideShowModelList.Count == 0)
            {
                return;
            }

            model.SlideShowList = new List<SlideShow>();
            foreach (var item in slideShowModelList)
            {
                model.SlideShowList.Add(new SlideShow()
                {
                    Name = item.Name,
                    PhotoUrl = item.Photo,
                    ResDesc = item.ResDesc,
                    SysfunctionResID = item.SysfunctionResID
                });
            }
        }

        /// <summary>
        /// 轮播图实体拼接
        /// </summary>
        /// <param name="model">付费会员相关配置实体</param>
        /// <param name="slideShowModelList">轮播图</param>
        private void PageItemJoint(MemberPlusConfig model, List<SlideShowModel> pageMenuModelList)
        {
            if (model == null || pageMenuModelList == null || pageMenuModelList.Count == 0)
            {
                return;
            }

            model.PageMenuList = new List<SlideShow>();
            foreach (var item in pageMenuModelList)
            {
                model.PageMenuList.Add(new SlideShow()
                {
                    Name = item.Name,
                    PhotoUrl = item.Photo,
                    ResDesc = item.ResDesc,
                    SysfunctionResID = item.SysfunctionResID
                });
            }
        }

        /// <summary>
        ///  轮播图校验
        /// </summary>
        /// <param name="slideShowModelList"></param>
        /// <param name="countLimit">0表示不限制</param>
        private void SlideShowValid(List<SlideShowModel> slideShowModelList, int countLimit = 0)
        {
            if (slideShowModelList == null || slideShowModelList.Count == 0)
            {
                return;
            }

            #region 参数校验
            if (countLimit > 0 && slideShowModelList.Count > countLimit)
            {
                throw new ValidException("轮播图最多只能有" + countLimit + "个");
            }
            int index = 1;
            foreach (var slideShow in slideShowModelList)
            {
                if (string.IsNullOrWhiteSpace(slideShow.Name))
                {
                    throw new ValidException("请填写编号 {0} 的名称", index);
                }
                if (string.IsNullOrWhiteSpace(slideShow.Photo))
                {
                    throw new ValidException("请上传编号 {0} 的图片", index);
                }
                if (slideShow.SysfunctionRes == null)
                {
                    throw new ValidException("请填写编号 {0} 的打开内容", index);
                }
                index++;
            }
            #endregion

            #region 上传 打开内容
            var updateSysRequest = new Mall.Service.ContractModel.UpdateSysfunctionResRequest() { UpdateList = new List<Mall.Service.ContractModel.SysfunctionResModel>() };
            foreach (var slideShow in slideShowModelList)
            {
                updateSysRequest.UpdateList.Add(slideShow.SysfunctionRes);
            }
            var updateSysResponse = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(updateSysRequest);
            if (updateSysResponse.Code != (int)Code.CodeEnum.Success)
            {
                throw new ValidException("上传 打开内容失败，{0}", updateSysResponse.Message);
            }
            #endregion

            #region 结果集处理
            for (int i = 0; i < updateSysResponse.Data.Count; i++)
            {
                slideShowModelList[i].SysfunctionResID = updateSysResponse.Data[i];
            }
            #endregion
        }
        #endregion

        #endregion

    }
}