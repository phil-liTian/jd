using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 活动
    /// </summary>
    public class ActivityController : BaseController
    {
        /// <summary>
        /// 活动详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Detail()
        {
            return View();
        }

        /// <summary>
        /// 活动详情V2
        /// </summary>
        /// <returns></returns>
        public ActionResult DetailV2()
        {
            return View();
        }

        /// <summary>
        /// 场次选择
        /// </summary>
        /// <returns></returns>
        public ActionResult DateChoice()
        {
            return View();
        }

        /// <summary>
        /// 报名结果
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUpResult()
        {
            return View();
        }

        /// <summary>
        /// 报名记录
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUpReCord()
        {
            return View();
        }

        /// <summary>
        /// 支付结果
        /// </summary>
        /// <returns></returns>
        public ActionResult PayResult()
        {
            return View();
        }

        /// <summary>
        /// 活动报名---老的
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUp2()
        {
            return View();
        }
        /// <summary>
        /// 活动报名3期
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUp()
        {
            return View();
        }

        /// <summary>
        /// 活动报名3期
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUpV2()
        {
            return View();
        }

        /// <summary>
        /// 活动报名模板页
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUpTmp()
        {
            return View();
        }

        /// <summary>
        /// 活动报名模板页
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUpTmpV2()
        {
            return View();
        }

        /// <summary>
        /// 确认信息
        /// </summary>
        /// <returns></returns>
        public ActionResult InfoConfirm()
        {
            return View();
        }
        
        /// <summary>
        /// 活动订单详情
        /// </summary>
        /// <returns></returns>
        public ActionResult SignUpDetail()
        {
            return View();
        }
        /// <summary>
        /// 我的活动
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public ActionResult MyActivity()
        {
            return View();
        }
    }
}