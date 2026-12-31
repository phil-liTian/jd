using Mc.Custom.Entity.QDJinMao;
using Mc.Custom.MP.Business.JinMaoGroup;
using Mc.Custom.MP.Repository.QDJinMao;
using Mc.Custom.MP.WebSite.Common;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.JinMaoTags;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class QDJinMaoController : BaseController<JinMaoGroupService>
    {
        private static JinMaoTagsBounsMaxRepository JinMaoTagsBounsMax =>
      MongoDB.Repository.RepositoryContainer.Resolve<JinMaoTagsBounsMaxRepository>();

        // GET: QDJinMao
        [CheckPermission(PermissionList.QDJinMaoTagsBonusRuleList)]
        [HttpGet]
        public ActionResult TagsBonusRuleList(long mallID)
        {
            ViewBag.mallID = mallID;
            //await JinMaoTagsBounsMax.DeleteOneAsync(s => s.MallID == mid);
            //await JinMaoTagsBounsMax.UpdateOrCreate(mid, 0, 10, Identity.CMSUser.Name);
            return View();
        }

        public async Task<ActionResult> TagsBonusRuleListView(long MallID, string RuleTitle, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await jinMaoTagsBounsRule.GetTagsBounsRuleList(MallID, RuleTitle, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)list.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list.Item2);
        }

        [CheckPermission(PermissionList.QDJinMaoTagsBonusRuleEdit)]
        [HttpGet]
        public async Task<ActionResult> TagsBonusRuleEdit(long mallID, long ruleid)
        {
            var jinMaoTags = await jinMaoTagsBounsRule.GetTagsBounsRuleByID(mallID, ruleid);
            return View(jinMaoTags);
        }

        [HttpPost]
        public async Task<ActionResult> TagsBonusRuleEdit(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
            {
                return Json(new { Code = 0, Meg = "提交的数据为空" });
            }
            try
            {
                var tagsBounsRule = fromdata.ToJsonObject<JinMaoTagsBounsRule>();
                tagsBounsRule.Updator = Identity.CMSUser.Name;
                await jinMaoTagsBounsRule.UpdateTagsBounsRule(tagsBounsRule);
                return Json(new { Code = 1, Meg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Meg = ex.Message });
                throw;
            }
        }

        [CheckPermission(PermissionList.QDJinMaoTagsBonusRuleEdit)]
        [HttpGet]
        public ActionResult TagsBonusRuleAdd(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public async Task<JsonResult> GetTagsBonusMax(long mallID)
        {
            var bounsMax = await JinMaoTagsBounsMax.GetAsync(s => s.MallID == mallID);
            return JsonResult(new { Code = 1, Data = bounsMax });
        }


        public async Task<JsonResult> TagsBonusMax(string fromdata)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromdata))
                {
                    return Json(new { Code = 0, Meg = "提交的数据为空" });
                }
                var bounsMax = fromdata.ToJsonObject<JinMaoTagsBounsMax>();
                await JinMaoTagsBounsMax.UpdateOrCreate(bounsMax.MallID, bounsMax.ID, bounsMax.MaxTimes, Identity.CMSUser.Name);
                return Json(new { Code = 1, Meg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Meg = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> UpdateTagsBonusRule(long ID, int Status)
        {
            await jinMaoTagsBounsRule.UpdateStatus(ID, Status, Identity.CMSUser.Name);
            return Json(new { Code = 1 });
        }

        public ActionResult SelectTags(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        private static JinMaoTagsBounsRuleRepository jinMaoTagsBounsRule =>
            MongoDB.Repository.RepositoryContainer.Resolve<JinMaoTagsBounsRuleRepository>();
        [HttpPost]
        ///获取标签
        public async Task<JsonResult> GetMallTags(long mallID, bool isShowGroup = false, long id = 0)
        {
            List<MallTagsTypeModel> mallTags = new List<MallTagsTypeModel>();
            var selecttags = await jinMaoTagsBounsRule.GetTagsBounsRules(mallID);
            if (id > 0)
            {
                var tag = await jinMaoTagsBounsRule.GetTagsBounsRuleByID(mallID, id);
                if (tag != null)
                {
                    selecttags.RemoveAll(s => s.ID == tag.ID);
                }
            }
            var taglist = new List<TagInfo>();
            if (selecttags != null && selecttags.Any())
            {
                selecttags.ForEach(s =>
                {
                    if (s.Tags != null && s.Tags.Any())
                    {
                        taglist.AddRange(s.Tags);
                    }
                });
            }
            var mpmallTags = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagListAsync(new ClientUser.Service.ContractModel.GetMemberTagListRequest
            {
                MallID = mallID,
            });

            if (mpmallTags.Code == 1)
            {
                MallTagsTypeModel mallTag = new MallTagsTypeModel()
                {
                    TagTypeID = 1,
                    TagTypeName = "会员标签"
                };
                mallTag.MallTags.AddRange(mpmallTags.Data.Select(s => new MallTagsModel()
                {
                    TagID = s.ID.ToString(),
                    TagName = s.TagName
                }));
                mallTags.Add(mallTag);
            }

            var impmallTags = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetMallTags",
                Args = new List<string> { mallID.ToString(), isShowGroup.ToString() }
            })).ConfigureAwait(false);

            if (impmallTags.Code == 1 && impmallTags.Data != null && impmallTags.Data.IsSuccess == true)
            {
                var bindResObj = impmallTags.Data.Response.ToJsonObject<BIProjectTags>();
                if (bindResObj != null && bindResObj.code == 1 && bindResObj.tags != null && bindResObj.tags.Count > 0)
                {
                    var projectTags = bindResObj.tags[0];//单一商场 
                    if (projectTags.DefaultTags != null && projectTags.DefaultTags.Count > 0)
                    {
                        MallTagsTypeModel mallTag = new MallTagsTypeModel()
                        {
                            TagTypeID = 2,
                            TagTypeName = "预设标签"
                        };
                        mallTag.MallTags.AddRange(projectTags.DefaultTags.Select(s => new MallTagsModel()
                        {
                            TagID = s.Name,
                            TagName = s.Name
                        }));
                        mallTags.Add(mallTag);
                    }
                    if (projectTags.CustomTags != null && projectTags.CustomTags.Count > 0)
                    {
                        MallTagsTypeModel mallTag = new MallTagsTypeModel()
                        {
                            TagTypeID = 3,
                            TagTypeName = "自定义标签"
                        };
                        mallTag.MallTags.AddRange(projectTags.CustomTags.Select(s => new MallTagsModel()
                        {
                            TagID = s.Name,
                            TagName = s.Name
                        }));
                        mallTags.Add(mallTag);
                    }
                    if (projectTags.ThirdPartyTags != null && projectTags.ThirdPartyTags.Count > 0)
                    {
                        MallTagsTypeModel mallTag = new MallTagsTypeModel()
                        {
                            TagTypeID = 4,
                            TagTypeName = "第三方标签"
                        };
                        mallTag.MallTags.AddRange(projectTags.ThirdPartyTags.Select(s => new MallTagsModel()
                        {
                            TagID = s.Name,
                            TagName = s.Name
                        }));
                        mallTags.Add(mallTag);
                    }
                }
                if (mallTags.Any())
                {
                    mallTags.ForEach(s =>
                    {
                        s.MallTags.ForEach(t =>
                        {
                            if (taglist.Any(x => x.TagTypeID == s.TagTypeID.ToString() && x.TagID == t.TagID))
                            {
                                t.Disable = true;
                            }
                        });
                    });
                }
                return Json(new { Code = 1, TData = mallTags });
            }

            return Json(new { Code = 0, TData = mallTags });
        }

        [HttpPost]
        public async Task<ActionResult> TagsBonusRuleAdd(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
            {
                return Json(new { Code = 0, Meg = "提交的数据为空" });
            }
            try
            {
                var tagsBounsRule = fromdata.ToJsonObject<JinMaoTagsBounsRule>();
                tagsBounsRule.CreateTime = DateTime.Now;
                tagsBounsRule.Creator = Identity.CMSUser.Name;
                tagsBounsRule.UpdateTime = null;
                tagsBounsRule.Updator = "";
                await jinMaoTagsBounsRule.Insert(tagsBounsRule);
                return Json(new { Code = 1, Meg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 0, Meg = ex.Message });
                throw;
            }
        }

        [CheckPermission(PermissionList.QDJinMaoBonuSupperLimit)]
        public ActionResult BonuSupperLimit(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> BonuSupperLimitView(long mallID, string jsFunc, int pageIndex, int pageSize)
        {
            var tuple = await baseBusiness.GetJMConsumeBonuSupperLimit(mallID, pageIndex, pageSize);
            var list = tuple.Item1;
            var count = (int)tuple.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(list);
        }

        [CheckPermission(PermissionList.QDJinMaoBonuSupperLimit)]
        public ActionResult CreateBonuSupperLimit(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> CreateBonuSupperLimit(JMConsumeBonuSupperLimit limit)
        {
            try
            {
                limit.Updator = Identity.CMSUser.Name;
                limit.UpdatorID = Identity.CMSUser.ID;
                if (limit.ID > 0)
                {
                    var bonuSupperLimit = await baseBusiness.GetConsumeBonuSupperLimit(limit.ID);
                    var apiResult = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = limit.MallID,
                        Method = "CreateConsumeBonusLimit",
                        Args = new List<string>() { bonuSupperLimit.RelationID, limit.PerDailyTimes.ToString(), limit.PerDailyBonus.ToString(), limit.PerMonthlyTimes.ToString(), limit.PerMonthlyBonus.ToString(), limit.Priority.ToString(), limit.EffectTime.ToString("yyyy-MM-dd"), limit.ExpireTime.ToString("yyyy-MM-dd") }
                    });
                    limit.SyncStatus = apiResult.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                    limit.SyncTime = DateTime.Now;
                    limit.SyncException = apiResult.Message;
                    bonuSupperLimit.EffectTime = limit.EffectTime;
                    bonuSupperLimit.ExpireTime = limit.ExpireTime;
                    bonuSupperLimit.PerDailyBonus = limit.PerDailyBonus;
                    bonuSupperLimit.PerDailyTimes = limit.PerDailyTimes;
                    bonuSupperLimit.PerMonthlyBonus = limit.PerMonthlyBonus;
                    bonuSupperLimit.PerMonthlyTimes = limit.PerMonthlyTimes;
                    bonuSupperLimit.Priority = limit.Priority;
                    bonuSupperLimit.SyncStatus = limit.SyncStatus;
                    bonuSupperLimit.SyncTime = limit.SyncTime;
                    bonuSupperLimit.SyncException = limit.SyncException;
                    await baseBusiness.UpdateBonuSupperLimit(bonuSupperLimit);
                }
                else
                {
                    limit.Creator = Identity.CMSUser.Name;
                    limit.CreatorID = Identity.CMSUser.ID;
                    limit.RelationID = Guid.NewGuid().ToString("N");
                    var apiResult = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = limit.MallID,
                        Method = "CreateConsumeBonusLimit",
                        Args = new List<string>() { limit.RelationID, limit.PerDailyTimes.ToString(), limit.PerDailyBonus.ToString(), limit.PerMonthlyTimes.ToString(), limit.PerMonthlyBonus.ToString(), limit.Priority.ToString(), limit.EffectTime.ToString("yyyy-MM-dd"), limit.ExpireTime.ToString("yyyy-MM-dd") }
                    });
                    limit.SyncStatus = apiResult.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
                    limit.SyncTime = DateTime.Now;
                    limit.SyncException = apiResult.Message;
                    await baseBusiness.CreateBonuSupperLimit(limit);
                }
                return Json(new { Code = 1, Msg = "" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 1, Msg = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> CreateConsumeBonusLimit(long Id)
        {
            var limit = await baseBusiness.GetConsumeBonuSupperLimit(Id);
            var apiResult = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = limit.MallID,
                Method = "CreateConsumeBonusLimit",
                Args = new List<string>() { limit.RelationID, limit.PerDailyTimes.ToString(), limit.PerDailyBonus.ToString(), limit.PerMonthlyTimes.ToString(), limit.PerMonthlyBonus.ToString(), limit.Priority.ToString(), limit.EffectTime.ToString("yyyy-MM-dd"), limit.ExpireTime.ToString("yyyy-MM-dd") }
            });
            limit.SyncStatus = apiResult.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail;
            limit.SyncTime = DateTime.Now;
            limit.SyncException = apiResult.Message;
            await baseBusiness.UpdateBonuSupperLimit(limit);
            return Json(new { Code = apiResult.Code, Msg = apiResult.Message });
        }

        [CheckPermission(PermissionList.QDJinMaoBonuSupperLimit)]
        public async Task<ActionResult> UpdateBonuSupperLimit(long mallID, long Id)
        {
            var bonuSupperLimit = await baseBusiness.GetConsumeBonuSupperLimit(Id);
            return View(bonuSupperLimit);
        }

    }
}