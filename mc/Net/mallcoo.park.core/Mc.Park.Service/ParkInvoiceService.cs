using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Service.ContractModel;
using Mc.InvoiceCenter.Client;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.ContractModel.Custom;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class ParkInvoiceService : BasicParkService
    {
        public const string spmc = "车辆停放服务";
        public const string spflbm = "3040502";
        public const long spbm = 3040502020200000000;
        public const double slv = 0.03;
        public const string unit = "次";

        public async Task<GetInvoiceCenterResponse> ApplyIC(long mallID, List<long> orderIDs, long uid, string ReturnUrl = "", long IsPark = 0, string Busnumber = "", string UUID = "")
        {
            GetInvoiceCenterResponse result = new GetInvoiceCenterResponse();
            result.Data = new InvoiceCenterModel();
            string spmc_r = spmc;
            double slv_r = slv;
            string spflbm_r = spflbm;
            long spbm_r = spbm;
            string spec_r = string.Empty;
            string unit_r = unit;
            try
            {

                #region  判断车场是否支持发票
                var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.InvoiceNotSupport.GetValue();
                    result.Message = Code.CodeEnum.InvoiceNotSupport.GetDesc();
                    return result;
                }
                var invoice = await parkFeeInvoiceSetRepo.GetModel(mallID);
                if (invoice == null || invoice.InvoiceType != Enum.InvoiceType.Electronic)
                {
                    result.Code = Code.CodeEnum.InvoiceNotSupport.GetValue();
                    result.Message = Code.CodeEnum.InvoiceNotSupport.GetDesc();
                    return result;
                }

                // 分车场获取对应信息
                if (IsPark == 1)
                {
                    var invoiceInfo = invoice.invoiceSetSplitInfo.FirstOrDefault(x => x.ParkID == (long.Parse(Busnumber)));
                    if (invoiceInfo != null)
                    {
                        if (!string.IsNullOrWhiteSpace(invoiceInfo.Name))
                        {
                            spmc_r = invoiceInfo.Name;
                        }
                        spflbm_r = invoiceInfo.ClassificationCode;
                        spbm_r = invoiceInfo.GoodsCode;
                        slv_r = invoiceInfo.TaxRate;
                        spec_r = !string.IsNullOrWhiteSpace(invoiceInfo.Specs) ? invoiceInfo.Specs : "";
                        unit_r = invoiceInfo.Unit;
                    }
                    else
                    {
                        result.Code = Code.CodeEnum.InvoiceNotSupport.GetValue();
                        result.Message = Code.CodeEnum.InvoiceNotSupport.GetDesc();
                        return result;
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(invoice.Name))
                    {
                        spmc_r = invoice.Name;
                    }
                    spflbm_r = invoice.ClassificationCode;
                    spbm_r = invoice.GoodsCode;
                    slv_r = invoice.TaxRate;
                    spec_r = !string.IsNullOrWhiteSpace(invoice.Specs) ? invoice.Specs : "";
                    unit_r = invoice.Unit;
                }
               
                #endregion

                // 判断orderIDs中是否含有已申请过的记录
                List<long> invoiceOrderList = new List<long>();
                ParkInvoiceCenter model = new ParkInvoiceCenter();
                string BusiOld = string.Empty;
                bool isUUidHandle = false;
                if (uid == 0 && !string.IsNullOrWhiteSpace(UUID) || uid > 0)
                {
                    List<ParkInvoiceCenter> inoviceList = new List<ParkInvoiceCenter>();
                    if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
                    {
                        inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0);
                    }
                    else if (uid > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(UUID))
                        {
                            inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && (x.ApplicantID == uid || x.ApplyUUID == UUID));
                        }
                        else
                        {
                            inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid);
                        }
                    }

                    inoviceList.ForEach(x => {
                        if (x.InvoiceStatus == Enum.InvoiceStatesType.Success || ((x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess) && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.Invoice_ExpireMinutes)))
                        {
                            invoiceOrderList.AddRange(x.OrderIDs);
                            if (x.OrderIDs.All(orderIDs.Contains) && x.OrderIDs.Count == orderIDs.Count)
                            {
                                model = x;
                                BusiOld = x.BuisNo;
                            }
                        }
                    });
                }
                else if (string.IsNullOrWhiteSpace(UUID))
                {
                    // 多个订单直接返回失败
                    if (orderIDs.Count > 1)
                    {
                        result.Code = CodeEnum.RepeatSubmit.GetValue();
                        result.Message = "多订单无法申请开票";
                        return result;
                    }
                    // 针对单个订单处理，直接检查订单是否已开票
                    var orderIDParam = orderIDs[0];
                    var inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && x.OrderIDs.Contains(orderIDParam), sortExp: x => x.ID, sortType: SortType.Descending);
                    inoviceList.ForEach(x => {
                        if (x.InvoiceStatus == Enum.InvoiceStatesType.Success || ((x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess) && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.Invoice_ExpireMinutes)))
                        {
                            invoiceOrderList.AddRange(x.OrderIDs);
                            if (x.OrderIDs.All(orderIDs.Contains) && x.OrderIDs.Count == orderIDs.Count)
                            {
                                model = x;
                                BusiOld = x.BuisNo;
                            }
                        }
                    });
                    isUUidHandle = true;
                }

                if (string.IsNullOrWhiteSpace(BusiOld) && invoiceOrderList.Intersect(orderIDs).Count() > 0)
                {
                    result.Code = CodeEnum.RepeatSubmit.GetValue();
                    result.Message = "此订单已申请开票，请前往开票记录查看";//CodeEnum.RepeatSubmit.GetDesc();
                    return result;
                }

                int totalPrice = 0;
                List<BusinessOrderModel> OrderList = new List<BusinessOrderModel>();
                List<InvoiceProjectModel> ProjectList = new List<InvoiceProjectModel>();

                var orderList = await orderRepo.GetListAsync(x => orderIDs.Contains(x.ID));
                // 判断是否有订单已经成功
                var orderSucList = orderList.Where(x => x.InvoiceStatus == InvoiceStatesType.Success).ToList();
                if (orderSucList.Count > 0)
                {
                    result.Code = CodeEnum.RepeatSubmit.GetValue();
                    result.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return result;
                }

                totalPrice = (int)orderList.Select(x => x.OrderPrice).Sum();

                 int sl = orderIDs.Count();

                orderList.ForEach(x=> {
                    OrderList.Add(new BusinessOrderModel() {
                        OrderNo = x.OrderTradeNo,
                        PayNo = x.PayOrderID,
                        OfflineOrderNo = x.FeeID,
                        PlateNo = !string.IsNullOrWhiteSpace(x.PlateNo) ? x.PlateNo : x.Barcode
                    });
                });

                ProjectList.Add(new InvoiceProjectModel() {
                    spmc = spmc_r,
                    spbm = spbm_r,
                    flbm = spflbm_r,
                    je = totalPrice,
                    slv = slv_r,
                    ggxh = spec_r,
                    dw = unit_r,
                    sl = sl
                });

                if (string.IsNullOrWhiteSpace(BusiOld))
                {
                    model.MallID = mallID;
                    model.OrderIDs = orderIDs;
                    model.OrderNos = orderList.Select(x => x.OrderTradeNo).ToList();
                    model.ApplicantID = uid;
                    model.ApplyUUID = UUID;
                    model.CreateTime = DateTime.Now;
                    model.InvoiceStatus = InvoiceStatesType.Applying;
                    model.BuisNo = await Mc.Park.Service.IncrementedService.GetInstance.GetInvoiceBusiNo(mallID);
                    model.Price = totalPrice;
                    await iCenterRepo.InsertAsync(model, MongoDB.Driver.WriteConcern.Acknowledged);
                }

                result.Data.ID = model.ID;
                result.Data.MallID = mallID;

                //开票中心，进行预下单操作
                var request = new InvoiceCenter.ClientApp.Service.ContractModel.CreateInvoiceOrderRequest()
                {
                    MallID = mallID,
                    UID = uid,
                    BusinessType = BusinessType.ParkingLot,
                    BusinessOrderNo = model.BuisNo,
                    OrderNum = orderList.Count,
                    InvoiceAmount = totalPrice,
                    OrderList = OrderList,
                    ProjectList = ProjectList,
                    ExpireMinutes = Mc.Park.Service.ConfigUtil.Invoice_ExpireMinutes,
                    ReturnUrl = ReturnUrl,
                    OrderTime = orderList.Select(x => x.UpdateTime).Min(),
                    OrderEndTime = orderList.Select(x => x.UpdateTime).Max(),
                    RefID = UUID
                };
                if (IsPark == 1)
                {
                    request.Busnumber = Busnumber;
                }
                var res = await APIClient.GetInstance.CreateInvoiceOrderAsync(request);
                if (res.Code == 1)
                {
                    string InvoiceOrderNo = res.Data.InvoiceOrderNo;
                    result.Data.InvoiceOrderNo = InvoiceOrderNo;
                    var invoiceStatus = InvoiceStatesType.Opening;
                    switch (res.Data.InvoiceStatus)
                    {
                        case 1:
                        case 2:
                            invoiceStatus = InvoiceStatesType.Opening;
                            break;
                        case 3:
                            invoiceStatus = InvoiceStatesType.Success;
                            break;
                    }
                    await iCenterRepo.FindOneAndUpdateAsync(x => x.ID == model.ID && x.InvoiceStatus != InvoiceStatesType.Success, x => x.Set(m => m.InvoiceOrderNo, InvoiceOrderNo).Set(m => m.InvoiceStatus, invoiceStatus), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                    #region 更新订单发票状态
                    try
                    {
                        for (int i = 0; i < orderList.Count; i++)
                        {
                            var orderNow = orderList[i];
                            await orderRepo.FindOneAndUpdateAsync(x => x.ID == orderNow.ID && x.InvoiceStatus != InvoiceStatesType.Success, x => x.Set(m => m.InvoiceOrderNo, InvoiceOrderNo).Set(m => m.InvoiceStatus, invoiceStatus));
                        }
                    }
                    catch { }
                    #region 添加发票任务
                    try
                    {
                        if (invoiceStatus != InvoiceStatesType.Success)
                        {
                            // 添加发票任务
                            await orderInvoiceFixTaskRepo.InsertAsync(new OrderInvoiceFixTask()
                            {
                                MallID = mallID,
                                UID = uid,
                                InvoiceOrderNo = InvoiceOrderNo,
                                InvoiceOrderID = model.ID,
                                OrderIDs = orderIDs
                            });
                        }
                    }
                    catch { }
                    #endregion
                    #endregion
                    result.Data.BusinessOrderNo = res.Data.BusinessOrderNo;
                    result.Data.ReturnUrl = res.Data.ReturnUrl;
                }
                else
                {
                    if (res.Code == 1002)// [Description("存在已下单、已开票或开票中的订单")]
                    {
                        result.Code = Mall.Code.CodeEnum.RepeatSubmit.GetValue();
                        result.Message = Mall.Code.CodeEnum.RepeatSubmit.GetDesc();
                    }
                    else
                    {
                        await iCenterRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, x => x.Set(m => m.InvoiceOrderNo, "").Set(m => m.InvoiceStatus, InvoiceStatesType.ApplyFail), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    }
                    result.Code = res.Code;
                    result.Message = res.Message;
                }
               
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        #region 发票服务
        /// <summary>
        /// 发票申领
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetInvoiceResponse> Apply(long mallID, List<long> orderIDs, long uid, string UUID = "")
        {
            GetInvoiceResponse result = new GetInvoiceResponse();
            result.Data = new InvoiceModel();

            try
            {
                // 判断车场是否支持发票
                var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
                if (park == null || !park.IsForInvoice)
                {
                    result.Code = Code.CodeEnum.InvoiceNotSupport.GetValue();
                    result.Message = Code.CodeEnum.InvoiceNotSupport.GetDesc();
                    return result;
                }

                // 判断orderIDs中是否含有已申请过的记录
                List<long> invoiceOrderList = new List<long>();
                List<ParkFeeInvoice> inoviceList = new List<ParkFeeInvoice>();
                if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
                {
                    inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0);
                }
                else if (uid > 0)
                {
                    if (!string.IsNullOrWhiteSpace(UUID))
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && (x.ApplicantID == uid || x.ApplyUUID == UUID));
                    }
                    else
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid);
                    }
                }

                inoviceList.ForEach(x => invoiceOrderList.AddRange(x.OrderIDs));
                if (invoiceOrderList.Intersect(orderIDs).Count() > 0)
                {
                    result.Code = CodeEnum.RepeatSubmit.GetValue();
                    result.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return result;
                }

                double totalPrice = 0;
                var orderList = await orderRepo.GetListAsync(x => orderIDs.Contains(x.ID));
                // 判断是否有订单已经成功
                var orderSucList = orderList.Where(x => x.InvoiceStatus == InvoiceStatesType.Success).ToList();
                if (orderSucList.Count > 0)
                {
                    result.Code = CodeEnum.RepeatSubmit.GetValue();
                    result.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return result;
                }
                foreach (var price in orderList.Select(x => x.OrderPrice))
                {
                    totalPrice += price;
                }

                //获取用户
                MallCardGetResponse mallCard = new MallCardGetResponse();
                var user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                if (user.Code == 1 && user.Data != null)
                    mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid });

                var vcode = await UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetNum10ByIDAsync(UniqueCode.Client.UCodeType.ParkingLot, orderIDs[0]);
                ParkFeeInvoice parkFeeInvoice = new ParkFeeInvoice();
                parkFeeInvoice.ApplicantCardNo = (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) ? mallCard.Data.CardNo : "";
                parkFeeInvoice.ApplicantMobile = (user.Code == 1 && user.Data != null) ? user.Data.Mobile : "";
                parkFeeInvoice.MallID = mallID;
                parkFeeInvoice.OrderIDs = orderIDs;
                parkFeeInvoice.OrderNos = orderList.Select(x => x.OrderNo).ToList();
                parkFeeInvoice.ApplicantID = uid;
                parkFeeInvoice.ApplyUUID = UUID;
                parkFeeInvoice.CreateTime = DateTime.Now;
                parkFeeInvoice.IsGetInvoice = false;
                parkFeeInvoice.VCode = vcode.Data;
                parkFeeInvoice.Price = totalPrice;
                await invoiceRepo.InsertAsync(parkFeeInvoice, MongoDB.Driver.WriteConcern.Acknowledged);

                // 开票成功，修改对应订单的开票状态字段
                await parkFeeOrderRepo.UpdateManyAsync(x => orderIDs.Contains(x.ID), x => x.Set(m => m.InvoiceStatus, InvoiceStatesType.Success).Set(m => m.InvoiceOrderNo, parkFeeInvoice.VCode));

                result.Data.ID = parkFeeInvoice.ID;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取发票列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetInvoiceListResponse> List(long mallID, long uid, string UUID = "")
        {
            GetInvoiceListResponse result = new GetInvoiceListResponse();
            result.Data = new List<InvoiceModel>();
            try
            {
                List<ParkFeeInvoice> inoviceList = new List<ParkFeeInvoice>();
                if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
                {
                    inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0, sortExp: x => x.ID, sortType: SortType.Descending);
                }
                else if (uid > 0)
                {
                    if (!string.IsNullOrWhiteSpace(UUID))
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && (x.ApplicantID == uid || x.ApplyUUID == UUID), sortExp: x => x.ID, sortType: SortType.Descending);
                    }
                    else
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid, sortExp: x => x.ID, sortType: SortType.Descending);
                    }
                }
                foreach (var item in inoviceList)
                {
                    result.Data.Add(GetData(item));
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取发票详情
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<GetInvoiceResponse> Detail(string invoiceID, string InvoiceOrderNo)
        {
            GetInvoiceResponse result = new GetInvoiceResponse();
            result.Data = new InvoiceModel();
            try
            {
                ParkFeeInvoice invoice = null;
                if (!string.IsNullOrWhiteSpace(invoiceID))
                {
                    invoice = await invoiceRepo.GetAsync(x => x.ID == invoiceID);
                }
                else if (!string.IsNullOrWhiteSpace(InvoiceOrderNo))
                {
                    invoice = await invoiceRepo.GetModelByCode(InvoiceOrderNo);
                }

                if (invoice == null)
                {
                    result.Code = Code.CodeEnum.InvoiceNotExsit.GetValue();
                    result.Message = Code.CodeEnum.InvoiceNotExsit.GetDesc();
                    return result;
                }

                var park = await parkRepo.GetAsync(x => x.MallID == invoice.MallID && x.Status == Park.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
                result.Data = GetData(invoice, park != null ? park.Tel : "", park != null ? park.ForInvoiceDesc : "");
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }


        public async Task<InvoiceCenterNotifyResponse> InvoiceCenterNotify(string invoiceNo, int invoiceState)
        {
            InvoiceCenterNotifyResponse invoiceCenterNotifyResponse = new InvoiceCenterNotifyResponse();
            try
            {
                InvoiceStatesType invoiceStatesType = InvoiceStatesType.Applying;
                switch (invoiceState)
                {
                    case -1:
                        invoiceStatesType = InvoiceStatesType.PreOrderTimeout;
                        break;
                    case 3:
                        invoiceStatesType = InvoiceStatesType.Success;
                        break;
                    case -3:
                    case -4:
                        invoiceStatesType = InvoiceStatesType.Fail;
                        break;
                    case -2:
                        invoiceStatesType = InvoiceStatesType.Timeout;
                        break;
                }
                if (invoiceStatesType != InvoiceStatesType.Applying)
                {
                    var invoice = await iCenterRepo.GetAsync(x => x.InvoiceOrderNo == invoiceNo);
                    if (invoice != null)
                    {
                        await iCenterRepo.FindOneAndUpdateAsync(x => x.ID == invoice.ID, x => x.Set(m => m.InvoiceStatus, invoiceStatesType).Set(m => m.UpdateTime, DateTime.Now));
                        if (invoice.OrderNos?.Count > 0)
                        {
                            for (int i = 0; i < invoice.OrderNos.Count; i++)
                            {
                                var order = invoice.OrderNos[i];
                                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == order, x => x.Set(m => m.InvoiceStatus, invoiceStatesType));
                            }
                        }
                    }
                }
                else
                {
                    invoiceCenterNotifyResponse.Code = -2;
                    invoiceCenterNotifyResponse.Message = "发票状态未收集";
                }
            }
            catch {}
            return invoiceCenterNotifyResponse;
        }

        #endregion


        public async Task<GetInvoiceSetResponse> GetInvoiceSet(long mallID)
        {
            GetInvoiceSetResponse result = new GetInvoiceSetResponse();
            result.Data = new InvoiceSetModel();
            try
            {
                var invoice = await parkFeeInvoiceSetRepo.GetModel(mallID);
                if (invoice == null)
                {
                    result.Code = Code.CodeEnum.InvoiceNotSupport.GetValue();
                    result.Message = Code.CodeEnum.InvoiceNotSupport.GetDesc();
                    return result;
                }
                result.Data.InvoiceType = invoice.InvoiceType;
                result.Data.IsParkInvoice = invoice.IsParkInvoice;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }


        /// <summary>
        /// 定制开票
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="OrderTradeNo"></param>
        /// <returns></returns>
        public async Task<GetInvoiceSetDZResponse> GetInvoiceSetDZ(long mallID, string OrderTradeNo)
        {
            GetInvoiceSetDZResponse result = new GetInvoiceSetDZResponse();
            result.Data = new InvoiceSetDZModel()
            {
                IsSupportInvioce = false,
                InvioceUrl = ""
            };
            List<long> MallIDDZ = new List<long>()
            {
                10296
            };
            if (ConfigUtil.EnvironmentType == 2)
            {
                MallIDDZ = new List<long>()
                {
                    11549,
                    11550,
                    11949
                };
            }
            try
            {
                if (!MallIDDZ.Contains(mallID))
                {
                    result.Code = Code.CodeEnum.InvoiceNotSupport.GetValue();
                    result.Message = Code.CodeEnum.InvoiceNotSupport.GetDesc();
                    return result;
                }
                var orderInfo = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo);
                if (orderInfo == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                var res = GetInvoiceInfo(mallID, orderInfo);
                result.Data.IsSupportInvioce = res.Item1;
                result.Data.InvioceUrl = res.Item2;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取定制
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private Tuple<bool, string> GetInvoiceInfo(long mallID, ParkFeeOrder order)
        {
            bool IsSupportInvioce = false;
            string InvioceUrl = string.Empty;

            switch (mallID)
            {
                case 11549:
                case 11550:
                    IsSupportInvioce = true;
                    var prefix = $"https://fpj{(ConfigUtil.EnvironmentType == 2 ? "" : "test")}.datarj.com/einv/kptService/kmgc/";
                    var dataInfo = new
                    {
                        on = order.OrderTradeNo,
                        ot = order.CreateTime.ToString("yyyyMMddHHmmss"),
                        pr = (order.OrderPrice / 100.0).ToString("0.##"),
                        sn = "kmgc_01",
                        sp = "",
                        qt = "",
                        type = "2"
                    };
                    var dataStr = Newtonsoft.Json.JsonConvert.SerializeObject(dataInfo);
                    var str = Util.EncryptHelper.MD5EncryptTo32($"data={dataStr}&key=75a576782ffe3fb7917f92696c0d386b");
                    var basestr = CommonUtil.EncodeBase64($"data={dataStr}&si={str}");
                    InvioceUrl = $"{prefix}{basestr}";
                    break;
                case 10296:
                    if (ConfigUtil.EnvironmentType != 2)
                    {
                        IsSupportInvioce = true;
                        //var prefix_t = $"https://fpj{(ConfigUtil.EnvironmentType == 2 ? "" : "test")}.datarj.com/einv/kptService/kmgc/";
                        var prefix_t = $"https://fw11.shdzfp.com:38443/app/pdf/proUrl?bm=tc8tUv&mw=";
                        var spbm = "8888";
                        var dataStr_t = $"9131010973540038X5;KPD01;{order.OrderTradeNo};{order.OrderTradeNo}{order.ID};{order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")};{spbm},1,{(order.OrderPrice / 100.0).ToString("0.##")};停车费";
                        var basestr_t = CommonUtil.Encrypt3DES($"{dataStr_t}", "AVk2ZTgyZ2I5MWEyMDk2ZA==");
                        InvioceUrl = $"{prefix_t}{basestr_t}";

                        //var prefix_t = $"http://fw2test.shdzfp.com:15007/app/pdf/proUrl?bm=Jw0001&mw=";
                        //var spbm = "1000";
                        //var dataStr_t = $"913101010000000090;KPD01;{order.OrderTradeNo};{order.OrderTradeNo}{order.ID};{order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")};{spbm},1,{(order.OrderPrice / 100.0).ToString("0.##")};停车费";
                        //var basestr_t = CommonUtil.Encrypt3DES($"{dataStr_t}", "9oyKs7cVo1yYzkuisP9bhA==");
                        //InvioceUrl = $"{prefix_t}{basestr_t}";
                    }
                    break;
                case 11949:
                    //销方纳税识别号： 9131010973540038X5
                    //开票点编码： KPD01
                    //商品编码： 8888
                    //编码： Bc7tUm
                    IsSupportInvioce = true;
                    var prefix_11949 = $"https://fw11.shdzfp.com:38443/app/pdf/proUrl?bm=tc8tUv&mw=";
                    var spbm_11949 = "8888";
                    var dataStr_11949 = $"9131010973540038X5;KPD01;{order.OrderTradeNo};{order.OrderTradeNo}{order.ID};{order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")};{spbm_11949},1,{(order.OrderPrice / 100.0).ToString("0.##")};停车费";
                    var basestr_11949 = CommonUtil.Encrypt3DES($"{dataStr_11949}", "AVk2ZTgyZ2I5MWEyMDk2ZA==");
                    InvioceUrl = $"{prefix_11949}{basestr_11949}";
                    break;
            }

            return new Tuple<bool, string>(IsSupportInvioce, InvioceUrl);
        }

        #region DTO对象转换
        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private InvoiceModel GetData(ParkFeeInvoice data, string tel = "", string invoiceIntro = "")
        {
            return new InvoiceModel()
            {
                ID = data.ID,
                CreateTime = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                IsGetInvoice = data.IsGetInvoice,
                VCode = data.VCode,
                Price = data.Price,
                Tel = tel,
                InvoiceIntro = invoiceIntro,
                OrderIDs = data.OrderIDs
            };
        } 
        #endregion
    }
}
