using Mc.PayCenter.Service;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Util;
using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    public class OPLogController : BaseController
    {
        private OPLogService _service = OPLogService.Instance;

        public ActionResult List()
        {
            return View();
        }

        public async Task<ActionResult> ListView(LogType type, TableName tablename, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            int skip = (pageIndex - 1) * pageSize;
            var responseResult = await _service.GetList(type, tablename, skip: skip, limit: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, responseResult.Item2, jsFunc + "({0})");
            var list = responseResult.Item1;
            ViewBag.pager = pager;
            ViewBag.List = list;
           
            return View();
        }


        public async Task<JsonResult> GetData(string id)
        {
            string jsonfind = string.Empty;
            StringBuilder sbefore = new StringBuilder();
            StringBuilder safter = new StringBuilder();
          
            var list =await  _service.GetByID(id);
            foreach (var item in list.ContentBefore)
            {
                string str = item.Value;
                if (!string.IsNullOrEmpty(str) && str.Length>30)
                {
                    str = str.Substring(0, 29)+"...";
                }
                sbefore.Append(item.Key+" : "+ str + "\r\n");
            }
            foreach (var item in list.ContentAfter)
            {
                string str = item.Value;
                if (!string.IsNullOrEmpty(str)&&str.Length > 30)
                {
                    str = str.Substring(0, 29) + "...";
                }
                safter.Append(item.Key + " : " + str + "\r\n");
            }
       
            return Json(new { sbefore =sbefore.ToString(),safter = safter.ToString() });
        }




    }
}