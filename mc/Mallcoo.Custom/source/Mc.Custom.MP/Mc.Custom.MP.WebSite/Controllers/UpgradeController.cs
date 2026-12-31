using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filter;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.Code;
using MongoDB.Repository;
using Mc.Custom.MP.Repository;
using Mc.Custom.Entity.Upgrade;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Entity.HGY;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 会员升级配置
    /// </summary>
    public class UpgradeController : BaseController
    {

        protected UpgradeConfigRepository upgradeConfigRepository => RepositoryContainer.Resolve<UpgradeConfigRepository>();

        private AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        /// <summary>
        /// 自动升级配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.LeaseConfigEdit)]
        public async Task<ActionResult> UpgradeConfig(long mallId)
        {
            var config = await upgradeConfigRepository.GetAsync(e=>e.MallID == mallId);
            if (config == null)
            {
                config = new UpgradeConfig() { MallID = mallId };
            }
            
            // 会员卡级别
            ViewBag.CardTypeList = new List<ComItem>();
            var cardTypeResult = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = mallId });
            if(cardTypeResult.Code  == 1)
            {
                ViewBag.CardTypeList = cardTypeResult.Data.Select(e => new ComItem
                {
                    ID = e.ID,
                    Name = e.Title
                });
            }
            var groupConfig= config.CommonPolicys.GroupBy(x => x.NewCardType.ID).Where(x => x.Count() > 1).ToList();
            ViewBag.groupConfig = groupConfig;
            config.CommonPolicys.RemoveAll(x => groupConfig.Select(k => k.Key).Contains(x.NewCardType.ID));
            return View(config);
        }


        public async Task<JsonResult> SaveUpgradeConfig(string formData)
        {

            bool HasCommonPolicys = CheckLoginUtil.IsHasPermission(PermissionList.HasCommonPolicys);
            bool HasSpecialPolicys = CheckLoginUtil.IsHasPermission(PermissionList.HasSpecialPolicys);
            bool HasSpecialBonusRules = CheckLoginUtil.IsHasPermission(PermissionList.HasSpecialBonusRules);
            bool HasSingleConsumption = CheckLoginUtil.IsHasPermission(PermissionList.SingleConsumption);


            var flag = false;
            try
            {

                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<UpgradeConfig>(formData);

                    foreach (var x in model.SingleConsumptionRules)
                    {
                        if (x.Id == 0)
                        {
                            x.Id = await autoIncrementedRepository.GetIncValue(model.MallID, "UpgradeConfig", "Id");
                        }
                    }
                    //model.SingleConsumptionRules.ForEach(async x =>
                    //{
                    //    if (x.Id == 0)
                    //    {
                    //        x.Id = await autoIncrementedRepository.GetIncValue(model.MallID, "UpgradeConfig", "Id");
                    //    }
                    //});

                    if (model.ID > 0)//编辑
                    {
                        var config = await upgradeConfigRepository.GetAsync(model.ID);
                        if (config == null)
                        {
                            return Json(new { success = flag, err = "配置不存在" });
                        }
                        config.CommonPolicys = HasCommonPolicys? model.CommonPolicys: config.CommonPolicys;
                        config.SpecialPolicys = HasSpecialPolicys? model.SpecialPolicys: config.SpecialPolicys;
                        config.SpecialBonusRules = HasSpecialBonusRules? model.SpecialBonusRules: config.SpecialBonusRules;
                        config.SingleConsumptionRules = HasSingleConsumption ? model.SingleConsumptionRules : config.SingleConsumptionRules;
                        config.UpdateTime = DateTime.Now;
                        config.UpdatorID = Identity.CMSUser.ID;
                        config.Updator = Identity.CMSUser.Name;
                        await upgradeConfigRepository.UpdateUpgradeConfigAsync(config.ID, config);
                        flag = true;
                    }
                    else//新增
                    {
                        model.MallID = Identity.MallID;
                        model.MallName = Identity.MallName;
                        model.Status = Mc.Mall.Enum.Status.Normal;
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;
                        await upgradeConfigRepository.InsertAsync(model);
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