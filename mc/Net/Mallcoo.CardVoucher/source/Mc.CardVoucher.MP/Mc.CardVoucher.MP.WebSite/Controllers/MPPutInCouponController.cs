using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 后台发券控制器
    /// </summary>
    public class MPPutInCouponController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 后台发券服务
        /// </summary>
        private static MPPutInCouponService mppicService = new MPPutInCouponService();

        /// <summary>
        /// 后台发券详细信息
        /// </summary>
        private static MPPutInInfoTRuleInfoService mpInfoSer = new MPPutInInfoTRuleInfoService();


        #endregion

        #region 后台发券主表

        /// <summary>
        /// 后台券发放模板列表页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponList)]
        public ActionResult Index(int mppicrID = 0)
        {
            //var entity = new Entity.MPPutInCouponRule()
            //{
            //    MallID = MallID,
            //    ID = mppicrID
            //};
            //var result = await mppicService.GetMPPutInCouponRulePageList(entity, DateTime.MinValue, DateTime.MinValue, null, null, DateTime.MinValue, DateTime.MinValue);
            //result.Page = new Pager().GetJumperForAjax(1, 10, result.Count, "Index.PageSelect({0})");
            //ViewBag.PageData = JsonConvert.SerializeObject(result);
            return View();
        }

        /// <summary>
        /// 后台发券编辑页面
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="code">第三方关联ID</param>
        /// <param name="name">后台发券任务的Name</param>
        /// <param name="type">发券类型</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        public async Task<ActionResult> Edit(string code, MpPutInCouponType type = MpPutInCouponType.MP, long mppicrID = 0, string name = "")
        {
            if (mppicrID == 0)
            {
                ViewBag.Title = "新增后台发券";
                //如果是新增，并且传入了type，将进入新的逻辑，去第三方拿券信息和接口信息
                if (type == MpPutInCouponType.BI || type == MpPutInCouponType.Marketing)//如果为第三方调用后台发券接口
                {
                    MPPutInCouponRule mppicr = new MPPutInCouponRule()
                    {
                        CreateID = Identity.CMSUser.ID,
                        CreateName = Identity.CMSUser.RealName,
                        IsRightAway = true,
                        MallID = MallID,
                        PutInObject = MPSendCouponObject.Custom,
                        PutInState = MPPutInState.Lock,
                        ThirdCode = code,
                        ThirdType = type,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                        UpdateID = Identity.CMSUser.ID,
                        UpdateName = Identity.CMSUser.RealName
                    };
                    if (type == MpPutInCouponType.Marketing)
                    {
                        mppicr.Title = name;
                    }
                    var mppicResult = await mppicService.GetMPPutInForThird(mppicr);
                    ViewBag.MPTitle = mppicResult.Data.Title;
                    ViewBag.MpPutInCouponRuleID = mppicResult.Data.MpPutInCouponRuleID;
                    ViewBag.MpPutInCouponInfoCount = mppicResult.Data.MpPutInCouponInfoCount;
                    //ViewBag.ThirdType = (int)mppicResult.Data.ThirdType;
                    ViewBag.Desc = "";
                    ViewBag.State = (int)mppicResult.Data.state;
                    if (mppicResult.Code != Code.Success)
                    {
                        //当传入BI时发生错误，这个新增将作为正常的卡券新增存在，此处可能需要异常处理（目前只是做提示用户）
                        if (mppicResult.Code == Code.DataIsNull)
                        {
                            ViewBag.Desc = "未获取到用户数据，请在BI系统中重试";
                        }
                        else
                        {
                            ViewBag.Desc = "跳转失败，请在BI系统中重试";
                        }
                    }
                }
            }
            else
            {
                ViewBag.Title = "修改后台发券";
            }
            ViewBag.ThirdType = (int)type;
            return View();
        }

        #endregion

        #region 后台发券详细

        /// <summary>
        /// 详细
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="mppicrID">后台发券ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponList)]
        public ActionResult InfoList(long mallId, long mppicrID)
        {
            ViewBag.Title = "后台发券详情";
            ViewBag.MallID = mallId;
            ViewBag.MPPIcrID = mppicrID;
            return View();
        }

        /// <summary>
        /// 查询详细信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="mpputRuleID">后台模板ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="userCard">用户卡号</param>
        /// <param name="userPhone">用户手机号</param>
        /// <param name="isExcptionUser">异常用户</param>
        /// <param name="sendStatus">发送状态</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页多少条数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponList)]
        public async Task<ActionResult> InfoListView(long mid, long mpputRuleID, long? userId, string userCard, string userPhone, bool? isExcptionUser, bool? sendStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var turpItem = await mpInfoSer.GetList_Async(mallID: mid, mpputRuleID: mpputRuleID, userId: userId, userCard: userCard, userPhone: userPhone, isExcptionUser: isExcptionUser, sendStatus: sendStatus, pageIndex: pageIndex, pageSize: pageSize);

            var cmsUser = Identity.CMSUser;
            #region 敏感数据处理
            if (turpItem.Item1 != null && turpItem.Item1.Count > 0)
            {
                foreach (MPPutInInfoTRuleInfo item in turpItem.Item1)
                {
                    item.PhoneNumber = PrivacyDataBusiness.ReplaceMobile(cmsUser, item.PhoneNumber, DataPermissionType.Query);
                }
            }
            #endregion

            ViewBag.List = turpItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, turpItem.Item2, jsFunc + "({0})");
            return View();
        }

        #endregion
    }
}