using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Extensions;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Common;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Report;
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.MySQL;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    //太古里报表
    public partial class ReportController : BaseController
    {
        Lazy<Business.Report.TGLConsumeMemberReportBusiness> consumeMemberReportBusiness => new Lazy<Business.Report.TGLConsumeMemberReportBusiness>();
        Lazy<Business.Report.TaikooLiQTMonthlyMemberReportBusiness> taikooLiQTMonthlyMemberReportBusiness => new Lazy<Business.Report.TaikooLiQTMonthlyMemberReportBusiness>();

        Lazy<MySQL.SQLClient> CustomMySqlClent => new Lazy<MySQL.SQLClient>(() => { return new MySQL.SQLClient(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ConnectionString"].ConnectionString); });
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiReport()
        {
            //var list = await Mc.Incentive.Service.Client.APIClient.GetInstance.

            return View();
        }

        #region 中台报表
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBI()
        {
            return View();
        }
        /// <summary>
        /// 会员历史数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIMemberHistory(long mallId)
        {
            return View(await consumeMemberReportBusiness.Value.GetListAsync(o => o.MallID == mallId, o => o.Date));
        }

        /// <summary>
        /// 月度封存表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIMemberLastMonth(long mallId, DateTime? date = null)
        {
            if (date.HasValue == false)
            {
                date = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day);
            }
            var entity = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date <= date.Value, o => o.Date, MongoDB.Repository.SortType.Descending);
            DateTime prevMonthDate = entity.Date.AddMonths(-1);
            DateTime prevYearDate = new DateTime(entity.Date.Year - 1, 12, 01);
            var prevMonth = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date <= prevMonthDate, o => o.Date, MongoDB.Repository.SortType.Descending);
            var prevYear = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date <= prevYearDate, o => o.Date, MongoDB.Repository.SortType.Descending);
            ViewBag.PrevMonth = prevMonth;
            ViewBag.PrevYear = prevYear;
            return View(entity);
        }

        /// <summary>
        /// 各卡级会员南北区消费汇总表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIMemberLastMonthCRMConsume(long mallId, DateTime? startDate, DateTime? endDate)
        {
            TGLConsumeMemberReport entity;
            TGLConsumeMemberReport yoyMonth;
            if (startDate.HasValue && endDate.HasValue)
            {
                startDate = startDate.Value.AddDays(1 - startDate.Value.Day);
                endDate = endDate.Value.AddDays(1 - endDate.Value.Day);

                entity = await consumeMemberReportBusiness.Value.GetComboineAsync(o => o.MallID == mallId && o.Date >= startDate.Value && o.Date <= endDate.Value);
                if (entity == null)
                {
                    entity = new TGLConsumeMemberReport()
                    {
                        Date = endDate.Value,
                        Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>()
                    };
                }
                yoyMonth = await consumeMemberReportBusiness.Value.GetComboineAsync(o => o.MallID == mallId && o.Date >= startDate.Value.Date.AddYears(-1) && o.Date <= endDate.Value.Date.AddYears(-1));
                if (yoyMonth == null)
                {
                    yoyMonth = new TGLConsumeMemberReport()
                    {
                        Date = endDate.Value.AddYears(-1),
                        Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>()
                    };
                }
                ViewBag.YOYMonth = yoyMonth;
                return View(entity);
            }
            else
            {
                entity = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId, o => o.Date, MongoDB.Repository.SortType.Descending);
                if (entity == null)
                {
                    entity = new TGLConsumeMemberReport()
                    {
                        Date = endDate.Value,
                        Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>()
                    };
                }
                yoyMonth = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date == entity.Date.AddYears(-1), o => o.Date, MongoDB.Repository.SortType.Descending);
                if (yoyMonth == null)
                {
                    yoyMonth = new TGLConsumeMemberReport()
                    {
                        Date = endDate.Value.AddYears(-1),
                        Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>()
                    };
                }
                ViewBag.YOYMonth = yoyMonth;
                return View(entity);
            }
        }
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIMemberActive(long mallId, DateTime? date = null)
        {
            if (date.HasValue == false)
            {
                date = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day);
            }
            var entity = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date <= date, o => o.Date, MongoDB.Repository.SortType.Descending);
            var yoyMonth = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date == entity.Date.AddYears(-1), o => o.Date, MongoDB.Repository.SortType.Descending);
            if (entity != null && entity.Datas != null && yoyMonth != null && yoyMonth.Datas != null)
            {
                foreach (var item in entity.Datas)
                {
                    if (!yoyMonth.Datas.ContainsKey(item.Key))
                    {
                        yoyMonth.Datas.Add(item.Key, new TGLConsumeMemberReportCardLevelItem() { Code = item.Value.Code, Level = item.Value.Level, Title = item.Value.Title });
                    }
                }
                foreach (var item in yoyMonth.Datas)
                {
                    if (!entity.Datas.ContainsKey(item.Key))
                    {
                        entity.Datas.Add(item.Key, new TGLConsumeMemberReportCardLevelItem() { Code = item.Value.Code, Level = item.Value.Level, Title = item.Value.Title });
                    }
                }
            }
            ViewBag.YOYMonth = yoyMonth;
            return View(entity);
        }

        /// <summary>
        /// 会员历史活跃
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIMemberHistoryActive(long mallId, int? year = null)
        {
            if (year.HasValue == false)
            {
                year = DateTime.Now.Year;
                var lastEntity = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId, o => o.Date, MongoDB.Repository.SortType.Descending);
                year = lastEntity.Year;
            }

            var entitys = await consumeMemberReportBusiness.Value.GetYearDicAsync(mallId, year.Value);
            var momDic = await consumeMemberReportBusiness.Value.GetYearDicAsync(mallId, year.Value - 1);

            ViewBag.Year = year.Value;
            ViewBag.MOMDic = momDic;
            return View(entitys);
        }
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIMemberYearComparison(long mallId, DateTime? date = null)
        {
            if (date.HasValue == false)
            {
                date = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day);
            }
            var entity = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date <= date.Value, o => o.Date, MongoDB.Repository.SortType.Descending);
            var yoyMonth = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date == entity.Date.AddYears(-1), o => o.Date, MongoDB.Repository.SortType.Descending);
            ViewBag.YOYMonth = yoyMonth;
            return View(entity);
        }

        [HttpGet]
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIImport(long mallId)
        {
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return View();
            }
            return HttpNotFound();
        }
        /// <summary>
        /// 导入历史数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIImport(long mallId, string type, HttpPostedFileBase file)
        {
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return HttpNotFound();
            }
            if (mallId < 1 || file == null || file.ContentLength < 1 || !file.FileName.ToUpper().EndsWith(".CSV"))
            {
                return JsonResult(Models.ResponseModel.FailResponse("参数错误"));
            }
            using (StreamReader sr = new StreamReader(file.InputStream))
            {
                var entityItems = await Util.ExcelUtil.GetListFromCSV<TGLConsumeMemberReportCardLevelItem>(sr);
                var entitys = entityItems.GroupBy(o => o.Date).Select(o => new TGLConsumeMemberReport()
                {
                    Date = o.Key,
                    Datas = o.GroupBy(p => p.Code).ToDictionary(p => p.Key, p => p.Last()),
                }).ToList();
                entitys.ForEach(o => o.MallID = mallId);
                switch (type)
                {
                    case "MemberHistory":
                        await consumeMemberReportBusiness.Value.ImportMemberHistory(entitys);
                        break;
                    //case "MonthIncreased":
                    //    await consumeMemberReportBusiness.Value.ImportMonthIncreased(entitys);
                    //    break;
                    case "CRMConsume":
                        await consumeMemberReportBusiness.Value.ImportCRMConsume(entitys);
                        break;
                    case "NewMember":
                        await consumeMemberReportBusiness.Value.ImportNewMember(entitys);
                        break;
                    case "ActiveMember":
                        await consumeMemberReportBusiness.Value.ImportActiveMember(entitys);
                        break;
                }
            }
            return JsonResult(Models.ResponseModel.SuccessResponse);
        }
        [HttpPost]
        [CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIImport_Build(long mallId)
        {
            await consumeMemberReportBusiness.Value.BuildYearTotal(mallId);
            return JsonResult(Models.ResponseModel.SuccessResponse);
        }
        #region 中台报表BI数据

        /// <summary>
        /// BI数据获取任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(PermissionList.TaikooLiSPLBIReport)]
        public async Task<ActionResult> TaikooliSPLBIJob(long mallId = 11125, DateTime? date = null)
        {
            if (date.HasValue == false)
            {
                date = DateTime.Now.Date.AddDays(-1);
                //删除时间晚于当前时间的数据
                await consumeMemberReportBusiness.Value.DeleteReport(o => o.MallID == mallId && o.Date >= date);
            }
            var flag = await TaikooliSPLBIMemberHistory(mallId, date.Value);
            if (flag == true)
            {
                await TaikooliSPLBICRMConsume(mallId, date.Value);
                await TaikooliSPLBIActiveMember(mallId, date.Value);
                await TaikooliSPLBIMonthNewMember(mallId, date.Value);
                return Json(Models.ResponseModel.SuccessResponse);
            }
            return Json(Models.ResponseModel.FailResponse("获取会员数据失败"));
        }
        /// <summary>
        /// 累计非0消费会员
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBIMemberHistory(long mallId, DateTime date)
        {
            DateTime startDate = new DateTime(date.Year, date.Month, 01);
            DateTime prevMonthDate = startDate.AddMonths(-1);
            DateTime prevYearDate = new DateTime(date.Year - 1, 12, 01);
            var biRes = await BIBusiness.BIAPI_New<Models.BI.TGL.SPLBINotZeroConsumeMemberTotalModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "NotZeroConsumeMemberTotal",
                StartDate = startDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            if (biRes != null && biRes.Count > 0)
            {
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = startDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                var lastMonth = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date < startDate, o => o.Date, MongoDB.Repository.SortType.Descending);
                //Func<string, int, TGLConsumeMemberReport, int> getConsumeMemberFunc = (code, consumeMemberTotal, lastEntity) =>
                //{
                //    if (lastEntity == null)
                //    {
                //        return 0;
                //    }
                //    if (lastEntity.Datas.ContainsKey(code))
                //    {
                //        return consumeMemberTotal - lastEntity.Datas[code].YearConsumeMember;
                //    }
                //    return 0;
                //};
                var itemList = new List<TGLConsumeMemberReportCardLevelItem>();
                foreach (var item in biRes)
                {
                    var code = GetTGLMembers(item._membership_tier_dim);
                    itemList.Add(new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item._membership_tier_dim,
                        Date = entity.Date,
                        ConsumeMember = item.index_count,
                        //ConsumeMember = getConsumeMemberFunc(code.Item1, item.index_count, lastMonth),
                    });
                }
                entity.Datas = itemList.OrderBy(o => o.Level).ToDictionary(o => o.Code);

                if (lastMonth != null)
                {
                    foreach (var item in entity.Datas)
                    {
                        if (lastMonth.Datas.ContainsKey(item.Key))
                        {
                            item.Value.Increased = item.Value.ConsumeMember - lastMonth.Datas[item.Key].ConsumeMember;
                        }
                    }
                }

                var prevYear = await consumeMemberReportBusiness.Value.GetAsync(o => o.MallID == mallId && o.Date == prevYearDate);
                if (prevYear != null)
                {
                    foreach (var item in entity.Datas)
                    {
                        if (prevYear.Datas.ContainsKey(item.Key))
                        {
                            item.Value.YearIncreased = item.Value.ConsumeMember - prevYear.Datas[item.Key].ConsumeMember;
                        }
                    }
                }
                await consumeMemberReportBusiness.Value.ImportMemberHistoryFromSPLBI(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            return false;
        }
        /// <summary>
        /// CRM销售数据
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBICRMConsume(long mallId, DateTime date)
        {
            DateTime monthStartDate = new DateTime(date.Year, date.Month, 01);
            DateTime yearStartDate = new DateTime(date.Year, 01, 01);
            var tasks = new List<Task>();
            //月
            var monthRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthCRMConsumeModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "CRMConsume",
                StartDate = monthStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(monthRes);
            //月北区
            var monthNRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthCRMConsumeModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "NorthCRMConsume",
                StartDate = monthStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(monthNRes);
            //月南区
            var monthSRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthCRMConsumeModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "SouthCRMConsume",
                StartDate = monthStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(monthSRes);
            //年
            var yearRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthCRMConsumeModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "CRMConsume",
                StartDate = yearStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(yearRes);
            //年北区
            var yearNRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthCRMConsumeModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "NorthCRMConsume",
                StartDate = yearStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(yearNRes);
            //年南区
            var yearSRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthCRMConsumeModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "SouthCRMConsume",
                StartDate = yearStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(yearSRes);
            await Task.WhenAll(tasks);
            if (yearRes.Result != null && yearRes.Result.Count > 0)
            {
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = monthStartDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                #region 年数据
                foreach (var item in yearRes.Result)
                {
                    var code = GetTGLMembers(item.membership_tier_dim);
                    entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item.membership_tier_dim,
                        Date = entity.Date,
                        YearCRMConsumeAmount = item.transaction_amount_sum_10007,
                    });
                }
                if (yearNRes.Result != null && yearNRes.Result.Count > 0)
                {
                    foreach (var item in yearNRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].NorthYearCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                NorthYearCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                if (yearSRes.Result != null && yearSRes.Result.Count > 0)
                {
                    foreach (var item in yearSRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].SouthYearCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                SouthYearCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                #endregion

                #region 月数据
                if (monthRes.Result != null && monthRes.Result.Count > 0)
                {
                    foreach (var item in monthRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].CRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                CRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                if (monthNRes.Result != null && monthNRes.Result.Count > 0)
                {
                    foreach (var item in monthNRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].NorthCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                NorthCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                if (monthSRes.Result != null && monthSRes.Result.Count > 0)
                {
                    foreach (var item in monthSRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].SouthCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                SouthCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                #endregion

                await consumeMemberReportBusiness.Value.ImportCRMConsumeFromSPLBI(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 活跃会员
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBIActiveMember(long mallId, DateTime date)
        {
            DateTime monthStartDate = new DateTime(date.Year, date.Month, 01);
            DateTime yearStartDate = new DateTime(date.Year, 01, 01);
            var tasks = new List<Task>();
            //月
            var monthRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIActiveMemberModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "ActiveMember",
                StartDate = monthStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(monthRes);
            //年
            var yearRes = BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIActiveMemberModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "ActiveMember",
                StartDate = yearStartDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            tasks.Add(yearRes);
            await Task.WhenAll(tasks);
            if (yearRes.Result != null && yearRes.Result.Count > 0)
            {
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = monthStartDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                #region 年数据
                foreach (var item in yearRes.Result)
                {
                    var code = GetTGLMembers(item.membership_tier_dim);
                    entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item.membership_tier_dim,
                        Date = entity.Date,
                        YearActive = item.distinct_totalcount_10007,
                    });
                }
                #endregion

                #region 月数据
                if (monthRes.Result != null && monthRes.Result.Count > 0)
                {
                    foreach (var item in monthRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].Active = item.distinct_totalcount_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                Active = item.distinct_totalcount_10007,
                            });
                        }
                    }
                }
                #endregion

                await consumeMemberReportBusiness.Value.ImportActiveMember(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 当年累计CRM销售
        /// </summary>
        /// <param name="date">数据时间</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBIYearCRMConsume(long mallId, DateTime date)
        {
            DateTime startDate = new DateTime(date.Year, 01, 01);
            var biRes = await BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthCRMConsumeModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "MonthCRMConsume",
                StartDate = startDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            if (biRes != null && biRes.Count > 0)
            {
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = startDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                foreach (var item in biRes)
                {
                    var code = GetTGLMembers(item.membership_tier_dim);
                    entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item.membership_tier_dim,
                        Date = entity.Date,
                        CRMConsumeAmount = item.transaction_amount_sum_10007,
                    });
                }
                await consumeMemberReportBusiness.Value.ImportCRMConsume(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 当月新增会员
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBIMonthNewMember(long mallId, DateTime date)
        {
            DateTime startDate = date.AddDays(1 - date.Day);
            DateTime prevMonthDate = date.AddMonths(-1);
            var biRes = await BIBusiness.BIAPI_New<Models.BI.TGL.SPLBIMonthNewMemberModel>(new ClientApp.Service.ContractModel.BI.BaseBIAPIRequest()
            {
                MallID = mallId,
                Action = "MonthNewMember",
                StartDate = startDate.ToDateString(),
                EndDate = date.ToDateString(),
            });
            if (biRes != null && biRes.Count > 0)
            {
                var prevMonth = await consumeMemberReportBusiness.Value.GetPrevMonthAsync(mallId, startDate);
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = startDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                foreach (var item in biRes)
                {
                    var code = GetTGLMembers(item._membership_tier_dim);
                    var itemEntity = new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item._membership_tier_dim,
                        Date = entity.Date,
                        NewMember = item.index_count,
                        YearNewMember = item.index_count,
                    };
                    if (prevMonth != null && prevMonth.Year == date.Year && prevMonth.Datas != null && prevMonth.Datas.ContainsKey(code.Item1))
                    {
                        itemEntity.YearNewMember += prevMonth.Datas[code.Item1].YearNewMember;
                    }
                    entity.Datas.Add(code.Item1, itemEntity);
                }
                await consumeMemberReportBusiness.Value.ImportNewMember(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            else
            {
                return false;
            }
        }

        private (string, int) GetTGLMembers(string memberTitle)
        {
            switch (memberTitle)
            {
                case "银卡": return ("AA", 1);
                case "金卡": return ("GG", 2);
                case "黑卡": return ("BB", 3);
                case "黑钻卡": return ("DD", 4);
                case "邀约制会员": return ("YY", 5);
            }
            return (memberTitle, 0);
        }
        #endregion
        #endregion

        #region 主动满赠

        /// <summary>
        /// 商户排名 - 送出 - 额外列调整（5000与20000交换）
        /// </summary>
        /// <param name="IBRID"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiShopReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumShop_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        new MySql.Data.MySqlClient.MySqlParameter("?ibrid_p",MySql.Data.MySqlClient.MySqlDbType.Int32)
                        {
                            Value = IBRID
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }
                dt.Columns.Add(new DataColumn("Rank", typeof(int)) { DefaultValue = "1" });
                dt.Columns["Rank"].SetOrdinal(1);
                dt.Columns.Remove("shopname1");
                dt.Columns["ShopName"].ColumnName = "Tenants";
                dt.Columns["Average"].ColumnName = "Average Expenditure";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i].SetField("Rank", i + 1);
                }

                //重新排序 交换【消费满5000】与【消费满20000】
                if (dt.Columns.Contains("消费满5000") && dt.Columns.Contains("消费满20000"))
                {
                    if (dt.Columns["消费满5000"].Ordinal < dt.Columns["消费满20000"].Ordinal)
                    {
                        int _oldOrdinal = dt.Columns["消费满5000"].Ordinal;
                        dt.Columns["消费满5000"].SetOrdinal(dt.Columns["消费满20000"].Ordinal);
                        dt.Columns["消费满20000"].SetOrdinal(_oldOrdinal);
                    }
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    //_cell.SetCellValue(row[column].ToString());
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue(0);
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("商户排名（送出） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        /// <summary>
        /// 日报表 - 送出 - 额外列调整（5000与20000交换）
        /// </summary>
        /// <param name="IBRID"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiAreaReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumArea_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        new MySql.Data.MySqlClient.MySqlParameter("?ibrid_p",MySql.Data.MySqlClient.MySqlDbType.Int32)
                        {
                            Value = IBRID
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                dt.Columns.Remove("area1");
                dt.Columns.Remove("day1");
                dt.Columns[3].SetOrdinal(4);


                DataTable dt2 = new DataTable();

                //单日记录
                List<DataRow> Record = new List<DataRow>(3);

                for (var i = 0; i < dt.Columns.Count; i++)
                {
                    dt2.Columns.Add(dt.Columns[i].ColumnName, dt.Columns[i].DataType);
                }
                //总计
                DataRow[] totalRows = new DataRow[3];
                int total = 0;
                totalRows[0] = dt2.NewRow();
                totalRows[1] = dt2.NewRow();
                totalRows[2] = dt2.NewRow();
                totalRows[0][0] = "总计";
                totalRows[0][2] = "南区";
                totalRows[1][0] = "总计";
                totalRows[1][2] = "北区";
                totalRows[2][0] = "总计";
                totalRows[2][2] = "西区";
                for (int i = 3; i < dt2.Columns.Count; i++)
                {
                    totalRows[0][i] = 0;
                    totalRows[1][i] = 0;
                    totalRows[2][i] = 0;
                }
                string lastTime = "";
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    var row = dt.Rows[i];
                    if (lastTime != row[0].ToString())
                    {
                        //生成统计
                        if (lastTime.Length > 0)
                        {
                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = row[0];
                            _rowCount[1] = row[1];
                            _rowCount[2] = "小计";

                            //小计计算
                            for (var j = 3; j < dt.Columns.Count; j++)
                            {
                                _rowCount.SetField<decimal>(j, Record.Sum(o => o[j].ToDecimal()));
                            }

                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(Record[2]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();

                            //报表天数
                            total++;
                        }

                        Record.Clear();
                        //新区块
                        var _row = dt2.NewRow();
                        _row[2] = "南区";
                        Record.Add(_row);
                        _row = dt2.NewRow();
                        _row[2] = "北区";
                        Record.Add(_row);
                        _row = dt2.NewRow();
                        _row[2] = "西区";
                        Record.Add(_row);
                        foreach (var item in Record)
                        {
                            item[0] = row[0];
                            item[1] = row[1];
                            for (int k = 3; k < dt2.Columns.Count; k++)
                            {
                                item[k] = 0;
                            }
                        }
                    }
                    //转换名称
                    switch (row.Field<string>(2))
                    {
                        case "S":
                            row[2] = "南区";
                            DataRowConvert(row, Record[0]);

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[0].SetField<long>(3, totalRows[0].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[0].SetField<decimal>(_i, totalRows[0].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }
                            break;
                        case "N":
                            row[2] = "北区";
                            DataRowConvert(row, Record[1]);
                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[1].SetField<long>(3, totalRows[1].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[1].SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }

                            break;
                        case "W":
                            row[2] = "西区";
                            DataRowConvert(row, Record[2]);
                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[2].SetField<long>(3, totalRows[2].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[2].SetField<decimal>(_i, totalRows[2].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }

                            break;
                    }


                    //生成统计
                    if (i == dt.Rows.Count - 1)
                    {
                        //生成统计记录
                        var _rowCount = dt2.NewRow();
                        _rowCount[0] = row[0];
                        _rowCount[1] = row[1];
                        _rowCount[2] = "小计";

                        //小计计算
                        for (var j = 3; j < dt.Columns.Count; j++)
                        {
                            _rowCount.SetField<decimal>(j, Record.Sum(o => o[j].ToDecimal()));
                        }

                        //写入新DataTable
                        dt2.Rows.Add(Record[0]);
                        dt2.Rows.Add(Record[1]);
                        dt2.Rows.Add(Record[2]);
                        dt2.Rows.Add(_rowCount);
                        Record.Clear();

                        //报表天数
                        total++;
                    }
                    lastTime = row[0].ToString();
                }

                dt2.Rows.Add(totalRows[0]);
                dt2.Rows.Add(totalRows[1]);
                dt2.Rows.Add(totalRows[2]);
                var _rowTotal = dt2.NewRow();
                _rowTotal[0] = "总计";
                totalRows[0][1] = total;
                totalRows[1][1] = total;
                totalRows[2][1] = total;
                _rowTotal[1] = total;
                _rowTotal[2] = "小计";


                //小计计算
                for (var j = 3; j < dt.Columns.Count; j++)
                {
                    _rowTotal.SetField<decimal>(j, totalRows.Sum(o => o[j].ToDecimal()));
                }

                dt2.Rows.Add(_rowTotal);

                //平均金额计算
                foreach (DataRow row in dt2.Rows)
                {
                    if (row == null)
                    {
                        continue;
                    }
                    if (row.Field<long>(3) != 0)
                    {
                        row.SetField<decimal>(5, Math.Round(row.Field<decimal>(4) / row.Field<long>(3), 4));
                    }
                    else
                    {
                        row.SetField<decimal>(5, 0);
                    }
                }

                //重新排序 按金额
                Regex regex = new Regex("[0-9,]{3,}");
                var activityNames = new List<KeyValuePair<string, string>>();
                var ordinals = new List<int>();
                for (int i = 6; i < dt2.Columns.Count; i++)
                {
                    if (regex.IsMatch(dt2.Columns[i].ColumnName))
                    {
                        activityNames.Add(new KeyValuePair<string, string>(regex.Match(dt2.Columns[i].ColumnName).Value.Replace(",", ""), dt2.Columns[i].ColumnName));
                        ordinals.Add(dt2.Columns[i].Ordinal);
                    }
                }
                activityNames = activityNames.OrderBy(o => o.Key.Length).ThenBy(o => o.Key).ToList();
                for (int i = 0; i < activityNames.Count; i++)
                {
                    dt2.Columns[activityNames[i].Value].SetOrdinal(ordinals[i]);
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    foreach (DataColumn column in dt2.Columns)
                    {
                        //表头格式
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleAllCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }
                    sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 1));
                    headerRow.Cells[0].SetCellValue("日期");
                    headerRow.Cells[2].SetCellValue("区域");
                    headerRow.Cells[3].SetCellValue("笔数");
                    headerRow.Cells[4].SetCellValue("金额");
                    headerRow.Cells[5].SetCellValue("平均每笔金额");

                    var cellStyleRight = workbook.CreateCellStyle();
                    cellStyleRight.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    for (int i = 0; i < dt2.Rows.Count; i += 4)
                    {
                        //合并单元格
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 4, 0, 0));
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 4, 1, 1));
                        for (int j = 0; j < 4; j++)
                        {
                            var row = dt2.Rows[i + j];
                            var dataRow = sheet.CreateRow(i + j + 1);
                            for (int k = 0; k < dt2.Columns.Count; k++)
                            {
                                if (j == 1 && (k == 0 || k == 1))
                                {
                                    continue;
                                }
                                var column = dt2.Columns[k];
                                var _cell = dataRow.CreateCell(column.Ordinal);

                                switch (k)
                                {
                                    case 0:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 1:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 2:

                                        break;
                                    case 3:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 4:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 5:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    default:
                                        _cell.CellStyle = cellStyleCenter;
                                        break;
                                }
                                //数据类型判断
                                var type = row[column].GetType().Name;
                                switch (type)
                                {
                                    case "Decimal":
                                        _cell.SetCellValue((double)row.Field<decimal>(column));
                                        break;
                                    case "Int32":
                                        _cell.SetCellValue((double)row.Field<int>(column));
                                        break;
                                    case "Int64":
                                        _cell.SetCellValue((double)row.Field<long>(column));
                                        break;
                                    default:
                                        _cell.SetCellValue(row[column].ToString());
                                        break;
                                }
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("日报表（送出） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        /// <summary>
        /// 主动满赠记录 - 发券
        /// </summary>
        /// <param name="IBRID"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetailReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var sql = $"SELECT * FROM `incentiveorderdetail` WHERE IBRID = {IBRID} AND TradeTime >= '{StartTime.ToString("yyyy-MM-dd HH:mm:ss")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}'";
                if (IBRID == 0)
                {
                    sql = $"SELECT * FROM `incentiveorderdetail` WHERE TradeTime >= '{StartTime.ToString("yyyy-MM-dd HH:mm:ss")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}'";
                }
                var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    //_cell.SetCellValue(row[column].ToString());
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue("");
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("主动满赠记录_发券 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        /// <summary>
        /// 主动满赠记录 - 核销
        /// </summary>
        /// <param name="IBRID"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetail2ReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var sql = $"SELECT * FROM `incentiveorderdetail_coupon` WHERE IBRID = {IBRID} AND TradeTime >= '{StartTime.ToString("yyyy-MM-dd HH:mm:ss")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}'";
                if (IBRID == 0)
                {
                    sql = $"SELECT * FROM `incentiveorderdetail_coupon` WHERE TradeTime >= '{StartTime.ToString("yyyy-MM-dd HH:mm:ss")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}'";
                }
                var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    //_cell.SetCellValue(row[column].ToString());
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue("");
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("主动满赠记录_核销 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        /// <summary>
        /// 商户排名 - 核销 - 额外列调整（5000与20000交换）
        /// </summary>
        /// <param name="IBRID"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiCouponShopReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumShop_Coupon_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        new MySql.Data.MySqlClient.MySqlParameter("?ibrid_p",MySql.Data.MySqlClient.MySqlDbType.Int32)
                        {
                            Value = IBRID
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }
                dt.Columns.Add(new DataColumn("Rank", typeof(int)) { DefaultValue = "1" });
                dt.Columns["Rank"].SetOrdinal(1);
                dt.Columns.Remove("shopname1");
                dt.Columns["ShopName"].ColumnName = "Tenants";
                dt.Columns["Average"].ColumnName = "Average Expenditure";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i].SetField("Rank", i + 1);
                }
                //重新排序 交换【消费满5000】与【消费满20000】
                if (dt.Columns.Contains("消费满5000") && dt.Columns.Contains("消费满20000"))
                {
                    if (dt.Columns["消费满5000"].Ordinal < dt.Columns["消费满20000"].Ordinal)
                    {
                        int _oldOrdinal = dt.Columns["消费满5000"].Ordinal;
                        dt.Columns["消费满5000"].SetOrdinal(dt.Columns["消费满20000"].Ordinal);
                        dt.Columns["消费满20000"].SetOrdinal(_oldOrdinal);
                    }
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    //_cell.SetCellValue(row[column].ToString());
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue(0);
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("商户排名（核销） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        /// <summary>
        /// 日报表 - 核销 - 额外列调整（5000与20000交换）
        /// </summary>
        /// <param name="IBRID"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiCouponAreaReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumArea_Coupon_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        new MySql.Data.MySqlClient.MySqlParameter("?ibrid_p",MySql.Data.MySqlClient.MySqlDbType.Int32)
                        {
                            Value = IBRID
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                dt.Columns.Remove("area1");
                dt.Columns.Remove("day1");
                dt.Columns[3].SetOrdinal(4);


                DataTable dt2 = new DataTable();

                //单日记录
                List<DataRow> Record = new List<DataRow>(3);

                for (var i = 0; i < dt.Columns.Count; i++)
                {
                    dt2.Columns.Add(dt.Columns[i].ColumnName, dt.Columns[i].DataType);
                }
                //总计
                DataRow[] totalRows = new DataRow[3];
                int total = 0;
                totalRows[0] = dt2.NewRow();
                totalRows[1] = dt2.NewRow();
                totalRows[2] = dt2.NewRow();
                totalRows[0][0] = "总计";
                totalRows[0][2] = "南区";
                totalRows[1][0] = "总计";
                totalRows[1][2] = "北区";
                totalRows[2][0] = "总计";
                totalRows[2][2] = "西区";
                for (int i = 3; i < dt2.Columns.Count; i++)
                {
                    totalRows[0][i] = 0;
                    totalRows[1][i] = 0;
                    totalRows[2][i] = 0;
                }
                string lastTime = "";
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    var row = dt.Rows[i];
                    if (lastTime != row[0].ToString())
                    {
                        //生成统计
                        if (lastTime.Length > 0)
                        {
                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = row[0];
                            _rowCount[1] = row[1];
                            _rowCount[2] = "小计";

                            //小计计算
                            for (var j = 3; j < dt.Columns.Count; j++)
                            {
                                _rowCount.SetField<decimal>(j, Record.Sum(o => o[j].ToDecimal()));
                            }

                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(Record[2]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();

                            //报表天数
                            total++;
                        }

                        Record.Clear();
                        //新区块
                        var _row = dt2.NewRow();
                        _row[2] = "南区";
                        Record.Add(_row);
                        _row = dt2.NewRow();
                        _row[2] = "北区";
                        Record.Add(_row);
                        _row = dt2.NewRow();
                        _row[2] = "西区";
                        Record.Add(_row);
                        foreach (var item in Record)
                        {
                            item[0] = row[0];
                            item[1] = row[1];
                            for (int k = 3; k < dt2.Columns.Count; k++)
                            {
                                item[k] = 0;
                            }
                        }
                    }
                    //转换名称
                    switch (row.Field<string>(2))
                    {
                        case "S":
                            row[2] = "南区";
                            DataRowConvert(row, Record[0]);

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[0].SetField<long>(3, totalRows[0].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[0].SetField<decimal>(_i, totalRows[0].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }
                            break;
                        case "N":
                            row[2] = "北区";
                            DataRowConvert(row, Record[1]);
                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[1].SetField<long>(3, totalRows[1].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[1].SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }

                            break;
                        case "W":
                            row[2] = "西区";
                            DataRowConvert(row, Record[2]);
                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[2].SetField<long>(3, totalRows[2].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[2].SetField<decimal>(_i, totalRows[2].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }
                            break;
                    }


                    //生成统计
                    if (i == dt.Rows.Count - 1)
                    {
                        //生成统计记录
                        var _rowCount = dt2.NewRow();
                        _rowCount[0] = row[0];
                        _rowCount[1] = row[1];
                        _rowCount[2] = "小计";

                        //小计计算
                        for (var j = 3; j < dt.Columns.Count; j++)
                        {
                            _rowCount.SetField<decimal>(j, Record.Sum(o => o[j].ToDecimal()));
                        }

                        //写入新DataTable
                        dt2.Rows.Add(Record[0]);
                        dt2.Rows.Add(Record[1]);
                        dt2.Rows.Add(Record[2]);
                        dt2.Rows.Add(_rowCount);
                        Record.Clear();

                        //报表天数
                        total++;
                    }
                    lastTime = row[0].ToString();
                }

                dt2.Rows.Add(totalRows[0]);
                dt2.Rows.Add(totalRows[1]);
                dt2.Rows.Add(totalRows[2]);
                var _rowTotal = dt2.NewRow();
                _rowTotal[0] = "总计";
                totalRows[0][1] = total;
                totalRows[1][1] = total;
                totalRows[2][1] = total;
                _rowTotal[1] = total;
                _rowTotal[2] = "小计";


                //小计计算
                for (var j = 3; j < dt.Columns.Count; j++)
                {
                    _rowTotal.SetField<decimal>(j, totalRows.Sum(o => o[j].ToDecimal()));
                }

                dt2.Rows.Add(_rowTotal);

                //平均金额计算
                foreach (DataRow row in dt2.Rows)
                {
                    if (row == null)
                    {
                        continue;
                    }
                    if (row.Field<long>(3) != 0)
                    {
                        row.SetField<decimal>(5, Math.Round(row.Field<decimal>(4) / row.Field<long>(3), 4));
                    }
                    else
                    {
                        row.SetField<decimal>(5, 0m);
                    }
                }

                //重新排序 按金额
                Regex regex = new Regex("[0-9,]{3,}");
                var activityNames = new List<KeyValuePair<string, string>>();
                var ordinals = new List<int>();
                for (int i = 6; i < dt2.Columns.Count; i++)
                {
                    if (regex.IsMatch(dt2.Columns[i].ColumnName))
                    {
                        activityNames.Add(new KeyValuePair<string, string>(regex.Match(dt2.Columns[i].ColumnName).Value.Replace(",", ""), dt2.Columns[i].ColumnName));
                        ordinals.Add(dt2.Columns[i].Ordinal);
                    }
                }
                activityNames = activityNames.OrderBy(o => o.Key.Length).ThenBy(o => o.Key).ToList();
                for (int i = 0; i < activityNames.Count; i++)
                {
                    dt2.Columns[activityNames[i].Value].SetOrdinal(ordinals[i]);
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();
                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    foreach (DataColumn column in dt2.Columns)
                    {
                        //表头格式
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleAllCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }
                    sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 1));
                    headerRow.Cells[0].SetCellValue("日期");
                    headerRow.Cells[2].SetCellValue("区域");
                    headerRow.Cells[3].SetCellValue("笔数");
                    headerRow.Cells[4].SetCellValue("金额");
                    headerRow.Cells[5].SetCellValue("平均每笔金额");

                    var cellStyleRight = workbook.CreateCellStyle();
                    cellStyleRight.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    int areaCount = 4;
                    for (int i = 0; i < dt2.Rows.Count; i += areaCount)
                    {
                        //合并单元格
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + areaCount, 0, 0));
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + areaCount, 1, 1));
                        for (int j = 0; j < areaCount; j++)
                        {
                            var row = dt2.Rows[i + j];
                            var dataRow = sheet.CreateRow(i + j + 1);
                            for (int k = 0; k < dt2.Columns.Count; k++)
                            {
                                if (j == 1 && (k == 0 || k == 1))
                                {
                                    continue;
                                }
                                var column = dt2.Columns[k];
                                var _cell = dataRow.CreateCell(column.Ordinal);

                                switch (k)
                                {
                                    case 0:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 1:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 2:

                                        break;
                                    case 3:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 4:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 5:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    default:
                                        _cell.CellStyle = cellStyleCenter;
                                        break;
                                }
                                //数据类型判断
                                var type = row[column].GetType().Name;
                                switch (type)
                                {
                                    case "Decimal":
                                        _cell.SetCellValue((double)row.Field<decimal>(column));
                                        break;
                                    case "Int32":
                                        _cell.SetCellValue((double)row.Field<int>(column));
                                        break;
                                    case "Int64":
                                        _cell.SetCellValue((double)row.Field<long>(column));
                                        break;
                                    default:
                                        _cell.SetCellValue(row[column].ToString());
                                        break;
                                }
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("日报表（核销） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        #region 数据修正接口
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetailReportDelete(long MallId, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var sql = $"DELETE FROM `incentiveorderdetail` WHERE MallID={MallId} AND TradeTime>='{StartTime.ToSQLDateTime()}' AND TradeTime<'{EndTime.ToSQLDateTime()}';";
                //return Content(sql);
                await CustomMySqlClent.Value.ExecuteNonQueryAsync(sql);
                return SuccessResponse;
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiCouponReportDelete(long MallId, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var sql = $"DELETE FROM `incentiveorderdetail_coupon` WHERE MallID={MallId} AND TradeTime>='{StartTime.ToSQLDateTime()}' AND TradeTime<'{EndTime.ToSQLDateTime()}';";
                //return Content(sql);
                await CustomMySqlClent.Value.ExecuteNonQueryAsync(sql);
                return SuccessResponse;
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetailBIReportDelete(long MallId, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var sql = $"DELETE FROM `incentiveorderdetail_bi` WHERE MallID={MallId} AND TradeTime>='{StartTime.ToSQLDateTime()}' AND TradeTime<'{EndTime.ToSQLDateTime()}';";
                //return Content(sql);
                await CustomMySqlClent.Value.ExecuteNonQueryAsync(sql);
                return SuccessResponse;
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message, trace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }
        /// <summary>
        /// 发券
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetailReportImport()
        {
            if (Request.Files.Count == 1)
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook(Request.Files[0].InputStream);
                var sheet = workbook.GetSheetAt(0);

                var headers = new List<string>();
                var headRow = sheet.GetRow(0);
                for (int i = 0; i < headRow.Cells.Count; i++)
                {
                    headers.Add(headRow.Cells[i].StringCellValue);
                }
                var values = new List<string>();
                for (int i = 1; i < sheet.LastRowNum; i++)
                {
                    var thisRow = sheet.GetRow(i);
                    var thisRowData = new List<string>();
                    for (int j = 0; j < headers.Count; j++)
                    {
                        thisRowData.Add(thisRow.Cells[j].ToString());
                    }
                    values.Add($"'{string.Join("','", thisRowData)}'".Replace("''", "NULL"));
                }
                var sql = $"INSERT INTO `incentiveorderdetail` (`{string.Join("`,`", headers)}`) VALUES ({string.Join("),(", values)})";

                await CustomMySqlClent.Value.ExecuteNonQueryAsync(sql);

                return JsonByJSONNET(new Models.ResponseModel<string> { Code = 1, Data = sql });
            }
            return JsonByJSONNET(new Models.ResponseModel { Code = 0 });
        }
        /// <summary>
        /// 核销
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetail2ReportImport()
        {
            if (Request.Files.Count == 1)
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook(Request.Files[0].InputStream);
                var sheet = workbook.GetSheetAt(0);

                var headers = new List<string>();
                var headRow = sheet.GetRow(0);
                for (int i = 0; i < headRow.Cells.Count; i++)
                {
                    headers.Add(headRow.Cells[i].StringCellValue);
                }
                var values = new List<string>();
                for (int i = 1; i < sheet.LastRowNum; i++)
                {
                    var thisRow = sheet.GetRow(i);
                    var thisRowData = new List<string>();
                    for (int j = 0; j < headers.Count; j++)
                    {
                        thisRowData.Add(thisRow.Cells[j].ToString());
                    }
                    values.Add($"'{string.Join("','", thisRowData)}'".Replace("''", "NULL"));
                }
                var sql = $"INSERT INTO `incentiveorderdetail_coupon` (`{string.Join("`,`", headers)}`) VALUES ({string.Join("),(", values)})";

                await CustomMySqlClent.Value.ExecuteNonQueryAsync(sql);

                return JsonByJSONNET(new Models.ResponseModel<string> { Code = 1, Data = sql });
            }
            return JsonByJSONNET(new Models.ResponseModel { Code = 0 });
        }
        #endregion

        #endregion

        #region 自动满赠

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiShopBIReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumShop_Bi_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        new MySql.Data.MySqlClient.MySqlParameter("?ibrid_p",MySql.Data.MySqlClient.MySqlDbType.Int32)
                        {
                            Value = IBRID
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }
                dt.Columns.Add(new DataColumn("Rank", typeof(int)) { DefaultValue = "1" });
                dt.Columns["Rank"].SetOrdinal(1);
                dt.Columns.Remove("shopname1");
                dt.Columns["ShopName"].ColumnName = "Tenants";
                dt.Columns["Average"].ColumnName = "Average Expenditure";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i].SetField("Rank", i + 1);
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue(0);
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("自动满赠 商户排名（送出） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiAreaBIReportExport(long IBRID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumArea_Bi_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        new MySql.Data.MySqlClient.MySqlParameter("?ibrid_p",MySql.Data.MySqlClient.MySqlDbType.Int32)
                        {
                            Value = IBRID
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.Date)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                dt.Columns.Remove("area1");
                dt.Columns.Remove("day1");
                dt.Columns[3].SetOrdinal(4);

                DataTable dt2 = new DataTable();
                List<DataRow> Record = new List<DataRow>(2);

                for (var i = 0; i < dt.Columns.Count; i++)
                {
                    dt2.Columns.Add(dt.Columns[i].ColumnName, dt.Columns[i].DataType);
                }

                DataRow[] totalRows = new DataRow[2];
                int total = 0;
                totalRows[0] = dt2.NewRow();
                totalRows[1] = dt2.NewRow();
                totalRows[0][0] = "总计";
                totalRows[0][2] = "南区";
                totalRows[1][0] = "总计";
                totalRows[1][2] = "北区";
                for (int i = 3; i < dt2.Columns.Count; i++)
                {
                    totalRows[0][i] = 0;
                    totalRows[1][i] = 0;
                }
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    var row = dt.Rows[i];
                    //转换名称
                    switch (row.Field<string>(2).Trim())
                    {
                        case "S":
                            row[2] = "南区";

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[0].SetField<long>(3, totalRows[0].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[0].SetField<decimal>(_i, totalRows[0].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }
                            break;
                        case "N":
                            row[2] = "北区";

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[1].SetField<long>(3, totalRows[1].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[1].SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }

                            break;
                    }
                    if (Record.Count == 0)
                    {
                        //新区块
                        var _row = dt2.NewRow();
                        //for (int j = 0; j < dt2.Columns.Count; j++)
                        //{
                        //    _row[j] = row[j] ?? 0;
                        //}
                        //_row[5] = Math.Round(_row.Field<decimal>(5), 2);
                        DataRowConvert(row, _row);

                        Record.Add(_row);
                    }
                    else
                    {
                        //已有区块信息
                        //判断日期是否一致
                        if (Record[0].Field<string>(0) == row.Field<string>(0))
                        {
                            //第二条记录
                            var _row = dt2.NewRow();
                            //for (int j = 0; j < dt2.Columns.Count; j++)
                            //{
                            //    _row[j] = row[j];
                            //}
                            //_row[5] = Math.Round(_row.Field<decimal>(5), 2);
                            DataRowConvert(row, _row);

                            Record.Add(_row);
                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = _row[0];
                            _rowCount[1] = _row[1];
                            _rowCount[2] = "小计";

                            _rowCount.SetField(3, Record[0].Field<long>(3) + Record[1].Field<long>(3));
                            _rowCount.SetField(4, Record[0].Field<decimal>(4) + Record[1].Field<decimal>(4));
                            _rowCount.SetField(5, Math.Round(Record[0].Field<decimal>(5) + Record[1].Field<decimal>(5), 2));

                            //礼品信息
                            for (var j = 6; j < dt.Columns.Count; j++)
                            {
                                _rowCount.SetField(j, Record[0].Field<decimal>(j) + Record[1].Field<decimal>(j));
                            }


                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();
                        }
                        else
                        {
                            //日期变更
                            //补全记录
                            var _row = dt2.NewRow();
                            _row[0] = Record[0][0];
                            _row[1] = Record[0][1];
                            for (var j = 3; j < dt2.Columns.Count; j++)
                            {
                                _row[j] = 0;
                            }
                            Record.Add(_row);
                            //判断南北区，并补全另一个区域
                            switch (Record[0].Field<string>(2))
                            {
                                case "南区":
                                    _row[2] = "北区";
                                    break;
                                case "北区":
                                    _row[2] = "南区";
                                    //需要调换两条记录的顺序
                                    var _t = Record[0];
                                    Record[0] = Record[1];
                                    Record[1] = _t;
                                    break;
                            }

                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = _row[0];
                            _rowCount[1] = _row[1];
                            _rowCount[2] = "小计";

                            //礼品信息
                            for (var j = 3; j < dt.Columns.Count; j++)
                            {
                                _rowCount[j] = Record[0][j];
                            }

                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();

                            //新条目
                            var _row2 = dt2.NewRow();
                            //for (int j = 0; j < dt2.Columns.Count; j++)
                            //{
                            //    _row2[j] = row[j];
                            //}
                            //_row2[5] = Math.Round(_row2.Field<decimal>(5), 2);
                            DataRowConvert(row, _row2);
                            Record.Add(_row2);
                        }
                        total++;
                    }
                }

                //最后为单条记录
                if (Record.Count > 0)
                {
                    //补全记录
                    var _row = dt2.NewRow();
                    _row[0] = Record[0][0];
                    _row[1] = Record[0][1];
                    for (var j = 3; j < dt2.Columns.Count; j++)
                    {
                        _row[j] = 0;
                    }
                    Record.Add(_row);
                    //判断南北区，并补全另一个区域
                    switch (Record[0].Field<string>(2))
                    {
                        case "南区":
                            _row[2] = "北区";
                            break;
                        case "北区":
                            _row[2] = "南区";
                            //需要调换两条记录的顺序
                            var _t = Record[0];
                            Record[0] = Record[1];
                            Record[1] = _t;
                            break;
                    }

                    //生成统计记录
                    var _rowCount = dt2.NewRow();
                    _rowCount[0] = _row[0];
                    _rowCount[1] = _row[1];
                    _rowCount[2] = "小计";

                    //礼品信息
                    for (var j = 3; j < dt.Columns.Count; j++)
                    {
                        _rowCount[j] = Record[0][j];
                    }

                    //写入新DataTable
                    dt2.Rows.Add(Record[0]);
                    dt2.Rows.Add(Record[1]);
                    dt2.Rows.Add(_rowCount);
                    Record.Clear();
                    total++;
                }


                dt2.Rows.Add(totalRows[0]);
                dt2.Rows.Add(totalRows[1]);
                var _rowTotal = dt2.NewRow();
                _rowTotal[0] = "总计";
                totalRows[0][1] = total;
                totalRows[1][1] = total;
                _rowTotal[1] = total;
                _rowTotal[2] = "小计";

                if (totalRows[0][3].GetType() != typeof(DBNull))
                {
                    _rowTotal.SetField<long>(3, totalRows[0].Field<long>(3) + totalRows[1].Field<long>(3));
                }
                for (int _i = 4; _i < totalRows[0].ItemArray.Length; _i++)
                {
                    if (totalRows[0][_i].GetType() == typeof(DBNull))
                    {
                        continue;
                    }
                    totalRows[0].SetField<decimal>(_i, Math.Round(totalRows[0].Field<decimal>(_i), 2));
                    totalRows[1].SetField<decimal>(_i, Math.Round(totalRows[1].Field<decimal>(_i), 2));
                    _rowTotal.SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + totalRows[0].Field<decimal>(_i));
                }
                dt2.Rows.Add(_rowTotal);

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    foreach (DataColumn column in dt2.Columns)
                    {
                        //表头格式
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleAllCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }
                    sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 5));
                    headerRow.Cells[0].SetCellValue("日期");
                    headerRow.Cells[2].SetCellValue("区域");
                    headerRow.Cells[3].SetCellValue("笔数");
                    headerRow.Cells[4].SetCellValue("金额");
                    headerRow.Cells[5].SetCellValue("平均每笔金额");

                    var cellStyleRight = workbook.CreateCellStyle();
                    cellStyleRight.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    for (int i = 0; i < dt2.Rows.Count; i += 3)
                    {
                        //合并单元格
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 3, 0, 0));
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 3, 1, 1));
                        for (int j = 0; j < 3; j++)
                        {
                            var row = dt2.Rows[i + j];
                            var dataRow = sheet.CreateRow(i + j + 1);
                            for (int k = 0; k < dt2.Columns.Count; k++)
                            {
                                if (j == 1 && (k == 0 || k == 1))
                                {
                                    continue;
                                }
                                var column = dt2.Columns[k];
                                var _cell = dataRow.CreateCell(column.Ordinal);

                                switch (k)
                                {
                                    case 0:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 1:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 2:

                                        break;
                                    case 3:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 4:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 5:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    default:
                                        _cell.CellStyle = cellStyleCenter;
                                        break;
                                }
                                //数据类型判断
                                var type = row[column].GetType().Name;
                                switch (type)
                                {
                                    case "Decimal":
                                        _cell.SetCellValue((double)row.Field<decimal>(column));
                                        break;
                                    case "Int32":
                                        _cell.SetCellValue((double)row.Field<int>(column));
                                        break;
                                    case "Int64":
                                        _cell.SetCellValue((double)row.Field<long>(column));
                                        break;
                                    default:
                                        _cell.SetCellValue(row[column].ToString());
                                        break;
                                }
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("自动满赠 日报表（送出） {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }
        #endregion

        #region IMS自动满赠参与情况
        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiIMSReportExport(string Type, long PlanID, DateTime StartTime, DateTime EndTime)
        {
            switch (Type)
            {
                case "IMSShopExport":
                    return await TaikooLiShopIMSReportExport(PlanID, StartTime, EndTime);
                case "IMSAreaExport":
                    return await TaikooLiAreaIMSReportExport(PlanID, StartTime, EndTime);
                case "IMSShopUseExport":
                    return await TaikooLiShopIMSUseReportExport(PlanID, StartTime, EndTime);
                case "IMSAreaUseExport":
                    return await TaikooLiAreaIMSUseReportExport(PlanID, StartTime, EndTime);
                case "IMSDetailExport":
                    return await TaikooLiDetailIMSReportExport(PlanID, StartTime, EndTime);
                case "IMSConsumeShopRankExport":
                    return await TaikooLiShopIMSConsumeRankReportExport(PlanID, StartTime, EndTime);
                case "IMSDetailRecordExport":
                    return await TaikooLiDetailRecordIMSReportExport(PlanID, StartTime, EndTime);
            }
            return Json(new { code = "error", message = "无此查询内容" }, JsonRequestBehavior.AllowGet);
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiShopIMSReportExport(long PlanID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumShop_IMS_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        //new MySql.Data.MySqlClient.MySqlParameter("?planId",MySql.Data.MySqlClient.MySqlDbType.Int64)
                        //{
                        //    Value = PlanID
                        //},
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }
                dt.Columns.Add(new DataColumn("Rank", typeof(int)) { DefaultValue = "1" });
                dt.Columns.Remove("ConsumeShopID");
                dt.Columns["Rank"].SetOrdinal(1);
                dt.Columns["ConsumeShopName"].ColumnName = "Tenants";
                dt.Columns["Average"].ColumnName = "Average Expenditure";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i].SetField("Rank", i + 1);
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue(0);
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS自动满赠 商户排名（送出） {0}.xls", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiAreaIMSReportExport(long PlanID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumArea_IMS_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        //new MySql.Data.MySqlClient.MySqlParameter("?planId",MySql.Data.MySqlClient.MySqlDbType.Int64)
                        //{
                        //    Value = PlanID
                        //},
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                dt.Columns.Remove("ConsumeShopArea1");
                dt.Columns.Remove("day1");
                dt.Columns[3].SetOrdinal(4);

                DataTable dt2 = new DataTable();
                List<DataRow> Record = new List<DataRow>(2);

                for (var i = 0; i < dt.Columns.Count; i++)
                {
                    dt2.Columns.Add(dt.Columns[i].ColumnName, dt.Columns[i].DataType);
                }

                DataRow[] totalRows = new DataRow[2];
                int total = 0;
                totalRows[0] = dt2.NewRow();
                totalRows[1] = dt2.NewRow();
                totalRows[0][0] = "总计";
                totalRows[0][2] = "南区";
                totalRows[1][0] = "总计";
                totalRows[1][2] = "北区";
                for (int i = 3; i < dt2.Columns.Count; i++)
                {
                    totalRows[0][i] = 0;
                    totalRows[1][i] = 0;
                }
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    var row = dt.Rows[i];
                    //转换名称
                    switch (row.Field<string>(2).Trim())
                    {
                        case "S":
                            row[2] = "南区";

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[0].SetField<long>(3, totalRows[0].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[0].SetField<decimal>(_i, totalRows[0].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }
                            break;
                        case "N":
                            row[2] = "北区";

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[1].SetField<long>(3, totalRows[1].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[1].SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }

                            break;
                    }
                    if (Record.Count == 0)
                    {
                        //新区块
                        var _row = dt2.NewRow();
                        //for (int j = 0; j < dt2.Columns.Count; j++)
                        //{
                        //    _row[j] = row[j] ?? 0;
                        //}
                        //_row[5] = Math.Round(_row.Field<decimal>(5), 2);
                        DataRowConvert(row, _row);

                        Record.Add(_row);
                    }
                    else
                    {
                        //已有区块信息
                        //判断日期是否一致
                        if (Record[0].Field<string>(0) == row.Field<string>(0))
                        {
                            //第二条记录
                            var _row = dt2.NewRow();
                            //for (int j = 0; j < dt2.Columns.Count; j++)
                            //{
                            //    _row[j] = row[j];
                            //}
                            //_row[5] = Math.Round(_row.Field<decimal>(5), 2);
                            DataRowConvert(row, _row);

                            Record.Add(_row);
                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = _row[0];
                            _rowCount[1] = _row[1];
                            _rowCount[2] = "小计";

                            _rowCount.SetField(3, Record[0].Field<long>(3) + Record[1].Field<long>(3));
                            _rowCount.SetField(4, Record[0].Field<decimal>(4) + Record[1].Field<decimal>(4));
                            _rowCount.SetField(5, Math.Round(Record[0].Field<decimal>(5) + Record[1].Field<decimal>(5), 2));

                            //礼品信息
                            for (var j = 6; j < dt.Columns.Count; j++)
                            {
                                _rowCount.SetField(j, Record[0].Field<decimal>(j) + Record[1].Field<decimal>(j));
                            }


                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();
                        }
                        else
                        {
                            //日期变更
                            //补全记录
                            var _row = dt2.NewRow();
                            _row[0] = Record[0][0];
                            _row[1] = Record[0][1];
                            for (var j = 3; j < dt2.Columns.Count; j++)
                            {
                                _row[j] = 0;
                            }
                            Record.Add(_row);
                            //判断南北区，并补全另一个区域
                            switch (Record[0].Field<string>(2))
                            {
                                case "南区":
                                    _row[2] = "北区";
                                    break;
                                case "北区":
                                    _row[2] = "南区";
                                    //需要调换两条记录的顺序
                                    var _t = Record[0];
                                    Record[0] = Record[1];
                                    Record[1] = _t;
                                    break;
                            }

                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = _row[0];
                            _rowCount[1] = _row[1];
                            _rowCount[2] = "小计";

                            //礼品信息
                            for (var j = 3; j < dt.Columns.Count; j++)
                            {
                                _rowCount[j] = Record[0][j];
                            }

                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();

                            //新条目
                            var _row2 = dt2.NewRow();
                            //for (int j = 0; j < dt2.Columns.Count; j++)
                            //{
                            //    _row2[j] = row[j];
                            //}
                            //_row2[5] = Math.Round(_row2.Field<decimal>(5), 2);
                            DataRowConvert(row, _row2);
                            Record.Add(_row2);
                        }
                        total++;
                    }
                }

                //最后为单条记录
                if (Record.Count > 0)
                {
                    //补全记录
                    var _row = dt2.NewRow();
                    _row[0] = Record[0][0];
                    _row[1] = Record[0][1];
                    for (var j = 3; j < dt2.Columns.Count; j++)
                    {
                        _row[j] = 0;
                    }
                    Record.Add(_row);
                    //判断南北区，并补全另一个区域
                    switch (Record[0].Field<string>(2))
                    {
                        case "南区":
                            _row[2] = "北区";
                            break;
                        case "北区":
                            _row[2] = "南区";
                            //需要调换两条记录的顺序
                            var _t = Record[0];
                            Record[0] = Record[1];
                            Record[1] = _t;
                            break;
                    }

                    //生成统计记录
                    var _rowCount = dt2.NewRow();
                    _rowCount[0] = _row[0];
                    _rowCount[1] = _row[1];
                    _rowCount[2] = "小计";

                    //礼品信息
                    for (var j = 3; j < dt.Columns.Count; j++)
                    {
                        _rowCount[j] = Record[0][j];
                    }

                    //写入新DataTable
                    dt2.Rows.Add(Record[0]);
                    dt2.Rows.Add(Record[1]);
                    dt2.Rows.Add(_rowCount);
                    Record.Clear();
                    total++;
                }


                dt2.Rows.Add(totalRows[0]);
                dt2.Rows.Add(totalRows[1]);
                var _rowTotal = dt2.NewRow();
                _rowTotal[0] = "总计";
                totalRows[0][1] = total;
                totalRows[1][1] = total;
                _rowTotal[1] = total;
                _rowTotal[2] = "小计";

                if (totalRows[0][3].GetType() != typeof(DBNull))
                {
                    _rowTotal.SetField<long>(3, totalRows[0].Field<long>(3) + totalRows[1].Field<long>(3));
                }
                for (int _i = 4; _i < totalRows[0].ItemArray.Length; _i++)
                {
                    if (totalRows[0][_i].GetType() == typeof(DBNull))
                    {
                        continue;
                    }
                    totalRows[0].SetField<decimal>(_i, Math.Round(totalRows[0].Field<decimal>(_i), 2));
                    totalRows[1].SetField<decimal>(_i, Math.Round(totalRows[1].Field<decimal>(_i), 2));
                    _rowTotal.SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + totalRows[0].Field<decimal>(_i));
                }
                dt2.Rows.Add(_rowTotal);

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    foreach (DataColumn column in dt2.Columns)
                    {
                        //表头格式
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleAllCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }
                    sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 5));
                    headerRow.Cells[0].SetCellValue("日期");
                    headerRow.Cells[2].SetCellValue("区域");
                    headerRow.Cells[3].SetCellValue("笔数");
                    headerRow.Cells[4].SetCellValue("金额");
                    headerRow.Cells[5].SetCellValue("平均每笔金额");

                    var cellStyleRight = workbook.CreateCellStyle();
                    cellStyleRight.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    for (int i = 0; i < dt2.Rows.Count; i += 3)
                    {
                        //合并单元格
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 3, 0, 0));
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 3, 1, 1));
                        for (int j = 0; j < 3; j++)
                        {
                            var row = dt2.Rows[i + j];
                            var dataRow = sheet.CreateRow(i + j + 1);
                            for (int k = 0; k < dt2.Columns.Count; k++)
                            {
                                if (j == 1 && (k == 0 || k == 1))
                                {
                                    continue;
                                }
                                var column = dt2.Columns[k];
                                var _cell = dataRow.CreateCell(column.Ordinal);

                                switch (k)
                                {
                                    case 0:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 1:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 2:

                                        break;
                                    case 3:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 4:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 5:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    default:
                                        _cell.CellStyle = cellStyleCenter;
                                        break;
                                }
                                //数据类型判断
                                var type = row[column].GetType().Name;
                                switch (type)
                                {
                                    case "Decimal":
                                        _cell.SetCellValue((double)row.Field<decimal>(column));
                                        break;
                                    case "Int32":
                                        _cell.SetCellValue((double)row.Field<int>(column));
                                        break;
                                    case "Int64":
                                        _cell.SetCellValue((double)row.Field<long>(column));
                                        break;
                                    default:
                                        _cell.SetCellValue(row[column].ToString());
                                        break;
                                }
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS自动满赠 日报表（送出） {0}.xls", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiShopIMSUseReportExport(long PlanID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumShop_IMS_Use_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        //new MySql.Data.MySqlClient.MySqlParameter("?planId",MySql.Data.MySqlClient.MySqlDbType.Int64)
                        //{
                        //    Value = PlanID
                        //},
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }
                dt.Columns.Add(new DataColumn("Rank", typeof(int)) { DefaultValue = "1" });
                dt.Columns.Remove("UseShopID");
                dt.Columns["Rank"].SetOrdinal(1);
                dt.Columns["UseShopName"].ColumnName = "Tenants";
                dt.Columns["Average"].ColumnName = "Average Expenditure";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i].SetField("Rank", i + 1);
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue(0);
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS自动满赠 商户排名（核销） {0}.xls", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiAreaIMSUseReportExport(long PlanID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("SumArea_IMS_Use_Proc", new List<MySql.Data.MySqlClient.MySqlParameter>()
                    {
                        //new MySql.Data.MySqlClient.MySqlParameter("?planId",MySql.Data.MySqlClient.MySqlDbType.Int64)
                        //{
                        //    Value = PlanID
                        //},
                        new MySql.Data.MySqlClient.MySqlParameter("?startDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = StartTime.ToString("yyyy-MM-dd") + " 00:00:00"
                        },
                        new MySql.Data.MySqlClient.MySqlParameter("?endDate",MySql.Data.MySqlClient.MySqlDbType.DateTime)
                        {
                            Value = EndTime.ToString("yyyy-MM-dd") + " 23:59:59"
                        }
                    });

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                dt.Columns.Remove("ConsumeShopArea1");
                dt.Columns.Remove("day1");
                dt.Columns[3].SetOrdinal(4);

                DataTable dt2 = new DataTable();
                List<DataRow> Record = new List<DataRow>(2);

                for (var i = 0; i < dt.Columns.Count; i++)
                {
                    dt2.Columns.Add(dt.Columns[i].ColumnName, dt.Columns[i].DataType);
                }

                DataRow[] totalRows = new DataRow[2];
                int total = 0;
                totalRows[0] = dt2.NewRow();
                totalRows[1] = dt2.NewRow();
                totalRows[0][0] = "总计";
                totalRows[0][2] = "南区";
                totalRows[1][0] = "总计";
                totalRows[1][2] = "北区";
                for (int i = 3; i < dt2.Columns.Count; i++)
                {
                    totalRows[0][i] = 0;
                    totalRows[1][i] = 0;
                }
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    var row = dt.Rows[i];
                    //转换名称
                    switch (row.Field<string>(2).Trim())
                    {
                        case "S":
                            row[2] = "南区";

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[0].SetField<long>(3, totalRows[0].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[0].SetField<decimal>(_i, totalRows[0].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }
                            break;
                        case "N":
                            row[2] = "北区";

                            //统计
                            if (row[3].GetType() != typeof(DBNull))
                            {
                                totalRows[1].SetField<long>(3, totalRows[1].Field<long>(3) + row.Field<long>(3));
                            }
                            for (int _i = 4; _i < row.ItemArray.Length; _i++)
                            {
                                if (row[_i].GetType() == typeof(DBNull))
                                {
                                    continue;
                                }
                                totalRows[1].SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + row.Field<decimal>(_i));
                            }

                            break;
                    }
                    if (Record.Count == 0)
                    {
                        //新区块
                        var _row = dt2.NewRow();
                        //for (int j = 0; j < dt2.Columns.Count; j++)
                        //{
                        //    _row[j] = row[j] ?? 0;
                        //}
                        //_row[5] = Math.Round(_row.Field<decimal>(5), 2);
                        DataRowConvert(row, _row);

                        Record.Add(_row);
                    }
                    else
                    {
                        //已有区块信息
                        //判断日期是否一致
                        if (Record[0].Field<string>(0) == row.Field<string>(0))
                        {
                            //第二条记录
                            var _row = dt2.NewRow();
                            //for (int j = 0; j < dt2.Columns.Count; j++)
                            //{
                            //    _row[j] = row[j];
                            //}
                            //_row[5] = Math.Round(_row.Field<decimal>(5), 2);
                            DataRowConvert(row, _row);

                            Record.Add(_row);
                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = _row[0];
                            _rowCount[1] = _row[1];
                            _rowCount[2] = "小计";

                            _rowCount.SetField(3, Record[0].Field<long>(3) + Record[1].Field<long>(3));
                            _rowCount.SetField(4, Record[0].Field<decimal>(4) + Record[1].Field<decimal>(4));
                            _rowCount.SetField(5, Math.Round(Record[0].Field<decimal>(5) + Record[1].Field<decimal>(5), 2));

                            //礼品信息
                            for (var j = 6; j < dt.Columns.Count; j++)
                            {
                                _rowCount.SetField(j, Record[0].Field<decimal>(j) + Record[1].Field<decimal>(j));
                            }


                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();
                        }
                        else
                        {
                            //日期变更
                            //补全记录
                            var _row = dt2.NewRow();
                            _row[0] = Record[0][0];
                            _row[1] = Record[0][1];
                            for (var j = 3; j < dt2.Columns.Count; j++)
                            {
                                _row[j] = 0;
                            }
                            Record.Add(_row);
                            //判断南北区，并补全另一个区域
                            switch (Record[0].Field<string>(2))
                            {
                                case "南区":
                                    _row[2] = "北区";
                                    break;
                                case "北区":
                                    _row[2] = "南区";
                                    //需要调换两条记录的顺序
                                    var _t = Record[0];
                                    Record[0] = Record[1];
                                    Record[1] = _t;
                                    break;
                            }

                            //生成统计记录
                            var _rowCount = dt2.NewRow();
                            _rowCount[0] = _row[0];
                            _rowCount[1] = _row[1];
                            _rowCount[2] = "小计";

                            //礼品信息
                            for (var j = 3; j < dt.Columns.Count; j++)
                            {
                                _rowCount[j] = Record[0][j];
                            }

                            //写入新DataTable
                            dt2.Rows.Add(Record[0]);
                            dt2.Rows.Add(Record[1]);
                            dt2.Rows.Add(_rowCount);
                            Record.Clear();

                            //新条目
                            var _row2 = dt2.NewRow();
                            //for (int j = 0; j < dt2.Columns.Count; j++)
                            //{
                            //    _row2[j] = row[j];
                            //}
                            //_row2[5] = Math.Round(_row2.Field<decimal>(5), 2);
                            DataRowConvert(row, _row2);
                            Record.Add(_row2);
                        }
                        total++;
                    }
                }

                //最后为单条记录
                if (Record.Count > 0)
                {
                    //补全记录
                    var _row = dt2.NewRow();
                    _row[0] = Record[0][0];
                    _row[1] = Record[0][1];
                    for (var j = 3; j < dt2.Columns.Count; j++)
                    {
                        _row[j] = 0;
                    }
                    Record.Add(_row);
                    //判断南北区，并补全另一个区域
                    switch (Record[0].Field<string>(2))
                    {
                        case "南区":
                            _row[2] = "北区";
                            break;
                        case "北区":
                            _row[2] = "南区";
                            //需要调换两条记录的顺序
                            var _t = Record[0];
                            Record[0] = Record[1];
                            Record[1] = _t;
                            break;
                    }

                    //生成统计记录
                    var _rowCount = dt2.NewRow();
                    _rowCount[0] = _row[0];
                    _rowCount[1] = _row[1];
                    _rowCount[2] = "小计";

                    //礼品信息
                    for (var j = 3; j < dt.Columns.Count; j++)
                    {
                        _rowCount[j] = Record[0][j];
                    }

                    //写入新DataTable
                    dt2.Rows.Add(Record[0]);
                    dt2.Rows.Add(Record[1]);
                    dt2.Rows.Add(_rowCount);
                    Record.Clear();
                    total++;
                }


                dt2.Rows.Add(totalRows[0]);
                dt2.Rows.Add(totalRows[1]);
                var _rowTotal = dt2.NewRow();
                _rowTotal[0] = "总计";
                totalRows[0][1] = total;
                totalRows[1][1] = total;
                _rowTotal[1] = total;
                _rowTotal[2] = "小计";

                if (totalRows[0][3].GetType() != typeof(DBNull))
                {
                    _rowTotal.SetField<long>(3, totalRows[0].Field<long>(3) + totalRows[1].Field<long>(3));
                }
                for (int _i = 4; _i < totalRows[0].ItemArray.Length; _i++)
                {
                    if (totalRows[0][_i].GetType() == typeof(DBNull))
                    {
                        continue;
                    }
                    totalRows[0].SetField<decimal>(_i, Math.Round(totalRows[0].Field<decimal>(_i), 2));
                    totalRows[1].SetField<decimal>(_i, Math.Round(totalRows[1].Field<decimal>(_i), 2));
                    _rowTotal.SetField<decimal>(_i, totalRows[1].Field<decimal>(_i) + totalRows[0].Field<decimal>(_i));
                }
                dt2.Rows.Add(_rowTotal);

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);
                    var cellStyleAllCenter = workbook.CreateCellStyle();
                    cellStyleAllCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    cellStyleAllCenter.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                    foreach (DataColumn column in dt2.Columns)
                    {
                        //表头格式
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleAllCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }
                    sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 5));
                    headerRow.Cells[0].SetCellValue("日期");
                    headerRow.Cells[2].SetCellValue("区域");
                    headerRow.Cells[3].SetCellValue("笔数");
                    headerRow.Cells[4].SetCellValue("金额");
                    headerRow.Cells[5].SetCellValue("平均每笔金额");

                    var cellStyleRight = workbook.CreateCellStyle();
                    cellStyleRight.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;
                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                    for (int i = 0; i < dt2.Rows.Count; i += 3)
                    {
                        //合并单元格
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 3, 0, 0));
                        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(i + 1, i + 3, 1, 1));
                        for (int j = 0; j < 3; j++)
                        {
                            var row = dt2.Rows[i + j];
                            var dataRow = sheet.CreateRow(i + j + 1);
                            for (int k = 0; k < dt2.Columns.Count; k++)
                            {
                                if (j == 1 && (k == 0 || k == 1))
                                {
                                    continue;
                                }
                                var column = dt2.Columns[k];
                                var _cell = dataRow.CreateCell(column.Ordinal);

                                switch (k)
                                {
                                    case 0:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 1:
                                        _cell.CellStyle = cellStyleAllCenter;
                                        break;
                                    case 2:

                                        break;
                                    case 3:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 4:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    case 5:
                                        _cell.CellStyle = cellStyleRight;
                                        break;
                                    default:
                                        _cell.CellStyle = cellStyleCenter;
                                        break;
                                }
                                //数据类型判断
                                var type = row[column].GetType().Name;
                                switch (type)
                                {
                                    case "Decimal":
                                        _cell.SetCellValue((double)row.Field<decimal>(column));
                                        break;
                                    case "Int32":
                                        _cell.SetCellValue((double)row.Field<int>(column));
                                        break;
                                    case "Int64":
                                        _cell.SetCellValue((double)row.Field<long>(column));
                                        break;
                                    default:
                                        _cell.SetCellValue(row[column].ToString());
                                        break;
                                }
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS自动满赠 日报表（核销） {0}.xls", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                ////ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetailIMSReportExport(long PlanID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var sql = $"SELECT ID,CardNo,Mobile,PlanID,CouponID,CouponName,MAX(TradeTime) AS Time,GROUP_CONCAT(TradeID) AS TradeID, GROUP_CONCAT(ConsumeShopName) AS ConsumeShopName,GROUP_CONCAT(Money) AS Money, GROUP_CONCAT(Bonus) AS Bonus FROM `TaikooLi_IMSCoupon` WHERE PlanID = {PlanID} AND TradeTime >= '{StartTime.ToString("yyyy-MM-dd")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd") + " 23:59:59.999"}' GROUP BY CouponID";
                if (PlanID == 0)
                {
                    sql = $"SELECT ID,CardNo,Mobile,PlanID,CouponID,CouponName,MAX(TradeTime) AS Time,GROUP_CONCAT(TradeID) AS TradeID, GROUP_CONCAT(ConsumeShopName) AS ConsumeShopName,GROUP_CONCAT(Money) AS Money, GROUP_CONCAT(Bonus) AS Bonus FROM `TaikooLi_IMSCoupon` WHERE TradeTime >= '{StartTime.ToString("yyyy-MM-dd")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd") + " 23:59:59.999"}' GROUP BY CouponID";
                }

                var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);

                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                case "DateTime":
                                    _cell.SetCellValue(row.Field<DateTime>(column));
                                    break;
                                default:
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue(0);
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS自动满赠 满赠参与情况列表 {0}.xls", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiShopIMSConsumeRankReportExport(long PlanID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                List<DataTable> dts = new List<DataTable>();
                var sql = $"SELECT ConsumeShopName,SUM(Money) AS Total,COUNT(ID) AS 'Count',AVG(Money) AS 'Avg' ,ConsumeShopID FROM `TaikooLi_IMSCoupon` WHERE PlanID={PlanID} AND TradeTime >= '{StartTime.ToString("yyyy-MM-dd")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd") + " 23:59:59.999"}' GROUP BY ConsumeShopID ORDER BY Total DESC";

                //sql = $"SELECT ConsumeShopName,SUM(Money) AS Total,COUNT(ID) AS 'Count',AVG(Money) AS 'Avg' ,ConsumeShopID FROM `TaikooLi_IMSCoupon` WHERE TradeTime >= '{StartTime.ToString("yyyy-MM-dd")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd") + " 23:59:59.999"}' GROUP BY ConsumeShopID ORDER BY Total DESC";

                if (PlanID == 0)
                {
                    sql = "SELECT PlanID FROM TaikooLi_IMSCoupon GROUP BY PlanID";
                    var _dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
                    foreach (DataRow _row in _dt.Rows)
                    {
                        sql = $"SELECT ConsumeShopName,SUM(Money) AS Total,COUNT(ID) AS 'Count',AVG(Money) AS 'Avg' ,ConsumeShopID FROM `TaikooLi_IMSCoupon` WHERE PlanID={_row.Field<long>(0)} AND TradeTime >= '{StartTime.ToString("yyyy-MM-dd")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd") + " 23:59:59.999"}' GROUP BY ConsumeShopID ORDER BY Total DESC";
                        _dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
                        _dt.TableName = _row[0].ToString();
                        dts.Add(_dt);
                    }
                }
                else
                {
                    dts.Add(await CustomMySqlClent.Value.ExecuteQueryAsync(sql));
                }

                if (dts.Count == 0 || dts[0].Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();

                    foreach (var dt in dts)
                    {

                        var sheet = workbook.CreateSheet(dt.TableName);

                        var headerRow = sheet.CreateRow(0);

                        var cellStyleCenter = workbook.CreateCellStyle();
                        cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = headerRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            _cell.SetCellValue(column.ColumnName);
                        }

                        foreach (DataRow row in dt.Rows)
                        {
                            var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                            foreach (DataColumn column in dt.Columns)
                            {
                                var _cell = dataRow.CreateCell(column.Ordinal);
                                _cell.CellStyle = cellStyleCenter;
                                //数据类型判断
                                var type = row[column].GetType().Name;
                                switch (type)
                                {
                                    case "Decimal":
                                        _cell.SetCellValue((double)row.Field<decimal>(column));
                                        break;
                                    case "Int32":
                                        _cell.SetCellValue((double)row.Field<int>(column));
                                        break;
                                    case "Int64":
                                        _cell.SetCellValue((double)row.Field<long>(column));
                                        break;
                                    case "DateTime":
                                        _cell.SetCellValue(row.Field<DateTime>(column));
                                        break;
                                    default:
                                        string _t = row[column].ToString();
                                        if (string.IsNullOrWhiteSpace(_t))
                                        {
                                            _cell.SetCellValue(0);
                                        }
                                        else
                                        {
                                            _cell.SetCellValue(_t);
                                        }
                                        break;
                                }
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS自动满赠 消费店铺排名 {0}.xls", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        [CheckPermission(PermissionList.TaikooLiReport)]
        public async Task<ActionResult> TaikooLiDetailRecordIMSReportExport(long PlanID, DateTime StartTime, DateTime EndTime)
        {
            try
            {
                var sql = $"SELECT * FROM `TaikooLi_IMSCoupon` WHERE PlanID = {PlanID} AND TradeTime >= '{StartTime.ToString("yyyy-MM-dd HH:mm:ss")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}'";
                if (PlanID == 0)
                {
                    sql = $"SELECT * FROM `TaikooLi_IMSCoupon` WHERE TradeTime >= '{StartTime.ToString("yyyy-MM-dd HH:mm:ss")}' AND TradeTime <= '{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}'";
                }
                var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);

                //数据处理，增加Rank列，移除shopname1列
                if (dt.Rows.Count == 0)
                {
                    throw new RowNotInTableException("无数据");
                }

                //导出Excel
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    var workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();
                    var sheet = workbook.CreateSheet();

                    var headerRow = sheet.CreateRow(0);

                    var cellStyleCenter = workbook.CreateCellStyle();
                    cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;

                    foreach (DataColumn column in dt.Columns)
                    {
                        var _cell = headerRow.CreateCell(column.Ordinal);
                        _cell.CellStyle = cellStyleCenter;
                        _cell.SetCellValue(column.ColumnName);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var dataRow = sheet.CreateRow(dt.Rows.IndexOf(row) + 1);
                        foreach (DataColumn column in dt.Columns)
                        {
                            var _cell = dataRow.CreateCell(column.Ordinal);
                            _cell.CellStyle = cellStyleCenter;
                            //数据类型判断
                            var type = row[column].GetType().Name;
                            switch (type)
                            {
                                case "Decimal":
                                    _cell.SetCellValue((double)row.Field<decimal>(column));
                                    break;
                                case "Int32":
                                    _cell.SetCellValue((double)row.Field<int>(column));
                                    break;
                                case "Int64":
                                    _cell.SetCellValue((double)row.Field<long>(column));
                                    break;
                                default:
                                    //_cell.SetCellValue(row[column].ToString());
                                    string _t = row[column].ToString();
                                    if (string.IsNullOrWhiteSpace(_t))
                                    {
                                        _cell.SetCellValue("");
                                    }
                                    else
                                    {
                                        _cell.SetCellValue(_t);
                                    }
                                    break;
                            }
                        }
                    }
                    workbook.Write(memoryStream);
                    var fileName = string.Format("IMS自动满赠记录 {0}.xls", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                    //return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = "无数据", ex = ex.Message }, JsonRequestBehavior.AllowGet);
                //ViewBag.MSG = "无数据";
                //ViewBag.MSG = ex.Message;
                //return View("TaikooLiReport");
            }
        }

        #endregion

        private static void DataRowConvert(DataRow rowA, DataRow rowB)
        {
            for (int j = 0; j < rowA.ItemArray.Length; j++)
            {
                rowB[j] = rowA[j].GetType() == typeof(DBNull) ? 0 : rowA[j];
            }
            rowB[5] = Math.Round(rowB.Field<decimal>(5), 2);
        }


        /// <summary>
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetBonusGiftCouponsExchangeRecordDataTable(List<BonusGiftCoupon> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("礼品名称", typeof(string));
            dt.Columns.Add("礼品编号", typeof(string));
            dt.Columns.Add("副标题（券）", typeof(string));
            dt.Columns.Add("礼品类型", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("会员姓名", typeof(string));
            dt.Columns.Add("会员卡籍", typeof(string));
            dt.Columns.Add("兑换数量", typeof(string));
            dt.Columns.Add("兑换时间", typeof(string));
            dt.Columns.Add("支付方式", typeof(string));
            dt.Columns.Add("支付积分", typeof(string));
            dt.Columns.Add("应支付金额", typeof(string));
            dt.Columns.Add("支付状态", typeof(string));
            dt.Columns.Add("扣积分状态", typeof(string));
            dt.Columns.Add("发券状态", typeof(string));
            dt.Columns.Add("兑换状态", typeof(string));
            dt.Columns.Add("券状态", typeof(string));

            if (list != null)
            {
                foreach (var consume in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单号"] = consume.OrderNo;
                    dr["礼品名称"] = consume.GiftName;
                    dr["礼品编号"] = consume.GiftID;
                    dr["副标题（券）"] = consume.CouponName;
                    dr["礼品类型"] = consume.GiftType;
                    dr["手机号"] = consume.Mobile;
                    dr["会员卡号"] = consume.CardNo;
                    dr["会员姓名"] = consume.UserName;
                    dr["会员卡籍"] = consume.CardTitle;
                    dr["兑换数量"] = consume.RealCount;
                    dr["兑换时间"] = consume.Time;
                    dr["支付方式"] = consume.PayType;
                    dr["支付积分"] = consume.Bonus;
                    dr["应支付金额"] = consume.Amount;
                    dr["支付状态"] = consume.PayStatus;
                    dr["扣积分状态"] = consume.ReduceFeeStatus;
                    dr["发券状态"] = consume.SendCouponStatus;
                    dr["兑换状态"] = consume.OrderStatus;
                    dr["券状态"] = consume.CouponStatus;

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #region 会员升降级报表
        /// <summary>
        /// 会员升降级报表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TaikooLiMallCardGradeChangeReport)]
        public async Task<ActionResult> TaikooLiMallCardGradeChangeReport(long mallId)
        {
            return View();
        }

        [CheckPermission(PermissionList.TaikooLiMallCardGradeChangeReport)]
        public async Task<ActionResult> TaikooLiMallCardGradeChangeReportExport(long mallId, DateTime startTime, DateTime endTime)
        {
            //获取升降级信息
            TaikooLiOpenOrBindingMallCardTotalRequest request = new TaikooLiOpenOrBindingMallCardTotalRequest()
            {
                StartDate = startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate = endTime.ToString("yyyy-MM-dd HH:mm:ss")
            };
            request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
            var response = await BIBusiness.BIAPI<TaikooLiOpenOrBindingMallCardTotalResponse, TaikooLiOpenOrBindingMallCardTotalRequest>(request);

            TaikooLiMallCardGradeChangeRequest request2 = new TaikooLiMallCardGradeChangeRequest()
            {
                StartDate = startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate = endTime.ToString("yyyy-MM-dd HH:mm:ss")
            };
            request2.APIId = BIAPIClient.BIAPIID.APIID[request2.APIKey];
            var response2 = await BIBusiness.BIAPI<TaikooLiMallCardGradeChangeResponse, TaikooLiMallCardGradeChangeRequest>(request2);

            //获取会员卡配置列表
            var mallcardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });
            if (mallcardConfigRes.Code != 1)
            {
                //return Json(new { code = "error", message = mallcardConfigRes.Message }, JsonRequestBehavior.AllowGet);
                return null;
            }

            var mallcards = mallcardConfigRes.Data.ToDictionary(o => o.Title, o => o);
            var mallcardList = mallcardConfigRes.Data.OrderBy(o => o.CardLevel).ToList();
            var headerDatas = new List<KeyValuePair<string, ClientUser.Service.ContractModel.MemberCardConfigModel[]>>();
            for (int i = 0; i < (mallcardList.Count - 1); i++)
            {
                for (int j = i + 1; j < mallcardList.Count; j++)
                {
                    headerDatas.Add(new KeyValuePair<string, ClientUser.Service.ContractModel.MemberCardConfigModel[]>($"{mallcardList[i].Title}-{mallcardList[j].Title}", new[] { mallcardList[i], mallcardList[j] }));
                }
            }
            var headerDatasDesc = headerDatas.OrderBy(o => o.Value[1].CardLevel).ToList();

            var useMallCards = new Dictionary<long, string>();
            var biChangeDatas = new Dictionary<string, TaikooLiMallCardGradeChangeModel>();
            foreach (var item in response2.table.current.Result)
            {
                if (mallcards.ContainsKey(item.card_type_dim) && mallcards.ContainsKey(item.card_type_before_dim))
                {
                    if (!useMallCards.ContainsKey(mallcards[item.card_type_dim].CardLevel.GetValue()))
                    {
                        useMallCards.Add(mallcards[item.card_type_dim].CardLevel.GetValue(), item.card_type_dim);
                    }
                    if (!useMallCards.ContainsKey(mallcards[item.card_type_before_dim].CardLevel.GetValue()))
                    {
                        useMallCards.Add(mallcards[item.card_type_before_dim].CardLevel.GetValue(), item.card_type_before_dim);
                    }
                    var _key = $"{item.card_type_before_dim}-{item.card_type_dim}";
                    var _entity = new TaikooLiMallCardGradeChangeModel()
                    {
                        Now = item.card_type_dim,
                        Before = item.card_type_before_dim,
                        NowCardLevel = mallcards[item.card_type_dim].CardLevel.GetValue(),
                        BeforeCardLevel = mallcards[item.card_type_before_dim].CardLevel.GetValue(),
                    };
                    var isUp = true;
                    //降级
                    if (mallcards[item.card_type_before_dim].CardLevel > mallcards[item.card_type_dim].CardLevel)
                    {
                        _key = $"{item.card_type_dim}-{item.card_type_before_dim}";
                        isUp = false;
                        _entity.Now = item.card_type_before_dim;
                        _entity.Before = item.card_type_dim;
                        _entity.NowCardLevel = mallcards[item.card_type_before_dim].CardLevel.GetValue();
                        _entity.BeforeCardLevel = mallcards[item.card_type_dim].CardLevel.GetValue();
                    }
                    if (!biChangeDatas.ContainsKey(_key))
                    {
                        biChangeDatas.Add(_key, _entity);
                    }
                    else
                    {
                        _entity = biChangeDatas[_key];
                    }

                    if (isUp)
                    {
                        _entity.Up = item.distinct_totalcount_25004;
                    }
                    else
                    {
                        _entity.Down = item.distinct_totalcount_25004;
                    }
                }
            }
            //ViewBag.New = response.table.current.Result[0].distinct_totalcount_25003;
            //ViewBag.MallCards = useMallCards.OrderBy(o => o.Key);
            //var datas = biChangeDatas.OrderBy(o => o.Value.NowCardLevel).ThenBy(o => o.Value.BeforeCardLevel).ToList();

            //导出Excel
            using (var memoryStream = new System.IO.MemoryStream())
            {
                var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
                var sheet = workbook.CreateSheet();

                var headerRow = sheet.CreateRow(0);

                var cellStyleCenter = workbook.CreateCellStyle();
                cellStyleCenter.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;


                headerRow.CreateCell(0).SetCellValue("");
                headerRow.CreateCell(1).SetCellValue("新开");
                int headerIndex = 2;
                for (var i = 0; i < headerDatas.Count; i++)
                {
                    headerRow.CreateCell(headerIndex).SetCellValue($"升级({headerDatas[i].Key})");
                    headerIndex++;
                }
                for (var i = 0; i < headerDatasDesc.Count; i++)
                {
                    headerRow.CreateCell(headerIndex).SetCellValue($"降级({headerDatasDesc[i].Value[1].Title}-{headerDatasDesc[i].Value[0].Title})");
                    headerIndex++;
                }
                headerRow.CreateCell(headerIndex).SetCellValue("小计");
                //headerIndex++;
                var countCell = headerIndex;
                long total = 0;
                int indexY = 1;
                var yDatas = mallcardList;
                foreach (var y in yDatas)
                {
                    long count = 0;
                    int indexX = 2;
                    var bodyRow = sheet.CreateRow(indexY);
                    bodyRow.CreateCell(0).SetCellValue(y.Title);
                    if (indexY == 1)
                    {
                        bodyRow.CreateCell(1).SetCellValue(response.table.current.Result[0].distinct_totalcount_25003);
                        count += response.table.current.Result[0].distinct_totalcount_25003;
                    }
                    foreach (var x in headerDatas)
                    {
                        if (!biChangeDatas.ContainsKey(x.Key))
                        {
                            indexX++;
                            continue;
                        }
                        var _data = biChangeDatas[x.Key];
                        //创建行
                        if (_data.BeforeCardLevel == y.CardLevel.GetValue() && _data.Up != 0)
                        {
                            count -= _data.Up;
                            bodyRow.CreateCell(indexX).SetCellValue(0 - _data.Up);
                        }
                        else if (_data.NowCardLevel == y.CardLevel.GetValue() && _data.Up != 0)
                        {
                            count += _data.Up;
                            bodyRow.CreateCell(indexX).SetCellValue(_data.Up);
                        }
                        else
                        {
                            bodyRow.CreateCell(indexX);
                        }
                        indexX++;
                    }
                    foreach (var x in headerDatasDesc)
                    {
                        if (!biChangeDatas.ContainsKey(x.Key))
                        {
                            indexX++;
                            continue;
                        }
                        var _data = biChangeDatas[x.Key];
                        //创建行
                        if (_data.BeforeCardLevel == y.CardLevel.GetValue() && _data.Down != 0)
                        {
                            count += _data.Down;
                            bodyRow.CreateCell(indexX).SetCellValue(_data.Down);
                        }
                        else if (_data.NowCardLevel == y.CardLevel.GetValue() && _data.Down != 0)
                        {
                            count -= _data.Down;
                            bodyRow.CreateCell(indexX).SetCellValue(0 - _data.Down);
                        }
                        else
                        {
                            bodyRow.CreateCell(indexX);
                        }
                        indexX++;
                    }
                    bodyRow.CreateCell(indexX).SetCellValue(count);
                    total += count;
                    indexY++;
                }
                var dataRow3 = sheet.CreateRow(indexY);
                dataRow3.CreateCell(0).SetCellValue("总计");
                dataRow3.CreateCell(countCell).SetCellValue(total);
                workbook.Write(memoryStream);
                var fileName = string.Format("会员升降级报表 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
            }

            //return JsonResult(, JsonRequestBehavior.AllowGet);
            //return View();
        }
        #endregion

        #region 前滩月度会员报表
        [CheckPermission(PermissionList.TaikooLiQTCRMMonthlyReport)]
        public async Task<ActionResult> QTCRMMonthly(long mallId)
        {
            return View();
        }
        [CheckPermission(PermissionList.TaikooLiQTCRMMonthlyReport)]
        public async Task<ActionResult> QTCRMMonthlyA(long mallId, int? year)
        {
            if (!year.HasValue)
            {
                year = DateTime.Now.Year;
            }
            var report = await taikooLiQTMonthlyMemberReportBusiness.Value.GetYearReportAsync(mallId, year.Value);
            var reportYoY = await taikooLiQTMonthlyMemberReportBusiness.Value.GetYearReportAsync(mallId, year.Value - 1);
            if (report == null)
            {
                report = new Dictionary<int, Entity.Report.TaikooLiQTMonthlyMemberReport>();
            }
            if (reportYoY == null)
            {
                reportYoY = new Dictionary<int, Entity.Report.TaikooLiQTMonthlyMemberReport>();
            }
            ViewBag.Now = report;
            ViewBag.YOY = reportYoY;
            //await BuildDebugData(mallId);
            ViewBag.Year = year.Value;
            return View();
        }
        [CheckPermission(PermissionList.TaikooLiQTCRMMonthlyReport)]
        public async Task<ActionResult> QTCRMMonthlyB(long mallId, int? year)
        {
            if (!year.HasValue)
            {
                year = DateTime.Now.Year;
            }
            var report = await taikooLiQTMonthlyMemberReportBusiness.Value.GetYearReportAsync(mallId, year.Value);
            var reportYoY = await taikooLiQTMonthlyMemberReportBusiness.Value.GetYearReportAsync(mallId, year.Value - 1);
            if (report == null)
            {
                report = new Dictionary<int, Entity.Report.TaikooLiQTMonthlyMemberReport>();
            }
            if (reportYoY == null)
            {
                reportYoY = new Dictionary<int, Entity.Report.TaikooLiQTMonthlyMemberReport>();
            }
            ViewBag.Now = report;
            ViewBag.YOY = reportYoY;
            ViewBag.Year = year.Value;
            //await BuildDebugData(mallId);
            return View();
        }
        [CheckPermission(PermissionList.TaikooLiQTCRMMonthlyReport)]
        public async Task<ActionResult> QTCRMMonthlyC(long mallId, int? year, int type = 0)
        {
            if (!year.HasValue)
            {
                year = DateTime.Now.Year;
            }
            var report = await taikooLiQTMonthlyMemberReportBusiness.Value.GetYearReportAsync(mallId, year.Value);
            var reportYoY = await taikooLiQTMonthlyMemberReportBusiness.Value.GetYearReportAsync(mallId, year.Value - 1);
            if (report == null)
            {
                report = new Dictionary<int, Entity.Report.TaikooLiQTMonthlyMemberReport>();
            }
            if (reportYoY == null)
            {
                reportYoY = new Dictionary<int, Entity.Report.TaikooLiQTMonthlyMemberReport>();
            }
            ViewBag.Now = report;
            ViewBag.YOY = reportYoY;
            ViewBag.Year = year;
            //await BuildDebugData(mallId);
            if (type != 0)
            {
                return View("QTCRMMonthlyC2");
            }
            return View();
        }

        [CheckPermission(PermissionList.TaikooLiQTCRMMonthlyReport)]
        [HttpGet]
        public async Task<ActionResult> QTCRMMonthlyAdmin(long mallId, int year, int month)
        {
            var report = await taikooLiQTMonthlyMemberReportBusiness.Value.GetReportAsync(mallId, new DateTime(year, month, 1));
            if (report != null)
            {
                ViewBag.Report = Newtonsoft.Json.JsonConvert.SerializeObject(report, Newtonsoft.Json.Formatting.Indented);
            }
            return Json(report, JsonRequestBehavior.AllowGet);
        }
        [CheckPermission(PermissionList.TaikooLiQTCRMMonthlyReport)]
        [HttpPost]
        public async Task<ActionResult> QTCRMMonthlyAdmin(long mallId, string json)
        {
            var report = Newtonsoft.Json.JsonConvert.DeserializeObject<Entity.Report.TaikooLiQTMonthlyMemberReport>(json);
            await taikooLiQTMonthlyMemberReportBusiness.Value.UpdateReportAsync(report);
            report = await taikooLiQTMonthlyMemberReportBusiness.Value.GetReportAsync(mallId, new DateTime(report.Year, report.Month, 1));
            if (report != null)
            {
                ViewBag.Report = Newtonsoft.Json.JsonConvert.SerializeObject(report, Newtonsoft.Json.Formatting.Indented);
            }
            return View();
        }
        [CheckPermission(PermissionList.TaikooLiQTCRMMonthlyReport)]
        [HttpPost]
        public async Task<ActionResult> QTCRMMonthlyReportSumAndYTDAdmin(long mallId, int year, int month)
        {
            var res = await taikooLiQTMonthlyMemberReportBusiness.Value.UpdateSumAndYTD(mallId, year, month);
            return JsonByJSONNET(res);
        }

        /// <summary>
        /// 构建测试数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task BuildDebugData(long mallId)
        {
            //测试数据
            var now = new Dictionary<int, Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReport>();
            var yoy = new Dictionary<int, Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReport>();
            //var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
            //{
            //    MallID = mallId
            //});
            var memberCardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallId,
            });

            //反射赋值
            var reportProperties = typeof(Entity.Report.TaikooLiQTMonthlyMemberReport).GetProperties();
            var excludeReportProperties = new HashSet<string>() { "MallID", "MallName", "CardLevel", "Year", "Month", "ID", "CreateTime", "UpdateTime", "Reports", "ReportDic" };
            var reportsProperties = typeof(Entity.Report.TaikooLiQTMonthlyMemberReportItemModel).GetProperties();
            var excludeReportsProperties = new HashSet<string>() { "CardTypeID", "CardTitle", "CardLevel" };
            for (int i = 1; i < 13; i++)
            {
                //主报表
                var report = new Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReport()
                {
                    MallID = mallId,
                    //MallName = mallRes.Data.MallName,
                    Year = DateTime.Now.Year,
                    Month = i,
                    Total_CRM_Captured_Sales = i * 1000,
                    Total_Mall_Sales = i * 100,
                    Total_No_of_1m_Members = i * 10,
                    Total_Spending_of_1m_Members = i * 10,
                };
                foreach (var property in reportProperties)
                {
                    if (!excludeReportProperties.Contains(property.Name))
                    {
                        if (property.GetValue(report).ToString().Equals("0"))
                        {
                            property.SetValue(report, Convert.ChangeType(i * 100, property.PropertyType));
                        }
                    }
                }
                var report2 = new Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReport()
                {
                    MallID = mallId,
                    //MallName = mallRes.Data.MallName,
                    Year = DateTime.Now.Year - 1,
                    Month = i,
                    Total_CRM_Captured_Sales = i * 100,
                    Total_Mall_Sales = i * 10,
                    Total_No_of_1m_Members = i * 1,
                    Total_Spending_of_1m_Members = i * 1,
                };
                foreach (var property in reportProperties)
                {
                    if (!excludeReportProperties.Contains(property.Name))
                    {
                        if (property.GetValue(report2).Equals(0))
                        {
                            property.SetValue(report2, Convert.ChangeType(i * 10, property.PropertyType));
                        }
                    }
                }
                //各卡级报表
                var reports = new Dictionary<string, Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReportItemModel>();
                var reports2 = new Dictionary<string, Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReportItemModel>();
                foreach (var memberCardConfig in memberCardConfigRes.Data)
                {
                    var data = i * 10;
                    var data2 = i * 5;
                    var reportItem = new Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReportItemModel()
                    {
                        CardTypeID = memberCardConfig.ID,
                        CardTitle = memberCardConfig.Title,
                        CardLevel = (int)memberCardConfig.CardLevel,
                    };
                    reports.Add(memberCardConfig.Title, reportItem);

                    foreach (var property in reportsProperties)
                    {
                        if (!excludeReportsProperties.Contains(property.Name))
                        {
                            property.SetValue(reportItem, Convert.ChangeType(data, property.PropertyType));
                        }
                    }
                    //reportItem.Total_Spending_By_Tier = 100;
                    var reportItem2 = new Mc.Custom.Entity.Report.TaikooLiQTMonthlyMemberReportItemModel()
                    {
                        CardTypeID = memberCardConfig.ID,
                        CardTitle = memberCardConfig.Title,
                        CardLevel = (int)memberCardConfig.CardLevel,
                    };
                    reports2.Add(memberCardConfig.Title, reportItem2);

                    foreach (var property in reportsProperties)
                    {
                        if (!excludeReportsProperties.Contains(property.Name))
                        {
                            property.SetValue(reportItem2, Convert.ChangeType(data2, property.PropertyType));
                        }
                    }
                    //reportItem2.Total_Spending_By_Tier = 10;
                }

                report.Reports = reports.Values.OrderBy(o => o.CardLevel).ToList();
                report.InitData();
                now.Add(report.Month, report);
                report2.Reports = reports2.Values.OrderBy(o => o.CardLevel).ToList();
                report2.InitData();
                yoy.Add(report2.Month, report2);
            }
            //YTD处理
            for (int i = 1; i < 13; i++)
            {
                if (i > 1)
                {
                    now[i].Total_CRM_Captured_Sales_YTD = now[i - 1].Total_CRM_Captured_Sales_YTD + now[i].Total_CRM_Captured_Sales;
                    now[i].Total_Mall_Sales_YTD = now[i - 1].Total_Mall_Sales_YTD + now[i].Total_Mall_Sales;
                    yoy[i].Total_CRM_Captured_Sales_YTD = yoy[i - 1].Total_CRM_Captured_Sales_YTD + yoy[i].Total_CRM_Captured_Sales;
                    yoy[i].Total_Mall_Sales_YTD = yoy[i - 1].Total_Mall_Sales_YTD + yoy[i].Total_Mall_Sales;

                    for (int j = 0; j < now[i].Reports.Count; j++)
                    {
                        now[i].Reports[j].Total_Spending_By_Tier_YTD = now[i].Reports[j].Total_Spending_By_Tier + now[i - 1].Reports[j].Total_Spending_By_Tier_YTD;
                        yoy[i].Reports[j].Total_Spending_By_Tier_YTD = yoy[i].Reports[j].Total_Spending_By_Tier + yoy[i - 1].Reports[j].Total_Spending_By_Tier_YTD;
                    }
                }
                else
                {
                    now[i].Total_CRM_Captured_Sales_YTD = now[i].Total_CRM_Captured_Sales;
                    now[i].Total_Mall_Sales_YTD = now[i].Total_Mall_Sales;
                    yoy[i].Total_CRM_Captured_Sales_YTD = yoy[i].Total_CRM_Captured_Sales;
                    yoy[i].Total_Mall_Sales_YTD = yoy[i].Total_Mall_Sales;

                    for (int j = 0; j < now[i].Reports.Count; j++)
                    {
                        now[i].Reports[j].Total_Spending_By_Tier_YTD = now[i].Reports[j].Total_Spending_By_Tier;
                        yoy[i].Reports[j].Total_Spending_By_Tier_YTD = yoy[i].Reports[j].Total_Spending_By_Tier;
                    }
                }
            }
            ViewBag.Now = now;
            ViewBag.YOY = yoy;
        }
        #endregion


        #region
        [HttpPost]
        public async Task<ActionResult> DeleteConsumeMemberReport(long mallId, long id)
        {
            try
            {
                await consumeMemberReportBusiness.Value.DeleteConsumeMemberReport(mallId, id);
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }
        #endregion
    }
}