using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Business.PageBuild;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.PageBuild;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.SharedRepository;
using MongoDB.Bson;

using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SharpCompress.Common;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class TestController : Controller
    {
        public string Invoke(int ms = 0)
        {
            return "OK";
        }
        public async Task<ActionResult> Test(int ms = 0)
        {
            
            DateTime sTime = DateTime.Now;
            if (ms > 0)
            {
                await Task.Delay(ms);
            }
            DateTime eTime = DateTime.Now;
            var res = string.Format("{0}|{1}-{2}", (eTime - sTime).TotalMilliseconds, sTime.ToString("HH:mm:ss.fff"), eTime.ToString("HH:mm:ss.fff"));
            return Content(res);
        }

        #region 第三方首页测试页
        public ActionResult ThirdTest()
        {
            return View();
        }

        #endregion
        public async Task<ActionResult> Upload()
        {
            var upLoadFile = Request.Form.Files["file"];
            string strFileName = upLoadFile.FileName;
            string file = Server.MapPath(string.Format("/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            using (var stream = new FileStream(file, FileMode.Create))
            {
                await upLoadFile.CopyToAsync(stream);
            }
            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "省市区", true);
            var list = new List<GeneralEntity.RegionWxPay>();
            foreach (DataRow row in dt.Rows)
            {
                var region = new GeneralEntity.RegionWxPay();
                var code = row[0];
                string name = (string)row[1];
                var str = name.Split(new string[] { ",," }, StringSplitOptions.None);
                if (str.Length == 2)//直辖市
                {
                    var city = str[1];
                    var area = city.Split(',');
                    if (area.Length == 2)//市下面的区
                    {
                        region.Name = area[1];
                        region.Depth = 3;
                        region.ParentID = list.FirstOrDefault(n => n.Name == area[0] && n.Depth == 1).ID;
                    }
                    else
                    {
                        region.Name = area[0];
                        region.Depth = 1;
                        region.ParentID = 0;
                    }
                }
                else
                {
                    str = name.Split(',');
                    if (str.Length == 2)//省
                    {
                        region.Name = str[1];
                        region.Depth = 1;
                        region.ParentID = 0;
                    }
                    else if (str.Length == 3)//市
                    {
                        region.Name = str[2];
                        if (str[1] == str[2])//特别行政区
                        {
                            region.Depth = 1;
                            region.ParentID = 0;
                        }
                        else
                        {
                            region.Depth = 2;
                            region.ParentID = list.FirstOrDefault(n => n.Name == str[1] && n.Depth == 1).ID;
                        }

                    }
                    else if (str.Length == 4)//区
                    {
                        region.Name = str[3];
                        region.Depth = 3;
                        if (str[2] == str[3] || str[1] == str[2])//省直辖区
                        {
                            region.ParentID = list.FirstOrDefault(n => n.Name == str[1] && n.Depth == 1).ID;
                        }
                        else
                        {
                            region.ParentID = list.FirstOrDefault(n => n.Name == str[2] && n.Depth == 2).ID;
                        }

                    }
                }
                region.ID = int.Parse(code.ToString());
                region.Status = 1;
                list.Add(region);

            }
            var repo = new RegionWxPayRepo();
             repo.InsertBatchAsync(list, MongoDB.Driver.WriteConcern.W1);
            return Content("导入成功");
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            //获得当前URL的Controller和Action
            string area = filterContext.RouteData.DataTokens.Keys.Contains("area") ? filterContext.RouteData.DataTokens["area"].ToString() : "";
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();

            #region 后台跨域调用第三方首页测试页
            if (action.ToLower() == "thirdtest")
            {
                string origin = request.Headers["Origin"];
                if (origin != null && origin.Replace("-t", "").Replace("-p", "").IndexOf("m.mallcoo.cn") >= 0)
                {
                    response.Headers.Add("Access-Control-Allow-Origin", origin);
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                }
            }
            #endregion
        }

    }
}