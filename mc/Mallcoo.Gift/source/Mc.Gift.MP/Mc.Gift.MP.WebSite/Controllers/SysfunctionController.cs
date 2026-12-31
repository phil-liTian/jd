using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Gift.MP.WebSite.Controllers
{
    public class SysfunctionController : BaseController
    {

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="resID"></param>
        /// <returns></returns>
        public JsonResult GetSysfunctionUrlByObj(Mall.Service.ContractModel.SysfunctionResModel resObj)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Mall.Service.ContractModel.GetSysfunctionUrlRequest()
            {
                MallID = resObj != null ? resObj.MallID : 0,
                SysResObj = resObj
            });
            if (res.Code == 1)
            {
                return Json(new { success = true, err = "", data = res.Data });
            }
            else
            {
                return Json(new { success = false, err = res.Message });
            }

        }
    }
}