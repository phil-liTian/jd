using Mc.Custom.Code;
using Mc.Custom.Extensions;
using Mc.Custom.Entity;
using Mc.Custom.Entity.CustomReport;
using Mc.Custom.Enum.Logs;
using Mc.Custom.MP.Business.Report;
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.MySQL;
using Mc.Mall.Code;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.MP.WebSite.Filters;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public partial class ReportController : BaseController
    {
        const string XYTGHParkingReportOSSKey = OSSKey + "XYTGHParking";
        Lazy<XYTGHParkingReportBusiness> XYTGHParkingReportBusiness => new Lazy<XYTGHParkingReportBusiness>();

        #region 车场报表

        #region 聚合页
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParking(long? mallId)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            return View();
        }
        #endregion

        #region 汇总表配置页
        //public async Task<ActionResult> XYTGHParkingConfigDelete()
        //{
        //    await XYTGHParkingReportBusiness.Value.DeleteTAll();
        //    return Json(Models.ResponseModel.SuccessResponse);
        //}
        /// <summary>
        /// 汇总表配置页
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingConfigList(long? mallId)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            var configs = await XYTGHParkingReportBusiness.Value.GetConfigs(mallId.Value);
            if (configs == null)
            {
                configs = new List<XYTGHParkingReportConfig>();
            }
            return View(configs);
        }
        /// <summary>
        /// 汇总表配置编辑
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingConfigEdit(long? mallId, long? id)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            ViewBag.ID = id;
            var mallRights = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.GetMallRightsDiscountList(new Park.DiscountService.ContractModel.GetDiscountSettingListRequest()
            {
                MallID = mallId.Value,
            });
            if (mallRights.Code == 1 && mallRights.Data != null && mallRights.Data.Count > 0)
            {
                ViewBag.MallRights = mallRights.Data.Select(o => new XYTGHParkingReportConfig_MallRight() { Name = o.DiscountName });
            }
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> GetXYTGHParkingConfig(long? mallId, long? id)
        {
            if (!mallId.HasValue || !id.HasValue)
            {
                return ParamErrorResponse;
            }
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }
            var config = await XYTGHParkingReportBusiness.Value.GetConfigAsync(mallId.Value, id.Value);
            return JsonByJSONNET(new Models.ResponseModel<XYTGHParkingReportConfig> { Data = config }, new Newtonsoft.Json.JsonSerializerSettings() { DateFormatString = "yyyy-MM-dd" });
        }

        [HttpPost]
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> SaveXYTGHParkingConfig(long? mallId, XYTGHParkingReportConfig config)
        {
            if (config == null)
            {
                return ParamErrorResponse;
            }
            if (!mallId.HasValue)
            {
                return ParamErrorResponse;
            }
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }

            //检查档期是否重叠
            var oldConfig = await XYTGHParkingReportBusiness.Value.GetConfigs(mallId.Value, config.StartDate, config.EndDate);
            if (oldConfig.Count > 1 || (oldConfig.Count > 0 && config.ID == 0) || (oldConfig.Count == 1 && oldConfig.First().ID != config.ID))
            {
                return JsonResult(Models.ResponseModel.FailResponse("存在重复档期"));
            }
            config.MallID = mallId.Value;
            config.Creator = Identity.CMSUser.Name;
            config.CreatorID = Identity.CMSUser.ID;
            await XYTGHParkingReportBusiness.Value.SaveConfig(config);
            return JsonResult(new Models.ResponseModel<long>() { Data = config.ID });
        }

        [HttpPost]
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> DeleteXYTGHParkingConfig(long? mallId, XYTGHParkingReportConfig config)
        {
            if (config == null)
            {
                return ParamErrorResponse;
            }
            if (config.ID == 0)
            {
                return ParamErrorResponse;
            }
            if (!mallId.HasValue)
            {
                return ParamErrorResponse;
            }
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }
            config.MallID = mallId.Value;
            config.Creator = Identity.CMSUser.Name;
            config.CreatorID = Identity.CMSUser.ID;
            await XYTGHParkingReportBusiness.Value.DeleteConfig(config);
            return SuccessResponse;
        }

        //[HttpPost]
        //public async Task<ActionResult> SaveAllXYTGHParkingConfig(long? mallId, List<XYTGHParkingReportConfigItem> configs)
        //{
        //    if (configs == null || configs.Count == 0)
        //    {
        //        return ParamErrorResponse;
        //    }
        //    if (!mallId.HasValue)
        //    {
        //        return ParamErrorResponse;
        //    }
        //    if (!CheckMallPermission(mallId))
        //    {
        //        return PermissionErrorResponse;
        //    }
        //    foreach (var config in configs)
        //    {
        //        if (config == null)
        //        {
        //            return ParamErrorResponse;
        //        }
        //        config.MallID = mallId.Value;
        //        config.Creator = Identity.CMSUser.Name;
        //        config.CreatorID = Identity.CMSUser.ID;
        //    }
        //    await XYTGHParkingReportBusiness.Value.SaveConfigs(configs);
        //    return SuccessResponse;
        //}
        #endregion

        #region 汇总表
        /// <summary>
        /// 汇总表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingSummary(long? mallId)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            return View();
        }
        [HttpPost]
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> GetXYTGHParkingSummary(long mallId, DateTime startTime, DateTime endTime)
        {
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }
            var configs = await XYTGHParkingReportBusiness.Value.GetConfigs(mallId, startTime, endTime);
            if (configs.Count == 0)
            {
                return Json(Models.ResponseModel.FailResponse("此时段无活动档期配置"));
            }
            if (configs.Count > 1)
            {
                return JsonByJSONNET(new Models.ResponseModel<IEnumerable<object>>() { Code = 0, Data = configs.Select(o => new { o.StartDate, o.EndDate }), Message = "活动期重叠" }, new Newtonsoft.Json.JsonSerializerSettings() { DateFormatString = "yyyy-MM-dd" });
            }
            var config = configs.First();
            //根据配置的档期和传入的时间来重组查询时间参数
            if (config.StartDate > startTime)
            {
                startTime = config.StartDate;
            }
            if (config.EndDate < endTime)
            {
                endTime = config.EndDate;
            }
            //SQL查询条件为小于endTime，需加一天来包含endTime
            endTime = endTime.Date.AddDays(1);
            #region 
            //foreach (var config in configs)
            //{
            //    var resultDataItem = new Dictionary<string, object>();
            //    List<MySqlParameter> mySqlParameters = new List<MySqlParameter>()
            //    {
            //        new MySqlParameter("starttime", MySqlDbType.DateTime){
            //            Value = startTime.ToSQLDateTime()
            //        },
            //        new MySqlParameter("endtime", MySqlDbType.DateTime){
            //            Value = endTime.ToSQLDateTime()
            //        },
            //        new MySqlParameter("excludecvrnos", MySqlDbType.VarChar, 4096)
            //        {
            //            Value =$"'{string.Join("','", excludeCVRNos)}'"
            //        },
            //        new MySqlParameter("excludemrs", MySqlDbType.VarChar, 4096)
            //        {
            //            Value =$"'{string.Join("','", excludeMallRights)}'"
            //        }
            //    };
            //    var cvrNos = new List<string>();
            //    var mrs = new List<string>();
            //    if (config.IsUseCoupon && config.CouponRules != null && config.CouponRules.Count > 0)
            //    {
            //        config.CouponRules.ForEach((o) =>
            //        {
            //            cvrNos.Add(o.RuleNo);
            //            excludeCVRNos.Add(o.RuleNo);
            //        });
            //    }
            //    if (config.IsMallRight && config.MallRights != null && config.MallRights.Count > 0)
            //    {
            //        config.MallRights.ForEach((o) =>
            //        {
            //            if (o.IsUseAlias)
            //            {
            //                mrs.Add(o.Alias);
            //                excludeMallRights.Add(o.Alias);
            //            }
            //            else
            //            {
            //                mrs.Add(o.Name);
            //                excludeMallRights.Add(o.Name);
            //            }
            //        });
            //    }
            //    mySqlParameters.Add(new MySqlParameter("cvrnos", MySqlDbType.VarChar, 4096)
            //    {
            //        Value = $"'{string.Join("','", cvrNos)}'"
            //    });
            //    mySqlParameters.Add(new MySqlParameter("mrs", MySqlDbType.VarChar, 4096)
            //    {
            //        Value = $"'{string.Join("','", mrs)}'"
            //    });
            //    var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("sp_xytgh_report_park_t_ucmr2", mySqlParameters);
            //    if (dt != null)
            //    {
            //        var dic = new Dictionary<string, decimal>();
            //        for (int i = 0; i < dt.Columns.Count; i++)
            //        {
            //            dic.Add(dt.Columns[i].ColumnName, string.IsNullOrWhiteSpace(dt.Rows[0][i].ToString()) ? 0 : decimal.Parse(dt.Rows[0][i].ToString()));
            //        }
            //        resultDataItem.Add("title", config.Title);
            //        resultDataItem.Add("data", dic);
            //        resultData.Add(resultDataItem);
            //    }
            //}
            #endregion
            List<Dictionary<string, object>> resultData = await BuildXYTGHParkingSummaryByConfig(config, startTime, endTime);
            return Json(new Models.ResponseModel<List<Dictionary<string, object>>>() { Data = resultData });
        }
        #endregion

        #region 分级数据处理
        /// <summary>
        /// 分级数据处理
        /// </summary>
        /// <param name="config"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        private async Task<List<Dictionary<string, object>>> BuildXYTGHParkingSummaryByConfig(XYTGHParkingReportConfig config, DateTime startTime, DateTime endTime)
        {
            List<string> excludeCVRNos = new List<string>();
            List<string> excludeMallRights = new List<string>();
            List<Dictionary<string, object>> resultData = new List<Dictionary<string, object>>();
            foreach (var configItem in config.ConfigItems)
            {
                resultData.Add(await BuildXYTGHParkingSummaryByConfig(configItem, excludeCVRNos, excludeMallRights, startTime, endTime));
            }
            return resultData;
        }
        /// <summary>
        /// 分级数据处理
        /// </summary>
        /// <param name="config"></param>
        /// <param name="excludeCVRNos"></param>
        /// <param name="excludeMallRights"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        private async Task<Dictionary<string, object>> BuildXYTGHParkingSummaryByConfig(XYTGHParkingReportConfigItem config, List<string> excludeCVRNos, List<string> excludeMallRights, DateTime startTime, DateTime endTime)
        {
            var resultDataItem = new Dictionary<string, object>();
            var excludecvrnos = $"'{string.Join("','", excludeCVRNos)}'";
            var excludemrs = $"'{string.Join("','", excludeMallRights)}'";
            //List<MySqlParameter> mySqlParameters = new List<MySqlParameter>()
            //    {
            //        new MySqlParameter("starttime", MySqlDbType.DateTime){
            //            Value = startTime.ToSQLDateTime()
            //        },
            //        new MySqlParameter("endtime", MySqlDbType.DateTime){
            //            Value = endTime.ToSQLDateTime()
            //        },
            //        new MySqlParameter("excludecvrnos", MySqlDbType.VarChar, 4096)
            //        {
            //            Value =$"'{string.Join("','", excludeCVRNos)}'"
            //        },
            //        new MySqlParameter("excludemrs", MySqlDbType.VarChar, 4096)
            //        {
            //            Value =$"'{string.Join("','", excludeMallRights)}'"
            //        }
            //    };
            var cvrNoList = new List<string>();
            var mrList = new List<string>();
            if (config.IsUseCoupon && config.CouponRules != null && config.CouponRules.Count > 0)
            {
                config.CouponRules.ForEach((o) =>
                {
                    cvrNoList.Add(o.RuleNo);
                    excludeCVRNos.Add(o.RuleNo);
                });
            }
            if (config.IsMallRight && config.MallRights != null && config.MallRights.Count > 0)
            {
                config.MallRights.ForEach((o) =>
                {
                    if (o.IsUseAlias)
                    {
                        mrList.Add(o.Alias);
                        excludeMallRights.Add(o.Alias);
                    }
                    else
                    {
                        mrList.Add(o.Name);
                        excludeMallRights.Add(o.Name);
                    }
                });
            }
            var mrs = $"'{string.Join("','", mrList)}'";
            var cvrNos = $"'{string.Join("','", cvrNoList)}'";
            //mySqlParameters.Add(new MySqlParameter("cvrnos", MySqlDbType.VarChar, 4096)
            //{
            //    Value = $"'{string.Join("','", cvrNos)}'"
            //});
            //mySqlParameters.Add(new MySqlParameter("mrs", MySqlDbType.VarChar, 4096)
            //{
            //    Value = $"'{string.Join("','", mrs)}'"
            //});

            //旧sql
            //var sql = $"SELECT   COUNT(a.id) AS `count`,  SUM(a.bonus) AS `bonus`,  SUM(a.order_total_price) AS `order_total_price`,  SUM(a.payment_amount) AS `payment_amount`,  SUM(a.total_free_amount) AS `total_free_amount`,  SUM(a.total_real_free_duration_hours) AS `total_real_free_duration_hours`,  SUM(a.total_real_free_duration_hours)*16/1.09*0.09 AS `tax_amount` FROM ( SELECT  o.id AS `id`, MAX(o.duration) AS `duration`, SUM(ot.bouns) AS `bonus`, MAX(o.order_total_price) AS `order_total_price`, MAX(o.payment_amount) AS `payment_amount`, MAX(o.total_free_amount) AS `total_free_amount`, MAX(o.total_free_amount)/16*60 AS `total_free_duration`, MAX(o.total_free_amount)/16 AS `total_free_duration_hours`, IF(MAX(o.payment_amount)>0,MAX(o.total_free_amount)/16,MAX(o.duration)/60) AS `total_real_free_duration_hours` FROM /*(SELECT * FROM xytgh_report_park_order WHERE time>='{startTime}' AND time<'{endTime}') AS o */ /*xytgh_report_park_order_free AS of*/ xytgh_report_park_order AS o INNER JOIN xytgh_report_park_order AS o1 ON o.id=o1.id AND o1.park_order_status = 3 INNER JOIN ( SELECT of.order_id,cu.id AS `cuid`,cu.bouns FROM xytgh_report_park_order_free AS of INNER JOIN xytgh_report_park_order_free AS of1 ON of.id=of1.id AND of1.order_time>='{startTime}' AND of1.order_time<'{endTime}' INNER JOIN xytgh_report_park_order_free AS of2 ON of.order_id=of2.order_id AND of2.`name` IN ('{string.Join("','", mrs)}')  LEFT JOIN xytgh_report_park_order_free AS of3 ON of.order_id=of3.order_id AND of3.`name` IN ({excludemrs})  LEFT JOIN xytgh_report_park_coupon_use AS cu ON of.order_id=cu.park_order_id LEFT JOIN xytgh_report_park_coupon_use AS cu2 ON of.order_id=cu2.park_order_id AND cu2.cvrid IN ({excludecvrnos}) WHERE of3.id IS NULL AND cu2.id IS NULL UNION SELECT cu3.park_order_id,cu3.id,cu3.bouns FROM xytgh_report_park_coupon_use AS cu3 INNER JOIN xytgh_report_park_coupon_use AS cu4 ON cu3.id = cu4.id AND cu4.cvrid IN('{string.Join("','", cvrNos)}') AND cu4.time >= '{startTime}' AND cu4.time < '{endTime}' LEFT JOIN xytgh_report_park_coupon_use AS cu5 ON cu3.park_order_id = cu5.park_order_id AND cu5.cvrid IN({excludecvrnos}) LEFT JOIN xytgh_report_park_order_free AS of4 ON cu3.park_order_id=of4.order_id AND of4.`name` IN ({excludemrs}) WHERE cu5.id IS NULL AND of4.id IS NULL ) AS ot ON o.id=ot.order_id GROUP BY o.id ) AS a;";

            //if (WebConfig.IsPublished) { }
            //var sql = $"SELECT COUNT(DISTINCT ofd.order_id) AS `count`,SUM(cu.bouns) AS `bonus`,SUM(o.total_free_amount) AS `total_free_amount`,SUM(o.total_free_amount)/16 AS `total_real_free_duration_hours`,SUM(o.total_free_amount)/16/1.09*0.09 AS `tax_amount`,SUM(o.order_total_price) AS order_total_price,SUM(o.payment_amount) AS payment_amount FROM ( SELECT DISTINCT order_id AS `order_id` FROM xytgh_report_park_order_free WHERE order_time >= '{startTime}' AND order_time < '{endTime}' AND `name` IN({mrs}) UNION SELECT DISTINCT park_order_id AS `order_id` FROM xytgh_report_park_coupon_use WHERE time >= '{startTime}' AND time < '{endTime}' AND cvrid IN({cvrNos}) ) AS ofd LEFT JOIN xytgh_report_park_order_free AS of3 ON ofd.order_id = of3.order_id AND of3.order_time >= '{startTime}' AND of3.order_time < '{endTime}' AND of3.`name` IN({excludemrs}) LEFT JOIN xytgh_report_park_coupon_use AS cu2 ON ofd.order_id = cu2.park_order_id AND cu2.time >= '{startTime}' AND cu2.time < '{endTime}' AND cu2.cvrid IN({excludecvrnos}) INNER JOIN xytgh_report_park_order AS o ON o.id = ofd.order_id LEFT JOIN xytgh_report_park_coupon_use AS cu ON ofd.order_id = cu.park_order_id WHERE of3.id IS NULL AND cu2.id IS NULL";

            var sql = $"SELECT COUNT(*) AS `count`, SUM(bouns) AS `bonus`, SUM(total_free_amount) AS `total_free_amount`, SUM(total_free_amount) / 16 AS `total_real_free_duration_hours`, SUM(total_free_amount) / 16 / 1.09 * 0.09 AS `tax_amount`, SUM(order_total_price) AS order_total_price, SUM(payment_amount) AS payment_amount FROM ( SELECT ofd.order_id, o.order_total_price, o.total_free_amount, o.payment_amount, sum(cu.bouns) AS `bouns` FROM ( SELECT DISTINCT order_id AS `order_id` FROM xytgh_report_park_order_free WHERE order_time >= '{startTime}' AND order_time < '{endTime}' AND `name` IN({mrs}) UNION SELECT DISTINCT park_order_id AS `order_id` FROM xytgh_report_park_coupon_use WHERE time >= '{startTime}' AND time < '{endTime}' AND cvrid IN({cvrNos}) ) AS ofd LEFT JOIN xytgh_report_park_order_free AS of3 ON ofd.order_id = of3.order_id AND of3.order_time >= '{startTime}' AND of3.order_time < '{endTime}' AND of3.`name` IN({excludemrs}) LEFT JOIN xytgh_report_park_coupon_use AS cu2 ON ofd.order_id = cu2.park_order_id AND cu2.time >= '{startTime}' AND cu2.time < '{endTime}' AND cu2.cvrid IN({excludecvrnos}) INNER JOIN xytgh_report_park_order AS o ON o.id = ofd.order_id LEFT JOIN xytgh_report_park_coupon_use AS cu ON ofd.order_id = cu.park_order_id WHERE of3.id IS NULL AND cu2.id IS NULL group by ofd.order_id ) AS t;";

            //var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("sp_xytgh_report_park_t_ucmr2", mySqlParameters);
            var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                var dic = new Dictionary<string, decimal>();
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    dic.Add(dt.Columns[i].ColumnName, string.IsNullOrWhiteSpace(dt.Rows[0][i].ToString()) ? 0 : decimal.Parse(dt.Rows[0][i].ToString()));
                }
                resultDataItem.Add("title", config.Title);
                resultDataItem.Add("data", dic);
            }
            return resultDataItem;
        }
        private async Task<List<(long, DateTime, DateTime, Dictionary<string, HashSet<T>>)>> GetXYTGHParkingOrderIdByConfigs<T>(long mallId, DateTime startTime, DateTime endTime)
        {
            var res = new List<(long, DateTime, DateTime, Dictionary<string, HashSet<T>>)>();
            var configs = await XYTGHParkingReportBusiness.Value.GetConfigs(mallId, startTime, endTime);
            foreach (var config in configs)
            {
                List<string> excludeCVRNos = new List<string>();
                List<string> excludeMallRights = new List<string>();
                var _s = startTime;
                var _e = endTime;
                if (_s < config.StartDate)
                {
                    _s = config.StartDate;
                }
                if (_e > config.EndDate)
                {
                    _e = config.EndDate;
                }
                //查SQL时，endDate加1天
                _e = _e.AddDays(1);
                Dictionary<string, HashSet<T>> resultDataItem = new Dictionary<string, HashSet<T>>();
                foreach (var configItem in config.ConfigItems)
                {
                    resultDataItem.Add(configItem.Title, await GetXYTGHParkingOrderIdByConfig<T>(configItem, excludeCVRNos, excludeMallRights, _s, _e));
                }
                res.Add((config.ID, config.StartDate, config.EndDate, resultDataItem));
            }
            return res;
        }
        private async Task<HashSet<T>> GetXYTGHParkingOrderIdByConfig<T>(XYTGHParkingReportConfigItem config, List<string> excludeCVRNos, List<string> excludeMallRights, DateTime startTime, DateTime endTime)
        {
            bool isChangeType = typeof(T).Name != "Object";
            var resultDataItem = new HashSet<T>();
            var starttime = startTime.ToSQLDateTime();
            var endtime = endTime.ToSQLDateTime();
            var excludecvrnos = $"'{string.Join("','", excludeCVRNos)}'";
            var excludemrs = $"'{string.Join("','", excludeMallRights)}'";
            var cvrNos = new List<string>();
            var mrs = new List<string>();
            if (config.IsUseCoupon && config.CouponRules != null && config.CouponRules.Count > 0)
            {
                config.CouponRules.ForEach((o) =>
                {
                    cvrNos.Add(o.RuleNo);
                    excludeCVRNos.Add(o.RuleNo);
                });
            }
            if (config.IsMallRight && config.MallRights != null && config.MallRights.Count > 0)
            {
                config.MallRights.ForEach((o) =>
                {
                    if (o.IsUseAlias)
                    {
                        mrs.Add(o.Alias);
                        excludeMallRights.Add(o.Alias);
                    }
                    else
                    {
                        mrs.Add(o.Name);
                        excludeMallRights.Add(o.Name);
                    }
                });
            }
            //var dt = await CustomMySqlClent.Value.ExecuteStoredProcedureAsync("sp_xytgh_report_park_ucmr", mySqlParameters);
            //var sql = $"SELECT of.order_id,cu.id AS `cuid`,cu.bouns FROM xytgh_report_park_order_free AS of INNER JOIN xytgh_report_park_order_free AS of1 ON of.id=of1.id AND of1.order_time>='{startTime}' AND of1.order_time<'{endTime}' INNER JOIN xytgh_report_park_order_free AS of2 ON of.order_id=of2.order_id AND of2.`name` IN ('{string.Join("','", mrs)}') INNER JOIN xytgh_report_park_order AS o ON o.id=of.order_id AND o.park_order_status=3 LEFT JOIN xytgh_report_park_order_free AS of3 ON of.order_id=of3.order_id AND of3.`name` IN ({excludemrs})  LEFT JOIN xytgh_report_park_coupon_use AS cu ON of.order_id=cu.park_order_id LEFT JOIN xytgh_report_park_coupon_use AS cu2 ON of.order_id=cu2.park_order_id AND cu2.cvrid IN ({excludecvrnos}) WHERE of3.id IS NULL AND cu2.id IS NULL UNION SELECT cu3.park_order_id,cu3.id,cu3.bouns FROM xytgh_report_park_coupon_use AS cu3 INNER JOIN xytgh_report_park_coupon_use AS cu4 ON cu3.id = cu4.id AND cu4.cvrid IN('{string.Join("','", cvrNos)}') AND cu4.time >= '{startTime}' AND cu4.time < '{endTime}' INNER JOIN xytgh_report_park_order AS o ON o.id = cu3.park_order_id AND o.park_order_status=3 LEFT JOIN xytgh_report_park_coupon_use AS cu5 ON cu3.park_order_id = cu5.park_order_id AND cu5.cvrid IN({excludecvrnos}) LEFT JOIN xytgh_report_park_order_free AS of4 ON cu3.park_order_id=of4.order_id AND of4.`name` IN ({excludemrs}) WHERE cu5.id IS NULL AND of4.id IS NULL";
            var sql = $"SELECT DISTINCT ofd.order_id AS `order_id`FROM ( SELECT order_id AS order_id FROM xytgh_report_park_order_free WHERE order_time >= '{startTime}' AND order_time < '{endTime}' AND `name` IN('{string.Join("','", mrs)}') UNION SELECT park_order_id AS order_id FROM xytgh_report_park_coupon_use WHERE time >= '{startTime}' AND time < '{endTime}' AND cvrid IN('{string.Join("','", cvrNos)}') ) AS ofd LEFT JOIN xytgh_report_park_order_free AS of3 ON ofd.order_id = of3.order_id AND of3.order_time >= '{startTime}' AND of3.order_time < '{endTime}' AND of3.`name` IN({excludemrs}) LEFT JOIN xytgh_report_park_coupon_use AS cu2 ON ofd.order_id = cu2.park_order_id AND cu2.time >= '{startTime}' AND cu2.time < '{endTime}' AND cu2.cvrid IN({excludecvrnos}) INNER JOIN xytgh_report_park_order AS o ON o.id = ofd.order_id LEFT JOIN xytgh_report_park_coupon_use AS cu ON ofd.order_id = cu.park_order_id WHERE of3.id IS NULL AND cu2.id IS NULL";
            var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (isChangeType)
                    {
                        resultDataItem.Add((T)Convert.ChangeType(dt.Rows[i][0], typeof(T)));
                    }
                    else
                    {
                        resultDataItem.Add((T)dt.Rows[i][0]);
                    }
                }
            }
            return resultDataItem;
        }
        #endregion

        #region 停车会员总消费
        /// <summary>
        /// 停车会员总消费
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingConsumeTotal(long? mallId)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            return View();
        }
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> GetXYTGHParkingConsumeTotal(long mallId, DateTime startTime, DateTime endTime)
        {
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }

            //SQL查询条件为小于endTime，需加一天来包含endTime
            endTime = endTime.Date.AddDays(1);
            var starttime = startTime.ToSQLDateTime();
            var endtime = endTime.ToSQLDateTime();
            var resultDataItem = new Dictionary<string, decimal>();
            var sql = $"SELECT  c.card_type, SUM(c.payment_amount), COUNT(c.payment_amount) FROM (SELECT  mobile, payment_amount,DATE_FORMAT(trade_time,'%Y-%m') AS trade_time,card_type FROM xytgh_report_park_consume WHERE trade_time >= '{starttime}' AND trade_time < '{endtime}' AND payment_amount IS NOT NULL) AS c INNER JOIN (SELECT  o.mobile, t.card_type,o.`date` FROM (SELECT  mobile, card_type FROM xytgh_report_park_taguser WHERE status = 1 AND is_delete = 0) AS t RIGHT JOIN (SELECT  mobile,DATE_FORMAT(time,'%Y-%m') AS `date` FROM xytgh_report_park_order WHERE mobile IS NOT NULL AND time >= '{starttime}' AND time < '{endtime}' AND park_order_status = 3 GROUP BY mobile,DATE_FORMAT(time,'%Y-%m')) AS o ON o.mobile = t.mobile WHERE t.mobile IS NULL) AS u ON c.mobile = u.mobile AND c.`trade_time` = u.`date` GROUP BY c.card_type; ";
            var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    resultDataItem.Add(dt.Rows[i][0].ToString(), decimal.Parse(dt.Rows[i][1].ToString()));
                }
            }
            sql = $"SELECT  u.card_type, SUM(c.payment_amount), COUNT(c.payment_amount) FROM (SELECT  mobile, payment_amount,DATE_FORMAT(trade_time,'%Y-%m') AS trade_time,card_type FROM xytgh_report_park_consume WHERE trade_time >= '{starttime}' AND trade_time < '{endtime}' AND payment_amount IS NOT NULL) AS c INNER JOIN (SELECT  o.mobile, t.card_type,o.`date` FROM (SELECT  mobile, card_type FROM xytgh_report_park_taguser WHERE status = 1 AND is_delete = 0) AS t INNER JOIN (SELECT  mobile,DATE_FORMAT(time,'%Y-%m') AS `date` FROM xytgh_report_park_order WHERE mobile IS NOT NULL AND time >= '{starttime}' AND time < '{endtime}' AND park_order_status = 3 GROUP BY mobile,DATE_FORMAT(time,'%Y-%m')) AS o ON o.mobile = t.mobile ) AS u ON c.mobile = u.mobile AND c.`trade_time` = u.`date` GROUP BY u.card_type; ";
            dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    resultDataItem.Add(dt.Rows[i][0].ToString() + "（菁英会）", decimal.Parse(dt.Rows[i][1].ToString()));
                }
            }
            var response = new Models.ResponseModel<List<KeyValuePair<string, decimal>>>() { Data = resultDataItem.ToList() };
            return Json(response);
        }
        #endregion

        #region 停车日会员总消费
        /// <summary>
        /// 停车日会员总消费
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingDayConsumeTotal(long? mallId)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            return View();
        }
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> GetXYTGHParkingDayConsumeTotal(long mallId, DateTime startTime, DateTime endTime)
        {
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }

            //SQL查询条件为小于endTime，需加一天来包含endTime
            endTime = endTime.Date.AddDays(1);
            var starttime = startTime.ToSQLDateTime();
            var endtime = endTime.ToSQLDateTime();
            var resultDataItem = new Dictionary<string, decimal>();

            var sql = $"SELECT c.card_type, SUM(c.payment_amount), COUNT(c.payment_amount) FROM (SELECT mobile, DATE(time) AS `date` FROM custom_db.xytgh_report_park_order WHERE total_free_amount > 0 AND time >= '{starttime}' AND time < '{endtime}' AND park_order_status = 3 AND mobile NOT IN(SELECT mobile FROM xytgh_report_park_taguser WHERE status = 1 AND is_delete = 0) GROUP BY mobile, DATE(time)) AS o RIGHT JOIN (SELECT mobile, card_type, payment_amount, DATE(trade_time) as trade_time FROM custom_db.xytgh_report_park_consume WHERE trade_time >= '{starttime}' AND trade_time<'{endtime}' ) AS c ON o.mobile = c.mobile AND o.`date` = c.trade_time WHERE o.mobile IS NOT NULL GROUP BY c.card_type; ";
            var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    resultDataItem.Add(dt.Rows[i][0].ToString(), decimal.Parse(dt.Rows[i][1].ToString()));
                }
            }
            sql = $"SELECT o.card_type, SUM(c.payment_amount), COUNT(c.payment_amount) FROM (SELECT o1.mobile AS `mobile`, DATE(o1.time) AS `date`, u.card_type AS `card_type` FROM (SELECT mobile, card_type FROM xytgh_report_park_taguser WHERE status = 1 AND is_delete = 0) AS u INNER JOIN custom_db.xytgh_report_park_order AS o1 ON o1.total_free_amount > 0 AND o1.time >= '{starttime}' AND o1.time < '{endtime}' AND o1.park_order_status = 3 AND o1.mobile = u.mobile GROUP BY mobile, DATE(time)) AS o RIGHT JOIN (SELECT mobile, card_type, payment_amount, DATE(trade_time) AS trade_time FROM custom_db.xytgh_report_park_consume WHERE trade_time >= '{starttime}' AND trade_time<'{endtime}') AS c ON o.mobile = c.mobile AND o.`date` = c.trade_time WHERE o.mobile IS NOT NULL GROUP BY o.card_type; ";
            dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    resultDataItem.Add(dt.Rows[i][0].ToString() + "（菁英会）", decimal.Parse(dt.Rows[i][1].ToString()));
                }
            }
            var response = new Models.ResponseModel<List<KeyValuePair<string, decimal>>>() { Data = resultDataItem.ToList() };
            return Json(response);
        }
        #endregion

        #region 满享会员平均消费
        /// <summary>
        /// 满享会员平均消费
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingConsumeMallRightAndUseCouponTotal(long? mallId)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            return View();
        }
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> GetXYTGHParkingConsumeMallRightAndUseCouponTotal(long mallId, DateTime startTime, DateTime endTime)
        {
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }

            long configId = 0;
            var exConfig = await Business.MallExtentionConfigBusiness.GetMallExtentionConfig(mallId, "ParkingReport_ParkingConsumeMallRightAndUseCouponTotal");
            if (exConfig != null && !string.IsNullOrWhiteSpace(exConfig.ConfigValue))
            {
                long.TryParse(exConfig.ConfigValue, out configId);
            }
            var configs = await XYTGHParkingReportBusiness.Value.GetConfigs(mallId, startTime, endTime);

            if (configs.Count == 0)
            {
                return Json(Models.ResponseModel.FailResponse("此时段无活动档期配置"));
            }
            if (configs.Count > 1)
            {
                return JsonByJSONNET(new Models.ResponseModel<IEnumerable<object>>() { Code = 0, Data = configs.Select(o => new { o.StartDate, o.EndDate }), Message = "活动期重叠" }, new Newtonsoft.Json.JsonSerializerSettings() { DateFormatString = "yyyy-MM-dd" });
            }
            var config = configs.First();
            var configItem = config.ConfigItems.FirstOrDefault(o => o.Title == "消费满享停车券");
            if (configItem == null)
            {
                return Json(Models.ResponseModel.FailResponse("数据错误"));
            }
            //根据配置的档期和传入的时间来重组查询时间参数
            if (config.StartDate > startTime)
            {
                startTime = config.StartDate;
            }
            if (config.EndDate < endTime)
            {
                endTime = config.EndDate;
            }
            //SQL查询条件为小于endTime，需加一天来包含endTime
            endTime = endTime.Date.AddDays(1);

            var starttime = startTime.ToSQLDateTime();
            var endtime = endTime.ToSQLDateTime();
            var excludeConfigs = config.ConfigItems.Where(o => o.Rank > configItem.Rank);
            var excludeCVRNos = new List<string>();
            var excludeMrs = new List<string>();
            if (excludeConfigs != null)
            {
                foreach (var item in excludeConfigs)
                {
                    if (item.IsUseCoupon)
                    {
                        foreach (var cu in item.CouponRules)
                        {
                            excludeCVRNos.Add(cu.RuleNo);
                        }
                    }
                    if (item.IsMallRight)
                    {
                        foreach (var mr in item.MallRights)
                        {
                            if (mr.IsUseAlias)
                            {
                                excludeMrs.Add(mr.Alias);
                            }
                            else
                            {
                                excludeMrs.Add(mr.Name);
                            }
                        }
                    }
                }
            }
            var excludemrs = excludeMrs.Count > 0 ? $"'{string.Join("','", excludeMrs)}'" : "''";
            var excludecvrnos = excludeCVRNos.Count > 0 ? $"'{string.Join("','", excludeCVRNos)}'" : "''";
            var mrs = configItem.IsMallRight && configItem.MallRights != null ? $"'{string.Join("','", configItem.MallRights.Select(o => o.Name))}'" : "''";
            var cvrnos = configItem.IsUseCoupon && configItem.CouponRules != null ? $"'{string.Join("','", configItem.CouponRules.Select(o => o.RuleNo))}'" : "''";
            var resultDataList = new Dictionary<string, decimal>();

            //var sql = $"SELECT c.card_type, SUM(c.payment_amount) AS amount_total, count(*) AS count, sum(c.payment_amount)/ count(*) AS amount_avg FROM( SELECT u.mobile, t.card_type FROM( SELECT cu.mobile AS `mobile` FROM( SELECT order_id FROM xytgh_report_park_order_free AS of WHERE of.name IN({mrs}) AND order_time >= '{starttime}' AND order_time < '{endtime}' ) AS of INNER JOIN( SELECT mobile, park_order_id FROM xytgh_report_park_coupon_use WHERE cvrid in ({cvrnos}) ) AS cu ON cu.park_order_id = of.order_id GROUP BY cu.mobile ) AS u LEFT JOIN xytgh_report_park_taguser AS t ON u.mobile = t.mobile AND t.status=1 AND t.is_delete=0 WHERE t.id IS NULL ) AS tu INNER JOIN xytgh_report_park_consume AS c ON tu.mobile = c.mobile AND c.trade_time >= '{starttime}' AND c.trade_time < '{endtime}' GROUP BY c.card_type; ";

            var sql = $"SELECT c.card_type, SUM(c.payment_amount) AS amount_total, count(*) AS count, sum(c.payment_amount) / count(*) AS amount_avg FROM( SELECT po.mobile FROM xytgh_report_park_order as po INNER JOIN xytgh_report_park_order as po1 ON po.id=po1.id AND po1.park_order_status = 3 INNER JOIN ( SELECT of.order_id AS `order_id` FROM xytgh_report_park_order_free AS of INNER JOIN xytgh_report_park_order_free AS of1 ON of.id = of1.id AND of1.order_time >= '{starttime}' AND of1.order_time < '{endtime}' INNER JOIN xytgh_report_park_order_free AS of2 ON of.order_id = of2.order_id AND of2.`name` IN ({mrs}) LEFT JOIN xytgh_report_park_order_free AS of3 ON of.order_id = of3.order_id AND of3.`name` IN ({excludemrs}) LEFT JOIN xytgh_report_park_coupon_use AS cu ON of.order_id = cu.park_order_id LEFT JOIN xytgh_report_park_coupon_use AS cu2 ON of.order_id = cu2.park_order_id AND cu2.cvrid IN ({excludecvrnos}) WHERE of3.id IS NULL AND cu2.id IS NULL UNION SELECT cu3.park_order_id AS `order_id` FROM xytgh_report_park_coupon_use AS cu3 INNER JOIN xytgh_report_park_coupon_use AS cu4 ON cu3.id = cu4.id AND cu4.cvrid IN({cvrnos}) AND cu4.time >= '{starttime}' AND cu4.time < '{endtime}' LEFT JOIN xytgh_report_park_coupon_use AS cu5 ON cu3.park_order_id = cu5.park_order_id AND cu5.cvrid IN({excludecvrnos}) LEFT JOIN xytgh_report_park_order_free AS of4 ON cu3.park_order_id = of4.order_id AND of4.`name` IN ({excludemrs}) WHERE cu5.id IS NULL AND of4.id IS NULL ) AS poid ON po.id = poid.order_id LEFT JOIN xytgh_report_park_taguser AS t ON t.mobile = po.mobile AND t.status = 1 AND t.is_delete = 0 WHERE po.mobile IS NOT NULL AND t.id IS NULL GROUP BY po.mobile ) AS tu INNER JOIN xytgh_report_park_consume AS c ON tu.mobile = c.mobile AND c.trade_time >= '{starttime}' AND c.trade_time < '{endtime}' GROUP BY c.card_type;";

            var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    resultDataList.Add(dt.Rows[i][0].ToString(), decimal.Parse(dt.Rows[i][3].ToString()));
                }
            }


            #region 菁英会
            sql = $"SELECT c.card_type, SUM(c.payment_amount) AS amount_total, count(*) AS count, sum(c.payment_amount) / count(*) AS amount_avg FROM( SELECT po.mobile FROM xytgh_report_park_order as po INNER JOIN ( SELECT of.order_id AS `order_id` FROM xytgh_report_park_order_free AS of INNER JOIN xytgh_report_park_order_free AS of1 ON of.id = of1.id AND of1.order_time >= '{starttime}' AND of1.order_time < '{endtime}' INNER JOIN xytgh_report_park_order_free AS of2 ON of.order_id = of2.order_id AND of2.`name` IN ({mrs}) LEFT JOIN xytgh_report_park_order_free AS of3 ON of.order_id = of3.order_id AND of3.`name` IN ({excludemrs}) LEFT JOIN xytgh_report_park_coupon_use AS cu ON of.order_id = cu.park_order_id LEFT JOIN xytgh_report_park_coupon_use AS cu2 ON of.order_id = cu2.park_order_id AND cu2.cvrid IN ({excludecvrnos}) WHERE of3.id IS NULL AND cu2.id IS NULL UNION SELECT cu3.park_order_id AS `order_id` FROM xytgh_report_park_coupon_use AS cu3 INNER JOIN xytgh_report_park_coupon_use AS cu4 ON cu3.id = cu4.id AND cu4.cvrid IN({cvrnos}) AND cu4.time >= '{starttime}' AND cu4.time < '{endtime}' LEFT JOIN xytgh_report_park_coupon_use AS cu5 ON cu3.park_order_id = cu5.park_order_id AND cu5.cvrid IN({excludecvrnos}) LEFT JOIN xytgh_report_park_order_free AS of4 ON cu3.park_order_id = of4.order_id AND of4.`name` IN ({excludemrs}) WHERE cu5.id IS NULL AND of4.id IS NULL ) AS poid ON po.id = poid.order_id INNER JOIN xytgh_report_park_taguser AS t ON t.mobile = po.mobile AND t.status = 1 AND t.is_delete = 0 WHERE po.mobile IS NOT NULL GROUP BY po.mobile ) AS tu INNER JOIN xytgh_report_park_consume AS c ON tu.mobile = c.mobile AND c.trade_time >= '{starttime}' AND c.trade_time < '{endtime}' GROUP BY c.card_type;";
            dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    resultDataList.Add(dt.Rows[i][0].ToString() + "（菁英会）", decimal.Parse(dt.Rows[i][3].ToString()));
                }
            }
            #endregion
            var response = new Models.ResponseModel<List<KeyValuePair<string, decimal>>>() { Data = resultDataList.ToList() };
            return Json(response);
        }
        #endregion

        #region 订单列表
        /// <summary>
        /// 兴业太古汇车场报表-订单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingOrderList(long? mallId)
        {
            if (!mallId.HasValue)
            {
                Util.CommonBLL.GotoError(2);
            }
            if (!CheckMallPermission(mallId))
            {
                Util.CommonBLL.GotoError(1);
            }
            ViewBag.DownloadBusinessType = Enum.DownloadBusinessType.XYTGHParkingReport;
            return View();
        }

        /// <summary>
        /// 兴业太古汇车场报表-订单导出
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingOrderListExport(long mallId, DateTime startTime, DateTime endTime)
        {
            if (!CheckMallPermission(mallId))
            {
                return PermissionErrorResponse;
            }
            DateTime endSQLTime = endTime.AddDays(1);
            string countSql = $"SELECT COUNT(*) FROM xytgh_report_park_order WHERE time>='{startTime.ToSQLDateTime()}' AND time<'{endSQLTime.ToSQLDateTime()}';";
            var countDT = await CustomMySqlClent.Value.ExecuteQueryAsync(countSql);
            int count = int.Parse(countDT.Rows[0][0].ToString());
            if (count == 0)
            {
                return JsonResult(new Models.ResponseModel() { Code = 0, Message = "无记录" });
            }
            var downloadRecord = await DownloadCenterBusiness.Value.BeginNewExportTask(mallId, Enum.DownloadBusinessType.XYTGHParkingReport);
            var _t = Task.Run(async () =>
              {
                  try
                  {
                      var configs = await XYTGHParkingReportBusiness.Value.GetConfigs(mallId, startTime, endTime);
                      var mallRightAliasDic = new Dictionary<long, Dictionary<string, string>>();
                      //构建权益别名映射字典
                      foreach (var config in configs)
                      {
                          var thisMallRightAliasDic = new Dictionary<string, string>();
                          mallRightAliasDic.Add(config.ID, thisMallRightAliasDic);
                          foreach (var configItem in config.ConfigItems)
                          {
                              if (configItem.IsMallRight && configItem.MallRights != null)
                              {
                                  foreach (var mallRight in configItem.MallRights)
                                  {
                                      if (mallRight.IsUseAlias && !thisMallRightAliasDic.ContainsKey(mallRight.Name))
                                      {
                                          thisMallRightAliasDic.Add(mallRight.Alias, mallRight.Name);
                                      }
                                  }
                              }
                          }
                      }
                      var fileName = $"兴业太古汇车场订单_{startTime.ToString("yyyy_MM_dd")}_{endTime.ToString("yyyy_MM_dd")}";
                      var tempPath = Server.MapPath($"/TEMP/Export/Report/XYTGHParkingReport/{fileName}");
                      if (!System.IO.Directory.Exists(tempPath))
                      {
                          System.IO.Directory.CreateDirectory(tempPath);
                      }
                      var resDT = new System.Data.DataTable("Result");
                      var ofNameHashSet = new HashSet<string>();
                      ofNameHashSet.Add("商场补贴");
                      ofNameHashSet.Add("会员权益");
                      ofNameHashSet.Add("商场停车券");
                      ofNameHashSet.Add("付费会员权益");
                      ofNameHashSet.Add("小桔充电权益");
                      ofNameHashSet.Add("会员专享消费满享");
                      ofNameHashSet.Add("会员专享权益积分兑换");

                      resDT.Columns.Add("车场名称");
                      resDT.Columns.Add("车辆流水号");
                      resDT.Columns.Add("线上车场订单号");
                      resDT.Columns.Add("线下车场订单号");
                      resDT.Columns.Add("磁卡/小票");
                      resDT.Columns.Add("车牌号");
                      resDT.Columns.Add("停车时长（分钟）");
                      resDT.Columns.Add("会员卡号");
                      resDT.Columns.Add("手机号");
                      foreach (var item in ofNameHashSet)
                      {
                          resDT.Columns.Add($"{item}扣时长（分钟）");
                          resDT.Columns.Add($"{item}抵扣金额（元）");
                      }
                      //resDT.Columns.Add("商场补贴扣时长（分钟）");
                      //resDT.Columns.Add("商场补贴抵扣金额（元）");
                      //resDT.Columns.Add("会员权益扣时长（分钟）");
                      //resDT.Columns.Add("会员权益抵扣金额（元）");
                      //resDT.Columns.Add("商场停车券扣时长（分钟）");
                      //resDT.Columns.Add("商场停车券抵扣金额（元）");
                      //resDT.Columns.Add("商场积分");
                      //resDT.Columns.Add("商场积分扣时长（分钟）");
                      //resDT.Columns.Add("商场积分抵扣金额（元）");
                      //resDT.Columns.Add("付费会员权益扣时长（分钟）");
                      //resDT.Columns.Add("付费会员权益抵扣金额（元）");
                      //resDT.Columns.Add("小桔充电权益扣时长（分钟）");
                      //resDT.Columns.Add("小桔充电权益抵扣金额（元）");
                      //resDT.Columns.Add("会员专享消费满享扣时长（分钟）");
                      //resDT.Columns.Add("会员专享消费满享抵扣金额（元）");
                      //resDT.Columns.Add("会员专享权益积分兑换扣时长（分钟）");
                      //resDT.Columns.Add("会员专享权益积分兑换抵扣金额（元）");
                      resDT.Columns.Add("应付金额（元）");
                      resDT.Columns.Add("总优惠金额（元）");
                      resDT.Columns.Add("实缴金额（元）");
                      resDT.Columns.Add("缴费方式");
                      resDT.Columns.Add("支付方式");
                      resDT.Columns.Add("订单状态");
                      resDT.Columns.Add("所属渠道");
                      resDT.Columns.Add("创建时间");

                      int pageSize = 10000;
                      int pageIndex = 0;
                      //获取各档次订单ID
                      var orderTypeDicList = await GetXYTGHParkingOrderIdByConfigs<long>(mallId, startTime, endTime);

                      ////SQL查询条件为小于endTime，需加一天来包含endTime
                      //endTime = endTime.Date.AddDays(1);

                      for (int take = 0; take < count; pageIndex++, take = pageIndex * pageSize)
                      {
                          //string sql = $"SELECT o.order_id, o.card_no, o.mobile, o.plate_no, o.duration, o.total_free_amount, o.order_total_price, o.payment_amount, o.time AS `time`, of.name AS `of_name`, of.amount AS `of_amount`, of.time AS `of_duration`, cu.cvrid AS `cu_cvrid` FROM (SELECT * FROM xytgh_report_park_order WHERE time >= '{startTime.ToSQLDateTime()}' AND time < '{endTime.ToSQLDateTime()}') AS o LEFT JOIN xytgh_report_park_order_free AS of ON o.id = of.order_id LEFT JOIN xytgh_report_park_coupon_use AS cu ON cu.park_order_id = o.id ORDER BY o.id";
                          string sql = $"SELECT o.id,o.park_name,o.serial_number,o.order_id, o.card_no, o.mobile, o.plate_no,o.fee_id,o.barcode,o.pay_channel,o.pay_type, o.park_order_status, o.duration, o.total_free_amount, o.order_total_price, o.payment_amount, o.time AS `time`, of.name AS `of_name`, of.amount AS `of_amount`, of.time AS `of_duration`, cu.cvrid AS `cu_cvrid` FROM xytgh_report_park_order AS o INNER JOIN (SELECT id FROM xytgh_report_park_order WHERE time >= '{startTime.ToSQLDateTime()}' AND time < '{endSQLTime.ToSQLDateTime()}' ORDER BY id LIMIT {pageIndex * pageSize}, {pageSize}) AS o1 USING(id) LEFT JOIN xytgh_report_park_order_free AS of ON o.id = of.order_id LEFT JOIN xytgh_report_park_coupon_use AS cu ON cu.park_order_id = o.id ORDER BY o.id";
                          var dt = await CustomMySqlClent.Value.ExecuteQueryAsync(sql);
                          var resDTRow = resDT.NewRow();
                          ulong prevId = 0;
                          for (int i = 0; i < dt.Rows.Count; i++)
                          {
                              var row = dt.Rows[i];
                              ulong oid = row["id"].ToUInt64();
                              var orderTime = (DateTime?)row["time"];
                              if (prevId != oid)
                              {
                                  prevId = oid;
                                  resDTRow = resDT.NewRow();
                                  resDT.Rows.Add(resDTRow);
                                  resDTRow["车场名称"] = row["park_name"];
                                  resDTRow["线上车场订单号"] = row["order_id"];
                                  resDTRow["车辆流水号"] = row["serial_number"];
                                  resDTRow["线下车场订单号"] = row["fee_id"];
                                  resDTRow["车牌号"] = row["plate_no"];
                                  resDTRow["停车时长（分钟）"] = row["duration"];
                                  resDTRow["会员卡号"] = row["card_no"];
                                  resDTRow["手机号"] = row["mobile"];
                                  resDTRow["磁卡/小票"] = row["barcode"];
                                  foreach (var item in ofNameHashSet)
                                  {
                                      resDTRow[$"{item}扣时长（分钟）"] = 0;
                                      resDTRow[$"{item}抵扣金额（元）"] = 0;
                                  }

                                  //resDTRow["商场补贴扣时长（分钟）"] = row[""];
                                  //resDTRow["商场补贴抵扣金额（元）"] = row[""];
                                  //resDTRow["会员权益扣时长（分钟）"] = row[""];
                                  //resDTRow["会员权益抵扣金额（元）"] = row[""];
                                  //resDTRow["商场停车券扣时长（分钟）"] = row[""];
                                  //resDTRow["商场停车券抵扣金额（元）"] = row[""];
                                  //resDTRow["商场积分"] = row[""];
                                  //resDTRow["商场积分扣时长（分钟）"] = row[""];
                                  //resDTRow["商场积分抵扣金额（元）"] = row[""];
                                  //resDTRow["付费会员权益扣时长（分钟）"] = row[""];
                                  //resDTRow["付费会员权益抵扣金额（元）"] = row[""];
                                  //resDTRow["小桔充电权益扣时长（分钟）"] = row[""];
                                  //resDTRow["小桔充电权益抵扣金额（元）"] = row[""];
                                  //resDTRow["会员专享消费满享扣时长（分钟）"] = row[""];
                                  //resDTRow["会员专享消费满享抵扣金额（元）"] = row[""];
                                  //resDTRow["会员专享权益积分兑换扣时长（分钟）"] = row[""];
                                  //resDTRow["会员专享权益积分兑换抵扣金额（元）"] = row[""];
                                  resDTRow["应付金额（元）"] = row["order_total_price"].ToNumberStringFixed();
                                  resDTRow["总优惠金额（元）"] = row["total_free_amount"].ToNumberStringFixed();
                                  resDTRow["实缴金额（元）"] = row["payment_amount"].ToNumberStringFixed();

                                  resDTRow["创建时间"] = row["time"];
                                  resDTRow["缴费方式"] = GetParkingOrderPayChannel((int)Convert.ChangeType(row["pay_channel"], typeof(int)));
                                  resDTRow["支付方式"] = GetParkingOrderPayType((Mall.Enum.PayType)System.Enum.Parse(typeof(Mall.Enum.PayType), row["pay_type"] + ""));

                                  switch ((int)Convert.ChangeType(row["park_order_status"], typeof(int)))
                                  {
                                      case 1:
                                          resDTRow["订单状态"] = "待支付";
                                          break;
                                      case 2:
                                          resDTRow["订单状态"] = "已支付";
                                          break;
                                      case 3:
                                          resDTRow["订单状态"] = "交易成功";
                                          break;
                                      case 4:
                                          resDTRow["订单状态"] = "交易失败";
                                          break;
                                      default:
                                          resDTRow["订单状态"] = "未知";
                                          break;
                                  }
                              }
                              //处理渠道数据
                              string type = "";
                              //获取对应的配置ID
                              long configId = 0;
                              if (orderTime.HasValue)
                              {
                                  foreach (var orderTypeDic in orderTypeDicList)
                                  {
                                      if (orderTypeDic.Item2 <= orderTime.Value.Date && orderTypeDic.Item3 >= orderTime.Value.Date)
                                      {
                                          configId = orderTypeDic.Item1;
                                          foreach (var orderType in orderTypeDic.Item4)
                                          {
                                              if (orderType.Value.Contains((long)Convert.ChangeType(row["id"], typeof(long))))
                                              {
                                                  type += orderType.Key;
                                              }
                                          }
                                          continue;
                                      }
                                  }
                              }
                              resDTRow["所属渠道"] = type;
                              //resDTRow["所属渠道"] = row[""];


                              //为resDTRow附加优惠信息
                              string ofName = row["of_name"].ToString();

                              if (mallRightAliasDic.ContainsKey(configId))
                              {
                                  if (!string.IsNullOrWhiteSpace(ofName))
                                  {
                                      var thisMallRightAliasDic = mallRightAliasDic[configId];
                                      if (thisMallRightAliasDic.ContainsKey(ofName))
                                      {
                                          ofName = thisMallRightAliasDic[ofName];
                                      }
                                      if (ofNameHashSet.Contains(ofName))
                                      {
                                          resDTRow[$"{ofName}扣时长（分钟）"] = row["of_duration"];
                                          resDTRow[$"{ofName}抵扣金额（元）"] = row["of_amount"].ToNumberStringFixed();
                                      }
                                  }
                              }

                          }
                      }

                      //var _fileName = $"{fileName}_{pageIndex + 1}.xlsx";
                      var _fileName = $"{fileName}.csv";
                      var fullFileName = $"{tempPath}/{_fileName}";
                      //var fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Create);
                      //fs.Close();
                      //new Util.ExportUtil().Export(resDT, fs);
                      Mc.Web.Util.CsvHelper.ExportCsv(resDT, fullFileName);
                      resDT.Clear();
                      GC.Collect(2);

                      //zip
                      var zipFileName = $"{tempPath}.zip";
                      Web.Util.Zip.ZipFile(tempPath, "", out string err);
                      System.IO.Directory.Delete(tempPath, true);
                      DateTime fileCreateTime = DateTime.Now;
                      var ossRes = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(Util.CommonBLL.UploadBasePath, XYTGHParkingReportOSSKey, zipFileName);
                      //ossRes.Item2
                      await DownloadCenterBusiness.Value.EndNewExportTask(downloadRecord.ID, fileName + ".zip", ossRes.Item2, fileCreateTime);
                      System.IO.File.Delete(zipFileName);
                  }
                  catch (Exception ex)
                  {
                      await DownloadCenterBusiness.Value.EndExceptionExportTask(downloadRecord.ID, ex);
                      await Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest
                      {
                          Exception = ex.StackTrace,
                          Type = (int)BusinessLogType.XYTGHParkingReport,
                          TypeName = BusinessLogType.XYTGHParkingReport.GetDesc()
                      });
                  }
              });

            return JsonResult(new Models.ResponseModel<DownLoadRecord>() { Code = 1, Data = downloadRecord });
        }

        [HttpGet]
        [CheckPermission(PermissionList.XYTGHParkingReport)]
        public async Task<ActionResult> XYTGHParkingOrderListExportDownload(long mallId, long id)
        {
            var downloadRecord = await DownloadCenterBusiness.Value.GetRecord(mallId, id);
            if (downloadRecord != null && downloadRecord.CreatorID == Identity.CMSUser.ID)
            {
                //处理下载
                byte[] bytes = Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(downloadRecord.FilePath);
                return File(bytes, "application/octet-stream", downloadRecord.FileName);
                //Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(Response, downloadRecord.FilePath);
                //Response.Headers["Content-Disposition"] = "attachment;filename=" + downloadRecord.FileName;
                ////Response.AddHeader("Content-Disposition", "attachment;filename=" + downloadRecord.FileName);
                //return null;
            }
            return JsonResult(new Models.ResponseModel { Code = -1, Message = "下载失败" }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        //private byte CardTypeSortFunc(string cardType)
        //{
        //    switch (cardType)
        //    {
        //        case "十全（未激活）":
        //            return 0;
        //        case "十全":
        //            return 1;
        //        case "百诺":
        //            return 2;
        //        case "千寻":
        //            return 3;
        //        case "千寻尊享":
        //            return 4;
        //        default:
        //            return 0;
        //    }
        //}

        #endregion

        #region 

        /// <summary>
        /// 车场订单缴费方式
        /// </summary>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        protected string GetParkingOrderPayChannel(int payChannel)
        {
            string PayChannel = "";
            switch (payChannel)
            {
                case 0:
                    PayChannel = "线上缴费";
                    break;
                case 1:
                    PayChannel = "线下缴费";
                    break;
                case 2:
                    PayChannel = "无感停车";
                    break;
                case 3:
                    PayChannel = "无";
                    break;
                case 4:
                    PayChannel = "免停车费";
                    break;
            }
            return PayChannel;
        }
        /// <summary>
        /// 车场订单支付方式
        /// </summary>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        protected string GetParkingOrderPayType(Mc.Mall.Enum.PayType payType)
        {
            string PayType = "默认";
            switch (payType)
            {
                case Mc.Mall.Enum.PayType.AliPay:
                case Mc.Mall.Enum.PayType.AliPayWap:
                case Mc.Mall.Enum.PayType.AliAppPay:
                case Mc.Mall.Enum.PayType.AliWapPay:
                case Mc.Mall.Enum.PayType.AliJsPay:
                    PayType = "支付宝";
                    break;
                case Mc.Mall.Enum.PayType.AliNoSec:
                    PayType = "支付宝免密";
                    break;
                case Mc.Mall.Enum.PayType.MpPay:
                case Mc.Mall.Enum.PayType.WeixinPay:
                case Mc.Mall.Enum.PayType.WxMin:
                    PayType = "微信";
                    break;
                case Mc.Mall.Enum.PayType.WxNoSec:
                    PayType = "微信免密";
                    break;
                case Mc.Mall.Enum.PayType.EBank:
                case Mc.Mall.Enum.PayType.UnionPay:
                case Mc.Mall.Enum.PayType.UnionPayControl:
                case Mc.Mall.Enum.PayType.UnionPayAllWay:
                    PayType = "银联全渠道";
                    break;
                case Mc.Mall.Enum.PayType.Cash:
                    PayType = "现金";
                    break;
                case Mc.Mall.Enum.PayType.PaPay:
                    PayType = "平安付";
                    break;
                case Mc.Mall.Enum.PayType.WftWx:
                    PayType = "威富通";
                    break;
                case Mc.Mall.Enum.PayType.UmsWxPay:
                case Mc.Mall.Enum.PayType.UmsMinPay:
                case Mc.Mall.Enum.PayType.QmfMinPay:
                    PayType = "银联商务";
                    break;
                case Mc.Mall.Enum.PayType.TenPay:
                    PayType = "财付通";
                    break;
                case Mc.Mall.Enum.PayType.BaiDuWapPay:
                    PayType = "百度Wap支付";
                    break;
                case Mc.Mall.Enum.PayType.Mobile:
                case Mc.Mall.Enum.PayType.CinemaCard:
                    PayType = "其他";
                    break;
                case Mc.Mall.Enum.PayType.NoSelect:
                case Mc.Mall.Enum.PayType.MemberPoint:
                    PayType = "无";
                    break;
                case Mc.Mall.Enum.PayType.CmbPay:
                    PayType = "招行一网通";
                    break;
                case Mc.Mall.Enum.PayType.CmbNoSecPay:
                    PayType = "招行免密";
                    break;
                case Mc.Mall.Enum.PayType.CmbQRPay:
                    PayType = "招商二维码支付";
                    break;
                case Mc.Mall.Enum.PayType.JdPay:
                    PayType = "京东白条";
                    break;
                case Mc.Mall.Enum.PayType.JdNoSecPay:
                    PayType = "白条无感支付";
                    break;
            }
            return PayType;
        }

        #endregion
    }
}