using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class AnalysisController : BaseController
    {
        /// <summary>
        /// 访问来源分布
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.VisitDistributionAnalysis)]
        public ActionResult VisitDistribution()
        {
            return View();
        }

        /// <summary>
        ///  访问页面分布
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.VisitPageAnalysis)]
        public ActionResult VisitPage()
        {
            return View();
        }

        /// <summary>
        /// 行为分析
        /// </summary>
        /// <returns></returns>
        [CheckPermission(LiteAppPermissionList.BehaiverAnalysis)]
        public ActionResult BehaiverAnalysis()
        {
            return View();
        }

    }
}