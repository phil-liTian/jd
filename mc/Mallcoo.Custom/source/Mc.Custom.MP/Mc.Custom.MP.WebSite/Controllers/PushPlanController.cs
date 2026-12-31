using Mc.Custom.Entity.PushPlan;
using Mc.Custom.Enum.PushPlan;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Common;
using Mc.Custom.MP.WebSite.Models.PushPlan;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class PushPlanController : BaseController<PushPlanBusiness>
    {
        [CheckBIPermission(BIPermissionList.IMS_Active_MiniprogList)]
        public ActionResult PushList(long mallid)
        {
            return View();
        }

        public async Task<JsonResult> PlanListData(long mallId, string name, int pageIndex, int pageSize)
        {
            var tuple = await baseBusiness.GetPushPlanList(mallId, name, pageIndex, pageSize);
            return JsonResult(new { d = tuple.Item1, c = tuple.Item2 });
        }

        [CheckBIPermission(BIPermissionList.IMS_Miniprog_Edit)]
        public async Task<ActionResult> EditPlan(long mallid, long id = 0)
        {
            var model = await baseBusiness.GetPlan(mallid, id);
            if (model == null)
            {
                model = new PushPlan()
                {
                    MallID = mallid,
                };
            }
            ViewBag.plan = model;
            var res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "JDTemplateQuery"
            });
            if (res.Code == 1)
            {
                ViewBag.Templates = res.Data;
            }
            //ViewBag.ViewBag.Templates
            return View();
        }

        [CheckBIPermission(BIPermissionList.IMS_Miniprog_Create)]
        public async Task<ActionResult> AddPlan(long mallid, long id = 0)
        {
            var model = await baseBusiness.GetPlan(mallid, id);
            if (model == null)
            {
                model = new PushPlan()
                {
                    MallID = mallid,
                };
            }
            ViewBag.plan = model;
            var res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "JDTemplateQuery"
            });
            if (res.Code == 1)
            {
                ViewBag.Templates = res.Data;
            }
            return View();
        }


        public async Task<ActionResult> ViewPlan(long mallid, long id = 0)
        {
            var model = await baseBusiness.GetPlan(mallid, id);
            if (model == null)
            {
                model = new PushPlan()
                {
                    MallID = mallid,
                };
            }
            ViewBag.plan = model;
            return View();
        }

        

        /// <summary>
        /// 获取标签
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetIMSTags(long MallID)
        {
            //获取IMS标签
            //var anyRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            //{
            //    MallID = MallID,
            //    Method = "GetIMSTags",
            //    Args = new List<string>()
            //        {
            //            MallID.ToString()
            //        }
            //});
            var err = "";
            var anyRes = BILocalProjectService.Instance().GetTags(out err);
            if (anyRes != null)
            {
                return JsonResult(new { Data = anyRes, Code = 1 });
            }
            else
            {
                return JsonResult(new { Message = err, Code = 0 });
            }
        }

        /// <summary>
        /// 获取标签人数
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> QueryTargetTagsCount(long MallID, List<List<string>> targetTags)
        {
            //获取IMS标签
            //var anyRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            //{
            //    MallID = MallID,
            //    Method = "QueryTargetTagsCount",
            //    Args = new List<string>()
            //    {
            //        MallID.ToString(),
            //        Newtonsoft.Json.JsonConvert.SerializeObject(targetTags)
            //    }
            //});
            var err = "";
            var anyRes = BILocalProjectService.Instance().QueryTargetTagsCount(targetTags, out err);
            return JsonResult(anyRes);
        }

        /// <summary>
        /// 更新活修改计划
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AddAndUpdatePlan(PushPlan plan)
        {
            var reault = await baseBusiness.SavePlan(plan);
            if (plan.IsSend)
            {
                SendMessages(plan);
            }
            return JsonResult(new { err = reault.Item2, c = reault.Item1 ? 1 : 0 });
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> DeletePlan(long mallid, long id = 0)
        {
            var reault = await baseBusiness.DeletePlan(mallid, id);
            return JsonResult(new { err = reault.Item2, c = reault.Item1 ? 1 : 0 });
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendPlan(long mallid, long id = 0)
        {
            var plan = await baseBusiness.GetPlan(mallid, id);
            await baseBusiness.UpdateSendStatus(plan);
            SendMessages(plan);
            return JsonResult(new {  });
        }
        
        /// <summary>
        /// 异步推送
        /// </summary>
        /// <param name="plan"></param>
        /// <returns></returns>
        public JsonResult SendMessages(PushPlan plan)
        {
            new Task(async () =>
            {
                ConcurrentBag<List<string>> destTags = new ConcurrentBag<List<string>>();
                Parallel.ForEach(plan.MarketTargets, e =>
                {
                    var tags = new List<string>();
                    foreach (var item in e)
                    {
                        var items = item.Split(':').ToList();
                        if (items.Count == 1)
                        {
                            tags.Add(items[0]);
                            tags.Add(items[0]);
                        }
                        else
                        {
                            tags.AddRange(items);
                        }
                    }
                    destTags.Add(tags);
                });

                //var tempRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                //{
                //    MallID = plan.MallID,
                //    Method = "TempCodeQuerySql",
                //    Args = new List<string>()
                //{
                //    Newtonsoft.Json.JsonConvert.SerializeObject(destTags)
                //}
                //});
                var err = "";
                var tempRes = BILocalProjectService.Instance().GetTempCodeWithTags(destTags);
                if (!string.IsNullOrEmpty(tempRes))
                {
                    var tempCode = tempRes;
                    if (!string.IsNullOrEmpty(tempCode))
                    {
                        // 查询数量
                        //var countRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                        //{
                        //    MallID = plan.MallID,
                        //    Method = "NewTagGetUniqIDCount",
                        //    Args = new List<string>()
                        //{
                        //    tempCode
                        //}
                        //});
                        var count =  BILocalProjectService.Instance().NewTagGetUniqIDCount(tempCode);
                        if (count >0)
                        {
                            plan.SendCount = count;
                            if (count > 0)
                            {
                                var allCount = count;
                                // 更新推送人数
                                var skip = 0;
                                do
                                {
                                    var usersRes = BILocalProjectService.Instance().NewTagGetUserListByUniqID(tempCode, 1000, skip);
                                    // 根据tempCode查询用户列表
                                    //var usersRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                                    //{
                                    //    MallID = plan.MallID,
                                    //    Method = "NewTagGetUsers",
                                    //    Args = new List<string>()
                                    //{
                                    //    skip.ToString(),
                                    //    tempCode
                                    //}
                                    //});
                                    
                                    if (usersRes.IsSuccess)
                                    {
                                        var mobileAlls = JsonConvert.DeserializeObject<List<MobileModel>>(usersRes.ResponseString.GetJsonString("d"));
                                        if (mobileAlls != null && mobileAlls.Count > 0)
                                        {
                                            var mobiles = mobileAlls.Where(e => !string.IsNullOrEmpty(e._mobile)).Select(e => e._mobile).ToList();
                                            if (mobiles.Count > 0)
                                            {
                                                var repeat = Math.Ceiling((double)mobiles.Count / (double)100);
                                                for (int i = 0; i < repeat; i++)
                                                {
                                                    var currentMobiles = mobiles.Skip(i * 100).Take(100);
                                                    // 推送
                                                    if (plan.MsgType == MsgType.Message && plan.MailMessage != null)
                                                    {
                                                        await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                                                        {
                                                            MallID = 777,
                                                            Method = "JDSendMailMessage",
                                                            Args = new List<string>()
                                                        {
                                                            plan.MailMessage.Title,
                                                            plan.MailMessage.Content,
                                                           JsonConvert.SerializeObject(currentMobiles)
                                                        }
                                                        });
                                                    }
                                                    else if (plan.Template != null && plan.Template.TemplateItems != null)
                                                    {
                                                        var templateContents = new List<string>();
                                                        foreach (var templateItem in plan.Template.TemplateItems)
                                                        {
                                                            templateContents.Add("\"" + templateItem.Key
                                                                + "\":{\"value\":\"" + templateItem.Value + "\"}");
                                                        }
                                                        // 微信模板消息
                                                        await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam
                                                        {
                                                            MallID = 777,
                                                            Method = "JDSendTemplateMsg",
                                                            Args = new List<string>()
                                                        {
                                                           plan.Template.ID,
                                                           JsonConvert.SerializeObject(currentMobiles),
                                                           "{"+string.Join(",",templateContents)+"}",
                                                           plan.Template.TemplateUrl??""
                                                        }
                                                        });
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    skip += 1000;
                                    if (skip >= allCount && skip < allCount + 1000)
                                    {
                                        skip = allCount;
                                    }
                                }
                                while (skip <= allCount);
                            }
                        }
                    }
                }
                await baseBusiness.UpdateSendStatus(plan);
            }).Start();

            return JsonResult(new { });
        }

        /// <summary>
        /// 权限
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="premission"></param>
        /// <returns></returns>
        public async Task<ActionResult> IsHasAuth(long mallId,BIPermissionList premission)
        {
            bool hasPermission = CheckLoginUtil.IsHasPermission(premission, mallId, Identity.CMSUser.ID);
            return JsonResult(new { f = hasPermission});
        }

    }
}