using Mc.CacheEntity;
using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.ClientApp.Service.ExtensionUtil;
using Mc.InvoiceCenter.Code;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class InvoiceService
    {
        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();
        private static InvoiceOrderLogRepo invoiceOrderLogRepo => RepositoryContainer.Resolve<InvoiceOrderLogRepo>();
        private static InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();
        private static RedisCacheService redisCacheService = new RedisCacheService();

        public async static Task ReConfigEmail()
        {
            await invoiceConfigRepo.UpdateManyAsync(e => !e.IsDel, Builders<InvoiceConfig>.Update.Set(e => e.Email, true));
        }

        /// <summary>
        /// 发票中心接口地址
        /// </summary>
        public static readonly string InvoiceCenter_ClientApp_API = ConfigurationManager.AppSettings["InvoiceCenter_ClientApp_API"];

        public static readonly string InvoiceCenter_WebSite = ConfigurationManager.AppSettings["InvoiceCenter_WebSite"];

        /// <summary>
        /// 查询开票配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryInvoiceConfigResponse> QueryInvoiceConfig(QueryInvoiceConfigRequest request)
        {
            try
            {
                QueryInvoiceConfigResponse response = new QueryInvoiceConfigResponse();
                var invoceConfig = new InvoiceConfig();
                if (string.IsNullOrWhiteSpace(request.Busnumber))
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == request.MallID && e.Status == Status.Normal && e.BusinessType == request.BusinessType);
                }
                else
                {
                    invoceConfig = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == request.MallID && e.Status == Status.Normal && e.BusinessType == request.BusinessType && e.BusinessNumber == request.Busnumber);
                }
                if (request.BusinessType == BusinessType.ParkingLot && !string.IsNullOrEmpty(request.Busnumber))
                {
                    if (invoceConfig == null)
                    {
                        response.Code = (int)InvoiceCenterCode.BillingNotSupported;
                        response.Message = InvoiceCenterCode.BillingNotSupported.GetDesc();
                        return response;
                    }
                }
                if (invoceConfig == null || string.IsNullOrEmpty(invoceConfig.SalesTaxName) || string.IsNullOrEmpty(invoceConfig.SalesTaxNo))
                {
                    response.Code = (int)InvoiceCenterCode.InvalidInviceConfig;
                    response.Message = InvoiceCenterCode.InvalidInviceConfig.GetDesc();
                    return response;
                }
                response.Data = new InvoiceConfigModel()
                {
                    Alipay = invoceConfig.Alipay,
                    Email = invoceConfig.Email,
                    SMS = invoceConfig.SMS,
                    WeChat = invoceConfig.WeChat
                };
                return response;
            }
            catch (Exception ex)
            {
                return new QueryInvoiceConfigResponse() { Code = 0, Message = ex.Message };
            }
        }

        public static async Task<ResponseModel<long>> ProOrderDeal(QueryInvoiceStatusRequest request)
        {
            var order = await invoiceOrderRepo.GetAsync(
                  Builders<InvoiceOrder>.Filter.Where(e => e.InvoiceStatus == InvoiceStatus.InvoiceSuccess && e.InvoiceOrderNo == request.InvoiceOrderNo));
            if (order != null)
            {
                UpdateDefinition<InvoiceOrder> updateInvoiceOrder = InvoiceOrderRepo.Update
                   .Set(f => f.InvoiceStatus, InvoiceStatus.InvoiceOpening)
                   .Set(f => f.RetryCount, 2);
                // 立即更新
                await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID),
                    updateInvoiceOrder);
            }

            return new ResponseModel<long>
            {
                Data = 0
            };
        }



        /// <summary>
        /// 创建发票订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<CreateInvoiceOrderResponse> CreateInvoiceOrder(CreateInvoiceOrderRequest request)
        {
            var response = new CreateInvoiceOrderResponse();
            if (request.ExpireMinutes <= 0)
            {
                response.Code = (int)InvoiceCenterCode.ExpireTime;
                response.Message = InvoiceCenterCode.ExpireTime.GetDesc();
                return response;
            }
            // 1.校验开票项目
            if (request.ProjectList == null || request.ProjectList.Count == 0)
            {
                response.Code = (int)InvoiceCenterCode.NotInvoiceProject;
                response.Message = InvoiceCenterCode.NotInvoiceProject.GetDesc();
                return response;
            }
            // 2.订单校验
            if (request.OrderList == null || request.OrderList.Count == 0)
            {
                response.Code = (int)InvoiceCenterCode.NotOrder;
                response.Message = InvoiceCenterCode.NotOrder.GetDesc();
                return response;
            }

            // 0.1 发票配置
            var invoceConfig = await GetInvoiceConfig(request.MallID, request.Busnumber, request.BusinessType);
            if (request.BusinessType == BusinessType.ParkingLot && !string.IsNullOrEmpty(request.Busnumber))
            {
                if (invoceConfig == null)
                {
                    response.Code = (int)InvoiceCenterCode.BillingNotSupported;
                    response.Message = InvoiceCenterCode.BillingNotSupported.GetDesc();
                    return response;
                }
            }
            if (invoceConfig == null || string.IsNullOrEmpty(invoceConfig.SalesTaxNo))
            {
                response.Code = (int)InvoiceCenterCode.InvalidInviceConfig;
                response.Message = InvoiceCenterCode.InvalidInviceConfig.GetDesc();
                return response;
            }

            //var payedNos = request.OrderList.Select(e => e.PayNo).ToList();
            //var isExist = await invoiceOrderRepo.ExistsAsync(e => e.MallID == request.MallID 
            //&& e.InvoiceStatus == InvoiceStatus.InvoiceSuccess && e.OrderList.Any(f => payedNos.Contains(f.PayNo)));
            //if (isExist)
            //{
            //    response.Code = (int)InvoiceCenterCode.ExistDealOrder;
            //    response.Message = InvoiceCenterCode.ExistDealOrder.GetDesc();
            //    return response;
            //}
            // 3.校验订单号
            var existInvoice = await invoiceOrderRepo.GetAsync(e => e.MallID == request.MallID &&
                e.InvoiceStatus != InvoiceStatus.PreOrderTimeout && e.InvoiceStatus != InvoiceStatus.InvoiceFail
             && e.BusinessOrderNo == request.BusinessOrderNo);
            var returnUrl = InvoiceCenter_WebSite;
            if (existInvoice != null)
            {
                if (existInvoice.InvoiceStatus == InvoiceStatus.PreOrderSuccess)
                {
                    returnUrl += $"{request.MallID}/Invoice/Apply?orderno={existInvoice.InvoiceOrderNo}";
                }
                else if (existInvoice.InvoiceStatus == InvoiceStatus.InvoiceSuccess || existInvoice.InvoiceStatus == InvoiceStatus.InvoiceOpening)
                {
                    returnUrl += $"{request.MallID}/Invoice/Detail?orderNo={existInvoice.InvoiceOrderNo}";
                }
                else if (existInvoice.InvoiceStatus == InvoiceStatus.InvoiceTimeout)
                {
                    response.Code = (int)InvoiceCenterCode.ExistBusinessOrderNo;
                    response.Message = InvoiceCenterCode.ExistBusinessOrderNo.GetDesc();
                    return response;
                }
                return new CreateInvoiceOrderResponse
                {
                    Code = 1,
                    Data = new CreateInvoiceOrderModel
                    {
                        InvoiceOrderNo = existInvoice.InvoiceOrderNo,
                        BusinessOrderNo = existInvoice.BusinessOrderNo,
                        ReturnUrl = returnUrl
                    }
                };
            }

            // 4.创建开发票订单
            var invoiceOrder = new InvoiceOrder
            {
                BusinessOrderNo = request.BusinessOrderNo,
                BusinessType = request.BusinessType,
                BusinessTypeName = request.BusinessType.GetDesc(),
                MallID = request.MallID,
                CreateTime = DateTime.Now,
                EmailStatus = EmailStatus.UnKnow,
                InvoiceAmount = request.InvoiceAmount,
                InvoiceStatus = InvoiceStatus.PreOrderSuccess,
                InvoiceType = InvoiceType.UnKnow,
                OrderNum = request.OrderNum,
                ReturnUrl = request.ReturnUrl,
                UserType = request.UserType,
                UID = request.UID,
                WxCardStatus = WeChatCardStatus.UnAuth,
                ExpireTime = DateTime.Now.AddMinutes(request.ExpireMinutes),
                OrderTime = request.OrderTime,
                OrderEndTime = request.OrderEndTime,
                BusinessNumber = request.Busnumber,
                RefId = request.RefID,
                AliCardStatus = AliCardStatus.UnAuth,
                AliCardDetail = new AliCardDetail(),
                SMSStatus = SMSStatus.UnKnow,
                ShopID = request.ShopID,
            };
            var platform = (InvoicePlatform)invoceConfig.Platform;
            invoiceOrder.Platform = platform;
            invoiceOrder.PlatformName = platform.GetDesc();

            // 发票订单号码
            invoiceOrder.InvoiceOrderNo = await GetTradeSerialNo(request.MallID);
            // 订单
            invoiceOrder.OrderList = Mc.Util.ModelConverter.ConvertObject<List<BusinessOrderModel>, List<BusinessOrder>>(request.OrderList);
            // 开票项目
            invoiceOrder.ProjectList = Mc.Util.ModelConverter.ConvertObject<List<InvoiceProjectModel>, List<InvoiceProject>>(request.ProjectList);

            //开票税额
            if (invoiceOrder.ProjectList != null)
            {
                foreach (var _project in invoiceOrder.ProjectList)
                {
                    if (_project.se == 0)
                    {
                        _project.se = (_project.je / (1 + _project.slv) * _project.slv);
                    }
                    //if (_project.dj == 0)
                    //{
                    //    _project.dj = _project.je / _project.sl;
                    //}
                }
            }
            //超过限额
            if ((invoceConfig.MaxInvoiceAmount * 100) < request.InvoiceAmount)
            {
                //response.Code = (int)InvoiceCenterCode.OutOfMaxInvoiceAmount;
                response.Code = (int)InvoiceCenterCode.OpeningOrderFail;
                response.Message = $"申请开票超过限额，上限{invoceConfig.MaxInvoiceAmount.ToString("F2")}元，请重新选择后提交。";
                return response;
            }
            //}

            //校验开票时间
            if (invoceConfig.IsTimeLimited)
            {
                var nowTime = DateTime.Now;
                if (invoceConfig.TimeLimitedType == 1)
                {
                    var ts = nowTime - request.OrderTime;
                    if (ts.TotalDays > invoceConfig.TimeLimitedValue.Value)
                    {
                        response.Code = (int)InvoiceCenterCode.OutOfInvoiceTimeLimited;
                        response.Message = $"仅支持为交易时间{invoceConfig.TimeLimitedValue}天内的订单开具发票，请核对时间后重试。";
                        return response;
                    }
                }
                else if (invoceConfig.TimeLimitedType == 2)
                {
                    var nowYear = nowTime.Year;
                    var nowMonth = nowTime.Month - 1;
                    var nowDay = invoceConfig.TimeLimitedValue;
                    if (nowMonth == 0)
                    {
                        nowYear--;
                        nowMonth = 12;
                    }
                    int dt = DateTime.DaysInMonth(nowYear, nowMonth);
                    if (dt - invoceConfig.TimeLimitedValue <= 0)
                    {
                        nowDay = dt;
                    }
                    var limitedTime = DateTime.Parse($"{nowYear}-{nowMonth}-{nowDay} 23:59:59");
                    if (request.OrderTime <= limitedTime)
                    {
                        response.Code = (int)InvoiceCenterCode.OutOfInvoiceTimeLimited;
                        response.Message = $"仅支持为上月{invoceConfig.TimeLimitedValue}号之后的订单开具发票，请核对时间后重试。";
                        return response;
                    }
                }
            }

            var filter = InvoiceOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.BusinessOrderNo == request.BusinessOrderNo);
            invoiceOrder = await invoiceOrderRepo.FindOneAndUpdateAsync(filter, invoiceOrder, true);
            // 日志
            await AddInvoiceOrderLog(invoiceOrder, OrderLogEvent.Create);
            response.Data = new CreateInvoiceOrderModel
            {
                BusinessOrderNo = request.BusinessOrderNo,
                InvoiceOrderNo = invoiceOrder.InvoiceOrderNo,
                ReturnUrl = returnUrl += $"{request.MallID}/Invoice/Apply?orderno={invoiceOrder.InvoiceOrderNo}"
            };
            return response;
        }



        /// <summary>
        /// 查询开票单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryInvoiceOrderResponse> QueryInvoiceOrder(QueryInvoiceOrderRequest request)
        {
            var response = new QueryInvoiceOrderResponse();
            // 1.查询
            var order = await invoiceOrderRepo.GetAsync(e => e.MallID == request.MallID /*&& e.UID == request.UID*/ && e.InvoiceOrderNo == request.InvoiceOrderNo);
            if (order == null)
            {
                response.Code = (int)InvoiceCenterCode.NotOrder;
                response.Message = InvoiceCenterCode.NotOrder.GetDesc();
                return response;
            }
            response.Data = new InvoiceOrderModel
            {
                InvoiceOrderNo = order.InvoiceOrderNo,
                BusinessOrderNo = order.BusinessOrderNo,
                BusinessType = order.BusinessType,
                BuyerTaxName = order.Purchaser?.InvoiceTitle,
                EmailStatus = order.EmailStatus,
                InvoiceAmount = order.InvoiceAmount,
                InvoiceStatus = order.InvoiceStatus,
                InvoiceTime = order.InvoiceTime,
                InvoiceUrl = order.Platform == InvoicePlatform.BWSH ? HttpUtility.UrlEncode(order.InvoiceUrl) : order.InvoiceUrl,
                OrderNum = order.OrderNum,
                SalesTaxName = order.SalesTaxName,
                WxCardStatus = order.WxCardStatus,
                ReturnUrl = order.ReturnUrl,
                ExpiredHour = order.ExpireTime.Hour,
                ExpiredMin = order.ExpireTime.Minute,
                HasInvoiceUrl = order.HasInvoiceUrl,
                Email = order.Email,
                Platform = order.Platform.GetValue(),
                InvoicingType = order.InvoicingType,
            };

            if(order.InvoiceStatus == InvoiceStatus.PreOrderSuccess)
            {
                response.Data.InvoicingTypes = new List<Raven.Rpc.IContractModel.KeyValue<int, string>> 
                    { new Raven.Rpc.IContractModel.KeyValue<int, string> { Key = (int)InvoicingType.VATEI,Value = InvoicingType.VATEI.GetDesc() } };
                // 支持的开票类型
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig != null && invoceConfig.InvoicingTypes != null && invoceConfig.InvoicingTypes.Count > 0)
                {
                    response.Data.InvoicingTypes = invoceConfig.InvoicingTypes.Select(e => new Raven.Rpc.IContractModel.KeyValue<int, string> { Key = e, Value = ((InvoicingType)e).GetDesc() }).ToList();
                }
            }

            var projectList = new List<InvoiceProjectModel>();
            if (order.ProjectList != null)
            {
                foreach (var item in order.ProjectList)
                {
                    var p_model = Util.ModelConverter.ConvertObject<InvoiceProject, InvoiceProjectModel>(item);
                    p_model.je /= 100;
                    p_model.se /= 100;
                    projectList.Add(p_model);
                }
            }

            response.Data.ProjectList = projectList;
            return response;
        }

        /// <summary>
        /// 查询开票订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryInvoiceOrderListResponse> QueryInvoiceOrderList(QueryInvoiceOrderListRequest request)
        {
            if (request.UID != 0 && !string.IsNullOrEmpty(request.RefId))
            {
                var invoiceOrders = await invoiceOrderRepo.GetListAsync(s => s.MallID == request.MallID && s.RefId.Equals(request.RefId));
                if (invoiceOrders != null)
                {
                    foreach (var item in invoiceOrders)
                    {
                        await invoiceOrderRepo.FindOneAndUpdateAsync(s => s.ID == item.ID, x => x.Set(f => f.UID, request.UID));
                    }
                }
            }
            var response = new QueryInvoiceOrderListResponse();
            // 1.查询
            FilterDefinition<InvoiceOrder> filter = null;
            if (!string.IsNullOrEmpty(request.RefId) && request.UID == 0)
            {
                filter = InvoiceOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.RefId == request.RefId && (e.InvoiceStatus == InvoiceStatus.PreOrderSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceFail || e.InvoiceStatus == InvoiceStatus.InvoiceSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceOpening));
            }
            else if (!string.IsNullOrEmpty(request.RefId) && request.UID > 0)
            {
                filter = InvoiceOrderRepo.Filter.Where(e => e.MallID == request.MallID && (e.RefId == request.RefId || e.UID == request.UID) && (e.InvoiceStatus == InvoiceStatus.PreOrderSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceFail || e.InvoiceStatus == InvoiceStatus.InvoiceSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceOpening));
            }
            else if (request.ShopID.HasValue && request.ShopID.Value > 0)
            {
                filter = InvoiceOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.ShopID == request.ShopID && (e.InvoiceStatus == InvoiceStatus.PreOrderSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceFail || e.InvoiceStatus == InvoiceStatus.InvoiceSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceOpening));
            }
            else if (request.UID != 0)
            {
                filter = InvoiceOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.UID == request.UID && (e.InvoiceStatus == InvoiceStatus.PreOrderSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceFail || e.InvoiceStatus == InvoiceStatus.InvoiceSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceOpening));
            }
            else
            {
                return response;
            }
            if (request.BusinessType.HasValue)
            {
                filter = InvoiceOrderRepo.Filter.And(filter, InvoiceOrderRepo.Filter.Where(e => e.BusinessType == request.BusinessType));
            }

            var orderList = await invoiceOrderRepo.GetListAsync(filter,
                sort: InvoiceOrderRepo.Sort.Descending(e => e.ID), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            response.Data = orderList.Select(e => new InvoiceOrderLModel
            {
                BusinessOrderNo = e.BusinessOrderNo,
                BusinessType = e.BusinessType,
                BuyerTaxName = e.Purchaser?.InvoiceTitle,
                CreateTime = e.CreateTime,
                InvoiceAmount = e.InvoiceAmount,
                InvoiceOrderNo = e.InvoiceOrderNo,
                InvoiceStatus = e.InvoiceStatus,
                OrderNum = e.OrderNum,
                SalesTaxName = e.SalesTaxName
            }).ToList();
            return response;
        }


        /// <summary>
        /// 开票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<OpenInvoiceResponse> OpenInvoice(OpenInvoiceRequest request)
        {
            var response = new OpenInvoiceResponse();
            // 0.用户合法性校验
            //var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
            //{
            //    MallID = request.MallID,
            //    UID = request.UID
            //});
            //if (userRes.Code != 1)
            //{
            //    response.Code = (int)CodeEnum.UserIsNull;
            //    response.Message = string.Format("猫酷{0}", response.Code);
            //    //response.Message = CodeEnum.UserIsNull.GetDesc();
            //    return response;
            //}
            // 增值税电子专用发票 校验 字段都是必传
            if (request.InvoicingType == InvoicingType.VATESI)
            {
                if(request.InvoiceType != 1 || request.Purchaser == null)
                {
                    response.Code = (int)InvoiceCenterCode.ExceptionOpeningOrder;
                    response.Message = "增值税专票不支持个人开票";
                    return response;
                }
                if (string.IsNullOrEmpty(request.Purchaser.Address))
                {
                    response.Code = (int)InvoiceCenterCode.ExceptionOpeningOrder;
                    response.Message = "开票地址不能为空";
                    return response;
                }
                if (string.IsNullOrEmpty(request.Purchaser.Phone))
                {
                    response.Code = (int)InvoiceCenterCode.ExceptionOpeningOrder;
                    response.Message = "电话号码不能为空";
                    return response;
                }
                if (string.IsNullOrEmpty(request.Purchaser.DepositBank))
                {
                    response.Code = (int)InvoiceCenterCode.ExceptionOpeningOrder;
                    response.Message = "开户银行不能为空";
                    return response;
                }
                if (string.IsNullOrEmpty(request.Purchaser.BankAccount))
                {
                    response.Code = (int)InvoiceCenterCode.ExceptionOpeningOrder;
                    response.Message = "银行账号不能为空";
                    return response;
                }
            }

            // 1.订单合法性校验
            var order = await invoiceOrderRepo.GetAsync(e => e.MallID == request.MallID && e.InvoiceOrderNo == request.InvoiceOrderNo,readPreference:ReadPreference.Primary);
            if (order == null)
            {
                response.Code = (int)InvoiceCenterCode.InvalidInviceOrder;
                //response.Message = string.Format("猫酷{0}", response.Code);
                response.Message = InvoiceCenterCode.InvalidInviceOrder.GetDesc();
                return response;
            }
            if (order.InvoiceStatus != InvoiceStatus.PreOrderSuccess)
            {
                response.Code = (int)InvoiceCenterCode.ExistDealOrder;
                if (order.InvoiceStatus == InvoiceStatus.PreOrderTimeout)
                {
                    response.Code = -3;
                }
                //response.Message = string.Format("猫酷{0}", response.Code);
                response.Message = InvoiceCenterCode.ExistDealOrder.GetDesc();
                return response;
            }
            // 2.开票配置
            var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
            if (invoceConfig == null || string.IsNullOrEmpty(invoceConfig.SalesTaxName) || string.IsNullOrEmpty(invoceConfig.SalesTaxNo))
            {
                response.Code = (int)InvoiceCenterCode.InvalidInviceConfig;
                //response.Message = string.Format("猫酷{0}", response.Code);
                response.Message = InvoiceCenterCode.InvalidInviceConfig.GetDesc();
                return response;
            }
            // 是否支持增值税发票申请
            if(request.InvoicingType == InvoicingType.VATESI && (invoceConfig.InvoicingTypes==null || !invoceConfig.InvoicingTypes.Contains((int)request.InvoicingType)))
            {
                response.Code = (int)InvoiceCenterCode.InvalidInviceConfig;
                response.Message = "不支持增值税专用发票开具";
                return response;
            }
            // 2.1 更新开票订单字段
            if (request.Purchaser == null || string.IsNullOrEmpty(request.Purchaser.InvoiceTitle))
            {
                response.Code = (int)InvoiceCenterCode.InvalidInviceTitle;
                //response.Message = string.Format("猫酷{0}", response.Code);
                response.Message = InvoiceCenterCode.InvalidInviceTitle.GetDesc();
                return response;
            }
            if(request.Purchaser!=null && !string.IsNullOrEmpty(request.Purchaser.TaxPayerNo))
            {
                request.Purchaser.TaxPayerNo = request.Purchaser.TaxPayerNo.Trim().ToUpper();
            }
            order.Purchaser = Util.ModelConverter.ConvertObject<TaxInfoModel, TaxInfo>(request.Purchaser);
            // 发票类型
            order.InvoiceType = (InvoiceType)request.InvoiceType;
            // 销方信息
            order.SalesTaxName = invoceConfig.SalesTaxName;
            order.SalesTaxNo = invoceConfig.SalesTaxNo;
            order.Platform = (InvoicePlatform)invoceConfig.Platform;
            order.PlatformName = order.Platform.GetDesc();
            // 发票类型
            order.InvoicingType = request.InvoicingType;
            // 3.开票请求
            order.ProjectList.ForEach(e =>
            {
                if (e.je > 0)
                {
                    e.je = e.je / 100;
                }
                if (e.se > 0)
                {
                    e.se = e.se / 100;
                }
                if(request.InvoicingType == InvoicingType.VATESI)
                {
                    e.zzslv = e.slv;
                }
            });
            var openParam = new CreateBillRequest
            {
                OrderNo = order.InvoiceOrderNo,
                appId = invoceConfig.Account,
                appSecret = invoceConfig.Secret,
                saltValue = invoceConfig.SaltValue,
                devAppKey = invoceConfig.DevAppKey,
                devAppSecret = invoceConfig.DevAppSecret,
                mid = order.MallID,
                email = "",
                gfdzdh = order.Purchaser?.Address + "  " + order.Purchaser?.Phone,
                gfmc = order.Purchaser?.InvoiceTitle,
                gfnsrsbh = order.Purchaser?.TaxPayerNo,
                gfyhmc = order.Purchaser?.DepositBank,
                gfyhzh = order.Purchaser?.BankAccount,
                gfyhmczh = order.Purchaser?.DepositBank + "  " + order.Purchaser?.BankAccount,
                jehj = ((double)order.InvoiceAmount) / 100,
                kpr = string.IsNullOrEmpty(invoceConfig.KprName) ? "" : invoceConfig.KprName,
                skr = string.IsNullOrEmpty(invoceConfig.SkrName) ? "" : invoceConfig.SkrName,
                fhr = string.IsNullOrEmpty(invoceConfig.FhrName) ? "" : invoceConfig.FhrName,
                memo = GetRemark(invoceConfig, order.Purchaser?.Remark),
                phone = order.Purchaser?.Phone,
                taxType = 0,
                type = "00XX0200",
                spobjs = Mc.Util.ModelConverter.ConvertObject<List<InvoiceProject>, List<GoodItem>>(order.ProjectList),
                kprId = request.UID.ToString(),
                sendUrl = $"{InvoiceCenter_ClientApp_API}weixin/openinvoicenotify",
                InvoiceDesc = invoceConfig.InvoiceDesc,
                TaxVersion = invoceConfig.TaxVersion,
                InvoiceType = order.InvoiceType,
                InvoicingType = order.InvoicingType,
                OfflineOrderNos = SetOfflineOrderNos(order),
                SaleCompany = new SaleCompanyModel
                {
                    SalesTaxNo = invoceConfig.SalesTaxNo,
                    SalesTaxName = invoceConfig.SalesTaxName,
                    LinkMobile = invoceConfig.LinkMobile,
                    LinkMan = invoceConfig.LinkMan,
                    DeviceNo = invoceConfig.DeviceNo,
                    BankNo = invoceConfig.BankNo,
                    BankName = invoceConfig.BankName,
                    Address = invoceConfig.Address,
                    TaxControlType = invoceConfig.TaxControlType,
                    TaxControlUrl = invoceConfig.TaxControlUrl,
                    InvoiceDeviceType = invoceConfig.InvoiceDeviceType,
                    InvoiceTypeCode = invoceConfig.InvoiceTypeCode,
                    PreferentialMark = invoceConfig.PreferentialMark,
                    TaxDiskNo = invoceConfig.TaxDiskNo,
                    InvoiceTerminalCode = invoceConfig.InvoiceTerminalCode,
                    OrgCode = invoceConfig.OrgCode,
                    RegionCode = invoceConfig.RegionCode,
                    LegalName = invoceConfig.LegalName,
                    LinkEmail = invoceConfig.LinkEmail,
                    CityName = invoceConfig.CityName,
                },
                Mobile = order.Mobile,
                OrderTime = order.OrderTime,
                OrderEndTime = order.OrderEndTime,
                Photo = invoceConfig.Photo,
                PhotoBase64 = invoceConfig.PhotoBase64,
                BusinessType = invoceConfig.BusinessType,
            };

            // 此处判读状态,防止多次重复开票
            var open_key = string.Format("InvoiceOpening:{0}{1}", request.UID, order.InvoiceOrderNo);
            var isOpened = await redisCacheService.GetAsync<bool>(open_key);
            if (isOpened)
            {
                response.Code = (int)InvoiceCenterCode.ExistDealOrder;
                //response.Message = string.Format("猫酷{0}", response.Code);
                response.Message = InvoiceCenterCode.ExistDealOrder.GetDesc();
                return response;
            }
            await redisCacheService.SetAsync<bool>(open_key, true, TimeSpan.FromMinutes(1));

            var invoiceStatus = InvoiceStatus.InvoiceOpening;
            try
            {
                var openResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform],
                    Method = "CreateNotifyBill",
                    Args = new List<string> { openParam.ToJson() }
                })).ConfigureAwait(false);
                response.Message = openResult.Message;
                if (openResult.Code == 1)
                {
                    response.Code = 1;
                    var invoiceInfo = openResult.Data.JsonToObject<CreateInvoiceResponse>();
                    if (invoiceInfo == null)
                    {
                        order.InvoiceID = openResult.Data;
                    }
                    else
                    {
                        order.InvoiceDetail = new InvoiceDetail()
                        {
                            InvoiceNo = invoiceInfo.InvoiceNo,
                            InvoiceCode = invoiceInfo.InvoiceCode,
                            InvoiceCheckCode = invoiceInfo.InvoiceCheckCode,
                            Drawer = invoceConfig.LinkMan,
                            DrawerID = "",
                        };
                        order.InvoiceID = string.IsNullOrEmpty(invoiceInfo.InvoiceID) ? invoiceInfo.InvoiceNo : invoiceInfo.InvoiceID;
                        // 如果获取到发票文件直接出票成功
                        //if (!string.IsNullOrEmpty(invoiceInfo.InvoicePdf))
                        //{
                        //    var tuple = await order.DownloadAndUploadFile(invoiceInfo.InvoicePdf);
                        //    if (tuple.Item1 == 1)
                        //    {
                        //        order.InvoiceUrl = tuple.Item2;
                        //        order.HasInvoiceUrl = true;
                        //        invoiceStatus = InvoiceStatus.InvoiceSuccess;
                        //    }
                        //}
                    }
                    order.InvoiceTime = DateTime.Now;
                    UpdateDefinition <InvoiceOrder> updateInvoiceOrder = InvoiceOrderRepo.Update.Set(e => e.InvoiceID, order.InvoiceID)
                        .Set(f => f.InvoiceDetail, order.InvoiceDetail);
                    if (invoiceInfo != null && invoiceInfo.InvoiceDate.HasValue)
                    {
                        updateInvoiceOrder = updateInvoiceOrder.Set(s => s.InvoiceTime, invoiceInfo.InvoiceDate.Value);
                        order.InvoiceTime = invoiceInfo.InvoiceDate.Value;
                    }
                    if (!string.IsNullOrEmpty(order.InvoiceUrl) && order.HasInvoiceUrl)
                    {
                        updateInvoiceOrder = updateInvoiceOrder.Set(s => s.InvoiceUrl, order.InvoiceUrl)
                            .Set(s => s.HasInvoiceUrl, order.HasInvoiceUrl)
                            .Set(s => s.InvoiceStatus, invoiceStatus);
                    }
                    // 立即更新开票ID
                    await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), updateInvoiceOrder);
                    await AddInvoiceOrderLog(order, OrderLogEvent.OpenSuccess, openResult.Data);
                }
                else if (openResult.Code == -1)// 超时
                {
                    response.Code = -2;
                    invoiceStatus = InvoiceStatus.InvoiceTimeout;
                    await AddInvoiceOrderLog(order, OrderLogEvent.OpenTimeout, openResult.Message);
                }
                else
                {
                    response.Code = (int)InvoiceCenterCode.OpeningOrderFail;
                    response.Message = string.Format("{0}/{1}{2}", InvoiceCenterCode.OpeningOrderFail.GetDesc(), openResult.Message, ((InvoicePlatform)invoceConfig.Platform).ToString().ToLower());
                    invoiceStatus = InvoiceStatus.InvoiceApplyFail;
                    await AddInvoiceOrderLog(order, OrderLogEvent.OpenFail, openResult.Message);
                }
            }
            catch (Exception ex)
            {
                invoiceStatus = InvoiceStatus.InvoiceFail;
                response.Code = (int)InvoiceCenterCode.ExceptionOpeningOrder;
                //response.Message = string.Format("猫酷{0}", response.Code);
                response.Message = InvoiceCenterCode.ExceptionOpeningOrder.GetDesc();
                await AddInvoiceOrderLog(order, OrderLogEvent.OpenFail, ex.Message);
            }

            order.EmailStatus = EmailStatus.UnKnow;
            if (!string.IsNullOrEmpty(request.Email))
            {
                order.Email = request.Email;
                order.EmailStatus = EmailStatus.ToBeSent;
            }
            //4. 更新订单
            DateTime time = order.InvoiceTime == DateTime.MinValue ? DateTime.Now : order.InvoiceTime;
            var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceID, order.InvoiceID)
                .Set(e => e.InvoiceType, order.InvoiceType)
                .Set(e => e.InvoicingType, order.InvoicingType)// 开票类型
                .Set(e => e.Purchaser, order.Purchaser)
                .Set(e => e.SalesTaxName, order.SalesTaxName)
                .Set(e => e.SalesTaxNo, order.SalesTaxNo)
                .Set(e => e.EmailStatus, order.EmailStatus)
                .Set(e => e.Email, order.Email)
                .Set(e => e.InvoiceTime, time)
                .Set(e => e.Platform, order.Platform)
                .Set(e => e.PlatformName, order.PlatformName);
            order = await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            if (order.InvoiceStatus != InvoiceStatus.InvoiceSuccess)
            {
                await invoiceOrderRepo.FindOneAndUpdateAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID),
                    InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, invoiceStatus));
            }
            response.Data = new OpenInvoiceModel
            {
                InvoiceID = order.InvoiceID,
                OrderID = order.ID
            };
            return response;
        }

        private static string GetRemark(InvoiceConfig_CE invoiceConfig, string remark)
        {
            if (string.IsNullOrWhiteSpace(remark))
            {
                return invoiceConfig.Remark ?? "";
            }
            else
            {
                if (invoiceConfig.OpenRemark && !string.IsNullOrWhiteSpace(invoiceConfig.Remark))
                {
                    return invoiceConfig.Remark + "  " + remark;
                }
                else
                {
                    return remark;
                }
            }
        }

        private static List<string> SetOfflineOrderNos(InvoiceOrder order)
        {
            if (order == null || order.OrderList == null)
            {
                return new List<string>();
            }
            List<string> list = new List<string>();
            foreach (var item in order.OrderList)
            {
                if (!string.IsNullOrWhiteSpace(item.OfflineOrderNo))
                {
                    list.Add(item.OfflineOrderNo);
                }
            }
            return list;
        }

        /// <summary>
        /// 开票回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<OpenInvoiceNotifyResponse> OpenInvoiceNotify(OpenInvoiceNotifyRequest request)
        {
            var response = new OpenInvoiceNotifyResponse();

            if (string.IsNullOrEmpty(request.invguid) && string.IsNullOrEmpty(request.orderNo))
            {
                response.Code = 0;
                response.Message = "无效的发票";
                return response;
            }
            InvoiceOrder order = null;
            // 订单
            if (!string.IsNullOrEmpty(request.invguid))
            {
                order = await invoiceOrderRepo.GetAsync(e => e.InvoiceID == request.invguid);
            }
            if (!string.IsNullOrEmpty(request.orderNo))
            {
                order = await invoiceOrderRepo.GetAsync(e => e.InvoiceOrderNo == request.orderNo);
            }
            if (order == null)
            {
                response.Code = 0;
                response.Message = "无效的开票申请";
                return response;
            }

            if (order.Platform == InvoicePlatform.ZSUKEY)
            {
                // 中税UKEY只有成功推送
                request.status = "2";
                request.fileType = FileTypeEnum.PDFFileDownload;
                request.url = request.pdfUrl;
            }

            if (request.status == "2")// 成功
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, "", "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                order.InvoiceDetail = new InvoiceDetail
                {
                    InvoiceCode = request.fpdm,
                    InvoiceNo = request.fphm,
                    DrawerID = request.kprId
                };
                order.InvoiceUrl = request.url;
                if (request.fileType == FileTypeEnum.PDFFileDownload)
                {
                    var tuple = await order.DownloadAndUploadFile(order.InvoiceUrl);
                    if (tuple.Item1 == 1)
                    {
                        order.InvoiceUrl = tuple.Item2;
                        order.HasInvoiceUrl = true;
                    }
                    else
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, request.reson, tuple.Item2);
                    }
                }


                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, DateTime.Now)
                    .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                    .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }
            else// if (request.status == "3")// 失败
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, request.reson, "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceFail;
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }
            //else
            //{
            //    await AddInvoiceOrderLog(order, OrderLogEvent.None, request.reson, "第三方回写状态");
            //}

            response.Code = 1;
            response.Message = "成功";
            return response;
        }


        /// <summary>
        /// 票通开票回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<PtCommonResponse> PtInvoiceNotify(PtCommonRequest request)
        {

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = DataDict.PlatformMapper[InvoicePlatform.PT],
                Method = "InvoiceNotify",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            var notify = result.Data.ToObject<InvoiceNotifyResponse>();
            if (result.Code != 1 || notify == null)
            {
                return new PtCommonResponse
                {
                    code = "9999",
                    msg = "系统内部异常"
                };

            }
            // 订单
            var order = await invoiceOrderRepo.GetAsync(e => e.InvoiceID == notify.content.invoiceReqSerialNo && e.SalesTaxNo == notify.content.taxpayerNum);
            if (order == null)
            {
                return new PtCommonResponse
                {
                    code = "9999",
                    msg = "无效的开票申请"
                };
            }
            if (!notify.issuccess)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, notify.msg, "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceFail;
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }
            else
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, "", "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                order.InvoiceDetail = new InvoiceDetail
                {
                    InvoiceCode = notify.content.invoiceCode,
                    InvoiceNo = notify.content.invoiceNo,
                };
                //if(!string.IsNullOrEmpty(notify.content.downloadUrl))
                //{
                //    order.InvoiceUrl = Encoding.UTF8.GetString(Convert.FromBase64String(notify.content.downloadUrl));
                //}

                order.HasInvoiceUrl = false;
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, DateTime.Now)
                     .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                     .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }
            return notify.res;
        }

        /// <summary>
        /// 金蝶云开票回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<InvoiceJDCNotifyResp> InvoiceJDCNotify(InvoiceJDCNotify request)
        {
            // 订单
            var order = await invoiceOrderRepo.GetAsync(e => e.InvoiceID == request.Data.serialNo && e.SalesTaxNo == request.Data.sellerTaxpayerId);
            if (order == null)
            {
                return new InvoiceJDCNotifyResp
                {
                    errorCode = "9999",
                    message = "无效的开票申请"
                };
            }
            if (request.returnCode != "0")
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, request.returnMsg, "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceFail;  // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }
            else
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, "", "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                order.InvoiceDetail = new InvoiceDetail
                {
                    InvoiceCode = request.Data.invoiceCode,
                    InvoiceNo = request.Data.invoiceNum,
                };
                order.HasInvoiceUrl = false;
                if (!string.IsNullOrEmpty(request.Data.invoiceFileUrl))
                {
                    order.InvoiceUrl = request.Data.invoiceFileUrl;
                    var tuple = await order.DownloadAndUploadFile(order.InvoiceUrl);
                    if (tuple.Item1 == 1)
                    {
                        order.InvoiceUrl = tuple.Item2;
                        order.HasInvoiceUrl = true;
                    }
                    else
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, request.returnMsg, tuple.Item2);
                    }
                }
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, DateTime.Now)
                     .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                     .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }

            return new InvoiceJDCNotifyResp()
            {
                errorCode = "0",
                message = "",
                success = true
            };
        }

        /// <summary>
        /// 查询开票结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<int>> QueryInvoiceStatus(QueryInvoiceStatusRequest request)
        {
            var response = new ResponseModel<int>();
            // 1.订单合法性校验
            var order = await invoiceOrderRepo.GetAsync(e => e.MallID == request.MallID && e.InvoiceOrderNo == request.InvoiceOrderNo && e.UID == request.UID);

            if (order == null)
            {
                response.Code = (int)InvoiceCenterCode.InvalidOpeningOrder;
                response.Message = InvoiceCenterCode.InvalidOpeningOrder.GetDesc();
                return response;
            }
            if (string.IsNullOrEmpty(order.InvoiceID))
            {
                response.Data = (int)order.InvoiceStatus;
                response.Message = order.InvoiceStatus.GetDesc();
                return response;
            }
            // 2.查询开票状态
            if (order.InvoiceStatus == InvoiceStatus.InvoiceOpening)
            {
                // 2.开票配置
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null || string.IsNullOrEmpty(invoceConfig.SalesTaxName) || string.IsNullOrEmpty(invoceConfig.SalesTaxNo))
                {
                    response.Code = (int)InvoiceCenterCode.InvalidInviceConfig;
                    response.Message = InvoiceCenterCode.InvalidInviceConfig.GetDesc();
                    return response;
                }
                try
                {
                    var queryParam = new QueryBillStatusRequest
                    {
                        appId = invoceConfig.Account,
                        appSecret = invoceConfig.Secret,
                        id = order.InvoiceID,
                        mid = request.MallID,
                        Nsrsbh = order.SalesTaxNo,
                        OrderNo = order.InvoiceOrderNo,
                        devAppKey = invoceConfig.DevAppKey,
                        devAppSecret = invoceConfig.DevAppSecret
                    };
                    var openResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform],
                        Method = "GetCreateBillStatus",
                        Args = new List<string> { queryParam.ToJson() }
                    })).ConfigureAwait(false);
                    if (openResult.Code == 1)
                    {
                        var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                        await AddInvoiceOrderLog(order, OrderLogEvent.OpenSuccess, openResult.Data);
                        order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                        order.InvoiceDetail = new InvoiceDetail
                        {
                            InvoiceCode = statusRes.@object.fpdm,
                            InvoiceNo = statusRes.@object.fphm,
                            Drawer = statusRes.@object.kpr,
                            DrawerID = statusRes.@object.kprId
                        };
                        //else if(statusRes.code == 6)
                        //{
                        //    await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, openResult.Data);
                        //    order.InvoiceStatus = InvoiceStatus.InvoiceFail;
                        //}
                        //3. 更新订单
                        var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                        var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus)
                            .Set(e => e.InvoiceDetail, order.InvoiceDetail);
                        await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                    }
                }
                catch (Exception)
                {

                }
            }
            response.Data = (int)order.InvoiceStatus;
            response.Message = order.InvoiceStatus.GetDesc();
            return response;
        }

        /// <summary>
        /// 发送邮件(待发送)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> SendInvoiceEmail(SendEmailRequest request)
        {
            //默认返回成功Code
            var response = new ResponseModel() { Code = 1 };
            var order = await invoiceOrderRepo.GetAsync(e => e.MallID == request.MallID && e.InvoiceOrderNo == request.InvoiceOrderNo);
            if (order == null)
            {
                response.Code = (int)InvoiceCenterCode.InvalidOpeningOrder;
                response.Message = InvoiceCenterCode.InvalidOpeningOrder.GetDesc();
                return response;
            }
            var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
            if (invoceConfig == null)
            {
                response.Code = (int)InvoiceCenterCode.InvalidInviceConfig;
                response.Message = InvoiceCenterCode.InvalidInviceConfig.GetDesc();
                return response;
            }
            if (invoceConfig.Platform == InvoicePlatform.O_ZY.GetValue() && string.IsNullOrWhiteSpace(request.Mobile))
            {
                response.Code = (int)InvoiceCenterCode.InvalidMobile;
                response.Message = InvoiceCenterCode.InvalidMobile.GetDesc();
                return response;
            }
            var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
            var emailStatus = EmailStatus.ToBeSent;
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                emailStatus = EmailStatus.NotInput;
            }
            var sMSStatus = SMSStatus.ToBeSent;
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                sMSStatus = SMSStatus.NotInput;
            }

            var updator = InvoiceOrderRepo.Update.Set(e => e.EmailStatus, emailStatus)
                .Set(e => e.Email, request.Email).Set(e => e.SMSStatus, sMSStatus).Set(e => e.Mobile, request.Mobile);
            var relOrder = await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            if (relOrder != null)
            {
                return response;
            }
            response.Code = (int)InvoiceCenterCode.InvalidOpeningOrder;
            response.Message = InvoiceCenterCode.InvalidOpeningOrder.GetDesc();
            return response;
        }

        /// <summary>
        /// 微信授权(待插卡)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> WxAuth(WxAuthRequest request)
        {
            var response = new ResponseModel();
            var order = await invoiceOrderRepo.GetAsync(e => e.InvoiceOrderNo == request.InvoiceOrderNo);
            if (order == null)
            {
                response.Code = (int)InvoiceCenterCode.InvalidOpeningOrder;
                response.Message = InvoiceCenterCode.InvalidOpeningOrder.GetDesc();
                return response;
            }
            var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = InvoiceOrderRepo.Update.Set(e => e.WxCardStatus, (request.AuthStatus == 1 ? WeChatCardStatus.InsertingCard : WeChatCardStatus.UnAuth));
            var relOrder = await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            if (relOrder != null)
            {
                await AddInvoiceOrderLog(order, request.AuthStatus == 1 ? OrderLogEvent.WxAuthSuccess : OrderLogEvent.WxAuthFail, op: "授权状态订阅服务");
                return response;
            }
            response.Code = (int)InvoiceCenterCode.InvalidOpeningOrder;
            response.Message = InvoiceCenterCode.InvalidOpeningOrder.GetDesc();
            return response;
        }

        #region Util 辅助方法
        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="evt"></param>
        /// <param name="thirdLog"></param>
        /// <returns></returns>
        public static async Task AddInvoiceOrderLog(InvoiceOrder order, OrderLogEvent evt, string thirdLog = "", string op = "")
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


        /// <summary>
        /// 获取订单集合流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static async Task<string> GetTradeSerialNo(long mid)
        {
            var no = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvoiceOrder", "InvoiceOrderNo", mid);
            return string.Format("{0}{1}{2}", "inv", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private static string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return value.ToString("X");
        }

        /// <summary>
        /// 项目发票基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessType"></param>
        /// <returns></returns>


        public static async Task<InvoiceConfig_CE_Sub> GetInvoiceConfig(long mallID, string busnumber, BusinessType businessType = BusinessType.ParkingLot)
        {
            var cache_key = InvoiceConfig_CE_Sub.GetKey(mallID, (int)businessType, string.IsNullOrEmpty(busnumber) ? "" : busnumber);
            var configModel = await redisCacheService.GetAsync<InvoiceConfig_CE_Sub>(cache_key);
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
                    //var invoiceConfigs = await invoiceConfigRepo.GetListAsync(e => !e.IsDel && e.MallID == mallID && e.Status == Status.Normal && e.BusinessType == businessType);
                    //if (invoiceConfigs.Any())
                    //{
                    //    invoceConfig = invoiceConfigs.OrderBy(f => f.CreateTime).FirstOrDefault();
                    //}
                    return null;
                }
                if (invoceConfig != null)
                {
                    var company = invoceConfig.Company;
                    if (company == null)
                    {
                        company = new TaxCompany();
                    }
                    configModel = new InvoiceConfig_CE_Sub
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
                        BankName = company.BankName,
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
                        KprName = company.KprName,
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
                        OrgCode = company.OrgCode,
                        RegionCode=company.RegionCode,
                        LegalName =company.LegalName,
                        CityName=company.CityName,
                        LinkEmail=company.LinkEmail,
                        Photo=company.Photo,
                        PhotoBase64 = company.PhotoBase64,
                    };
                    configModel.InvoicingTypes = new List<int> { 1 };
                    if (invoceConfig.Company.InvoicingTypes != null 
                        && invoceConfig.Company.InvoicingTypes.Count > 0)
                    {
                        configModel.InvoicingTypes = invoceConfig.Company.InvoicingTypes.Select(e => (int)e).ToList();
                    }
                    redisCacheService.Set<InvoiceConfig_CE_Sub>(cache_key, configModel, TimeSpan.FromMinutes(3));
                }
            }
            return configModel;
        }
        #endregion

        #region 重新获取发票PDF

        public static async Task<ResponseModel<string>> getInvoicePDF(InvoiceOrder order)
        {
            try
            {
                if (order.Platform == InvoicePlatform.PT)
                {
                    return await getInvoicePDFIsFilePT(order);
                }
                else if (order.Platform == InvoicePlatform.BW)
                {
                    return await getInvoicePDFIsFile(order);
                }
                else if (order.Platform == InvoicePlatform.HXSH)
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
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                    devAppKey = invoceConfig.DevAppKey,
                    devAppSecret = invoceConfig.DevAppSecret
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
                response.Code = string.IsNullOrWhiteSpace(order.InvoiceUrl) ? 0 : 1;
                response.Data = order.InvoiceUrl;
                return response;
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.Message, "SendEmail");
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
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                    devAppKey = invoceConfig.DevAppKey,
                    devAppSecret = invoceConfig.DevAppSecret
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
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
                    return response;
                }
                var bill = invoiceResult.Data.ToObject<Bill>();
                if (bill == null)
                {
                    response.Code = 0;
                    response.Message = invoiceResult.Message;
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, order.InvoiceTime)
                    .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                    .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                response.Code = string.IsNullOrWhiteSpace(order.InvoiceUrl) ? 0 : 1;
                response.Data = order.InvoiceUrl;
                return response;
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.Message, "SendEmail");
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
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                    response.Code = 0;
                    response.Message = openResult.Message;
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
                    return response;
                }
                // 开票结果
                var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                if (statusRes.code == 3)
                {
                    // 开票成功
                    await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, openResult.Data, "SendEmail");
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
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
                        return response;
                    }
                    var bill = invoiceResult.Data.ToObject<Bill>();
                    if (bill == null)
                    {
                        response.Code = 0;
                        response.Message = invoiceResult.Message;
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
                        return response;
                    }
                    order.InvoiceTime = bill.kprq;
                    order.InvoiceUrl = bill.url;
                }
                else if (statusRes.code == 6)
                {
                    response.Code = 0;
                    response.Message = InvoiceStatus.InvoiceFail.GetDesc();
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
                    return response;

                }
                else if (openResult.Code == -1)
                {
                    response.Code = 0;
                    response.Message = openResult.Message;
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
                    return response;
                }
                else
                {
                    // 开票结果
                    var statusRes = openResult.Data.ToObject<QueryBillStatusResponse>();
                    if (statusRes.code == 3)
                    {
                        // 开票成功
                        await AddInvoiceOrderLog(order, OrderLogEvent.Exception, openResult.Data, "SendEmail");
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
                            await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                var invoceConfig = await GetInvoiceConfig(order.MallID, order.BusinessNumber, order.BusinessType);
                if (invoceConfig == null)
                {
                    response.Code = 0;
                    response.Message = OrderLogEvent.InvalidInvoiceConfig.GetDesc();
                    await AddInvoiceOrderLog(order, OrderLogEvent.Exception, response.Message, "SendEmail");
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
                    await AddInvoiceOrderLog(order, OrderLogEvent.QueryPDFFail, invoiceResult.Message, "SendEmail");
                    response.Code = 0;
                    response.Message = invoiceResult.Message;
                    return response;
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
                response.Code = string.IsNullOrEmpty(order.InvoiceUrl) ? 0 : 1;
                response.Data = order.InvoiceUrl;
                return response;
            }
            catch (Exception ex)
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.ToString(), "SendEmail");
                response.Code = 0;
                response.Message = ex.Message;
                return response;
            }
        }


        #endregion


        public async static Task<ResponseModel<Dictionary<long, string>>> ResetOpenInvocieStatus()
        {
            var fail_ret = new Dictionary<long, string>();
            var starttime = new DateTime(2022, 5, 16);
            var orderList = await invoiceOrderRepo.GetListAsync(e => e.Platform == InvoicePlatform.BW_XC
                && e.InvoiceStatus == InvoiceStatus.InvoiceFail && e.InvoiceTime > starttime);
            fail_ret.Add(orderList.Count, "总数");
            var reO = 0;
            foreach (var order in orderList)
            {
                // 查询订单是够存在开票成功的
                var f_orders = order.OrderList.Select(e => e.OrderNo).ToList();
                var exist_ = await invoiceOrderRepo.ExistsAsync(e => e.Platform == InvoicePlatform.BW_XC
                     && (e.InvoiceStatus == InvoiceStatus.InvoiceSuccess || e.InvoiceStatus == InvoiceStatus.InvoiceOpening) && e.OrderList.Any(f => f_orders.Contains(f.OrderNo)));
                if (exist_)
                {
                    fail_ret.Add(order.ID, order.InvoiceOrderNo);
                    continue;
                }
                order.InvoiceStatus = InvoiceStatus.InvoiceOpening;
                order.RetryCount = 7;
                await invoiceOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, order);
                reO += 1;
            }
            fail_ret.Add(reO, "重新开票数");

            return new ResponseModel<Dictionary<long, string>> { Data = fail_ret };
        }


        public async static Task<ResponseModel> ResetInvocieTime()
        {
            var starttime = new DateTime(2022, 5, 16);
            var orderList = await invoiceOrderRepo.GetListAsync(e => e.Platform == InvoicePlatform.BW_XC
                && e.InvoiceStatus == InvoiceStatus.InvoiceOpening && e.InvoiceTime > starttime);
            foreach (var order in orderList)
            {
                order.InvoiceTime = DateTime.Now;
                await invoiceOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, order);
            }
            return new ResponseModel { };
        }


        /// <summary>
        /// 开票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task ReOpenInvoice(QueryInvoiceStatusRequest request)
        {
            // inv1348C011113111033334
            var mallid = request.MallID;
            var startTime = new DateTime(2022, 11, 10);
            var end = new DateTime(2022, 12, 10);
            List<InvoiceOrder> orderList = null;
            if (!string.IsNullOrEmpty(request.InvoiceOrderNo))
            {
                orderList = await invoiceOrderRepo.GetListAsync(e => e.MallID == mallid
                    && e.InvoiceOrderNo == request.InvoiceOrderNo
                    && e.InvoiceStatus == InvoiceStatus.InvoiceSuccess);
            }
            else
            {
                //orderList = await invoiceOrderRepo.GetListAsync(e => e.MallID == mallid
                //    && e.InvoiceStatus == InvoiceStatus.InvoiceOpening
                //    && e.InvoiceTime >= startTime && e.InvoiceTime <= end);
            }
            if (orderList != null && orderList.Count > 0)
            {
                // 2.开票配置
                //var invoceConfig = await GetInvoiceConfig(mallid, null, BusinessType.ECSelf);
                foreach (var order in orderList)
                {
                    UpdateDefinition<InvoiceOrder> updateInvoiceOrder = InvoiceOrderRepo.Update.Set(s => s.RetryCount, 1)
                        .Set(s => s.InvoiceStatus,  InvoiceStatus.InvoiceOpening)
                        .Set(s => s.InvoiceTime, DateTime.Now);
                    // 立即更新开票查询次数
                    await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), updateInvoiceOrder);

                    // 3.开票请求
//                    List<GoodItem> goods = new List<GoodItem> { };
//                    foreach (var project in order.ProjectList)
//                    {
//                        project.se = (project.je / (1 + project.slv) * project.slv);
//                        goods.Add(new GoodItem
//                        {
//                            slv = (float)project.slv,
//                            sl = project.sl,
//                            dj = project.dj,
//                            dw = project.dw,
//                            flbm = project.flbm,
//                            ggxh = project.ggxh,
//                            je = project.je / 100,
//                            se = (float)project.se / 100,
//                            spbm = project.spbm,
//                            spbm2 = project.spbm2,
//                            spmc = project.spmc
//                        });
//                    }
//;
//                    var openParam = new CreateBillRequest
//                    {
//                        OrderNo = "N" + order.InvoiceOrderNo.Substring(4),
//                        appId = invoceConfig.Account,
//                        appSecret = invoceConfig.Secret,
//                        saltValue = invoceConfig.SaltValue,
//                        devAppKey = invoceConfig.DevAppKey,
//                        devAppSecret = invoceConfig.DevAppSecret,
//                        mid = order.MallID,
//                        email = "",
//                        gfdzdh = order.Purchaser?.Address + "  " + order.Purchaser?.Phone,
//                        gfmc = order.Purchaser?.InvoiceTitle,
//                        gfnsrsbh = order.Purchaser?.TaxPayerNo,
//                        gfyhmc = order.Purchaser?.DepositBank,
//                        gfyhzh = order.Purchaser?.BankAccount,
//                        gfyhmczh = order.Purchaser?.DepositBank + "  " + order.Purchaser?.BankAccount,
//                        jehj = ((double)order.InvoiceAmount) / 100,
//                        kpr = string.IsNullOrEmpty(invoceConfig.KprName) ? "" : invoceConfig.KprName,
//                        skr = string.IsNullOrEmpty(invoceConfig.SkrName) ? "" : invoceConfig.SkrName,
//                        fhr = string.IsNullOrEmpty(invoceConfig.FhrName) ? "" : invoceConfig.FhrName,
//                        memo = GetRemark(invoceConfig, order.Purchaser?.Remark),
//                        phone = order.Purchaser?.Phone,
//                        taxType = 0,
//                        type = "00XX0200",
//                        spobjs = goods,
//                        kprId = "0",
//                        sendUrl = $"{InvoiceCenter_ClientApp_API}weixin/openinvoicenotify",
//                        InvoiceDesc = invoceConfig.InvoiceDesc,
//                        TaxVersion = invoceConfig.TaxVersion,
//                        InvoiceType = order.InvoiceType,
//                        OfflineOrderNos = SetOfflineOrderNos(order),
//                        SaleCompany = new SaleCompanyModel
//                        {
//                            SalesTaxNo = invoceConfig.SalesTaxNo,
//                            SalesTaxName = invoceConfig.SalesTaxName,
//                            LinkMobile = invoceConfig.LinkMobile,
//                            LinkMan = invoceConfig.LinkMan,
//                            DeviceNo = invoceConfig.DeviceNo,
//                            BankNo = invoceConfig.BankNo,
//                            Address = invoceConfig.Address,
//                            TaxControlType = invoceConfig.TaxControlType,
//                            TaxControlUrl = invoceConfig.TaxControlUrl,
//                            InvoiceDeviceType = invoceConfig.InvoiceDeviceType,
//                            InvoiceTypeCode = invoceConfig.InvoiceTypeCode,
//                            PreferentialMark = invoceConfig.PreferentialMark,
//                            TaxDiskNo = invoceConfig.TaxDiskNo,
//                            InvoiceTerminalCode = invoceConfig.InvoiceTerminalCode,
//                            OrgCode = invoceConfig.OrgCode
//                        },
//                        Mobile = order.Mobile
//                    };

//                    try
//                    {
//                        var openResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
//                        {
//                            MallID = DataDict.PlatformMapper[(InvoicePlatform)invoceConfig.Platform],
//                            Method = "CreateNotifyBill",
//                            Args = new List<string> { openParam.ToJson() }
//                        })).ConfigureAwait(false);
//                        if (openResult.Code == 1)
//                        {
//                            var invoiceInfo = openResult.Data.JsonToObject<CreateInvoiceResponse>();
//                            if (invoiceInfo == null)
//                            {
//                                order.InvoiceID = openResult.Data;
//                            }

//                            UpdateDefinition<InvoiceOrder> updateInvoiceOrder = InvoiceOrderRepo.Update.Set(e => e.InvoiceID, order.InvoiceID)
//                                .Set(f => f.InvoiceDetail, order.InvoiceDetail).Set(s => s.HasInvoiceUrl, false)
//                                .Set(s => s.InvoiceUrl, "")
//                                .Set(s=>s.RetryCount,1)
//                                .Set(s => s.EmailStatus, (order.EmailStatus == EmailStatus.BeenSent ? EmailStatus.ToBeSent : order.EmailStatus))
//                                .Set(s => s.InvoiceStatus, InvoiceStatus.InvoiceOpening)
//                                .Set(s => s.ProjectList, order.ProjectList)
//                                .Set(s => s.InvoiceTime, DateTime.Now);

//                            // 立即更新开票ID
//                            await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), updateInvoiceOrder);
//                            await AddInvoiceOrderLog(order, OrderLogEvent.OpenSuccess, "重新开票：" + openResult.Data);
//                        }
//                        else if (openResult.Code == -1)// 超时
//                        {
//                            await AddInvoiceOrderLog(order, OrderLogEvent.OpenTimeout, "重新开票：" + openResult.Message);
//                        }
//                        else
//                        {
//                            await AddInvoiceOrderLog(order, OrderLogEvent.OpenFail, "重新开票：" + openResult.Message);
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        await AddInvoiceOrderLog(order, OrderLogEvent.OpenFail, "重新开票：" + ex.Message);
//                    }
                }

            }
        }

        public static async Task<string> RefreshInvoice(RefreshInvoiceRequest request)
        {
            var platforms = new List<InvoicePlatform>()
            {
                InvoicePlatform.HXSH,
                InvoicePlatform.BWCloud,
                InvoicePlatform.ZSUKEY,
                InvoicePlatform.BWCloud_Local,
                InvoicePlatform.NN_Open,
                InvoicePlatform.HX51FP,
                InvoicePlatform.ZSESY,
                InvoicePlatform.BWCloudV6,
                InvoicePlatform.BWSHAEI,
                InvoicePlatform.JDY_XH,
                InvoicePlatform.SH_GZ,
                InvoicePlatform.NN_OpenAEI,
                InvoicePlatform.NSTAEI,
                InvoicePlatform.SGJTAEI,
                InvoicePlatform.LQFZAEI,
                InvoicePlatform.XTDAEI,
                InvoicePlatform.GDY
            };

            var orderList = await invoiceOrderRepo.GetListAsync(e => e.InvoiceTime >= request.StartTime && e.InvoiceTime <= request.EndTime
                    && e.InvoiceStatus == InvoiceStatus.InvoiceSuccess
                    && platforms.Contains(e.Platform));
            var mallids = new List<long>();
            if (orderList != null && orderList.Count > 0)
            {
                foreach (var order in orderList)
                {
                    if (!string.IsNullOrEmpty(order.InvoiceUrl) && order.InvoiceUrl.Contains("oss.mallcoo.cn"))
                    {
                        // 判断发票文件大小
                        var pdfLen = await CommonUtil.GetPDFLength(order.InvoiceUrl);
                        if (pdfLen <= 10000)
                        {
                            if (!mallids.Contains(order.MallID))
                            {
                                mallids.Add(order.MallID);
                            }
                            UpdateDefinition<InvoiceOrder> updateInvoiceOrder = InvoiceOrderRepo.Update.Set(s => s.RetryCount, 1)
                                .Set(s => s.InvoiceStatus, InvoiceStatus.InvoiceOpening)
                                .Set(s => s.InvoiceTime, DateTime.Now.AddMinutes(-10));
                            // 立即更新开票查询次数
                            await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), updateInvoiceOrder);
                        }
                    }
                }
            }

            return string.Join(",", mallids);
        }




        public static async Task<InvoicePYTNotifyResponse> InvoicePYTNotify(InvoicePYTNotifyRequest request)
        {
            if(request.invoiceMain == null)
            {
                return new InvoicePYTNotifyResponse
                {
                    code = "1",
                    message = "无效的开票参数"
                };
            }
            // 订单
            var order = await invoiceOrderRepo.GetAsync(e => e.InvoiceID == request.invoiceMain.salesbillNo
                && e.SalesTaxNo == request.invoiceMain.sellerTaxNo && e.Platform == InvoicePlatform.PYTAEI);
            if (order == null)
            {
                return new InvoicePYTNotifyResponse
                {
                    code = "1",
                    message = "无效的开票单"
                };
            }

            if (request.invoiceMain.status == 0)//作废
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, "该发票已作废", "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceFail;  // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }
            else if (request.invoiceMain.redFlag == 5)// 红冲票
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, "该发票已红冲", "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceFail;  // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }
            else
            {
                await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceSuccess, "", "第三方回写状态");
                order.InvoiceStatus = InvoiceStatus.InvoiceSuccess;
                order.InvoiceDetail = new InvoiceDetail
                {
                    InvoiceCode = request.invoiceMain.invoiceCode,
                    InvoiceNo = request.invoiceMain.invoiceNo,
                };
                order.HasInvoiceUrl = false;
                if (!string.IsNullOrEmpty(request.invoiceMain.pdfPath))
                {
                    order.InvoiceUrl = request.invoiceMain.pdfPath;
                    var tuple = await order.DownloadAndUploadFile(order.InvoiceUrl);
                    if (tuple.Item1 == 1)
                    {
                        order.InvoiceUrl = tuple.Item2;
                        order.HasInvoiceUrl = true;
                    }
                    else
                    {
                        await AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToMcFail, "发票文件上传失败", tuple.Item2);
                        return new InvoicePYTNotifyResponse
                        {
                            code = "0",
                            message = "发票文件未生成"
                        };
                    }
                }
                // 更新订单
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus).Set(e => e.InvoiceTime, DateTime.Now)
                     .Set(e => e.InvoiceDetail, order.InvoiceDetail).Set(e => e.InvoiceUrl, order.InvoiceUrl)
                     .Set(e => e.HasInvoiceUrl, order.HasInvoiceUrl);
                await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
            }

            return new InvoicePYTNotifyResponse()
            {
                code = "1",
                message = ""
            };
        }

        public static async Task<string> ResetInvoiceTime(WxAccessTokenRequest request)
        {
            var orderList = await invoiceOrderRepo.GetListAsync(e=> e.InvoiceStatus 
                == InvoiceStatus.InvoiceOpening && e.MallID == request.MallID);
            foreach (var order in orderList)
            {
               var result =  await invoiceOrderRepo.FindOneAndUpdateAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID),
                                InvoiceOrderRepo.Update.Set(e => e.InvoiceTime, DateTime.Now)
                                .Set(e => e.RetryCount, 1));
            }
            return $"{request.MallID}_{orderList.Count}";
        }

        /// <summary>
        /// 票易通发票作废
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<InvoicePYTNotifyResponse> InvoicePYTCancel(InvoicePYTCancelRequest request)
        {
            if (request.main == null || request.main.Count == 0)
            {
                return new InvoicePYTNotifyResponse
                {
                    code = "1",
                    message = "无效的开票参数"
                };
            }

            foreach (var item in request.main)
            {
                if (!string.IsNullOrEmpty(item.processRemark) && item.processRemark == "作废成功")
                {
                    // 订单
                    var order = await invoiceOrderRepo.GetAsync(e => e.InvoiceID
                        == item.salesbillNo && e.InvoiceStatus == InvoiceStatus.InvoiceOpening
                        && e.Platform == InvoicePlatform.PYTAEI);
                    if (order == null)
                    {
                        return new InvoicePYTNotifyResponse
                        {
                            code = "1",
                            message = "无效的开票单"
                        };
                    }
                    if (order.InvoiceStatus == InvoiceStatus.InvoiceSuccess && order.HasInvoiceUrl)
                    {
                        return new InvoicePYTNotifyResponse()
                        {
                            code = "1",
                            message = ""
                        };
                    }
                    
                    await AddInvoiceOrderLog(order, OrderLogEvent.InvoiceFail, "该发票已作废", "第三方回写状态");
                    order.InvoiceStatus = InvoiceStatus.InvoiceFail;  // 更新订单
                    var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID);
                    var updator = InvoiceOrderRepo.Update.Set(e => e.InvoiceStatus, order.InvoiceStatus);
                    await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                }
            }
            
            return new InvoicePYTNotifyResponse()
            {
                code = "1",
                message = ""
            };
        }
    }
}
