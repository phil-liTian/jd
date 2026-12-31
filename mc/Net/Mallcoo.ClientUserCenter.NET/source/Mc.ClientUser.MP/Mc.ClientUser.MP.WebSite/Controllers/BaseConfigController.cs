using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using RabbitMQ.Client.Framing.Impl;
using System.Data;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class BaseConfigController : BaseController
    {
        

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private BonusRemarkConfigRepo bonusRemarkConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusRemarkConfigRepo>();
            }
        }

        private BonusDiscardReasonRepo bonusDiscardReasonRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusDiscardReasonRepo>();
            }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }


        [CheckPermission(PermissionList.BonusRemarkConfig)]
        public async Task<ActionResult> BonusRemarkConfig(long mallID)
        {
            var bonusRemarkConfig =await bonusRemarkConfigRepo.GetAsync(x => x.MallID == mallID);

            ViewBag.BonusRemarkConfig = bonusRemarkConfig;

            ViewBag.MallID = mallID;
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallCardSetting != null)
            {
                ViewBag.CRMType = mallCardSetting.CRMType;
            }
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                ViewBag.IsInnerUser = 1;
            }

            return View();
        }

       
        /// <summary>
        /// 积分备注保存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusRemarkConfig)]
        public async Task<ActionResult> DoBonusRemarkConfig(long mallID,string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<BonusRemarkConfig>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    //仅支持选择备注，请至少填写一个备注
                    if (model.OnlyBonusRemark && (model.BonusRemarkList==null || model.BonusRemarkList.Count<=0))
                    {
                        return Json(new { success = false, err = "仅支持选择备注，请至少填写一个备注" });
                    }
                    //仅支持选择备注，请至少填写一个备注
                    if (model.OnlyKfRemark && (model.BonusKfRemarkList == null || model.BonusKfRemarkList.Count <= 0))
                    {
                        return Json(new { success = false, err = "仅支持选择客服备注，请至少填写一个客服备注" });
                    }
                    if((model.BonusRemarkList != null && model.BonusRemarkList.Count > 20))
                    {
                        return Json(new { success = false, err = "积分备注，最多预设20个" });
                    }
                    if ((model.BonusKfRemarkList != null && model.BonusKfRemarkList.Count > 20))
                    {
                        return Json(new { success = false, err = "客服备注，最多预设20个" });
                    }


                    if (model.ID > 0)
                    {
                        var entity = await bonusRemarkConfigRepo.GetAsync(x => x.ID == model.ID);
                        var oldentity = entity.ToBsonDocument();
                        if (entity != null)
                        {
                            entity.OnlyBonusRemark = model.OnlyBonusRemark;
                            entity.OnlyKfRemark = model.OnlyKfRemark;
                            entity.BonusRemarkList = model.BonusRemarkList;
                            entity.BonusKfRemarkList = model.BonusKfRemarkList;
                            
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.UpdateTime = DateTime.Now;
                            await bonusRemarkConfigRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                        }
                        else
                        {
                            return Json(new { success = false, err = "参数错误，不存在该数据" });
                        }
                    }
                    else
                    {
                        //新增时判断该商户规则是否已存在
                        var bonusRemarkConfig = await bonusRemarkConfigRepo.GetAsync(x => x.MallID == model.MallID, readPreference: ReadPreference.PrimaryPreferred);
                        if (bonusRemarkConfig != null)
                        {
                            return Json(new { success = false, err = "规则已存在，请刷新页面后重试" });
                        }
                        
                        model.Updator = Identity.CMSUser.Name;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.CreatorID = Identity.CMSUser.ID;
                        await bonusRemarkConfigRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }


        /// <summary>
        /// 作废原因配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusDiscardReasonConfig)]
        public async Task<ActionResult> BonusDiscardReason(long mallID)
        {
            var bonusDiscardReason = await bonusDiscardReasonRepo.GetAsync(x => x.MallID == mallID);

            ViewBag.BonusDiscardReason = bonusDiscardReason;

            ViewBag.MallID = mallID;
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallCardSetting != null)
            {
                ViewBag.CRMType = mallCardSetting.CRMType;
            }
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                ViewBag.IsInnerUser = 1;
            }

            return View();
        }

        /// <summary>
        /// 作废原因保存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusDiscardReasonConfig)]
        public async Task<ActionResult> DoBonusDiscardReason(long mallID, string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<BonusDiscardReason>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    //先剔除空名原因，使后续条数校验针对有效列表
                    model.ReasonList?.RemoveAll(x => string.IsNullOrWhiteSpace(x.ReasonName));

                    //仅支持选择作废原因，请至少填写一个作废原因
                    if (model.OnlySelectReason && (model.ReasonList == null || model.ReasonList.Count <= 0))
                    {
                        return Json(new { success = false, err = "仅支持选择作废原因，请至少填写一个作废原因" });
                    }
                    if (model.ReasonList != null && model.ReasonList.Count > 20)
                    {
                        return Json(new { success = false, err = "作废原因，最多预设20个" });
                    }
                    if (model.ReasonList != null)
                    {
                        //为新增原因分配唯一ID，消费积分核查作废按 DiscardReasonID 匹配子项
                        var maxID = model.ReasonList.Count > 0 ? model.ReasonList.Max(x => x.ID) : 0;
                        foreach (var item in model.ReasonList.Where(x => x.ID <= 0))
                        {
                            item.ID = ++maxID;
                        }
                    }

                    if (model.ID > 0)
                    {
                        var entity = await bonusDiscardReasonRepo.GetAsync(x => x.ID == model.ID && x.MallID == model.MallID);
                        if (entity != null)
                        {
                            var oldentity = entity.ToBsonDocument();
                            entity.OnlySelectReason = model.OnlySelectReason;
                            entity.ReasonList = model.ReasonList;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.UpdateTime = DateTime.Now;
                            await bonusDiscardReasonRepo.UpdateAsync(t => t.ID == entity.ID, entity, oldentity);
                        }
                        else
                        {
                            return Json(new { success = false, err = "参数错误，不存在该数据" });
                        }
                    }
                    else
                    {
                        //新增时判断该商户规则是否已存在
                        var bonusDiscardReason = await bonusDiscardReasonRepo.GetAsync(x => x.MallID == model.MallID, readPreference: ReadPreference.PrimaryPreferred);
                        if (bonusDiscardReason != null)
                        {
                            return Json(new { success = false, err = "规则已存在，请刷新页面后重试" });
                        }

                        model.Creator = Identity.CMSUser.Name;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;
                        model.UpdatorID = Identity.CMSUser.ID;
                        await bonusDiscardReasonRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }


    }
}