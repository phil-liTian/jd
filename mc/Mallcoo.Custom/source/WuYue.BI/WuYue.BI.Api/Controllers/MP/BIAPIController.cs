using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.BI.Api.Util;
using WuYue.BI.ContractModel;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Enum;
using WuYue.BI.Service;
using WuYue.BI.Service.MP;
using WuYue.BI.Api.Filter;

namespace WuYue.BI.Api.Controllers.MP
{
    /// <summary>
    /// 停车场信息维护
    /// </summary>
    [RoutePrefix("api/bi")]
    public class BIAPIController : BaseApiController
    {
        [HttpPost]
        [Route("develop")]
        public async Task<BI.ContractModel.ResponseModel<string>> Develop(BaseBIAPIRequest request)
        {
            return new ContractModel.ResponseModel<string>()
            {
                Data = BIAPIClient.APIUrl.BIUrl[request.DateType]
            };
        }
        [LanNoAuth]
        [HttpPost]
        [Route("developbi")]
        public async Task<BI.ContractModel.ResponseModel<string>> DevelopBI(BaseBIAPIRequest request)
        {
            var webrequest = WebRequest.CreateHttp(Util.Config.BI_API + request.StartDate);
            return new ContractModel.ResponseModel<string>()
            {
                Data = await BIMPService.PostAsync(Util.Config.BI_API + request.StartDate, request.DateType)
            };
        }

        #region 营收统计

        #region 固定临停收入统计 - 含导出

        [HttpPost]
        [Route("revenuestatistics")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStatistics_Show)]
        public async Task<RevenueStatisticsResponse> RevenueStatistics(RevenueStatisticsRequest request)
        {
            request.IsGroupByMall = false;
            await CheckMallIds(request);
            return await BIMPService.RevenueStatistics(request);
        }

