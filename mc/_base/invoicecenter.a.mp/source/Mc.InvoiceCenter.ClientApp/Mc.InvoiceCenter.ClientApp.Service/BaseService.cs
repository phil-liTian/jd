using Mc.CacheEntity;
using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Code;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.InvoiceCenter.ClientApp.Service.ExtensionUtil;
using MongoDB.Driver;
using Senparc.Weixin.CommonAPIs;
using Mc.InvoiceCenter.ClientApp.Service.Model;
using System.Net.Mail;
using Senparc.Weixin.Exceptions;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class BaseService
    {
        protected static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();
        protected static InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();
        private static InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        private static RedisCacheService redisCacheService = new RedisCacheService();

        protected static async Task<InvoiceConfig_CE> GetInvoiceConfig(long mallID, string busnumber, BusinessType businessType = BusinessType.ParkingLot)
        {
            var cache_key = InvoiceConfig_CE.GetKey(mallID, (int)businessType, string.IsNullOrEmpty(busnumber) ? "" : busnumber);
            var configModel = await redisCacheService.GetAsync<InvoiceConfig_CE>(cache_key);
            if (configModel == null)
            {
                var invoceConfig = new InvoiceConfig();
                if (string.IsNullOrWhiteSpace(busnumber))
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == mallID && e.Status == Status.Normal && e.BusinessType == businessType);
                }
                else
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == mallID && e.Status == Status.Normal && e.BusinessType == businessType && e.BusinessNumber == busnumber);
                }
                if (invoceConfig == null || string.IsNullOrEmpty(invoceConfig.SalesTaxNo))
                {
                    return null;
                }
                if (invoceConfig != null)
                {
                    var company = invoceConfig.Company;
                    if (company == null)
                    {
                        company = new TaxCompany();
                    }
                    configModel = new InvoiceConfig_CE
                    {
                        Account = invoceConfig.Account,
                        Secret = invoceConfig.Secret,
                        SaltValue = invoceConfig.SaltValue,
                        MallID = invoceConfig.MallID,
                        SalesTaxName = invoceConfig.SalesTaxName,
                        SalesTaxNo = invoceConfig.SalesTaxNo,
                        BusinessType = (int)invoceConfig.BusinessType,
                        Platform = (int)invoceConfig.Platform,
                        MaxInvoiceAmount = invoceConfig.MaxInvoiceAmount,
                        Address = company.Address,
                        BankNo = company.BankNo,
                        DeviceNo = company.DeviceNo,
                        LinkMan = company.LinkMan,
                        LinkMobile = company.LinkMobile,
                        IsTimeLimited = invoceConfig.IsTimeLimited,
                        TimeLimitedType = invoceConfig.TimeLimitedType,
                        TimeLimitedValue = invoceConfig.TimeLimitedValue,
                        TaxControlType = invoceConfig.Company.TaxControlType,
                        TaxControlUrl = invoceConfig.Company.TaxControlUrl,
                        InvoiceDesc = invoceConfig.InvoiceDesc,
                        Busnumber = invoceConfig.BusinessNumber,
                        KprName = company.SkrName,
                        SkrName = company.SkrName,
                        FhrName = company.FhrName,
                        InvoiceDeviceType = company.InvoiceDeviceType,
                        InvoiceTypeCode = company.InvoiceTypeCode,
                        TaxDiskNo = company.TaxDiskNo,
                        PreferentialMark = company.PreferentialMark,
                        DevAppKey = company.DevAppKey,
                        DevAppSecret = company.DevAppSecret,
                        InvoiceTerminalCode = company.InvoiceTerminalCode,
                        OpenRemark = invoceConfig.OpenRemark,
                        Remark = invoceConfig.Remark,
                        TaxVersion = invoceConfig.TaxVersion,
                        OrgCode = company.OrgCode
                    };
                    redisCacheService.Set<InvoiceConfig_CE>(cache_key, configModel, TimeSpan.FromMinutes(3));
                }
            }
            return configModel;
        }

        private static async Task AddInvoiceOrderLog(InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string op = "发票中心订单更新任务")
        {
            var log = new InvoiceOrderLog
            {
                InterfaceLog = thirdLog,
                LogEvent = evt,
                LogMsg = evt.GetDesc(),
                LogTime = DateTime.Now,
                Operator = order.UID.ToString(),
                OrderID = order.ID,
                OrderNo = order.InvoiceOrderNo,
                OrderTime = order.CreateTime
            };
            if (!string.IsNullOrEmpty(op))
            {
                log.Operator = op;
            }
            await invoiceOrderLogRepo.InsertAsync(log);
        }

        protected static List<InvoicePlatform> InvoicePlatformsGroup1 => new List<InvoicePlatform>()
        {
            InvoicePlatform.HXSH,
            InvoicePlatform.BWCloud,
            InvoicePlatform.ZSUKEY,
            InvoicePlatform.BWCloud_Local
        };

        protected static List<InvoicePlatform> InvoicePlatformsGroup2 => new List<InvoicePlatform>()
        {
            InvoicePlatform.ZS,
            InvoicePlatform.BWJS,
            InvoicePlatform.BWSH,
            InvoicePlatform.HX
        };

        protected async Task<List<InvoiceOrder>> GetInvoiceOrders_Hour()
        {
            return await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceOpening && e.InvoiceTime >= DateTime.Now.AddHours(-3) && e.InvoiceTime <= DateTime.Now.AddMinutes(-5)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 30);
        }

        protected async Task<List<InvoiceOrder>> GetInvoiceOrders_Week()
        {
            return await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceOpening && e.InvoiceTime >= DateTime.Now.AddHours(-3) && e.InvoiceTime <= DateTime.Now.AddDays(-7)), sort: InvoiceOrderRepo.Sort.Ascending(e => e.ID), limit: 30);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        protected async Task InvoiceOrdersModify(InvoiceOrder order)
        {
            try
            {
                if (order.Platform == InvoicePlatform.PT)
                {
                    await InvoiceOrderPlatform_PT(order);
                }
                else if (order.Platform == InvoicePlatform.BW)
                {
                    await InvoiceOrderPlatform_BW(order);
                }
                else if (InvoicePlatformsGroup1.Contains(order.Platform))
                {
                    await InvoiceDetail(order);
                }
                else if (InvoicePlatformsGroup2.Contains(order.Platform))
                {
                    await InvoiceOrderPlatform(order);
                }
                else
                {
                    await InvoiceOrderPlatform(order);
                }
            }
            catch (Exception ex)
            {

            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task InvoiceDetail(InvoiceOrder order)
        {
            try
            {
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, OrderLogEvent.InvalidInvoiceConfig.GetDesc());
                }
                var queryInvoiceParam = SetGetBillRequest(order, invoceConfig);
                var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                var invoiceResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetBillInfo",
                    Args = new List<string> { queryInvoiceParam.ToJson() }
                })).ConfigureAwait(false);
                if (invoiceResult.Code != 1)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                }
                var bill = invoiceResult.Data.ToObject<Bill>();
                if (bill == null)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                }
                InvoiceDetail detail = new InvoiceDetail()
                {
                    InvoiceNo = bill.fphm,
                    InvoiceCode = bill.fpdm
                };
                order.HasInvoiceUrl = true;
                if (bill.FileType == FileTypeEnum.PDFFileUrl)
                {
                    order.InvoiceUrl = bill.url;
                }
                if (bill.FileType == FileTypeEnum.PDFFileBase64)
                {
                    var tuple = await order.UploadPDFBase64(bill.FileContent);
                    if (tuple.Item1 == 1)
                    {
                        order.InvoiceUrl = tuple.Item2;
                    }
                    order.HasInvoiceUrl = true;
                }
                if (bill.FileType == FileTypeEnum.PDFFileDownload)
                {
                    var tuple = await order.DownloadAndUploadFile(bill.FileContent);
                    if (tuple.Item1 == 1)
                    {
                        order.InvoiceUrl = tuple.Item2;
                    }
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
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceUrl, order.InvoiceUrl).Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                if (order.InvoiceDetail == null || string.IsNullOrEmpty(order.InvoiceDetail.InvoiceNo) || string.IsNullOrEmpty(order.InvoiceDetail.InvoiceCode))
                {
                    updator = updator.Set(s => s.InvoiceDetail, detail);
                }
                if (bill.IsUsekprq)
                {
                    updator = updator.Set(s => s.InvoiceTime, bill.kprq);
                }
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                if (!string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess);
                }
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.Message);
            }
        }

        /// <summary>
        /// 中税|航信|百旺（上海）|百旺（江苏）
        /// 开票商
        /// </summary>
        private static async Task InvoiceOrderPlatform(InvoiceOrder order)
        {
            try
            {
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, OrderLogEvent.InvalidInvoiceConfig.GetDesc());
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
                var openResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetCreateBillStatus",
                    Args = new List<string> { queryParam.ToJson() }
                })).ConfigureAwait(false);
                if (openResult.Code != 1)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, openResult.Message);
                }
                // 开票结果
                var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                if (statusRes.code == 3)
                {
                    // 开票成功
                    await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, openResult.Data);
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

                    var invoiceResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = client_mid,
                        Method = "GetBillInfo",
                        Args = new List<string> { queryInvoiceParam.ToJson() }
                    })).ConfigureAwait(false);
                    if (invoiceResult.Code != 1)
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, invoiceResult.Message);
                    }
                    var bill = invoiceResult.Data.ToObject<Bill>();
                    if (bill == null)
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, invoiceResult.Message);
                    }
                    order.InvoiceTime = bill.kprq;
                    order.InvoiceUrl = bill.url;
                }
                else if (statusRes.code == 6)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, InvoiceStatus.InvoiceFail.GetDesc());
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
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 百旺（沪友）
        /// 开票商为百旺（沪友）的订单
        /// Platform=3
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task InvoiceOrderPlatform_BW(InvoiceOrder order)
        {
            try
            {
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, OrderLogEvent.InvalidInvoiceConfig.GetDesc());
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
                var openResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetCreateBillStatus",
                    Args = new List<string> { queryParam.ToJson() }
                })).ConfigureAwait(false);
                if (openResult.Code == 0)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, openResult.Message);
                }
                else if (openResult.Code == -1)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, openResult.Message);
                }
                else
                {
                    // 开票结果
                    var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                    if (statusRes.code == 3)
                    {
                        // 开票成功
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, openResult.Data);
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

                        var invoiceResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = client_mid,
                            Method = "GetBillInfo",
                            Args = new List<string> { queryInvoiceParam.ToJson() }
                        })).ConfigureAwait(false);
                        if (invoiceResult.Code != 1)
                        {
                            await AddInvoiceOrderLog(order, OrderLogEvent.Exception, invoiceResult.Message);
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
                            var pdf = await order.GetPdf(client_mid, param.ToJson());
                            if (pdf.Item1 == 1)
                            {
                                order.InvoiceUrl = pdf.Item2;
                            }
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
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// 票通
        /// 开票商为票通的订单
        /// Platform=2
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task InvoiceOrderPlatform_PT(InvoiceOrder order)
        {
            try
            {
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, OrderLogEvent.InvalidInvoiceConfig.GetDesc());
                }
                var client_mid = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform];
                // 查询发票
                var queryInvoiceParam = SetGetBillRequest(order, invoceConfig);
                var invoiceResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = client_mid,
                    Method = "GetBillInfo",
                    Args = new List<string> { queryInvoiceParam.ToJson() }
                })).ConfigureAwait(false);
                if (invoiceResult.Code != 1)
                {
                    await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message);
                }
                var bill = invoiceResult.Data.ToObject<Bill>();
                if (!string.IsNullOrEmpty(bill.url))
                {
                    var pdf = await order.UploadPDFBase64(bill.url);
                    if (pdf.Item1 == 1)
                    {
                        order.InvoiceUrl = pdf.Item2;
                    }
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
            }
            catch (Exception)
            {

            }
        }

        private static GetBillRequest SetGetBillRequest(InvoiceOrder order, InvoiceConfig_CE invoceConfig)
        {
            var request = new GetBillRequest
            {
                mid = order.MallID,
                appId = invoceConfig.Account,
                appSecret = invoceConfig.Secret,
                saltValue = invoceConfig.SaltValue,
                Nsrsbh = order.SalesTaxNo,
                OrderNo = order.InvoiceOrderNo,
                InvoiceID = order.InvoiceID,
                devAppKey = invoceConfig.DevAppKey,
                devAppSecret = invoceConfig.DevAppSecret
            };
            return request;
        }

        /// <summary>
        /// 发邮件或者微信插卡
        /// </summary>
        /// <returns></returns>
        public async Task SendEmailAndWxCard()
        {
            // 1.查询待发送邮件或者待插卡的订单
            var dealOrderList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceSuccess && (e.EmailStatus == EmailStatus.ToBeSent || e.WxCardStatus == WeChatCardStatus.InsertingCard)),
                sort: InvoiceOrderRepo.Sort.Descending(e => e.ID), limit: 30);
            if (dealOrderList.Count == 0)
            {
                return;
            }
            var mallList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mall.Service.ContractModel.GetMallListRequest
            {
                MallIDList = dealOrderList.Select(e => e.MallID).ToList(),
                PageIndex = 1,
                PageSize = 30
            });
            foreach (var order in dealOrderList)
            {

                if (!string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    if (order.EmailStatus == EmailStatus.ToBeSent)
                    {
                        await SendEmail(order, mallList.Data.FirstOrDefault(e => e.MallID == order.MallID).MallName);
                    }

                    if (order.WxCardStatus == WeChatCardStatus.InsertingCard)
                    {
                        await WeChatCard(order);
                    }

                    //if (order.SMSStatus == SMSStatus.BeenSent)
                    //{
                    //    SMS(order);
                    //}

                    //if (order.AliCardStatus == AliCardStatus.InsertingCard && order.AliCardDetail != null && !string.IsNullOrEmpty(order.AliCardDetail.UserID))
                    //{
                    //    await AliCard(order);
                    //}
                }

            }
        }

        private async Task AliCard(InvoiceOrder order)
        {
            var invoiceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
            if (invoiceConfig == null)
            {
                return;
            }
            var jsonData = new
            {
                m_short_name = "",
                sub_m_short_name = "",
                invoice_info = new
                {
                    user_id = order.AliCardDetail.UserID,
                    out_invoice_id = order.InvoiceOrderNo,
                    file_download_url = order.InvoiceUrl,
                    file_download_type = invoiceConfig.Platform != 9 ? "PDF" : "JPG"
                }
            }.ToJson();
            var response = await Mc.OPService.Client.APIClient.GetInstance.InvoiceSyncSimpleSendAsync(new OPService.ContractModel.Ali.AliRequest()
            {
                MallID = order.MallID,
                PlatForm = OPService.Enum.PlatForm.Ali,
                BizContent = jsonData
            });
            order.AliCardStatus = AliCardStatus.InsertFail;
            if (response.Code == OPService.Code.CodeEnum.Success)
            {
                order.AliCardStatus = AliCardStatus.InsertedCard;
            }
            await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.AliCardStatus, order.AliCardStatus).Set(s => s.AliCardDetail, order.AliCardDetail));
            await CommonUtil.AddInvoiceOrderLog(order, order.AliCardStatus == AliCardStatus.InsertedCard ? OrderLogEvent.InsertInvoiceToAliPaySuccess : OrderLogEvent.InsertInvoiceToAliPayFail, response.Message, op: "支付宝插卡服务");

        }

        private void SMS(InvoiceOrder order)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="mall"></param>
        /// <returns></returns>
        private async Task SendEmail(InvoiceOrder order, string mall)
        {
            if (string.IsNullOrEmpty(order.Email))
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SendEmailFail_NotEmail, op: "发送邮件服务");
                await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.EmailStatus, EmailStatus.SendFail));
                return;
            }
            var mailTos = new string[] { order.Email };
            try
            {
                var mailBody = "<p style='text-align: center;'><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 32px;'>您申请的电子发票已开出</span></p>";
                mailBody += "<p style='text-align: center;'><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 15px;'>请点击下方链接查看并核对发票明细</span><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 16px;'><br/></span></p>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span></p>";
                mailBody += "<hr/><span style='font-size: 20px;font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: 30px; background-color: rgb(255, 255, 255);'>尊敬的" + mall + "用户:</span>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>感谢您使用" + mall + "开票业务，查看发票对应的开票内容请单击下方“点我查看/下载发票”。</span></p><br/>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'><a href='" + order.InvoiceUrl + "' class='' style='font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;'>点我查看/下载发票</a></span></p>";
                //await SendEmail("invoicecenter@mallcoo.cn", mailTos, null, $"{mall}电子发票", mailBody, "Fapiaozhongxin123",
                //    "smtp.exmail.qq.com", true, order.InvoiceUrl);
                await SendEmailByMc( mailTos,$"{mall}电子发票", mailBody);
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SendEmailSuccess, op: "发送邮件服务");
                await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.EmailStatus, EmailStatus.BeenSent));
            }
            catch (Exception ex)
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SendEmailFail, ex.ToString(), op: "发送邮件服务");
                await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.EmailStatus, EmailStatus.SendFail));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task WeChatCard(InvoiceOrder order)
        {
            try
            {
                var flag = await WxInsertCardService(order);
                // 插卡成功
                if (flag)
                {
                    order.WxCardStatus = WeChatCardStatus.InsertedCard;
                }
                else
                {
                    order.WxCardStatus = WeChatCardStatus.InsertFail;
                }
            }
            catch (Exception ex)
            {
                order.WxCardStatus = WeChatCardStatus.InsertFail;
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.Message, op: "发票插卡服务");
            }

            await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.WxCardStatus, order.WxCardStatus)
                        .Set(e => e.WxCardDetail, order.WxCardDetail));
        }

        /// <summary>
        /// 上传发票
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<bool> WxInsertCardService(InvoiceOrder order)
        {
            var appID = await Mc.OPService.Client.APIClient.GetInstance.GetMPAppIDAsync(new OPService.ContractModel.MPConfigRequest
            {
                MallID = order.MallID,
                PlatForm = OPService.Enum.PlatForm.WeiXin
            });
            if (appID.Code == OPService.Code.CodeEnum.Success)
            {
                var accessToken = await OPService.Client.APIClient.GetInstance.GetAccessTokenAsync(new OPService.ContractModel.AccessTokenRequest
                {
                    MallID = order.MallID,
                });
                if (accessToken.Code == OPService.Code.CodeEnum.Success)
                {
                    try
                    {
                        return await InsertInvoiceToWx(order, accessToken.Data, appID.Data);
                    }
                    catch (Exception ex)
                    {
                        await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToWxFail, ex.Message, op: "上传发票至微信服务器服务");
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 微信插卡
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertInvoiceToWx(InvoiceOrder order, string accessToken, string appID)
        {
            var s_media_id = string.Empty;
            var config = new InvoiceConfig();
            if (string.IsNullOrWhiteSpace(order.BusinessNumber))
            {
                config = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == order.MallID && e.Status == Status.Normal && e.BusinessType == order.BusinessType);
            }
            else
            {
                config = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == order.MallID && e.Status == Status.Normal && e.BusinessType == order.BusinessType && e.BusinessNumber == order.BusinessNumber);
            }
            if (config == null)
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InvalidInvoiceConfig, op: "发票插卡服务");
                return false;
            }
            if (config.WxInvoiceConfig == null || config.WxInvoiceConfig.AppID != appID)
            {
                config.WxInvoiceConfig = new WxInvoiceConfig
                {
                    AppID = appID
                };
            }
            // 判断微信开票平台标识
            if (string.IsNullOrEmpty(config.WxInvoiceConfig.S_pappid))
            {
                var S_pappid_Res = CommonJsonSend.Send<Model.S_pappidRes>(accessToken, "https://api.weixin.qq.com/card/invoice/seturl?access_token={0}", new { });
                if (S_pappid_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.GetWxInvoiceS_PappidFail, S_pappid_Res.ToJson(), op: "发票插卡服务");
                    // 失败
                    return false;
                }
                config.WxInvoiceConfig.S_pappid = S_pappid_Res.invoice_url.Substring(S_pappid_Res.invoice_url.IndexOf("s_pappid=") + 9);
            }
            // 设置商户联系方式
            if (!config.WxInvoiceConfig.IsSetContract)
            {
                var param = new
                {
                    contact = new
                    {
                        time_out = 3600,
                        phone = config.SalesTaxPhone
                    }
                };
                var contract_Res = CommonJsonSend.Send<BaseResponse>(accessToken, "https://api.weixin.qq.com/card/invoice/setbizattr?action=set_contact&access_token={0}", param);
                if (contract_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SetWxContractFail, contract_Res.ToJson(), op: "发票插卡服务");
                    return false;
                }
                config.WxInvoiceConfig.IsSetContract = true;
            }

            var uploadPdfRes = await UploadMediaUtil.UploadMedia<UploadPdfRes>(string.Format("https://api.weixin.qq.com/card/invoice/platform/setpdf?access_token={0}", accessToken), order.InvoiceUrl);
            if (uploadPdfRes.errcode == 0)//成功
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToWxSuccess, uploadPdfRes.s_media_id + "---" + order.InvoiceUrl, op: "上传发票至微信服务器服务");
                // 文件ID
                s_media_id = uploadPdfRes.s_media_id;
            }
            else
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToWxFail, uploadPdfRes.ToJson(), op: "上传发票至微信服务器服务");
                return false;
            }

            // 创建开票模板ID
            if (string.IsNullOrEmpty(config.WxInvoiceConfig.WxInvoiceTemplateID))
            {
                var mallInfoRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                {
                    MallID = order.MallID
                });
                if (mallInfoRes.Code == 0)
                {
                    return false;
                }

                // 上传商家logo素材
                var uploadRes = await UploadMediaUtil.UploadMedia<UploadImageRes>(string.Format("https://api.weixin.qq.com/cgi-bin/media/uploadimg?access_token={0}", accessToken), "http://i1.mallcoo.cn/sp_mall/55q3x3bf-ab6a-4cf7-b11b-3d001bec12e1.png", "application/octet-stream", "media");
                // 
                if (uploadRes.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadLogoFail, uploadRes.ToJson(), op: "发票插卡服务");
                    return false;
                }
                // 创建发票模板
                var template = new WxInvoiceTemplate
                {
                    invoice_info = new InvoiceInfo
                    {
                        payee = config.SalesTaxName,
                        type = "增值税普通发票",
                        base_info = new TemplateBaseInfo
                        {
                            logo_url = uploadRes.url,
                            title = config.SalesTaxShorter
                        }
                    }
                };
                var template_Res = CommonJsonSend.Send<TemplateRes>(accessToken, "https://api.weixin.qq.com/card/invoice/platform/createcard?access_token={0}", template);
                if (template_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.CreateInvoiceTemplateFail, template_Res.ToJson(), op: "发票插卡服务");
                    return false;
                }
                config.WxInvoiceConfig.WxInvoiceTemplateID = template_Res.card_id;
            }
            // 更新配置信息
            await invoiceConfigRepo.UpdateOneAsync(InvoiceConfigRepo.Filter.Where(e => e.ID == config.ID), InvoiceConfigRepo.Update.Set(e => e.WxInvoiceConfig, config.WxInvoiceConfig));

            var fee_without_taxs = (int)(order.ProjectList.Sum(e => e.je));
            var taxs = (int)(order.ProjectList.Sum(e => e.se));
            var wxInsertData = new WxInvoiceInsertModel
            {
                appid = appID,
                card_id = config.WxInvoiceConfig.WxInvoiceTemplateID,
                order_id = order.InvoiceOrderNo,
                card_ext = new CardExt
                {
                    nonce_str = Guid.NewGuid().ToString().Replace("-", ""),
                    user_card = new WxUserCard
                    {
                        invoice_user_data = new InvoiceUserData
                        {
                            billing_no = order.InvoiceDetail?.InvoiceCode,
                            billing_code = order.InvoiceDetail?.InvoiceNo,
                            check_code = order.InvoiceDetail?.InvoiceCheckCode ?? order.MallID + order.InvoiceDetail.InvoiceNo,
                            fee = order.InvoiceAmount,
                            s_pdf_media_id = s_media_id,
                            title = order.Purchaser.InvoiceTitle,
                            billing_time = GetTimeStampTen(order.InvoiceTime),
                            fee_without_tax = fee_without_taxs,
                            tax = taxs,
                            info = order.ProjectList.Select(f => new Produce
                            {
                                name = f.spmc,
                                num = f.sl,
                                price = (int)f.dj,
                                unit = f.dw
                            }).ToList(),
                            buyer_number = order.Purchaser.TaxPayerNo,
                            buyer_address_and_phone = order.Purchaser.Address,
                            buyer_bank_account = order.Purchaser.DepositBank + "" + order.Purchaser.BankAccount,
                            seller_number = order.SalesTaxNo,
                            seller_bank_account = order.SalesTaxName
                        }
                    }
                }
            };
            try
            {
                var inster_Res = CommonJsonSend.Send<InsertInvoiceRes>(accessToken, "https://api.weixin.qq.com/card/invoice/insert?access_token={0}", wxInsertData);
                if (inster_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InsertInvoiceToWxFail, inster_Res.ToJson(), op: "发票插卡服务");
                    return false;
                }
                order.WxCardDetail = new WeChatCardDetail
                {
                    OpenID = inster_Res.openid,
                    WxInvoiceCode = inster_Res.code,
                    WxInvoiceID = config.WxInvoiceConfig.WxInvoiceTemplateID
                };
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InsertInvoiceToWxSuccess, inster_Res.ToJson(), op: "发票插卡服务");
                return true;
            }
            catch (ErrorJsonResultException ex)
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InsertInvoiceToWxFail, ex.JsonResult.ToJson(), op: "发票插卡服务");
            }
            return false;
        }

        /// <summary> 
        /// 获取时间戳 10位
        /// </summary> 
        /// <returns></returns> 
        public static int GetTimeStampTen(DateTime current)
        {
            return (int)((current.ToUniversalTime().Ticks - 621355968000000000) / 10000000);
        }

        /// <summary>
        /// 邮件发送
        /// </summary>
        /// <param name="mailToArray"></param>
        /// <param name="mailSubject"></param>
        /// <param name="mailBody"></param>
        /// <returns></returns>
        public static async Task<bool> SendEmailByMc(string[] mailToArray, string mailSubject, string mailBody)
        {

            var ret = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 10000,
                Args = new List<string> { mailBody, "1", DataDict.EmailSenderID, mailSubject, mailToArray.FirstOrDefault() },
                Method = "SendEmail"
            });
            if (ret.Code == 1 && ret.Data != null && ret.Data.IsSuccess)
            {
                return true;
            }
            throw new Exception(ret.Data?.ExceptionMessage);
        }


        /// <summary>
        /// 邮件发送
        /// </summary>
        /// <param name="mailFrom"></param>
        /// <param name="mailToArray"></param>
        /// <param name="mailCcArray"></param>
        /// <param name="mailSubject"></param>
        /// <param name="mailBody"></param>
        /// <param name="mailPwd"></param>
        /// <param name="host"></param>
        /// <param name="isbodyHtml"></param>
        /// <param name="pdfPath"></param>
        /// <returns></returns>
        public static async Task<bool> SendEmail(string mailFrom, string[] mailToArray, string[] mailCcArray, string mailSubject, string mailBody, string mailPwd, string host, bool isbodyHtml, string pdfPath)
        {
            //使用指定的邮件地址初始化MailAddress实例
            MailAddress maddr = new MailAddress(mailFrom);
            //初始化MailMessage实例
            MailMessage myMail = new MailMessage();

            //向收件人地址集合添加邮件地址
            if (mailToArray != null)
            {
                for (int i = 0; i < mailToArray.Length; i++)
                {
                    myMail.To.Add(mailToArray[i].ToString());
                }
            }
            //向抄送收件人地址集合添加邮件地址
            if (mailCcArray != null)
            {
                for (int i = 0; i < mailCcArray.Length; i++)
                {
                    myMail.CC.Add(mailCcArray[i].ToString());
                }
            }
            //发件人地址
            myMail.From = maddr;
            //电子邮件的标题
            myMail.Subject = mailSubject;
            //电子邮件的主题内容使用的编码
            myMail.SubjectEncoding = Encoding.UTF8;
            //电子邮件正文
            myMail.Body = mailBody;
            //电子邮件正文的编码
            myMail.BodyEncoding = Encoding.UTF8;
            myMail.Priority = MailPriority.Normal;
            myMail.IsBodyHtml = isbodyHtml;
            //在有附件的情况下添加附件
            //try
            //{
            //    // 获取pdf流信息
            //    HttpWebRequest requestPdf = (HttpWebRequest)WebRequest.Create(pdfPath);
            //    var fileStream = (await requestPdf.GetResponseAsync()).GetResponseStream();
            //    Attachment attachFile = new Attachment(fileStream, Path.GetFileName(pdfPath), "application/pdf");
            //    myMail.Attachments.Add(attachFile);
            //}
            //catch (Exception err)
            //{
            //    throw new Exception("在添加附件时有错误:" + err);
            //}
            SmtpClient smtp = new SmtpClient(host, 587);
            smtp.UseDefaultCredentials = false;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            //指定发件人的邮件地址和密码以验证发件人身份
            smtp.Credentials = new System.Net.NetworkCredential(mailFrom, mailPwd);
            //设置SMTP邮件服务器
            smtp.EnableSsl = true;
            try
            {
                //将邮件发送到SMTP邮件服务器
                await smtp.SendMailAsync(myMail);
                return true;
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                Console.WriteLine("发送邮件失败，出错信息是：{0}", ex);
                throw ex;
            }
            finally
            {
                smtp.Dispose();
            }
        }
    }
}
