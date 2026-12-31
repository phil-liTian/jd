using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.MP.Business;
using Mc.InvoiceCenter.MP.WebSite.Filter;
using Mc.InvoiceCenter.MP.WebSite.Util;
using Mc.InvoiceCenter.MP.WebSite.ViewModel;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.InvoiceCenter.MP.WebSite.Controllers
{
    public class OrderController : BaseController
    {
        #region 订单列表
        /// <summary>
        /// 配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.InvoiceOrderList)]
        public ActionResult List(long mallID, string invOrderNo = "")
        {
            ViewBag.mallID = mallID;
            ViewBag.InvOrderNo = invOrderNo;
            return View();
        }
        [CheckPermission(PermissionList.InvoiceOrderList)]
        public async Task<ActionResult> ListView(OrderSearchModel search)
        {
            var tuple = await InvoiceOrderBusiness.GetInvoiceOrderList(search.MallID, search.BusinessOrderNo, search.BusinessType, search.RatNo,
                search.Buyer, search.StartTime, search.EndTime, search.InvoiceOrderNo, search.InvoiceStatus, search.pageIndex, search.pageSize, search.OrderNo);
            var pager = new Pager().GetJumperForAjax(search.pageIndex, search.pageSize, (int)tuple.Item1, search.jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item2);
        }
        [CheckPermission(PermissionList.InvoiceOrderList)]
        public async Task<JsonResult> ExportOrders(OrderSearchModel search)
        {
            try
            {

                var tuple = await InvoiceOrderBusiness.GetInvoiceOrderListNoPage(search.MallID, search.BusinessOrderNo, search.BusinessType, search.RatNo, search.Buyer, search.StartTime, search.EndTime, search.InvoiceOrderNo, search.InvoiceStatus, search.OrderNo);
                if (tuple.Item1 == 0)
                {
                    return JsonResult(new
                    {
                        Code = 0,
                        Message = "没有可以导出的数据"
                    });
                }
                var memoryStream = GetInvoiceOrderDataTable(tuple.Item2).ExportExcel();

                var getExport = await Mc.Mall.Client.APIClient.GetInstance.GetExcel(new Mall.Service.ContractModel.Export.GetExportExcelRequest()
                {
                    ExportExcelType = 903,
                });
                long downloadID = 0;
                if (getExport.Code == 1 && getExport.Data != null)
                {
                    downloadID = getExport.Data.ID;
                }
                else
                {
                    Mall.Service.ContractModel.Export.AddExportExcelRequest request = new Mall.Service.ContractModel.Export.AddExportExcelRequest()
                    {
                        MallID = search.MallID,
                        UserID = Identity.CMSUser.ID,
                        ExportExcelType = 903,
                        FilterExp = search.ToJson()
                    };
                    // 下载中心添加一条记录
                    var result = await Mc.Mall.Client.APIClient.GetInstance.AddExcel(request);
                    if (result.Code != 1)
                    {
                        return JsonResult(new
                        {
                            Code = result.Code,
                            Message = result.Message
                        });
                    }
                    downloadID = result.Data;
                }

                var filename = string.Format("开票单记录_{1}_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmssfff"), search.MallID);
                string path = AppDomain.CurrentDomain.BaseDirectory + "//invoiceorders";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                path = path + "//" + filename;
                using (MemoryStream stream = new MemoryStream(memoryStream.ToArray()))
                {
                    using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        stream.WriteTo(fileStream);
                    }
                }
                var Upload = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(CommonBLL.UploadBasePath, "public", path);
                if (!string.IsNullOrWhiteSpace(Upload.Item1))
                {
                    return JsonResult(new
                    {
                        Code = 0,
                        Message = Upload.Item1
                    });
                }
                System.IO.File.Delete(path);
                var url = Upload.Item2 + "?alias=" + HttpUtility.UrlEncode(filename);
                var updateExcel = await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                {
                    ID = downloadID,
                    Url = url,
                    Status = Mall.Enum.ExportExcelStatus.ExportSuccess,
                    Desc = ""
                });
                if (updateExcel.Code != 1)
                {
                    return JsonResult(new
                    {
                        Code = updateExcel.Code,
                        Message = updateExcel.Message
                    });
                }
                return JsonResult(new
                {
                    Code = 1,
                    Message = "下载成功，请稍后至下载中心查看!"
                });
            }
            catch (Exception ex)
            {
                return JsonResult(new
                {
                    Code = 500,
                    Message = ex.Message
                });
            }
        }

        public static DataTable GetInvoiceOrderDataTable(List<InvoiceOrder> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("发票中心订单号", typeof(string));
            dt.Columns.Add("业务开票单号", typeof(string));
            dt.Columns.Add("业务订单号", typeof(string));
            dt.Columns.Add("合并开票订单数", typeof(string));
            dt.Columns.Add("开票业务", typeof(string));
            dt.Columns.Add("合计开票金额(元)", typeof(string));
            dt.Columns.Add("开票项目", typeof(string));
            dt.Columns.Add("开票类型", typeof(string));
            dt.Columns.Add("开票抬头", typeof(string));
            dt.Columns.Add("税号", typeof(string));
            dt.Columns.Add("微信插票状态", typeof(string));
            dt.Columns.Add("邮箱发送状态", typeof(string));
            dt.Columns.Add("开票状态", typeof(string));
            dt.Columns.Add("开票单创建时间", typeof(string));
            dt.Columns.Add("开票时间", typeof(string));

            dt.Columns.Add("发票文件", typeof(string));
            //dt.Columns.Add("发票号码", typeof(string));
            //dt.Columns.Add("发票代码", typeof(string));
            //dt.Columns.Add("发票校验码", typeof(string));
            //dt.Columns.Add("发票抬头", typeof(string));
            //dt.Columns.Add("开票人税号", typeof(string));
            //dt.Columns.Add("开票人手机号", typeof(string));
            //dt.Columns.Add("开票人邮箱", typeof(string));
            //dt.Columns.Add("发票文件", typeof(string));
            //dt.Columns.Add("税率", typeof(string));
            //dt.Columns.Add("申请人手机号", typeof(string));

            if (list != null)
            {
                foreach (var order in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["发票中心订单号"] = order.InvoiceOrderNo;
                    dr["业务开票单号"] = order.BusinessOrderNo;
                    dr["业务订单号"] = string.Join(",", order.OrderList.Select(s => s.OrderNo));
                    dr["合并开票订单数"] = order.OrderNum;
                    dr["开票业务"] = order.BusinessType.GetDesc();
                    dr["合计开票金额(元)"] = ((decimal)order.InvoiceAmount / 100).ToString("F2");
                    dr["开票项目"] = order.ProjectList.FirstOrDefault().spmc;
                    dr["开票类型"] = order.InvoiceType.GetDesc();
                    dr["开票抬头"] = order.Purchaser?.InvoiceTitle;
                    dr["税号"] = order.Purchaser?.TaxPayerNo;
                    dr["微信插票状态"] = order.WxCardStatus.GetDesc();
                    dr["邮箱发送状态"] = order.EmailStatus.GetDesc();
                    dr["开票状态"] = order.InvoiceStatus.GetDesc();
                    dr["开票单创建时间"] = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["开票时间"] = order.InvoiceTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["发票文件"] = order.InvoiceUrl;
                    
                    //if (order.InvoiceStatus == InvoiceStatus.InvoiceSuccess)
                    //{
                    //    if (order.InvoiceDetail != null)
                    //    {
                    //        dr["发票号码"] = order.InvoiceDetail?.InvoiceNo;
                    //        dr["发票代码"] = order.InvoiceDetail?.InvoiceCode;
                    //        dr["发票校验码"] = order.InvoiceDetail?.InvoiceCheckCode;
                    //    }
                    //    dr["开票人手机号"] = order.Purchaser?.Phone;
                    //    dr["发票抬头"] = order.Purchaser?.InvoiceTitle;
                    //    dr["开票人税号"] = order.Purchaser?.TaxPayerNo;
                    //    dr["开票人邮箱"] = order.Email;
                    //    dr["税率"] = order.ProjectList?.FirstOrDefault()?.slv.ToString("F3");
                    //    dr["发票文件"] = order.InvoiceUrl;
                    //}
                    //if (order.UID > 0)
                    //{
                    //    var request = (HttpWebRequest)WebRequest.Create("https://m.mallcoo.cn/api/custom/common/GetUserInfoByMobile");
                    //    request.Method = "POST";
                    //    request.ContentType = "application/json";

                    //    var up = new {
                    //        MallID = order.MallID,
                    //        UID = order.UID
                    //    };
                    //    byte[] data = System.Text.Encoding.UTF8.GetBytes(Newtonsoft.Json.JsonConvert.SerializeObject(up));
                    //    Stream newStream = request.GetRequestStream();
                    //    newStream.Write(data, 0, data.Length);
                    //    newStream.Close();
                    //    var response = (HttpWebResponse)request.GetResponse();
                    //    var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                    //    var userRS = Newtonsoft.Json.JsonConvert.DeserializeObject<GetUserResult>(responseString);
                    //    if (userRS != null && userRS.m == 1 && userRS.d != null)
                    //    {
                    //        dr["申请人手机号"] = userRS.d.Mobile;
                    //    }
                    //}

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// 日志
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public async Task<ActionResult> LogView(long oid)
        {
            var logs = await InvoiceOrderBusiness.GetOrderLogList(oid);
            return View(logs);
        }

        /// <summary>
        /// 日志
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public async Task<ActionResult> Reject(long MallID, long oid)
        {
            await InvoiceOrderBusiness.ChangeOrderStatus(MallID, oid, Enum.InvoiceStatus.InvoiceFail);
            return Content("Success");
        }

        /// <summary>
        /// 更新开票单状态
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<JsonResult> RefreshMonthOrders(long mid)
        {
            // 直接修改开票时间及重试次数
            await invoiceOrderRepo.FindOneAndUpdateAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceOrderNo == "inv134B30A1029610003707"),
                    InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, InvoiceStatus.InvoiceOpening));
            var orderlist = await InvoiceOrderBusiness.GetMonthOpeningOrders(mid);
            if (orderlist != null && orderlist.Any())
            {
                foreach (var order in orderlist)
                {
                    try
                    {
                        await getInvoicePDF(order);
                    }
                    catch (Exception ex)
                    {
                        await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString());
                    }
                }
                return JsonResult(new { Code = 1, Meg = "订单状态更新完成!" });
            }
            return JsonResult(new { Code = 0, Meg = "未找到订单信息!" });
        }
        #endregion

        #region 重新获取发票PDF

        public static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        public static async Task<ResponseModel<string>> getInvoicePDF(InvoiceOrder order)
        {
            try
            {
                if (order.Platform == InvoicePlatform.PT || order.Platform == InvoicePlatform.PTAEI)
                {
                    return await getInvoicePDFIsFilePT(order);
                }
                else if (order.Platform == InvoicePlatform.BW)
                {
                    return await getInvoicePDFIsFile(order);
                }
                else if (order.Platform == InvoicePlatform.HXSH || order.Platform == InvoicePlatform.BWCloud_Local)
                {
                    return await getInvoiceDetails(order);
                }
                else if (order.Platform == InvoicePlatform.BWCloud || order.Platform == InvoicePlatform.ZSUKEY)
                {
                    return await getInvoicePDFFileBWCloud(order);
                }
                else
                {
                    return await getInvoicePDFIsUrl(order);
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel<string>()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        private static async Task<ResponseModel<string>> getInvoiceDetails(InvoiceOrder order)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            try
            {
                var invoceConfig = await InvoiceConfigBusiness.GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
                    return response;
                }
                var queryInvoiceParam = new GetBillRequest
                {
                    appId = invoceConfig.Account,
                    appSecret = invoceConfig.Secret,
                    saltValue = invoceConfig.SaltValue,
                    mid = order.MallID,
                    Nsrsbh = order.SalesTaxNo,
                    OrderNo = order.InvoiceOrderNo,
                    InvoiceID = order.InvoiceID,
                    devAppKey = invoceConfig.Company.DevAppKey,
                    devAppSecret = invoceConfig.Company.DevAppSecret
                };
                var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetBillInfo",
                    Args = new List<string> { queryInvoiceParam.ToJson() }
                })).ConfigureAwait(false);
                if (invoiceResult.Code != 1)
                {
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                }
                var bill = invoiceResult.Data.ToObject<Bill>();
                if (bill == null)
                {
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                }
                InvoiceDetail detail = new InvoiceDetail()
                {
                    InvoiceNo = bill.fphm,
                    InvoiceCode = bill.fpdm
                };
                if (bill.FileType == FileTypeEnum.PDFFileUrl)
                {
                    order.InvoiceUrl = bill.url;
                    order.HasInvoiceUrl = true;
                }
                if (bill.FileType == FileTypeEnum.PDFFileBase64)
                {
                    order.InvoiceUrl = await uploadPDF(order, bill.FileContent);
                    order.HasInvoiceUrl = true;
                }
                if (string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    order.HasInvoiceUrl = false;
                }
                else
                {
                    order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                }
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceUrl, order.InvoiceUrl).Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl).Set(s => s.InvoiceTime, bill.kprq).Set(s => s.InvoiceDetail, detail);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                if (!string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess);
                }
                response.Code = string.IsNullOrWhiteSpace(order.InvoiceUrl) ? 0 : 1;
                response.Data = order.InvoiceUrl;
                return response;
            }
            catch (Exception ex)
            {
                await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.Message, "SendEmail");
                return new ResponseModel<string>()
                {
                    Code = 500
                };
            }
        }

        private static async Task<ResponseModel<string>> getInvoicePDFFileBWCloud(InvoiceOrder order)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            try
            {
                var invoceConfig = await InvoiceConfigBusiness.GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                // 查询PDF文件
                var queryInvoiceParam = new GetBillRequest
                {
                    appId = invoceConfig.Account,
                    appSecret = invoceConfig.Secret,
                    saltValue = invoceConfig.SaltValue,
                    mid = order.MallID,
                    Nsrsbh = order.SalesTaxNo,
                    OrderNo = order.InvoiceOrderNo,
                    InvoiceID = order.InvoiceID,
                    devAppKey = invoceConfig.Company.DevAppKey,
                    devAppSecret = invoceConfig.Company.DevAppSecret
                };
                var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetBillInfo",
                    Args = new List<string> { queryInvoiceParam.ToJson() }
                })).ConfigureAwait(false);
                if (invoiceResult.Code != 1)
                {
                    response.Code = 0;
                    response.Message = invoiceResult.Message;
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                var bill = invoiceResult.Data.ToObject<Bill>();
                if (bill == null)
                {
                    response.Code = 0;
                    response.Message = invoiceResult.Message;
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                order.InvoiceUrl = bill.url;
                order.HasInvoiceUrl = true;
                if (string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    order.HasInvoiceUrl = false;
                }
                else
                {
                    order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                }
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceUrl, order.InvoiceUrl).Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                response.Code = string.IsNullOrWhiteSpace(order.InvoiceUrl) ? 0 : 1;
                response.Data = order.InvoiceUrl;
                return response;
            }
            catch (Exception ex)
            {
                await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.Message);
                return new ResponseModel<string>()
                {
                    Code = 500
                };
            }
        }

        /// <summary>
        /// 中税|航信|百旺（上海）|百旺（江苏）
        /// </summary>
        private static async Task<ResponseModel<string>> getInvoicePDFIsUrl(InvoiceOrder order)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            try
            {
                var invoceConfig = await InvoiceConfigBusiness.GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                var queryParam = new QueryBillStatusRequest
                {
                    appId = invoceConfig.Account,
                    appSecret = invoceConfig.Secret,
                    id = order.InvoiceID,
                    mid = order.MallID,
                    Nsrsbh = order.SalesTaxNo,
                    OrderNo = order.InvoiceOrderNo
                };
                var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                var openResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetCreateBillStatus",
                    Args = new List<string> { queryParam.ToJson() }
                })).ConfigureAwait(false);
                if (openResult.Code != 1)
                {
                    if(openResult.Message.Contains("不提供自定义接口服务"))
                    {
                        // 直接修改开票时间及重试次数
                        await invoiceOrderRepo.FindOneAndUpdateAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID),
                                InvoiceOrderRepo.Update.Set(e => e.InvoiceTime, DateTime.Now)
                                .Set(e => e.RetryCount, 1));
                    }
                    else
                    {
                        await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    }
                    response.Code = 0;
                    response.Message = openResult.Message;
                    return response;
                }
                // 开票结果
                var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                if (statusRes.code == 3)
                {
                    // 开票成功
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, openResult.Data);
                    order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                    order.InvoiceDetail = new InvoiceDetail
                    {
                        InvoiceCode = statusRes.@object.fpdm,
                        InvoiceNo = statusRes.@object.fphm,
                        Drawer = statusRes.@object.kpr,
                        DrawerID = statusRes.@object.kprId
                    };
                    // 查询发票地址
                    var queryInvoiceParam = new GetBillRequest
                    {
                        appId = invoceConfig.Account,
                        appSecret = invoceConfig.Secret,
                        mid = order.MallID,
                        fpdm = statusRes.@object.fpdm,
                        fphm = statusRes.@object.fphm,
                        Nsrsbh = order.SalesTaxNo,
                        OrderNo = order.InvoiceOrderNo,
                        InvoiceID = order.InvoiceID
                    };

                    var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = client_mid,
                        Method = "GetBillInfo",
                        Args = new List<string> { queryInvoiceParam.ToJson() }
                    })).ConfigureAwait(false);
                    if (invoiceResult.Code != 1)
                    {
                        response.Code = 0;
                        response.Message = invoiceResult.Message;
                        await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                        return response;
                    }
                    var bill = invoiceResult.Data.ToObject<Bill>();
                    if (bill == null)
                    {
                        response.Code = 0;
                        response.Message = invoiceResult.Message;
                        await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                        return response;
                    }
                    order.InvoiceTime = bill.kprq;
                    order.InvoiceUrl = bill.url;
                }
                else if (statusRes.code == 6)
                {
                    response.Code = 0;
                    response.Message = InvoiceStatus.InvoiceFail.GetDesc();
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                order.HasInvoiceUrl = true;
                if (string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    order.HasInvoiceUrl = false;
                }
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, order.InvoiceTime)
                    .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                    .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                return new ResponseModel<string>()
                {
                    Code = string.IsNullOrWhiteSpace(order.InvoiceUrl) ? 0 : 1,
                    Data = order.InvoiceUrl
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel<string>()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 百旺（沪友）
        /// </summary>
        /// <returns></returns>
        private static async Task<ResponseModel<string>> getInvoicePDFIsFile(InvoiceOrder order)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            try
            {
                var invoceConfig = await InvoiceConfigBusiness.GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                // 查询发票开票状态
                var queryParam = new QueryBillStatusRequest
                {
                    appId = invoceConfig.Account,
                    appSecret = invoceConfig.Secret,
                    id = order.InvoiceID,
                    mid = order.MallID,
                    Nsrsbh = order.SalesTaxNo,
                    OrderNo = order.InvoiceOrderNo
                };
                var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                var openResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetCreateBillStatus",
                    Args = new List<string> { queryParam.ToJson() }
                })).ConfigureAwait(false);
                if (openResult.Code == 0)
                {
                    response.Code = 0;
                    response.Message = openResult.Message;
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;

                }
                else if (openResult.Code == -1)
                {
                    response.Code = 0;
                    response.Message = openResult.Message;
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                else
                {
                    // 开票结果
                    var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                    if (statusRes.code == 3)
                    {
                        // 开票成功
                        await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, openResult.Data);
                        order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                        order.InvoiceDetail = new InvoiceDetail
                        {
                            InvoiceCode = statusRes.@object.fpdm,
                            InvoiceNo = statusRes.@object.fphm,
                            Drawer = statusRes.@object.kpr,
                            DrawerID = statusRes.@object.kprId
                        };
                        // 查询发票地址
                        var queryInvoiceParam = new GetBillRequest
                        {
                            appId = invoceConfig.Account,
                            appSecret = invoceConfig.Secret,
                            mid = order.MallID,
                            fpdm = statusRes.@object.fpdm,
                            fphm = statusRes.@object.fphm,
                            Nsrsbh = order.SalesTaxNo,
                            OrderNo = order.InvoiceOrderNo,
                            InvoiceID = order.InvoiceID
                        };

                        var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = client_mid,
                            Method = "GetBillInfo",
                            Args = new List<string> { queryInvoiceParam.ToJson() }
                        })).ConfigureAwait(false);
                        if (invoiceResult.Code != 1)
                        {
                            response.Code = 0;
                            response.Message = invoiceResult.Message;
                            await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                            return response;
                        }
                        var bill = invoiceResult.Data.ToObject<Bill>();
                        if (!string.IsNullOrEmpty(bill.url) && (InvoicePlatform)invoceConfig.Platform == InvoicePlatform.BW)
                        {
                            // 百旺需要单独提取发票
                            var param = new
                            {
                                appId = invoceConfig.Account,
                                appSecret = invoceConfig.Secret,
                                mid = order.MallID,
                                pdfKey = bill.url
                            };
                            var pdf = await GetPdf(order, client_mid, param.ToJson());
                            order.InvoiceUrl = pdf;
                        }
                        order.InvoiceTime = bill.kprq;
                    }
                }
                order.HasInvoiceUrl = true;
                if (string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    order.HasInvoiceUrl = false;
                }
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, order.InvoiceTime)
                    .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                    .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                return new ResponseModel<string>()
                {
                    Code = string.IsNullOrWhiteSpace(order.InvoiceUrl) ? 0 : 1,
                    Data = order.InvoiceUrl
                };
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 票通
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task<ResponseModel<string>> getInvoicePDFIsFilePT(InvoiceOrder order)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            try
            {
                var invoceConfig = await InvoiceConfigBusiness.GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message);
                    return response;
                }
                var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                // 查询发票
                var queryInvoiceParam = new GetBillRequest
                {
                    mid = order.MallID,
                    Nsrsbh = order.SalesTaxNo,
                    OrderNo = order.InvoiceID,
                    InvoiceID = order.InvoiceID
                };
                var invoiceResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetBillInfo",
                    Args = new List<string> { queryInvoiceParam.ToJson() }
                })).ConfigureAwait(false);
                if (invoiceResult.Code != 1)
                {
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                    response.Code = 0;
                    response.Message = invoiceResult.Message;
                    return response;
                }
                var bill = invoiceResult.Data.ToObject<Bill>();
                if (!string.IsNullOrEmpty(bill.url))
                {
                    var pdf = await uploadPDF(order, bill.url);
                    order.InvoiceUrl = pdf;
                    order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                }
                order.InvoiceTime = bill.kprq;
                order.HasInvoiceUrl = true;
                if (string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    order.HasInvoiceUrl = false;
                }

                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceTime, order.InvoiceTime).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                    .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl).Set(e => e.InvoiceStatus, order.InvoiceStatus);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                response.Code = string.IsNullOrEmpty(order.InvoiceUrl) ? 0 : 1;
                response.Data = order.InvoiceUrl;
                return response;
            }
            catch (Exception ex)
            {
                await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString());
                response.Code = 0;
                response.Message = ex.Message;
                return response;
            }
        }

        private static async Task<string> GetPdf(InvoiceOrder order, long mid, string param)
        {
            try
            {
                var pdfResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = mid,
                    Method = "GetPDF",
                    Args = new List<string> { param }
                })).ConfigureAwait(false);
                if (pdfResult.Code != 1)
                {
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, pdfResult.Message);
                    return "";
                }
                return await uploadPDF(order, pdfResult.Data);
            }
            catch (Exception ex)
            {
                await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, ex.ToString());
            }
            return "";
        }

        private static async Task<string> uploadPDF(InvoiceOrder order, string pdfBase64)
        {
            try
            {
                var fileStreams = Convert.FromBase64String(pdfBase64);
                var filename = order.InvoiceOrderNo + "-" + Guid.NewGuid() + ".pdf";
                string path = AppDomain.CurrentDomain.BaseDirectory + "//invoice";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                path = path + "//" + filename;
                using (var mem = new MemoryStream(fileStreams))
                {
                    using (var file = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        mem.WriteTo(file);
                    }
                }
                // 上传至服务器
                var result = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(CommonBLL.UploadBasePath, "public", path);
                if (string.IsNullOrEmpty(result.Item1))
                {
                    System.IO.File.Delete(path);
                    var url = result.Item2;
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcSuccess, "上传发票pdf成功," + url);
                    return url;
                }
                else
                {
                    await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, result.Item1);
                }
            }
            catch (Exception ex)
            {
                await InvoiceOrderBusiness.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, ex.StackTrace);
            }
            return "";
        }
        #endregion
    }



    public class GetUserResult
    {
        public int m { get; set; }
        public D d { get; set; }
    }

    public class D
    {
        public int ID { get; set; }
        public string Mobile { get; set; }
    }
}