using Mc.Custom.Entity.CustomPage;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.CustomPage;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 定制配置页面
    /// </summary>
    public class CustomPageController : BaseController
    {
        Lazy<CustomPageBusiness> customPageBusiness => new Lazy<CustomPageBusiness>();
        public async Task<ActionResult> ControlEdit()
        {
            return View(new CustomPageConfig()
            {
                Title = "测试A组件",
                Controls = new List<CustomPageControlItemModel>()
                {
                    new CustomPageControlItemModel(){
                        JsonKey="inputA",
                        Name="输入框A",
                        ControlId = 1,
                        IsBasicControl = true,
                    }
                }
            });
        }

        public async Task<ActionResult> MPEdit(long mallId, string pageName)
        {
            return View(new CustomPageConfig()
            {
                Title = "测试A组件",
                Controls = new List<CustomPageControlItemModel>()
                {
                    new CustomPageControlItemModel(){
                        JsonKey="inputA",
                        Name="输入框A",
                        ControlId = 1,
                        IsBasicControl = true,
                        IsRequired = true,
                        GetValueJs = "console.log(this);return this.value;",
                    }
                }
            });
        }

        public async Task<ActionResult> CSHJParkFusionPage(long mallid)
        {
            const string name = "CSHJParkFusionPage";
            var entity = await customPageBusiness.Value.GetPageData(mallid, name);
            if (entity == null)
            {
                entity = new Entity.CustomPage.CustomPageData()
                {
                    MallID = mallid,
                    Name = name
                };
            }
            return View(entity);
        }
        [HttpPost]
        public async Task<ActionResult> CSHJParkFusionPage(CustomPageData entity)
        {
            var result = new ResponseModel() { Code = 1 };
            entity.Creator = Identity.CMSUser.Name;
            entity.CreatorID = Identity.CMSUser.ID;
            try
            {
                await customPageBusiness.Value.SavePageData(entity);
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;
            }
            return JsonResult(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetPageData(long mallid, string name)
        {
            var entity = await customPageBusiness.Value.GetPageData(mallid, name);
            if (entity == null)
            {
                entity = new Entity.CustomPage.CustomPageData()
                {
                    MallID = mallid,
                    Name = name
                };
            }
            return Content(JsonConvert.SerializeObject(new ResponseModel<CustomPageData>() { Code = 1, Data = entity }), "application/json");
        }
    }
}