using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity.HGY;
using Mc.Custom.Entity.Taikoo;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 太古集团定制
    /// </summary>
    public class TaikooController : BaseController
    {

        protected ValetParkingRightsRepository parkingRights => RepositoryContainer.Resolve<ValetParkingRightsRepository>();

        /// <summary>
        /// 代客泊车优惠配置
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ValetParking(long mallid = 10296)
        {
            var config = await parkingRights.GetAsync(e => e.MallID == mallid);
            if (config == null)
            {
                config = new ValetParkingRights() { MallID = mallid };
            }

            // 会员卡级别
            ViewBag.CardTypeList = new List<ComItem>();
            var cardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallid });
            if (cardTypeResult.Code == 1)
            {
                ViewBag.CardTypeList = cardTypeResult.Data.Select(e => new ComItem
                {
                    ID = e.ID,
                    Name = e.Title
                });
            }
            return View(config);
        }

        public async Task<JsonResult> SaveRights(string formData)
        {
            var flag = false;
            try
            {

                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<ValetParkingRights>(formData);
                    if (model.ID > 0)//编辑
                    {
                        var config = await parkingRights.GetAsync(model.ID);
                        if (config == null)
                        {
                            return Json(new { success = flag, err = "配置不存在" });
                        }
                        config.RightsPolicys = model.RightsPolicys;
                        config.UpdateTime = DateTime.Now;
                        config.UpdatorID = Identity.CMSUser.ID;
                        config.Updator = Identity.CMSUser.Name;
                        await parkingRights.UpdateRightsAsync(config.ID, config);
                        flag = true;
                    }
                    else//新增
                    {
                        model.MallID = Identity.MallID;
                        model.MallName = Identity.MallName;
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;
                        await parkingRights.InsertAsync(model);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
    }
}