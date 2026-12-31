using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using ShoppingMall.CMS.Business.DownLoad;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.Repository;
using NPOI.SS.UserModel;
using System.IO;
using NPOI.HSSF.UserModel;

namespace ShoppingMall.CMS.Business
{
    public class ReportBusiness
    {
        #region GetInstance

        private static Lazy<ReportBusiness> _instance = new Lazy<ReportBusiness>(() => new ReportBusiness());
        public static ReportBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>(); }
        }
        #endregion

        private ReportBusiness()
        { }

        /// <summary>
        /// 商铺订单状态分析
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result ShopOrderStatusReport(ShopReportSearch search)
        {
            Result<ShopReportDomain> result = new Result<ShopReportDomain>() { Data = new ShopReportDomain() };
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var predicate = PredicateBuilder.True<Order>();
                    predicate = predicate.And(r => r.ShopID == search.ShopID && r.Status == Mallcoo.Lib.Enum.Status.Normal);
                    if (search.StartTime.HasValue)
                    {
                        predicate = predicate.And(r => r.CreateTime > search.StartTime.Value);
                    }
                    if (search.EndTime.HasValue)
                    {
                        var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                        predicate = predicate.And(r => r.CreateTime <= time);
                    }
                    var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    var orderGroup = query.GroupBy(r => r.OrderStatus).Select(r => new
                    {
                        Count = r.Count(),
                        OrderStatus = r.Key,
                        Price = r.Sum(t => t.TotalPrice),
                    }).ToList();
                    var all = (float)query.Count();
                    foreach (var group in orderGroup)
                    {
                        var name = group.OrderStatus.GetDescription();
                        var count = group.Count;
                        result.Data.OrderStatusReports.Add(new OrderStatusReport()
                        {
                            Count = count,
                            Rate = (count / all) * 100,
                            Price = group.Price,
                            Name = name
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 商铺产品交易分析
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result ShopProductReport(ShopReportSearch search)
        {
            Result<ShopReportDomain> result = new Result<ShopReportDomain>() { Data = new ShopReportDomain() };
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var predicate = PredicateBuilder.True<Order>();
                    predicate = predicate.And(r => r.ShopID == search.ShopID && r.Status == Mallcoo.Lib.Enum.Status.Normal && r.OrderStatus == OrderStatus.Accomplished);
                    if (search.StartTime.HasValue)
                    {
                        predicate = predicate.And(r => r.CreateTime > search.StartTime.Value);
                    }
                    if (search.EndTime.HasValue)
                    {
                        var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                        predicate = predicate.And(r => r.CreateTime <= time);
                    }
                    var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    var orderIds = query.Select(r => r.ID).ToList();
                    var reports = work.Set<OrderDetail>().AsNoTracking().Where(r => orderIds.Contains(r.OrderID)).GroupBy(r => r.ProductID).Select(r => new
                    {
                        ProductID = r.Key,
                        Quantity = r.Sum(t => t.Quantity),
                        Pirce = r.Sum(t => t.SubTotalPrice2)
                    }).ToList();
                    var productIds = reports.Select(r => r.ProductID).ToList();
                    var products = work.Set<Product>().AsNoTracking().Where(r => productIds.Contains(r.ID)).Select(r => new { Name = r.Name, ID = r.ID }).ToList();
                    foreach (var report in reports)
                    {
                        var product = products.FirstOrDefault(r => r.ID == report.ProductID);
                        if (product != null)
                        {
                            result.Data.ProductReports.Add(new ProductReport()
                            {
                                Name = product.Name,
                                Quantity = report.Quantity,
                                Pirce = report.Pirce
                            });
                        }
                        else
                        {
                            result.Data.ProductReports.Add(new ProductReport()
                            {
                                Name = "产品编号：" + report.ProductID.ToString() + "（产品不存在）",
                                Quantity = report.Quantity,
                                Pirce = report.Pirce
                            });
                        }
                    }
                    result.Data.ProductReports = result.Data.ProductReports.OrderByDescending(r => r.Quantity).ToList();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 商铺交易概况
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result ShopOrderReport(ShopReportSearch search)
        {
            Result<ShopReportDomain> result = new Result<ShopReportDomain>() { Data = new ShopReportDomain() };
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var predicate = PredicateBuilder.True<Order>();
                    predicate = predicate.And(r => r.ShopID == search.ShopID && r.Status == Mallcoo.Lib.Enum.Status.Normal);
                    if (search.StartTime.HasValue)
                    {
                        predicate = predicate.And(r => r.CreateTime > search.StartTime.Value);
                    }
                    if (search.EndTime.HasValue)
                    {
                        var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                        predicate = predicate.And(r => r.CreateTime <= time);
                    }
                    var orderReport = new OrderReport();
                    var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    var orders = query.Select(r => new
                    {
                        UID = r.UID,
                        TotalPrice = r.TotalPrice,
                        OrderStatus = r.OrderStatus
                    }).ToList();
                    orderReport.OrderCount = orders.Count;
                    orderReport.OrderUIDCount = orders.Select(r => r.UID).Distinct().Count();
                    orderReport.OrderTotalPrice = orders.Sum(r => r.TotalPrice);
                    var payedOrders = orders.Where(r => r.OrderStatus == OrderStatus.Payed ||
                                                    r.OrderStatus == OrderStatus.Accepted ||
                                                    r.OrderStatus == OrderStatus.Send ||
                                                    r.OrderStatus == OrderStatus.Accomplished).ToList();
                    orderReport.OrderPayCount = payedOrders.Count;
                    orderReport.OrderPayUIDCount = payedOrders.Select(r => r.UID).Distinct().Count();
                    orderReport.OrderPayTotalPrice = payedOrders.Sum(r => r.TotalPrice);
                    result.Data.OrderReport = orderReport;
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 商铺交易趋势
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result ShopTradeReport(ShopReportSearch search)
        {
            Result<ShopReportDomain> result = new Result<ShopReportDomain>() { Data = new ShopReportDomain() };
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var orderTradeReport = new OrderTradeReport();
                    var predicate = PredicateBuilder.True<Order>();
                    predicate = predicate.And(r => r.ShopID == search.ShopID && r.Status == Mallcoo.Lib.Enum.Status.Normal);
                    if (search.StartTime.HasValue)
                    {
                        predicate = predicate.And(r => r.CreateTime > search.StartTime.Value);
                    }
                    if (search.EndTime.HasValue)
                    {
                        var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                        predicate = predicate.And(r => r.CreateTime <= time);
                    }
                    var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    var orders = query.Select(r => new
                    {
                        UID = r.UID,
                        TotalPrice = r.TotalPrice,
                        OrderStatus = r.OrderStatus,
                        Date = r.CreateTime
                    }).ToList();
                    var dates = orders.Select(r => r.Date.ToString("yyyy-MM-dd")).Distinct().ToList();
                    orderTradeReport.Dates.AddRange(dates);
                    foreach (var date in dates)
                    {
                        var dayOrders = orders.Where(r => r.Date.ToString("yyyy-MM-dd") == date);
                        var dayPayOrders = dayOrders.Where(r => r.OrderStatus == OrderStatus.Payed ||
                                                    r.OrderStatus == OrderStatus.Accepted ||
                                                    r.OrderStatus == OrderStatus.Send ||
                                                    r.OrderStatus == OrderStatus.Accomplished).ToList();
                        var dayOrderCount = dayOrders.Count();
                        var dayPayOrderCount = dayPayOrders.Count;
                        var percent = Math.Round(((float)dayPayOrderCount / (float)dayOrderCount) * 100, 2);
                        var amount = dayPayOrders.Sum(r => r.TotalPrice);
                        orderTradeReport.Orders.Add(dayOrderCount);
                        orderTradeReport.PayOrders.Add(dayPayOrderCount);
                        orderTradeReport.Percents.Add(percent);
                        orderTradeReport.Amounts.Add(amount);
                    }
                    result.Data.OrderTradeReport = orderTradeReport;
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        ///  商场订单概况
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result MallOrderReport(ShopReportSearch search)
        {
            Result<ShopReportDomain> result = new Result<ShopReportDomain>() { Data = new ShopReportDomain() };
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var predicate = PredicateBuilder.True<Order>();
                    predicate = predicate.And(r => r.MallID == search.MallID && r.Status == Mallcoo.Lib.Enum.Status.Normal);
                    if (search.StartTime.HasValue)
                    {
                        predicate = predicate.And(r => r.CreateTime > search.StartTime.Value);
                    }
                    if (search.EndTime.HasValue)
                    {
                        var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                        predicate = predicate.And(r => r.CreateTime <= time);
                    }
                    var orderReport = new OrderReport();
                    var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    var orders = query.Select(r => new
                    {
                        UID = r.UID,
                        TotalPrice = r.TotalPrice,
                        OrderStatus = r.OrderStatus
                    }).ToList();
                    orderReport.OrderCount = orders.Count;
                    orderReport.OrderUIDCount = orders.Select(r => r.UID).Distinct().Count();
                    orderReport.OrderTotalPrice = orders.Sum(r => r.TotalPrice);
                    var payedOrders = orders.Where(r => r.OrderStatus == OrderStatus.Payed ||
                                                    r.OrderStatus == OrderStatus.Accepted ||
                                                    r.OrderStatus == OrderStatus.Send ||
                                                    r.OrderStatus == OrderStatus.Accomplished).ToList();
                    orderReport.OrderPayCount = payedOrders.Count;
                    orderReport.OrderPayUIDCount = payedOrders.Select(r => r.UID).Distinct().Count();
                    orderReport.OrderPayTotalPrice = payedOrders.Sum(r => r.TotalPrice);
                    result.Data.OrderReport = orderReport;
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 商场产品交易报表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result MallTradeReport(ShopReportSearch search)
        {
            Result<ShopReportDomain> result = new Result<ShopReportDomain>() { Data = new ShopReportDomain() };
            try
            {
                using (var work = new OrderUnitOfWork())
                {
                    var orderTradeReport = new OrderTradeReport();
                    var predicate = PredicateBuilder.True<Order>();
                    predicate = predicate.And(r => r.MallID == search.MallID && r.Status == Mallcoo.Lib.Enum.Status.Normal);
                    if (search.StartTime.HasValue)
                    {
                        predicate = predicate.And(r => r.CreateTime > search.StartTime.Value);
                    }
                    if (search.EndTime.HasValue)
                    {
                        var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                        predicate = predicate.And(r => r.CreateTime <= time);
                    }
                    var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                    var orders = query.Select(r => new
                    {
                        UID = r.UID,
                        TotalPrice = r.TotalPrice,
                        OrderStatus = r.OrderStatus,
                        Date = r.CreateTime
                    }).ToList();
                    var dates = orders.Select(r => r.Date.ToString("yyyy-MM-dd")).Distinct().ToList();
                    orderTradeReport.Dates.AddRange(dates);
                    foreach (var date in dates)
                    {
                        var dayOrders = orders.Where(r => r.Date.ToString("yyyy-MM-dd") == date);
                        var dayPayOrders = dayOrders.Where(r => r.OrderStatus == OrderStatus.Payed ||
                                                    r.OrderStatus == OrderStatus.Accepted ||
                                                    r.OrderStatus == OrderStatus.Send ||
                                                    r.OrderStatus == OrderStatus.Accomplished).ToList();
                        var dayOrderCount = dayOrders.Count();
                        var dayPayOrderCount = dayPayOrders.Count;
                        var percent = Math.Round(((float)dayPayOrderCount / (float)dayOrderCount) * 100, 2);
                        var amounts = dayPayOrders.Sum(r => r.TotalPrice);
                        orderTradeReport.Orders.Add(dayOrderCount);
                        orderTradeReport.PayOrders.Add(dayPayOrderCount);
                        orderTradeReport.Percents.Add(percent);
                        orderTradeReport.Amounts.Add(amounts);
                    }
                    result.Data.OrderTradeReport = orderTradeReport;
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        private List<OrderStatus> payOrderStatuses = new List<OrderStatus>
        {
             OrderStatus.Payed,
             OrderStatus.Accepted,
             OrderStatus.Send,
             OrderStatus.Accomplished

        };
        /// <summary>
        /// 订单交易趋势导出 
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<Result> MallTradeReportExport(ShopReportSearch search,CMSUserSModel user, string uploadUrl, string uploadBaseKey) {
            Result<ShopReportDomain> result = new Result<ShopReportDomain>() { Data = new ShopReportDomain() };
            if (!search.StartTime.HasValue || !search.EndTime.HasValue) {
                result.SetErrorMsg("请选择时间");
                return result;
            }
            var endTime = search.EndTime.Value.AddDays(1);
            if ((endTime - search.StartTime.Value).TotalDays > 31) {
                result.SetErrorMsg("最多导出31天的数据");
                return result;
            }
            try
            {
                OrderTradeReport orderTradeReport = GetTradeReportExportData(search);

                //创建一条导出任务
                var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, search.ShopID, user.ID, user.Name, DownLoadType.MallTradeReport, DownLoadStatus.ExportIn, search);

                #region 获取需要导出的数量
                var nowTime = DateTime.Now;
                //临时目录，导出完成后会删除
                string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/accountstatement/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
                using (var work = new OrderUnitOfWork())
                {
                    try
                    {
                        var fileName = string.Format("{0}.xls", nowTime.ToString("yyyyMMddHHmmss"));
                        DataToExcel(orderTradeReport, tempFilePath, fileName);
                        //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                        var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "MallTradeReportExport");

                        //将导出任务置为成功
                        await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, DownLoadType.MallTradeReport);

                        //删除临时目录
                        System.IO.Directory.Delete(tempFilePath, true);
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        //将导出任务置为失败
                        await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), DownLoadType.MallTradeReport);
                        result.SetException(ex);
                        //删除临时目录
                        System.IO.Directory.Delete(tempFilePath, true);
                        return result;
                    }
                }

            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;


        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="orderTradeReport"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        private void DataToExcel(OrderTradeReport orderTradeReport, string path, string fileName)
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            ICellStyle rowStyle = workbook.CreateCellStyle();//设置一个共用的CellStyle,必须放在循环外面，否则会出现错误：The maximum number of cell styles was exceeded. You can define up to 4000 styles in a .xls workbook

            #region 设置Excel表格标题
            IRow headerRow = worksheet.CreateRow(0);
            int headerRowIndex = 0;
            headerRow.CreateCell(headerRowIndex++).SetCellValue("日期");//0
            headerRow.CreateCell(headerRowIndex++).SetCellValue("下单笔数");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("付款笔数");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("下单金额");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("付款金额");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("转换率");

            #endregion
            var index = 1;
            for (int i = 0; i < orderTradeReport.Dates.Count(); i++)
            {
                int cellIndex = 0;
                var dataRow = worksheet.CreateRow(index);
                dataRow.CreateCell(cellIndex++).SetCellValue(orderTradeReport.Dates[i]);
                dataRow.CreateCell(cellIndex++).SetCellValue(orderTradeReport.Orders[i]);
                dataRow.CreateCell(cellIndex++).SetCellValue(orderTradeReport.PayOrders[i]);
                dataRow.CreateCell(cellIndex++).SetCellValue(orderTradeReport.OrderAmounts[i]+"");
                dataRow.CreateCell(cellIndex++).SetCellValue(orderTradeReport.Amounts[i]+"");
                dataRow.CreateCell(cellIndex++).SetCellValue(orderTradeReport.Percents[i]);
                index++;
            }
            


            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }

        /// <summary>
        /// 获取导出数据
        /// </summary>
        /// <param name="shopReportSearch"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        private OrderTradeReport GetTradeReportExportData(ShopReportSearch search)
        {
            using (var work = new OrderUnitOfWork())
            {
                var orderTradeReport = new OrderTradeReport();
                var predicate = PredicateBuilder.True<Order>();
                predicate = predicate.And(r => r.MallID == search.MallID && r.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (search.StartTime.HasValue)
                {
                    predicate = predicate.And(r => r.CreateTime > search.StartTime.Value);
                }
                if (search.EndTime.HasValue)
                {
                    var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                    predicate = predicate.And(r => r.CreateTime <= time);
                }
                var query = work.Set<Order>().AsNoTracking().AsExpandable().Where(predicate);
                var orders = query.Select(r => new
                {
                    UID = r.UID,
                    TotalPrice = r.TotalPrice,
                    OrderStatus = r.OrderStatus,
                    PostFee=r.PostFee,
                    Date = r.CreateTime
                }).ToList();
                for (int i = 0; i <= (search.EndTime.Value - search.StartTime.Value).TotalDays; i++)
                {
                    var dateStr = search.StartTime.Value.AddDays(i).ToString("yyyy-MM-dd");
                    var dayOrders = orders.Where(r => r.Date.ToString("yyyy-MM-dd") == dateStr).ToList();
                    var dayPayOrders = dayOrders.Where(r => payOrderStatuses.Contains(r.OrderStatus)).ToList();
                    var dayOrderCount = dayOrders.Count;
                    var dayPayOrderCount = dayPayOrders.Count;
                    var percent = dayOrderCount==0?0: Math.Round(((float)dayPayOrderCount / (float)dayOrderCount) * 100, 2);
                    var amounts = dayPayOrders.Sum(r => r.TotalPrice+ r.PostFee);
                    var orderAmounts = dayOrders.Sum(r => r.TotalPrice + r.PostFee);
                    orderTradeReport.Dates.Add(dateStr);
                    orderTradeReport.Orders.Add(dayOrderCount);
                    orderTradeReport.PayOrders.Add(dayPayOrderCount);
                    orderTradeReport.Percents.Add(percent);
                    orderTradeReport.Amounts.Add(amounts);
                    orderTradeReport.OrderAmounts.Add(orderAmounts);

                }

                return orderTradeReport;
            }
        }

    }
}
