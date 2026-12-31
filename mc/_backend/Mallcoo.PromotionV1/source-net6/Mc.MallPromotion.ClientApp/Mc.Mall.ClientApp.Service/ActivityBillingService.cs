using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动开票业务
    /// </summary>
    public class ActivityBillingService
    {
        #region 仓储

        /// <summary>
        /// 活动订单
        /// </summary>
        private readonly PromotionOrderRepo activityRepo;
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;
        /// <summary>
        /// 开票记录
        /// </summary>
        private readonly ActivityBillingRecordRepo billingRecordRepo;
        /// <summary>
        /// 开票任务
        /// </summary>
        private readonly ActivityBillingTaskRepo billingTaskRepo;
        /// <summary>
        /// 场次
        /// </summary>
        private readonly PromotionSessionRepo promotionSessionRepo;
        /// <summary>
        /// 分类
        /// </summary>
        private readonly PromotionCategoryRepo promotionCategoryRepo;

        #endregion
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="activityRepo"></param>
        public ActivityBillingService(PromotionOrderRepo activityRepo, PromotionRepo promotionRepo, ActivityBillingRecordRepo billingRecordRepo,
            ActivityBillingTaskRepo billingTaskRepo, PromotionSessionRepo promotionSessionRepo, PromotionCategoryRepo promotionCategoryRepo)
        {
            this.activityRepo = activityRepo;
            this.promotionRepo = promotionRepo;
            this.billingRecordRepo = billingRecordRepo;
            this.billingTaskRepo = billingTaskRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.promotionCategoryRepo = promotionCategoryRepo;
        }


        #region  查询开票数据列表
        /// <summary>
        /// 开票列表查询
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<ActivityBillingReponse> GetBillingOrderList(ActivityBillingRequest request, long userID)
        {
            var result = new ActivityBillingReponse();

            #region 判断入参 
            if (request == null || request.MallID < 1 || userID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 定义变量
            var billingModelList = new List<ActivityBillingModel>();
            #endregion

            #region 查询数据
            var successOrderIdList = await billingRecordRepo.GetBillingSuccessList(mallID: request.MallID, userID: userID);
            var executingOrderIdList = await billingRecordRepo.GetBillingExecuteingList(mallID: request.MallID, userID: userID);
            #endregion

            #region 拼接数据
            var billingOrderTuple = await GetBillingOrder(request: request, userID: userID,
                                                         successOrderIdList: successOrderIdList,
                                                         executingOrderIdList: executingOrderIdList,
                                                         billingModelList: billingModelList);
            result.Data = new ActivityBillingResponse
            {
                BillingList = billingOrderTuple.Item1,
                PageID = billingOrderTuple.Item2
            };
            #endregion
            return result;
        }
        #endregion

        #region 开票
        /// <summary>
        /// 开票
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<ActivityToBillingResponse> DoBilling(ActivityToBillingRequest request, long userID, string hui_Url)
        {
            // 发票中心开票结果5分钟查询一次 20220422确定30s查询一次
            int searchSeconds = 30;
            var result = new ActivityToBillingResponse();
            if (request == null || request.MallID < 1 || request.OrderIDList == null ||
               request.OrderIDList.Count < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #region 查询订单数据
            var orderList = await activityRepo.GetBillingToOrderList(mallID: request.MallID, orderIdList: request.OrderIDList);
            if (orderList == null || orderList.Count < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 已经开票的或者还在开票中的不能再次开票
            var isCanBilling = await billingRecordRepo.IsCanBilling(mallID: request.MallID,
                                                                    userID: userID,
                                                                    orderIdList: orderList.Select(o => o.ID).ToList());
            if (isCanBilling)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "存在开票中或者已开票成的数据";
                return result;
            }
            #endregion

            #region 查看订单是否都是可以开票的订单
            // 是否有未支付或者报名未成功订单
            var isNotPaySign = orderList.Exists(x => x.SignStatus != PromotionSignStatus.SignSuccess || x.PayStatus != PromotionPayState.PaySuccess);
            if (isNotPaySign)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "数据异常，请重新选择";
                return result;
            }
            isNotPaySign = orderList.Exists(x => x.PayType != PromotionPayType.AllMoney && x.PayType != PromotionPayType.Mixed);
            if (isNotPaySign)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "存在无须支付金额的订单";
                return result;
            }
            isNotPaySign = orderList.Exists(x => x.IsSupportRefund && !x.IsConsumed);
            if (isNotPaySign)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "存在支持退款且未核销订单";
                return result;
            }
            isNotPaySign = orderList.Exists(x => x.IsAutoExpiredRefund && !x.IsConsumed);
            if (isNotPaySign)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "存在自动过期且未核销订单";
                return result;
            }
            #endregion

            #region 查询分类
            var categoryEn = await promotionCategoryRepo.GetParentCategory(mallid: request.MallID);
            if (categoryEn == null || string.IsNullOrEmpty(categoryEn.GoodsName) || categoryEn.GoodsNo < 1 || categoryEn.GoodsRate < 1)
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = "开票参数配置异常";
                return result;
            }
            #endregion

            var billigOrderNo = IdBuilder.CreateOrderId(userID);
            var billingRequest = new InvoiceCenter.ClientApp.Service.ContractModel.CreateInvoiceOrderRequest()
            {
                MallID = request.MallID,
                UID = userID,
                BusinessType = InvoiceCenter.Enum.BusinessType.Activity,
                BusinessOrderNo = billigOrderNo,
                OrderNum = orderList.Count,
                InvoiceAmount = Convert.ToInt32(orderList.Sum(o => o.Amount) * 100),
                //Busnumber = billigOrderNo, //单商场多开票商使用
                OrderList = orderList.Select(o => new BusinessOrderModel
                {
                    OrderNo = o.OrderNo,
                    PayNo = o.PayCenterOrderID
                }).ToList(),
                ProjectList = new List<InvoiceProjectModel> {
                           new InvoiceProjectModel
                           {
                               spmc = categoryEn.GoodsName,
                               spbm = categoryEn.GoodsNo,
                               slv = Convert.ToDouble(categoryEn.GoodsRate)/100,
                               flbm = categoryEn.GoodsClassifyNo,
                               dw = categoryEn.Unit,
                               ggxh = categoryEn.NormsName,
                               je= Convert.ToInt32(orderList.Sum(o => o.Amount)*100),
                               sl = orderList.Count
                           }
                      },
                ReturnUrl = $"{hui_Url}{request.MallID}/activity/invoice",
                ExpireMinutes = 20,
                OrderTime = DateTime.Now,
                RefID = ""
            };
            var billingResult = await Mc.InvoiceCenter.Client.APIClient.GetInstance.CreateInvoiceOrderAsync(billingRequest);
            if (billingResult.Code != 1 || billingResult.Data == null ||
                string.IsNullOrEmpty(billingResult.Data.InvoiceOrderNo))
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = billingResult.Message;
                return result;
            }
            #region 开票记录
            var billingRecord = new ActivityBillingRecord
            {
                MallID = request.MallID,
                OrderIdList = request.OrderIDList,
                BusinessOrderNo = billingResult.Data.BusinessOrderNo,
                InvoiceOrderNo = billingResult.Data.InvoiceOrderNo,
                UserID = userID,
                ReturnUrl = billingResult.Data.ReturnUrl,
                CreateTime = DateTime.Now,
                Status = 1,
                InvoiceAmount = Convert.ToInt32(orderList.Sum(o => o.Amount) * 100),
                GoodsName = categoryEn.GoodsName,
                GoodsClassifyNo = categoryEn.GoodsClassifyNo,
                GoodsNo = categoryEn.GoodsNo,
                GoodsRate = categoryEn.GoodsRate,
                Unit = categoryEn.Unit,
                NormsName = categoryEn.NormsName
            };
            await billingRecordRepo.InsertAsync(billingRecord);
            #endregion

            #region 开票任务
            var billingTask = new ActivityBillingTask
            {
                MallID = request.MallID,
                BillingRecordID = billingRecord.ID,
                CreateTime = DateTime.Now,
                ExecuteTime = DateTime.Now.AddSeconds(searchSeconds),
                Status = PromotionTaskStatus.Queue,
                TryCount = 0,
                UserID = userID,
                InvoiceOrderNo = billingResult.Data.InvoiceOrderNo,
                Desc = ""
            };
            await billingTaskRepo.InsertAsync(billingTask);
            #endregion

            result.Data = new ActivityToBillingModel
            {
                BusinessOrderNo = billingResult.Data.BusinessOrderNo,
                InvoiceOrderNo = billingResult.Data.InvoiceOrderNo,
                ReturnUrl = billingResult.Data.ReturnUrl
            };
            return result;
        }
        #endregion

        #region 拼接返回数据
        //private List<ActivityBillingModel> GetSignModelList(List<PromotionOrder> orderList, List<Promotion> promotionList)
        //{
        //    var list = new List<ActivityBillingModel>();
        //    if (promotionList == null)
        //    {
        //        promotionList = new List<Promotion>();
        //    }
        //    ActivityBillingModel signModel;
        //    foreach (var item in orderList)
        //    {
        //        signModel = new ActivityBillingModel();
        //        signModel.MallID = item.MallID;
        //        signModel.PromotionID = item.PromotionID;
        //        signModel.OrderID = item.ID;
        //        var promotionEn = promotionList.Find(o => o.ID == item.PromotionID);
        //        if (promotionEn != null)
        //        {
        //            var choiseSessionCount = 1;
        //            if (item.SignSessions != null && item.SignSessions.Count > 0)
        //            {
        //                choiseSessionCount = item.SignSessions.Sum(x => x.Count);
        //            }
        //            signModel.IsSupportBilling = IsSupportBillings(activityEn: promotionEn, order: item);
        //            signModel.PromotionName = promotionEn.Name;
        //            signModel.PayType = promotionEn.PayType;
        //            //signModel.PayAmount = promotionEn.PayAmount * choiseSessionCount;
        //            signModel.PayBonus = promotionEn.DeductionBonus * choiseSessionCount;
        //            signModel.Photo = GetSmallImg(promotionEn: promotionEn);
        //        }
        //        signModel.OperationTime = item.UpdateTime;
        //        #region 订单状态

        //        if (item.SignStatus == PromotionSignStatus.SignSuccess)
        //        {
        //            signModel.OrderStatus = 1;
        //        }
        //        if (item.RefundStatus == PromotionRefundStatus.RefundAudit)
        //        {
        //            signModel.OrderStatus = 2;
        //        }
        //        #endregion

        //        list.Add(signModel);
        //    }
        //    return list;
        //}
        #endregion

        #region 有小图时返回小图
        /// <summary>
        /// 有小图时返回小图
        /// </summary>
        /// <param name="promotionEn"></param>
        /// <returns></returns>
        private string GetSmallImg(Promotion promotionEn)
        {
            // 只要传了小图就返回小图
            return string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
        }
        #endregion

        #region 是否支持开票
        private bool IsSupportBillings(Promotion activityEn, PromotionOrder order)
        {
            var isSupportBilling = false;
            if (activityEn.IsSupportRefund)
            {
                if (order.RefundStatus == PromotionRefundStatus.NotRefund ||
                   order.RefundStatus == PromotionRefundStatus.None)
                {
                    if (order.PayTime < DateTime.Now.AddDays(-15))
                    {
                        isSupportBilling = true;
                    }
                }
            }
            else
            {
                isSupportBilling = true;
            }

            return isSupportBilling;
        }
        #endregion

        #region 循环查询订单
        private async Task<Tuple<List<ActivityBillingModel>, long>> GetBillingOrder(ActivityBillingRequest request, long userID,
            List<long> successOrderIdList, List<long> executingOrderIdList, List<ActivityBillingModel> billingModelList)
        {
            #region 查询数据            
            var orderList = await activityRepo.GetBillingOrderList(mallId: request.MallID, userId: userID, orderIdList: successOrderIdList,
                searchType: request.SearchType, pageSize: request.PageSize, pageID: request.PageID);
            if (orderList != null && orderList.Count > 0)
            {
                var sessionIdList = orderList.Select(o => o.SessionID).ToList();
                var sessionList = await promotionSessionRepo.GetSessionListByIdList(mallID: request.MallID, idList: sessionIdList);

                var promotionIdList = orderList.Select(o => o.PromotionID).ToList();
                var promotionList = await promotionRepo.GetPromotionListByIDList(idList: promotionIdList);

                foreach (var item in orderList)
                {
                    var promotionEn = promotionList.Find(x => x.ID == item.PromotionID);
                    if (promotionEn == null)
                    {
                        continue;
                    }
                    // 支持退款 且未有退款驳回
                    if (item.IsSupportRefund && !item.IsRefundRejection)
                    {
                        if (item.RefundStatus == PromotionRefundStatus.RefundAudit || item.RefundStatus == PromotionRefundStatus.Refunding)
                        {
                            continue;
                        }
                        if (item.RefundStatus == PromotionRefundStatus.NotRefund)
                        {
                            var sessionEn = sessionList.Find(x => x.ID == item.SessionID);
                            if (sessionEn == null)
                            {
                                continue;
                            }
                            /*if (promotionEn.RefundDateType == 2)
                            {
                                #region 任意时段 场次结束后15天才可以开票
                                if (sessionEn.SessionEndTime.AddDays(15) > DateTime.Now)
                                {
                                    continue;
                                }
                                #endregion
                            }
                            else
                            {
                                #region 场次开始前多少小时  增加10分钟时用于任务跑数据
                                if (sessionEn.SessionStartTime.AddHours(-promotionEn.CountDownHour) > DateTime.Now.AddMinutes(10))
                                {
                                    continue;
                                }
                                #endregion
                            }*/
                        }
                    }
                    #region 拼接记录
                    billingModelList.Add(CombindBillingData(order: item, activity: promotionEn, executingOrderIdList: executingOrderIdList));
                    #endregion
                }
                #region 如果订单数据返回了每页需要返回的数据，并且返回给前端的数据又少于需要的数据 则需要再次查询
                if (orderList.Count == request.PageSize && billingModelList.Count < request.PageSize)
                {
                    request.PageID = orderList.LastOrDefault().ID;
                    await GetBillingOrder(request: request, userID: userID, successOrderIdList: successOrderIdList,
                           executingOrderIdList: executingOrderIdList, billingModelList: billingModelList);
                }
                #endregion
                var pageID = orderList.LastOrDefault().ID;
                return new Tuple<List<ActivityBillingModel>, long>(billingModelList, pageID);
            }
            else
            {
                return new Tuple<List<ActivityBillingModel>, long>(billingModelList, request.PageID);
            }
            #endregion
        }
        #endregion

        #region 拼接记录
        /// <summary>
        /// 拼接开票返回数据
        /// </summary>
        /// <param name="order">订单</param>
        /// <param name="activity">活动</param>
        /// <param name="executingOrderIdList">执行中的订单数据</param>
        /// <returns></returns>
        private ActivityBillingModel CombindBillingData(PromotionOrder order, Promotion activity, List<long> executingOrderIdList)
        {
            ActivityBillingModel signModel = new ActivityBillingModel();
            signModel.MallID = order.MallID;
            signModel.PromotionID = order.PromotionID;
            signModel.OrderID = order.ID;
            if (executingOrderIdList.Exists(x => x == order.ID))
            {
                signModel.OrderStatus = 3;
                signModel.IsSupportBilling = false;
            }
            else
            {
                if (order.RefundStatus == PromotionRefundStatus.RefundAudit)
                {
                    signModel.OrderStatus = 2;
                    signModel.IsSupportBilling = false;
                }
                else
                {
                    if (!order.IsSupportRefund)
                    {
                        signModel.OrderStatus = 1;
                        signModel.IsSupportBilling = true;
                    }
                    else
                    {
                        if (order.IsConsumed)
                        {
                            signModel.OrderStatus = 1;
                            signModel.IsSupportBilling = true;
                        }
                        else
                        {
                            signModel.OrderStatus = 1;
                            signModel.IsSupportBilling = false;
                        }
                    }
                }
            }
            signModel.PromotionName = activity.Name;
            signModel.PayType = order.PayType;
            signModel.PayAmount = order.Amount;
            signModel.PayBonus = order.Bonus;
            signModel.Photo = GetSmallImg(promotionEn: activity);
            signModel.OperationTime = order.UpdateTime;

            return signModel;
        }
        #endregion

    }
}
