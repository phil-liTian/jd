using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.EF.BatchCustom.Model;
using ShoppingMall.CMS.Repository.MongoDB.BatchCustom;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.BatchCustom
{
    /// <summary>
    /// 批量下单相关
    /// </summary>
    public class BatchCustomOrderBusiness
    {
        #region GetInstance

        private static Lazy<BatchCustomOrderBusiness> _instance = new Lazy<BatchCustomOrderBusiness>(() => new BatchCustomOrderBusiness());
        public static BatchCustomOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private CreateCustomOrderTaskRepository createCustomOrderTaskRep => RepositoryContainer.Resolve<CreateCustomOrderTaskRepository>();

        private BCImportDetailRepository bcImportDetailRep => RepositoryContainer.Resolve<BCImportDetailRepository>();

        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceRepository orderTradeInvoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceRepository>();


        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        DownLoadTaskRepositoryAsync downLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        /// <summary>
        /// 批量定制单优化详情
        /// </summary>
        BCOrderPromotionDetailRepository bcOrderPromotionDetailRep => RepositoryContainer.Resolve<BCOrderPromotionDetailRepository>();

        #endregion

        /// <summary>
        /// 获取批量定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetBCOrderListDto>> GetPageList(GetBCustomOrderRequest request)
        {
            var result = new PageResult<List<GetBCOrderListDto>>();
            if (request == null || request.MallID <= 0)
            {
                result.SetErrorMsg("参数错误");
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var pageResult = work.BatchCustomOrderRep.GetPageList(work, request.MallID, request.ProductName, request.OrderStatus, request.BCOrderNo, request.UserName, request.Mobile, request.PayType, request.PageIndex, request.PageSize, request.BCReturnStatus);
                result.Data = ModelConverter.ConvertObject<List<BacthCustomOrderRepDto>, List<GetBCOrderListDto>>(pageResult.Item2);
                var orderIds = result.Data.Select(x => x.ID).ToList();
                var orderReturns = work.BatchCustomReturnOrderRep.GetList(x => orderIds.Contains(x.BCOrderID) && x.Status == Status.Normal && x.ReturnStatus != BCReturnStatus.Cancel && x.ReturnStatus != BCReturnStatus.Reject).ToList();
                if (orderReturns.Count > 0)
                {
                    foreach (var item in result.Data)
                    {
                        item.OrderReturnStatus = orderReturns.OrderByDescending(x => x.ID).FirstOrDefault(x => x.BCOrderID == item.ID)?.ReturnStatus ?? 0;
                    }
                }
                result.Count = pageResult.Item1;
            }
            if (result.Count > 0)
            {
                //获取发票信息
                var orderTradeIds = result.Data.Select(x => x.OrderTradeID).ToList();
                var invoices = orderTradeInvoiceRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID) && x.Status == Status.Normal);

                //获取优惠信息
                var orderIds = result.Data.Select(x => x.ID).ToList();
                var promotions = bcOrderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.Type == OrderPromotionDetailType.Order).ToList();


                foreach (var item in result.Data)
                {
                    var invoice = invoices.FirstOrDefault(x => x.OrderTradeID == item.OrderTradeID);
                    item.HaveInvoice = invoice != null;
                    item.InvoiceType = invoice?.InvoiceType;

                    foreach (var detail in item.ProductList)
                    {
                        var detailPromotion = promotions?.FirstOrDefault(x => x.OrderDetailId == detail.ID && x.Type == OrderPromotionDetailType.Order);
                        if (detailPromotion != null && detailPromotion.PromotionItems != null)
                        {
                            var couponPromotions = detailPromotion.PromotionItems.Where(x => x.Type == PromotionType.DiscountCoupon || x.Type == PromotionType.Vouchers).ToList();
                            var pointPromotions = detailPromotion.PromotionItems.Where(x => x.Type == PromotionType.ProductBonus).ToList();
                            detail.CouponPromotion = couponPromotions != null ? couponPromotions.Sum(x => x.SubPromotionPrice) : 0;
                            detail.PointPromotion = pointPromotions != null ? pointPromotions.Sum(x => x.SubPromotionPrice) : 0;
                            detail.Points = pointPromotions != null ? Math.Abs(pointPromotions.Sum(x => x.SubPromotionPoints)) : 0;
                        }
                    }
                }
            }
            return result;
        }



        /// <summary>
        /// 生成批量下单任务
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result CreateCustomOrderTask(CreateCustomOrderRequest request, CMSUserSModel user)
        {
            var result = new Result();
            BatchCustomOrder bcOrder = null;
            //添加分布式锁
            var locked = rep_Redis.LockeTake(request.OrderNo, "CreateCustomOrderTask");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                bcOrder = work.BatchCustomOrderRep.Get(x => x.MallID == request.MallID && x.BCOrderNo == request.OrderNo);
                if (bcOrder == null)
                {
                    result.SetError("参数错误，未查询到指定批量下单订单");
                    rep_Redis.LockRelease(request.OrderNo, "CreateCustomOrderTask");
                    return result;
                }
                var returnOrder = work.BatchCustomReturnOrderRep.Get(x => x.BCOrderID == bcOrder.ID && x.Status == Status.Normal && x.ReturnStatus != BCReturnStatus.Cancel && x.ReturnStatus != BCReturnStatus.Reject);
                if (returnOrder != null)
                {
                    result.SetError($"当前订单退款中");
                    if (returnOrder.ReturnStatus == BCReturnStatus.Returned)
                    {
                        result.SetError($"当前订单已退款");
                    }
                    rep_Redis.LockRelease(request.OrderNo, "CreateCustomOrderTask");
                    return result;
                }
                if (bcOrder.BCOrderStatus != BCOrderStatus.Payed && bcOrder.BCOrderStatus != BCOrderStatus.PartCompleted && bcOrder.BCOrderStatus != BCOrderStatus.CompleteFail)
                {
                    result.SetError($"当前订单状态不可生成：{bcOrder.BCOrderStatus.GetDescription()}");
                    rep_Redis.LockRelease(request.OrderNo, "CreateCustomOrderTask");
                    return result;
                }
                var importDetailCount = bcImportDetailRep.Count(x => x.MallID == request.MallID && x.ImportStatus == BCImportStatus.UnGenerate && x.BCOrderID == bcOrder.ID && x.Status == Status.Normal);
                if (importDetailCount == 0)
                {
                    result.SetError($"当前不存在可执行的导入明细，请检查");
                    rep_Redis.LockRelease(request.OrderNo, "CreateCustomOrderTask");
                    return result;
                }
                var isOk = work.BatchCustomOrderRep.UpdateStatus(bcOrder.ID, BCOrderStatus.OnCreate, user.Name, user.ID);
                if (!isOk)
                {
                    result.SetError("生成定制单失败，请刷新后重试");
                    rep_Redis.LockRelease(request.OrderNo, "CreateCustomOrderTask");
                    return result;
                }
            }
            var task = new CreateCustomOrderTask();
            task.MallID = bcOrder.MallID;
            task.BCOrderID = bcOrder.ID;
            task.BCOrderNo = bcOrder.BCOrderNo;
            bcImportDetailRep.UpdateMany(x => x.BCOrderID == bcOrder.ID && x.Status == Status.Normal && x.ImportStatus == Enum.BatchCustom.BCImportStatus.UnGenerate, x => x.Set(t => t.ImportStatus, Enum.BatchCustom.BCImportStatus.Generating));
            createCustomOrderTaskRep.Insert(task);
            rep_Redis.LockRelease(request.OrderNo, "CreateCustomOrderTask");
            return result;
        }


        /// <summary>
        /// 线下收款 确认
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result ConfirmRemit(ConfirmRemitRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result();
            OrderTrade orderTrade = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTrade = work.orderTradeRep.Get(x => x.MallID == request.MallID && x.ID == request.OrderTradeID);
            }
            if (orderTrade == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            if (orderTrade.OrderPayStatus != Enum.OrderPayStatus.Unpay)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "订单状态有误，请刷新后重试";
                return result;
            }
            var locked = rep_Redis.LockeTake(request.OrderTradeID.ToString(), "ConfirmRemit");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }

            List<BatchCustomOrder> batchCustomOrders = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                batchCustomOrders = work.BatchCustomOrderRep.GetList(x => x.OrderTradeID == orderTrade.ID).ToList();
            }

            if (batchCustomOrders == null || batchCustomOrders.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("获取批量定制单失败"));
                return result;
            }

            var checkRemit = batchCustomOrders.Any(x => x.BCOrderStatus != BCOrderStatus.UnPay || x.PayType != PayType.OfflineRemit
            || x.RemitStatus != Enum.Custom.RemitStatusEnum.UpPay);
            if (!checkRemit)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("批量定制单线下转账状态异常"));
                return result;
            }

            var req = new ContractModel.ShoppingService.Order.PayCallBackRequest
            {
                Amount = orderTrade.TotalAmount,
                OrderNo = orderTrade.OrderTradeNo,
                PayChannel = (int)PayType.OfflineRemit,
                PaymentTime = DateTime.Now,
            };
            req.Sign = SignAndValidateHelper.SignRequest(req, "mallcoo_paycallback");
            var rep = ShoppingMall.Service.Client.APIClient.GetInstance.BCustomPayNotifySign(req);
            if (rep.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = rep.Message;
                rep_Redis.LockRelease(request.OrderTradeID.ToString(), "ConfirmRemit");
                return result;
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                work.BatchCustomOrderRep.UpdateWhenRemitConfirm(orderTrade.ID, Enum.Custom.RemitStatusEnum.Completed, currentCMSUser.Name, currentCMSUser.ID);
            }

            rep_Redis.LockRelease(request.OrderTradeID.ToString(), "ConfirmRemit");
            return result;
        }

        /// <summary>
        /// 获取发票信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<OrderInvoiceDomain> GetInvoice(BCOrderInvoiceRequest request)
        {
            var result = new Result<OrderInvoiceDomain>();
            var invoice = orderTradeInvoiceRep.Get(x => x.OrderTradeID == request.OrderTradeID && x.MallID == request.MallID && x.Status == Status.Normal) ?? new OrderTradeInvoice();
            var list = new List<OrderInvoiceDomain>();
            result.Data = new OrderInvoiceDomain
            {
                OrderTradeID = invoice.OrderTradeID,
                Email = invoice.Email,
                InvoiceContent = invoice.InvoiceContent.GetDescription(),
                TaxNO = invoice.TaxNO,
                Title = invoice.Title,
                Address = invoice.Province + invoice.City + invoice.District + invoice.Town + invoice.Address,
                Receiver = invoice.Receiver,
                ReceiverTel = invoice.ReceiverTel,
                TitleType = invoice.TitleType,
                InvoiceType = invoice.InvoiceType,
                BackAccount = invoice.BackAccount,
                CompanyAddress = invoice.CompanyAddress,
                CompanyBank = invoice.CompanyBank,
                CompanyMobile = invoice.CompanyMobile,
            };
            return result;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> Export(GetBCustomOrderRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.BatchOrderList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/batchOrder/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            int totalCount = GetPageList(request).Count;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;
            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetPageList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data, request.MallID, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion
            return result;
        }

        /// <summary>
        /// 生成Excel
        /// </summary>
        /// <param name="data"></param>
        /// <param name="mallID"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<GetBCOrderListDto> data, long mallID, string tempFilePath, string fileName)
        {
            var excelUtils = new ExcelUtils<BCOrderExcelModel>();
            excelUtils.SetHeaderForAuto();
            var rowIndex = 1;
            foreach (var item in data)
            {
                var tr = ModelConverter.ConvertObject<GetBCOrderListDto, BCOrderExcelModel>(item);
                tr.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                tr.UpdateTime = item.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                tr.OrderStatus = item.PayType == PayType.OfflineRemit && item.OrderStatus == BCOrderStatus.UnPay ? item.RemitStatus != Enum.Custom.RemitStatusEnum.Completed ? item.RemitStatusDesc : item.OrderStatusDesc : item.OrderStatusDesc;
                tr.ReturnOrderStatus =  item.OrderReturnStatusDesc;
                tr.HaveInvoice = item.HaveInvoice ? "是" : "否";
                foreach (var product in item.ProductList)
                {
                    tr.ProductName = product.ProductName;
                    tr.SkuName = product.SkuName;
                    tr.Quantity = product.Quantity;
                    tr.RemainQuantity = product.RemainQuantity;
                    tr.TotalPrice = product.TotalPrice;
                    tr.Points = product.Points;
                    tr.PointPromotion = product.PointPromotion;
                    tr.CouponPromotion = product.CouponPromotion;
                    tr.SubTotalPrice2 = product.SubTotalPrice2;
                    excelUtils.SetRowForAuto(rowIndex, tr);
                    rowIndex++;
                }

            }
            excelUtils.WriteToFile(tempFilePath, fileName);
        }


        /// <summary>
        /// 后台申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result ApplyReturnOrder(BCApplyReturnOrderRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.OrderNo))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.ReturnReason))
            {
                result.Code = CodeEnum.Error;
                result.Message = "请填写退款原因";
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var bcorder = work.BatchCustomOrderRep.Get(x => x.MallID == request.MallID && x.BCOrderNo == request.OrderNo);
                if (bcorder == null)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "参数错误";
                    return result;
                }
                var res = ShoppingMall.Service.Client.APIClient.GetInstance.BCustomApplyReturnOrder(new ContractModel.Custom.request.BCApplyReturnOrderRequest
                {
                    BCOrderID = bcorder.ID,
                    MallID = bcorder.MallID,
                    ForceAutoRefund = true,
                    Operator = user.Name,
                    OperatorID = user.ID,
                    ReturnNote = request.ReturnNote,
                    ReturnReason = request.ReturnReason,
                    UID = bcorder.UID
                });
                if (res.Code != 1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = res.Message;
                }
                return result;
            }
        }

        /// <summary>
        /// 定制单未支付取消
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result OrderCancel(BCustomOrderCancelRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID <= 0 || request.OrderTradeID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var bcorder = work.BatchCustomOrderRep.Get(x => x.MallID == request.MallID && x.OrderTradeID == request.OrderTradeID);
                if (bcorder == null)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "参数错误";
                    return result;
                }
                var res = ShoppingMall.Service.Client.APIClient.GetInstance.BatchCustomOrderCancel(new ContractModel.OrderModel.CancelOrderRequest
                {
                    OrderTradeID = request.OrderTradeID,
                    MallID = request.MallID,
                    bCOrderStatus = 99,
                    Operator = user.Name,
                    OperatorID = user.ID
                });
                if (res.Code != 1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = res.Message;
                }
                return result;
            }
        }
    }
}