        [HttpPost]
        [Route("revenuestatisticsdownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStatistics_Export)]
        public async Task<ResponseModel> RevenueStatisticsDownload(RevenueStatisticsRequest request)
        {
            request.IsGroupByMall = false;
            return await RevenueStatisticsDownloadPrivate(request);
        }

        [HttpPost]
        [Route("revenuestatisticsbymall")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStatisticsByMall_Show)]
        public async Task<RevenueStatisticsResponse> RevenueStatisticsByMall(RevenueStatisticsRequest request)
        {
            request.IsGroupByMall = true;
            await CheckMallIds(request);
            return await BIMPService.RevenueStatistics(request);
        }

        [HttpPost]
        [Route("revenuestatisticsbymalldownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStatisticsByMall_Export)]
        public async Task<ResponseModel> RevenueStatisticsByMallDownload(RevenueStatisticsRequest request)
        {
            request.IsGroupByMall = true;
            return await RevenueStatisticsDownloadPrivate(request);
        }

        private async Task<ResponseModel> RevenueStatisticsDownloadPrivate(RevenueStatisticsRequest request)
        {
            await CheckMallIds(request);
            var title = "固定临停收入统计";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
           {
               var etm = o as ExportTableModel<RevenueStatisticsRequest>;

               DataTable dt = new DataTable();
               if (request.IsGroupByMall)
               {
                   dt.Columns.Add("商场", typeof(string));
               }
               dt.Columns.Add("时间", typeof(string));
               dt.Columns.Add("临停收入", typeof(string));
               dt.Columns.Add("固定收入", typeof(string));
               var list = (await BIMPService.RevenueStatistics(etm.Request)).Data;
               if (list != null)
               {
                   foreach (var item in list)
                   {
                       DataRow dr = dt.NewRow();
                       if (request.IsGroupByMall)
                       {
                           dr["商场"] = item.MallName;
                       }
                       dr["时间"] = item.Date.ExportFormatDate(request);
                       dr["临停收入"] = item.TemporaryParkingAmount;
                       dr["固定收入"] = item.StableAmount;
                       dt.Rows.Add(dr);
                   }
               }
               var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
               var filePath = "";
               try
               {
                   filePath = Export.ExportExcel(dt, fileName, title, id);
               }
               catch (Exception ex)
               {
                   //异常暂不处理，fileName为空时回更改状态为导出失败
               }
               await DownloadService.UpdateOne(etm.ID, fileName, filePath);
           }, new ExportTableModel<RevenueStatisticsRequest>
           {
               ID = id,
               Name = title,
               Request = request
           });
            return new ResponseModel()
            {
            };
        }

        #endregion

        #region 临停收入结构占比统计 - 含导出

        [HttpPost]
        [Route("revenuestructure")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStructure_Show)]
        public async Task<RevenueStructureResponse> RevenueStructure(RevenueStructureRequest request)
        {
            request.IsGroupByMall = false;
            await CheckMallIds(request);
            return await BIMPService.RevenueStructure(request);
        }

        [HttpPost]
        [Route("revenuestructuredownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStructure_Export)]
        public async Task<ResponseModel> RevenueStructureDownload(RevenueStructureRequest request)
        {
            request.IsGroupByMall = false;
            return await RevenueStructureDownloadPrivate(request);
        }

        [HttpPost]
        [Route("revenuestructurebymall")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStructureByMall_Show)]
        public async Task<RevenueStructureResponse> RevenueStructureByMall(RevenueStructureRequest request)
        {
            request.IsGroupByMall = true;
            await CheckMallIds(request);
            return await BIMPService.RevenueStructure(request);
        }

        [HttpPost]
        [Route("revenuestructurebymalldownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStructureByMall_Export)]
        public async Task<ResponseModel> RevenueStructureByMallDownload(RevenueStructureRequest request)
        {
            request.IsGroupByMall = true;
            return await RevenueStructureDownloadPrivate(request);
        }

        private async Task<ResponseModel> RevenueStructureDownloadPrivate(RevenueStructureRequest request)
        {
            await CheckMallIds(request);
            var title = "临停收入结构占比统计";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<RevenueStructureRequest>;

                DataTable dt = new DataTable();
                if (request.IsGroupByMall)
                {
                    dt.Columns.Add("商场", typeof(string));
                }
                dt.Columns.Add("时间", typeof(string));
                dt.Columns.Add("实收金额", typeof(string));
                dt.Columns.Add("优惠金额", typeof(string));
                dt.Columns.Add("异常金额", typeof(string));
                var list = (await BIMPService.RevenueStructure(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        if (request.IsGroupByMall)
                        {
                            dr["商场"] = item.MallName;
                        }
                        dr["时间"] = item.Date.ExportFormatDate(request);
                        dr["实收金额"] = item.PaymentAmount;
                        dr["优惠金额"] = item.TotalFreeAmount;
                        dr["异常金额"] = item.ExceptionAmount;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<RevenueStructureRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        #endregion

        #region 线上线下收入 - 含导出

        [HttpPost]
        [Route("revenueonlineandoffline")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueOnlineAndOffline_Show)]
        public async Task<RevenueOnlineAndOfflineResponse> RevenueOnlineAndOffline(RevenueOnlineAndOfflineRequest request)
        {
            request.IsGroupByMall = false;
            await CheckMallIds(request);
            return await BIMPService.RevenueOnlineAndOffline(request);
        }

        [HttpPost]
        [Route("revenueonlineandofflinedownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueOnlineAndOffline_Export)]
        public async Task<ResponseModel> RevenueOnlineAndOfflineDownload(RevenueOnlineAndOfflineRequest request)
        {
            request.IsGroupByMall = false;
            return await RevenueOnlineAndOfflineDownloadPrivate(request);
        }


        [HttpPost]
        [Route("revenueonlineandofflinebymall")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueOnlineAndOfflineByMall_Show)]
        public async Task<RevenueOnlineAndOfflineResponse> RevenueOnlineAndOfflineByMall(RevenueOnlineAndOfflineRequest request)
        {
            request.IsGroupByMall = true;
            await CheckMallIds(request);
            return await BIMPService.RevenueOnlineAndOffline(request);
        }

        [HttpPost]
        [Route("revenueonlineandofflinebymalldownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueOnlineAndOfflineByMall_Export)]
        public async Task<ResponseModel> RevenueOnlineAndOfflineByMallDownload(RevenueOnlineAndOfflineRequest request)
        {
            request.IsGroupByMall = true;
            return await RevenueOnlineAndOfflineDownloadPrivate(request);
        }

        [HttpPost]
        [Route("revenueonlineandofflinedownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueOnlineAndOffline_Export)]
        private async Task<ResponseModel> RevenueOnlineAndOfflineDownloadPrivate(RevenueOnlineAndOfflineRequest request)
        {
            await CheckMallIds(request);
            var title = "线上线下收入";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<RevenueOnlineAndOfflineRequest>;

                DataTable dt = new DataTable();
                if (request.IsGroupByMall)
                {
                    dt.Columns.Add("商场", typeof(string));
                }
                dt.Columns.Add("时间", typeof(string));
                dt.Columns.Add("线上收入总额(元)", typeof(string));
                dt.Columns.Add("线上收入占比", typeof(string));
                dt.Columns.Add("线下收入总额(元)", typeof(string));
                dt.Columns.Add("线下收入占比", typeof(string));
                var list = (await BIMPService.RevenueOnlineAndOffline(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        if (request.IsGroupByMall)
                        {
                            dr["商场"] = item.MallName;
                        }
                        dr["时间"] = item.Date.ExportFormatDate(request);
                        dr["线上收入总额(元)"] = item.OnlinePaymentAmount;
                        dr["线上收入占比"] = item.OnlineRate + "%";
                        dr["线下收入总额(元)"] = item.OfflinePaymentAmount;
                        dr["线下收入占比"] = item.OfflineRate + "%";
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<RevenueOnlineAndOfflineRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        #endregion

        #endregion

        #region 指标统计 - 含导出

        [HttpPost]
        [Route("indicatorstatistics")]
        [CheckPermission(PermissionList.WuYueParkBI_IndicatorStatistics_Show)]
        public async Task<IndicatorStatisticsResponse> IndicatorStatistics(IndicatorStatisticsRequest request)
        {
            await CheckMallIds(request);
            return await BIMPService.IndicatorStatistics(request);
        }

        [HttpPost]
        [Route("indicatorstatisticsdownload")]
        [CheckPermission(PermissionList.WuYueParkBI_IndicatorStatistics_Export)]
        public async Task<ResponseModel> IndicatorStatisticsDownload(IndicatorStatisticsRequest request)
        {
            await CheckMallIds(request);
            var title = "指标统计";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<IndicatorStatisticsRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("日期", typeof(string));
                dt.Columns.Add("商场名称", typeof(string));
                //dt.Columns.Add("车厂名称", typeof(string));
                dt.Columns.Add("临停收入(元)", typeof(string));
                dt.Columns.Add("固定收入(元)", typeof(string));
                dt.Columns.Add("收入指标(元)", typeof(string));
                dt.Columns.Add("指标完成率", typeof(string));
                var list = (await BIMPService.IndicatorStatistics(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["日期"] = item.Date;
                        dr["商场名称"] = item.MallName;
                        //dr["车厂名称"] = item.ParkName;
                        dr["临停收入(元)"] = item.TemporaryParkingAmount;
                        dr["固定收入(元)"] = item.StableAmount;
                        dr["收入指标(元)"] = item.TargetAmount;
                        dr["指标完成率"] = item.Rate >= 0 ? item.Rate + "%" : "";
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<IndicatorStatisticsRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        #endregion


        #region 临停收入报表 - 含导出

        [HttpPost]
        [Route("reporttemporary")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayTemporary_Show)]
        public async Task<ReportTemporaryResponse> BIReportTemporary(ReportDayTemporaryRerequet request)
        {
            await CheckMallIds(request);
            return await BIMPService.BIReportTemporary(request);
        }
        [HttpPost]
        [Route("reporttemporarydownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayTemporary_Export)]
        public async Task<ResponseModel> BIReportTemporaryDownload(ReportDayTemporaryRerequet request)
        {
            await CheckMallIds(request);
            return await BIReportTemporaryDownloadPrivate(request);
        }

        [HttpPost]
        [Route("reportdaytemporary")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayTemporary_Show)]
        public async Task<ReportTemporaryResponse> BIReportDayTemporary(ReportDayTemporaryRerequet request)
        {
            await CheckMallIds(request);
            return await BIMPService.BIReportTemporary(request);
        }

        [HttpPost]
        [Route("reportmonthtemporary")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportMonthTemporary_Show)]
        public async Task<ReportTemporaryResponse> BIReportMonthTemporary(ReportDayTemporaryRerequet request)
        {
            await CheckMallIds(request);
            return await BIMPService.BIReportTemporary(request);
        }

        [HttpPost]
        [Route("reportdaytemporarydownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayTemporary_Export)]
        public async Task<ResponseModel> BIReportDayTemporaryDownload(ReportDayTemporaryRerequet request)
        {
            await CheckMallIds(request);
            return await BIReportTemporaryDownloadPrivate(request);
        }
        [HttpPost]
        [Route("reportmonthtemporarydownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportMonthTemporary_Export)]
        public async Task<ResponseModel> BIReportMonthTemporaryDownload(ReportDayTemporaryRerequet request)
        {
            await CheckMallIds(request);
            return await BIReportTemporaryDownloadPrivate(request);
        }

        private async Task<ResponseModel> BIReportTemporaryDownloadPrivate(ReportDayTemporaryRerequet request)
        {
            var title = "临停收入报表";
            //switch (request.DateType)
            //{
            //    case "day":
            //        title += "-日报";
            //        break;
            //    case "Week":
            //        title += "-周报";
            //        break;
            //    case "Month":
            //        title += "-月报";
            //        break;
            //    case "Year":
            //        title += "-年报";
            //        break;
            //}
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
                        {
                            var etm = o as ExportTableModel<ReportDayTemporaryRerequet>;

                            DataTable dt = new DataTable();
                            dt.Columns.Add("商场名称", typeof(string));
                            dt.Columns.Add("时间", typeof(string));
                            //dt.Columns.Add("车场名称", typeof(string));
                            dt.Columns.Add("应收总额", typeof(string));
                            dt.Columns.Add("实收总额", typeof(string));
                            dt.Columns.Add("总优惠金额", typeof(string));
                            dt.Columns.Add("异常金额", typeof(string));
                            dt.Columns.Add("现金实收", typeof(string));
                            dt.Columns.Add("支付宝实收", typeof(string));
                            dt.Columns.Add("微信实收", typeof(string));
                            dt.Columns.Add("银联实收", typeof(string));

                            dt.Columns.Add("支付宝订单数", typeof(string));
                            dt.Columns.Add("微信订单数", typeof(string));
                            dt.Columns.Add("权益订单数", typeof(string));
                            dt.Columns.Add("其他订单数", typeof(string));
                            dt.Columns.Add("总订单数", typeof(string));

                            dt.Columns.Add("使用积分的总单数", typeof(string));
                            dt.Columns.Add("使用的总积分值", typeof(string));

                            //dt.Columns.Add("券优惠", typeof(string));
                            //dt.Columns.Add("积分抵扣", typeof(string));
                            //dt.Columns.Add("权益抵扣", typeof(string));
                            //dt.Columns.Add("补贴", typeof(string));

                            dt.Columns.Add("商场补贴扣时长（分钟）", typeof(double));
                            dt.Columns.Add("商场补贴抵扣金额（元）", typeof(double));
                            dt.Columns.Add("商场补贴(新城)扣时长（分钟）", typeof(double));
                            dt.Columns.Add("商场补贴(新城)抵扣金额（元）", typeof(double));
                            dt.Columns.Add("会员权益扣时长（分钟）", typeof(double));
                            dt.Columns.Add("会员权益抵扣金额（元）", typeof(double));
                            dt.Columns.Add("会员权益(新城)扣时长（分钟）", typeof(double));
                            dt.Columns.Add("会员权益(新城)抵扣金额（元）", typeof(double));
                            dt.Columns.Add("商场积分抵扣时长（分钟）", typeof(double));
                            dt.Columns.Add("商场积分(新城)扣时长（分钟）", typeof(double));
                            dt.Columns.Add("商场积分(新城)抵扣金额（元）", typeof(double));
                            dt.Columns.Add("可叠加券扣时长（分钟）", typeof(double));
                            dt.Columns.Add("可叠加券抵扣金额（元）", typeof(double));
                            dt.Columns.Add("不可叠加券扣时长（分钟）", typeof(double));
                            dt.Columns.Add("不可叠加券抵扣金额（元）", typeof(double));
                            dt.Columns.Add("线上占比", typeof(string));
                            dt.Columns.Add("线下占比", typeof(string));
                            dt.Columns.Add("开票占比", typeof(string));
                            var list = (await BIMPService.BIReportTemporary(etm.Request)).Data;
                            if (list != null)
                            {
                                foreach (var item in list)
                                {
                                    DataRow dr = dt.NewRow();
                                    dr["商场名称"] = item.MallName;
                                    dr["时间"] = item.Date.ExportFormatDate(request);
                                    //dr["车场名称"] = item.ParkName;
                                    dr["应收总额"] = item.OrderTotalAmount;
                                    dr["实收总额"] = item.PaymentAmount;
                                    dr["总优惠金额"] = item.TotalFreeAmount;
                                    dr["异常金额"] = item.ExceptionAmount;
                                    dr["现金实收"] = item.CashAmount;
                                    dr["支付宝实收"] = item.AlipayAmount;
                                    dr["微信实收"] = item.WeChatAmount;
                                    dr["银联实收"] = item.UnionPayAmount;

                                    dr["支付宝订单数"] = item.AlipayTotal;
                                    dr["微信订单数"] = item.WeChatTotal;
                                    dr["权益订单数"] = item.PrivilegeTotal;
                                    dr["其他订单数"] = item.OtherTotal;
                                    dr["总订单数"] = item.Total;

                                    dr["使用积分的总单数"] = item.BonusOrderTotal;
                                    dr["使用的总积分值"] = item.BonusTotal;

                                    //dr["券优惠"] = item.CouponAmountTotal;
                                    //dr["积分抵扣"] = item.BonusAmountTotal;
                                    //dr["权益抵扣"] = item.MemberAmountTotal;
                                    //dr["补贴"] = item.MallAmountTotal;

                                    dr["商场补贴扣时长（分钟）"] = item.MallDuration;
                                    dr["商场补贴抵扣金额（元）"] = item.MallAmount;
                                    dr["商场补贴(新城)扣时长（分钟）"] = item.MallXCDuration;
                                    dr["商场补贴(新城)抵扣金额（元）"] = item.MallXCAmount;
                                    dr["会员权益扣时长（分钟）"] = item.MallCardDuration;
                                    dr["会员权益抵扣金额（元）"] = item.MallCardAmount;
                                    dr["会员权益(新城)扣时长（分钟）"] = item.MallCardXCDuration;
                                    dr["会员权益(新城)抵扣金额（元）"] = item.MallCardXCAmount;
                                    dr["商场积分抵扣时长（分钟）"] = item.BonusDuration;
                                    dr["商场积分(新城)扣时长（分钟）"] = item.BonusXCDuration;
                                    dr["商场积分(新城)抵扣金额（元）"] = item.BonusXCAmount;
                                    dr["可叠加券扣时长（分钟）"] = item.SuperimposedCouponDuration;
                                    dr["可叠加券抵扣金额（元）"] = item.SuperimposedCouponAmount;
                                    dr["不可叠加券扣时长（分钟）"] = item.NotSuperimposedCouponDuration;
                                    dr["不可叠加券抵扣金额（元）"] = item.NotSuperimposedCouponAmount;
                                    dr["线上占比"] = item.OnlineRate + "%";
                                    dr["线下占比"] = item.OffLineRate + "%";
                                    dr["开票占比"] = item.InvoiceRate + "%";
                                    dt.Rows.Add(dr);
                                }
                            }
                            var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                            var filePath = "";
                            try
                            {
                                filePath = Export.ExportExcel(dt, fileName, title, id);
                            }
                            catch (Exception ex)
                            {
                                //异常暂不处理，fileName为空时回更改状态为导出失败
                            }
                            await DownloadService.UpdateOne(etm.ID, fileName, filePath);
                        }, new ExportTableModel<ReportDayTemporaryRerequet>
                        {
                            ID = id,
                            Name = title,
                            Request = request
                        });
            return new ResponseModel()
            {
            };
        }

        #endregion

        #region 固定收入报表 - 含导出

        [HttpPost]
        [Route("reportstable")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayStable_Show)]
        public async Task<ReportStableResponse> BIReportStable(ReportStableRerequet request)
        {
            await CheckMallIds(request);
            return await BIMPService.BIReportStable(request);
        }

        [HttpPost]
        [Route("reportstabledownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayStable_Export)]
        public async Task<ResponseModel> BIReportStableDownload(ReportStableRerequet request)
        {
            await CheckMallIds(request);
            return await BIReportStableDownloadPrivate(request);
        }

        [HttpPost]
        [Route("reportdaystable")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayStable_Show)]
        public async Task<ReportStableResponse> BIReportDayStable(ReportStableRerequet request)
        {
            await CheckMallIds(request);
            return await BIMPService.BIReportStable(request);
        }
        [HttpPost]
        [Route("reportmonthstable")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportMonthStable_Show)]
        public async Task<ReportStableResponse> BIReportMonthStable(ReportStableRerequet request)
        {
            await CheckMallIds(request);
            return await BIMPService.BIReportStable(request);
        }

        [HttpPost]
        [Route("reportdaystabledownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportDayStable_Export)]
        public async Task<ResponseModel> BIReportDayStableDownload(ReportStableRerequet request)
        {
            await CheckMallIds(request);
            return await BIReportStableDownloadPrivate(request);
        }

        [HttpPost]
        [Route("reportmonthstabledownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIReportMonthStable_Export)]
        public async Task<ResponseModel> BIReportMonthStableDownload(ReportStableRerequet request)
        {
            await CheckMallIds(request);
            return await BIReportStableDownloadPrivate(request);
        }

        private async Task<ResponseModel> BIReportStableDownloadPrivate(ReportStableRerequet request)
        {
            var title = "固定收入报表";
            //switch (request.DateType)
            //{
            //    case "day":
            //        title += "-日报";
            //        break;
            //    case "Week":
            //        title += "-周报";
            //        break;
            //    case "Month":
            //        title += "-月报";
            //        break;
            //    case "Year":
            //        title += "-年报";
            //        break;
            //}
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<ReportStableRerequet>;

                DataTable dt = new DataTable();
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("时间", typeof(string));
                //dt.Columns.Add("车场名称", typeof(string));
                dt.Columns.Add("应收总额", typeof(string));
                dt.Columns.Add("实收总额", typeof(string));
                dt.Columns.Add("现金实收", typeof(string));
                dt.Columns.Add("支付宝实收", typeof(string));
                dt.Columns.Add("微信实收", typeof(string));
                dt.Columns.Add("银联实收", typeof(string));
                dt.Columns.Add("其他", typeof(string));
                var list = (await BIMPService.BIReportStable(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商场名称"] = item.MallName;
                        dr["时间"] = item.Date.ExportFormatDate(request);
                        //dr["车场名称"] = item.ParkName;
                        dr["应收总额"] = item.OrderTotalAmount;
                        dr["实收总额"] = item.PaymentAmount;
                        dr["现金实收"] = item.CashAmount;
                        dr["支付宝实收"] = item.AlipayAmount;
                        dr["微信实收"] = item.WeChatAmount;
                        dr["银联实收"] = item.UnionPayAmount;
                        dr["其他"] = item.OtherPayAmount;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<ReportStableRerequet>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        #endregion

        #region 停车时长 - 含导出

        [HttpPost]
        [Route("parkingtime")]
        [CheckPermission(PermissionList.WuYueParkBI_BIParkingTime_Show)]
        public async Task<ParkingTimeResponse> BIParkingTime(ParkingTimeRequest request)
        {
            await CheckMallIds(request);
            return await BIMPService.ParkingTime(request);
        }

        [HttpPost]
        [Route("parkingtimedownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIParkingTime_Export)]
        public async Task<ResponseModel> BIParkingTimeDownload(ParkingTimeRequest request)
        {
            await CheckMallIds(request);
            var title = "停车时长";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<ParkingTimeRequest>;

                DataTable dt = new DataTable();
                try
                {
                    dt.Columns.Add("日期", typeof(string));
                    dt.Columns.Add("＜15m", typeof(string));
                    dt.Columns.Add("15-30m", typeof(string));
                    dt.Columns.Add("30-60m", typeof(string));
                    dt.Columns.Add("1-2h", typeof(string));
                    dt.Columns.Add("2-3h", typeof(string));
                    dt.Columns.Add("3-4h", typeof(string));
                    dt.Columns.Add("4-5h", typeof(string));
                    dt.Columns.Add("5-6h", typeof(string));
                    dt.Columns.Add("6-7h", typeof(string));
                    dt.Columns.Add("7-8h", typeof(string));
                    dt.Columns.Add("≥8h", typeof(string));


                    var list = (await BIMPService.ParkingTime(etm.Request)).Data;
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            DataRow dr = dt.NewRow();
                            dr["日期"] = item.Date.ExportFormatDate(request);
                            dr["＜15m"] = item.LessFifteen;
                            dr["15-30m"] = item.FifteenToThirty;
                            dr["30-60m"] = item.ThirtyToOneHour;
                            dr["1-2h"] = item.TwoHours;
                            dr["2-3h"] = item.ThreeHours;
                            dr["3-4h"] = item.FourHours;
                            dr["4-5h"] = item.FiveHours;
                            dr["5-6h"] = item.SixHours;
                            dr["6-7h"] = item.SevenHours;
                            dr["7-8h"] = item.EightHours;
                            dr["≥8h"] = item.MoreThan;
                            dt.Rows.Add(dr);
                        }
                    }
                    var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                    var filePath = "";

                    filePath = Export.ExportExcel(dt, fileName, title, id);
                    await DownloadService.UpdateOne(etm.ID, fileName, filePath);
                }
                catch (Exception ex)
                {
                    await DownloadService.UpdateOne(etm.ID, "", "");
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
            }, new ExportTableModel<ParkingTimeRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }


        [HttpPost]
        [Route("parkingtimebymall")]
        [CheckPermission(PermissionList.WuYueParkBI_BIParkingTimeByMall_Show)]
        public async Task<ParkingTimeResponse> BIParkingTimeByMall(ParkingTimeRequest request)
        {
            await CheckMallIds(request);
            return await BIMPService.ParkingTimeByMall(request);
        }

        [HttpPost]
        [Route("parkingtimebymalldownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIParkingTimeByMall_Export)]
        public async Task<ResponseModel> BIParkingTimeByMallDownload(ParkingTimeRequest request)
        {
            await CheckMallIds(request);
            var title = "商场停车时长";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<ParkingTimeRequest>;
                DataTable dt = new DataTable();
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("日期", typeof(string));
                dt.Columns.Add("＜15m", typeof(string));
                dt.Columns.Add("15-30m", typeof(string));
                dt.Columns.Add("30-60m", typeof(string));
                dt.Columns.Add("1-2h", typeof(string));
                dt.Columns.Add("2-3h", typeof(string));
                dt.Columns.Add("3-4h", typeof(string));
                dt.Columns.Add("4-5h", typeof(string));
                dt.Columns.Add("5-6h", typeof(string));
                dt.Columns.Add("6-7h", typeof(string));
                dt.Columns.Add("7-8h", typeof(string));
                dt.Columns.Add("≥8h", typeof(string));
                var list = (await BIMPService.ParkingTimeByMall(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商场名称"] = item.MallName;
                        dr["日期"] = item.Date.ExportFormatDate(request);
                        dr["＜15m"] = item.LessFifteen;
                        dr["15-30m"] = item.FifteenToThirty;
                        dr["30-60m"] = item.ThirtyToOneHour;
                        dr["1-2h"] = item.TwoHours;
                        dr["2-3h"] = item.ThreeHours;
                        dr["3-4h"] = item.FourHours;
                        dr["4-5h"] = item.FiveHours;
                        dr["5-6h"] = item.SixHours;
                        dr["6-7h"] = item.SevenHours;
                        dr["7-8h"] = item.EightHours;
                        dr["≥8h"] = item.MoreThan;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<ParkingTimeRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        #endregion

        #region 车流统计 - 含导出

        [HttpPost]
        [Route("parkingstream")]
        [CheckPermission(PermissionList.WuYueParkBI_BIEntryLeave_Show)]
        public async Task<EntryLeaveResponse> BIEntryLeave(EntryLeaveRequest request)
        {
            await CheckMallIds(request);
            return await BIMPService.EntryLeave(request);
        }

        [HttpPost]
        [Route("parkingstreamdownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIEntryLeave_Export)]
        public async Task<ResponseModel> BIEntryLeaveDownload(EntryLeaveRequest request)
        {
            await CheckMallIds(request);
            var title = "车流统计";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<EntryLeaveRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("日期", typeof(string));
                dt.Columns.Add("进场车流数", typeof(string));
                dt.Columns.Add("出场车流数", typeof(string));
                dt.Columns.Add("车位周转率", typeof(string));
                var list = (await BIMPService.EntryLeave(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["日期"] = item.Date;
                        dr["进场车流数"] = item.Entry;
                        dr["出场车流数"] = item.Leave;
                        dr["车位周转率"] = item.Rate + "%";
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<EntryLeaveRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        [HttpPost]
        [Route("parkingstreambymall")]
        [CheckPermission(PermissionList.WuYueParkBI_BIEntryLeaveByMall_Show)]
        public async Task<EntryLeaveResponse> BIEntryLeaveByMall(EntryLeaveRequest request)
        {
            if (request.MallIDs.Count == 0)
            {
                return new EntryLeaveResponse() { Code = 0 };
            }
            await CheckMallIds(request);
            return await BIMPService.EntryLeaveByMall(request);
        }

        [HttpPost]
        [Route("parkingstreambymalldownload")]
        [CheckPermission(PermissionList.WuYueParkBI_BIEntryLeaveByMall_Export)]
        public async Task<ResponseModel> BIEntryLeaveByMallDownload(EntryLeaveRequest request)
        {
            await CheckMallIds(request);
            var title = "商场车流统计";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<EntryLeaveRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("日期", typeof(string));
                dt.Columns.Add("进场车流数", typeof(string));
                dt.Columns.Add("出场车流数", typeof(string));
                dt.Columns.Add("车位周转率", typeof(string));
                var list = (await BIMPService.EntryLeaveByMall(etm.Request)).Data;
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        DataRow dr = dt.NewRow();
                        dr["商场名称"] = item.MallName;
                        dr["日期"] = item.Date.ExportFormatDate(request);
                        dr["进场车流数"] = item.Entry;
                        dr["出场车流数"] = item.Leave;
                        dr["车位周转率"] = item.Rate + "%";
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownloadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<EntryLeaveRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }


        #endregion

        #region 临停营收明细 - 含导出

        [HttpPost]
        [Route("revenuetemporarydetail")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueTemporaryParking_Show)]
        public async Task<RevenueTemporaryParkingDetailResponse> BIRevenueTemporaryParking(RevenueTemporaryParkingDetailRequest request)
        {
            await CheckMallIds(request);
            return await BIMPService.RevenueTemporaryParking(request);
        }

        [HttpPost]
        [Route("revenuetemporarydetaildownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueTemporaryParking_Export)]
        public async Task<ResponseModel> BIRevenueTemporaryParkingDownload(RevenueTemporaryParkingDetailRequest request)
        {
            await CheckMallIds(request);
            request.PageIndex = 1;
            request.PageSize = 10000;
            var title = "临停营收明细";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);

            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<RevenueTemporaryParkingDetailRequest>;
                RevenueTemporaryParkingDetailResponse response;
                List<DataTable> dts = new List<DataTable>();
                try
                {
                    int pages = 1;
                    int foreachIndex = 0;
                    response = await BIMPService.RevenueTemporaryParking(etm.Request, true);
                    var list = response.Data;
                    if (list != null)
                    {
                        DataTable dt = null;
                        foreach (var item in list)
                        {
                            if (foreachIndex % request.PageSize == 0)
                            {
                                if (dt != null)
                                {
                                    dts.Add(dt);
                                }
                                dt = new DataTable();
                                dt.Columns.Add("商场名称", typeof(string));
                                //dt.Columns.Add("车厂名称", typeof(string));
                                dt.Columns.Add("支付时间", typeof(string));
                                dt.Columns.Add("交易编号", typeof(string));
                                dt.Columns.Add("车牌号", typeof(string));
                                dt.Columns.Add("进场时间", typeof(string));
                                dt.Columns.Add("出场时间", typeof(string));
                                dt.Columns.Add("停车时长(分钟)", typeof(string));
                                dt.Columns.Add("应收金额", typeof(double));
                                dt.Columns.Add("实收金额", typeof(double));
                                dt.Columns.Add("优惠金额", typeof(double));
                                dt.Columns.Add("异常金额", typeof(double));
                                dt.Columns.Add("支付方式", typeof(string));
                                //dt.Columns.Add("积分抵扣(元)", typeof(string));
                                dt.Columns.Add("商场补贴抵扣金额（元）", typeof(double));
                                dt.Columns.Add("商场补贴扣时长（分钟）", typeof(double));

                                dt.Columns.Add("会员权益抵扣金额（元）", typeof(double));
                                dt.Columns.Add("会员权益扣时长（分钟）", typeof(double));

                                dt.Columns.Add("商场积分抵扣（元）", typeof(double));
                                dt.Columns.Add("商场积分抵扣时长（分钟）", typeof(double));

                                dt.Columns.Add("停车券抵扣金额（元）", typeof(double));
                                dt.Columns.Add("停车券抵扣时间（分钟）", typeof(double));

                                dt.Columns.Add("商场补贴(新城)抵扣金额（元）", typeof(double));
                                dt.Columns.Add("商场补贴(新城)扣时长（分钟）", typeof(double));

                                dt.Columns.Add("会员权益(新城)抵扣金额（元）", typeof(double));
                                dt.Columns.Add("会员权益(新城)扣时长（分钟）", typeof(double));

                                dt.Columns.Add("商场积分(新城)抵扣金额（元）", typeof(double));
                                dt.Columns.Add("商场积分(新城)扣时长（分钟）", typeof(double));

                                dt.Columns.Add("可叠加券扣时长（分钟）", typeof(double));
                                dt.Columns.Add("可叠加券抵扣金额（元）", typeof(double));

                                dt.Columns.Add("不可叠加券扣时长（分钟）", typeof(double));
                                dt.Columns.Add("不可叠加券抵扣金额（元）", typeof(double));
                            }
                            //dt.Columns.Add("支付渠道", typeof(string));
                            //dt.Columns.Add("支付方式", typeof(string));

                            foreachIndex++;

                            DataRow dr = dt.NewRow();
                            dr["商场名称"] = item.MallName;
                            //dr["车厂名称"] = item.ParkName;
                            dr["支付时间"] = item.PaymentTime;
                            dr["交易编号"] = item.OrderID;
                            dr["车牌号"] = item.PlateNo;
                            dr["进场时间"] = item.EntryTime;
                            dr["出场时间"] = item.LeaveTime;
                            dr["停车时长(分钟)"] = item.Duration;
                            //dr["券优惠(元)"] = item.CouponAmount;
                            //dr["积分抵扣(元)"] = item.BonusAmount;
                            dr["应收金额"] = item.OrderTotalPrice;
                            dr["实收金额"] = item.PaymentAmount;
                            dr["优惠金额"] = item.OrderDurationPrice;
                            dr["异常金额"] = item.ExceptionAmount;
                            dr["支付方式"] = item.PaymentMethod;

                            dr["商场补贴抵扣金额（元）"] = item.MallAmount;
                            dr["商场补贴扣时长（分钟）"] = item.MallDuration;

                            dr["会员权益抵扣金额（元）"] = item.MallCardAmount;
                            dr["会员权益扣时长（分钟）"] = item.MallCardDuration;

                            dr["商场积分抵扣（元）"] = item.BonusAmount;
                            dr["商场积分抵扣时长（分钟）"] = item.BonusDuration;

                            dr["停车券抵扣金额（元）"] = item.CouponAmount;
                            dr["停车券抵扣时间（分钟）"] = item.TotalCouponDuration;

                            dr["商场补贴(新城)抵扣金额（元）"] = item.MallXCAmount;
                            dr["商场补贴(新城)扣时长（分钟）"] = item.MallXCDuration;

                            dr["会员权益(新城)抵扣金额（元）"] = item.MallCardXCAmount;
                            dr["会员权益(新城)扣时长（分钟）"] = item.MallCardXCDuration;

                            dr["商场积分(新城)抵扣金额（元）"] = item.BonusXCAmount;
                            dr["商场积分(新城)扣时长（分钟）"] = item.BonusXCDuration;

                            dr["可叠加券抵扣金额（元）"] = item.SuperimposedCouponAmount;
                            dr["可叠加券扣时长（分钟）"] = item.SuperimposedCouponDuration;

                            dr["不可叠加券扣时长（分钟）"] = item.NotSuperimposedCouponDuration;
                            dr["不可叠加券抵扣金额（元）"] = item.NotSuperimposedCouponAmount;

                            //dr["支付渠道"] = item.PaymentType;
                            //dr["支付方式"] = item.PaymentMethod;
                            dt.Rows.Add(dr);
                        }
                        dts.Add(dt);
                    }

                    response = null;
                    var fileName = etm.Name + "_" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    var filePath = "";
                    if (dts.Count == 1)
                    {
                        filePath = Export.ExportExcel(dts[0], fileName, title, id);
                    }
                    else
                    {
                        filePath = Export.ExportExcels(dts, fileName, title, id);
                    }
                    await DownloadService.UpdateOne(etm.ID, fileName, filePath);
                }
                catch (Exception ex)
                {
                    await DownloadService.UpdateOne(etm.ID, "", "", remark: ex.Message + "," + ex.StackTrace);
                }
                finally
                {
                    dts = null;
                    GC.Collect(0);
                }
            }, new ExportTableModel<RevenueTemporaryParkingDetailRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        #endregion

        #region 固定营收明细 - 含导出

        [HttpPost]
        [Route("revenuestabledetail")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStableParking_Show)]
        public async Task<RevenueStableParkingDetailResponse> BIRevenueStableParking(RevenueStableParkingDetailRequest request)
        {
            await CheckMallIds(request);
            return await BIMPService.RevenueStableParking(request);
        }

        [HttpPost]
        [Route("revenuestabledetaildownload")]
        [CheckPermission(PermissionList.WuYueParkBI_RevenueStableParking_Export)]
        public async Task<ResponseModel> BIRevenueStableParkingDownload(RevenueStableParkingDetailRequest request)
        {
            await CheckMallIds(request);
            request.PageIndex = 1;
            request.PageSize = 10000;
            var title = "固定营收明细";
            if (await DownloadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownloadService.AddNewOne(title, CMSUser);
            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<RevenueStableParkingDetailRequest>;
                List<DataTable> dts = new List<DataTable>();
                try
                {
                    int pages = 1;
                    int foreachIndex = 0;

                    var list = (await BIMPService.RevenueStableParking(etm.Request, true)).Data;
                    if (list != null && list.Count() > 0)
                    {
                        DataTable dt = null;
                        foreach (var item in list)
                        {
                            if (foreachIndex % request.PageSize == 0)
                            {
                                if (dt != null)
                                {
                                    dts.Add(dt);
                                }
                                dt = new DataTable();
                                dt.Columns.Add("商场名称", typeof(string));
                                //dt.Columns.Add("车场名称", typeof(string));
                                dt.Columns.Add("车牌号", typeof(string));
                                dt.Columns.Add("事件类型", typeof(string));
                                dt.Columns.Add("支付时间", typeof(string));
                                dt.Columns.Add("交易编号", typeof(string));
                                dt.Columns.Add("应付金额(元)", typeof(string));
                                dt.Columns.Add("实付金额(元)", typeof(string));
                                dt.Columns.Add("支付方式", typeof(string));
                                dt.Columns.Add("月租生效日期", typeof(string));
                                dt.Columns.Add("月租过期日期", typeof(string));
                            }
                            foreachIndex++;

                            DataRow dr = dt.NewRow();
                            dr["商场名称"] = item.MallName;
                            //dr["车场名称"] = item.ParkName;
                            dr["车牌号"] = item.PlateNo;
                            dr["事件类型"] = item.OrderType;
                            dr["支付时间"] = item.PaymentTime;
                            dr["交易编号"] = item.OrderID;
                            dr["应付金额(元)"] = item.OrderAmount;
                            dr["实付金额(元)"] = item.PaymentAmount;
                            dr["支付方式"] = item.PaymentMethod;
                            dr["月租生效日期"] = item.ApplyTime;
                            dr["月租过期日期"] = item.ExpireTime;
                            dt.Rows.Add(dr);

                        }
                        dts.Add(dt);
                    }
                    else
                    {
                        await DownloadService.UpdateOne(etm.ID, "", "", remark: "无数据");
                    }
                    var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                    var filePath = "";
                    if (dts.Count == 1)
                    {
                        filePath = Export.ExportExcel(dts[0], fileName, title, id);
                    }
                    else
                    {
                        filePath = Export.ExportExcels(dts, fileName, title, id);
                    }
                    await DownloadService.UpdateOne(etm.ID, fileName, filePath);
                }
                catch (Exception ex)
                {
                    await DownloadService.UpdateOne(etm.ID, "", "", remark: ex.Message + "," + ex.StackTrace);
                }
                finally
                {
                    dts = null;
                    GC.Collect(0);
                }
            }, new ExportTableModel<RevenueStableParkingDetailRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }
        #endregion

    }
}
