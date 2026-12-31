using Mc.Content.MP.Business;
using Mc.Content.MP.WebSite.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Module
{
    [Area("Module")]
    public class CommonController : BaseController
    {
        #region 
        private ServiceModuleBusiness serviceModuleBusiness = new ServiceModuleBusiness();
        #endregion

        [HttpPost]
        public JsonResult Test()
        {
            return Json(new {success = true,mess="dTest"}) ;
        }


        #region 获取详情
        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="requetst"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetModuleItem(GetMallModuleItemRequest requetst)
        {
            var result = await serviceModuleBusiness.GetMallModuleItem(requetst);
            if(result == null)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            if (!result.Item2)
            {
                return Json(new { success = false, mess = result.Item3 });
            }
            return Json(new { success = true, data = result.Item1, mess = "" });
        }
        #endregion

    }
}