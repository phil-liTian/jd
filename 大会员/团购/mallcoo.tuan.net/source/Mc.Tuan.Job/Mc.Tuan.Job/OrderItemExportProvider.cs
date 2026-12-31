using Mc.Mall.Code;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.Job.Desensitization;
using Mc.Tuan.Job.ExportProviders;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Job
{
    /// <summary>
    /// 子订单导出
    /// </summary>
    [DependencyIoc(typeof(OrderItemExportProvider))]
    public class OrderItemExportProvider : ExportProvider<OrderViewModel>
    {
        readonly IOrderRepository _repository;
        readonly IOrderExtendRepository _orderExtendRep;
        readonly ITuanRepository _tuanRep;
        readonly ICategoryRepository _categoryRep;
        readonly IRefundOrderRepository _refundOrderRep;
        readonly IOrderGoodsInfoRepository orderGoodsInfoRep;
        readonly IOrderItemRepository _orderItemRep;

        readonly Log _log;
        static readonly Dictionary<string, string> Mapper = new Dictionary<string, string>
        {
            {"订单单号","ID" } ,
            {"子订单单号","OrderItemId" } ,
            { "支付单号","PayOrderId" } ,
            { "支付流水号","OrderPayNumber" } ,
            { "团购类型","TuanType" } ,
            { "团购ID","TuanId" } ,
            { "订单名称","TuanName"} ,
            { "团购分类","TuanCategoryName" } ,
            { "用户名","NickName"} ,
            { "用户Id","UserId"} ,
            { "手机号","UserMobile" } ,
            { "下单时间","CreateTime" } ,
            { "买家留言","BuyerMessage"  } ,
            { "团购价(元)","TuanPrice"  } ,           
            { "会员等级优惠(元)","MemberLevelDiscount" } ,
            { "拼单优惠","GroupDiscount" } ,
            { "支付积分","UsedScore" } ,
            /*{ "积分抵扣(元)","ScorePrice" } ,*/
            { "实付金额(元)","PayCash"} ,
            { "支付时间","PayTime" } ,
            { "支付渠道","ChannelDesc"} ,
            { "支付状态","OrderStatusDesc" },
            { "退款状态","RefundStatusDesc" },
            { "发券状态","SendCouponStatusDesc"} ,
            { "发券数量","SendCouponDesc" },
            { "分账状态","ShareStatusDesc" },
            { "扣积分状态","ScoreStatusDesc" },
            { "拼单状态","GroupStatusDesc" },
            { "已退款金额(元)","RefundCash" },
            { "已退还积分","ReturnScore" }
        };

        public OrderItemExportProvider() : base(new Log(nameof(OrderItemExportProvider)))
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRepository>();
            _orderExtendRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderExtendRepository>();
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _categoryRep = GlobalAppContext.ServiceProvider.GetRequiredService<ICategoryRepository>();
            _refundOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<IRefundOrderRepository>();
            orderGoodsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderGoodsInfoRepository>();
            _orderItemRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();
        }
        protected override async Task<List<OrderViewModel>> GetList(string queryModel, int pageIndex, int limit, long userId = 0)
        {
            var model = JsonConvert.DeserializeObject<OrderQueryModel>(queryModel);
            if (model == null)
            {
                throw new Exception(string.Format(ExportConst.ArgumentNull, queryModel));
            }
            var list = await _repository.GetOrdersByQueryExportModel(model, pageIndex, limit);
            await SetList(list, model.MallId, userId);
            return list;
        }

        protected override Dictionary<string, string> GetMapper()
        {
            return Mapper;
        }

        protected override string GetFileName()
        {
            return "团购子订单";
        }

        async Task SetList(List<OrderViewModel> list, long mallId, long userId = 0)
        {
            var desensitizationModel = DesensitizationUtil.GetUserDesensitization(userId);
            var oids = list.Select(o => o.ID).ToList();
            if (oids.Any())
            {
                var orederExtends = await _orderExtendRep.GetByIds(oids);

                //获取订单所属退款单
                var refundOrderList = await _refundOrderRep.GetRefundOrderByMallIdAndOrderIds(oids, mallId);
                //获取订单明细表
                var orderItemList = await _orderItemRep.GetListByOrderIds(oids);
                //获取订单子项Ids
                var orderItemIds = orderItemList.Select(p => p.ID).ToList();
                //获取订单商品信息表
                var orderGoodsInfoList = await orderGoodsInfoRep.GetGoodsInfosByOrderItemIdsAsync(orderItemIds);

                //获取支付渠道信息列表
                var channelInfoList = await AllClientService.PayService.GetPayChannelSupportListAsync();

                list.ForEach(o =>
                {
                    o.BuyCount = 1;// 已按子单
                    var oe = orederExtends.FirstOrDefault(a => a.ID == o.ID);
                    o.BuyerMessage = oe?.BuyerMessage ?? "";
                    o.PayOrderId = oe?.PayOrderId ?? "";
                    o.TotalAmount = o.TuanPrice * o.BuyCount;
                    try
                    {
                        o.NickName = DesensitizationUtil.ReplaceWithSpecialChars(o.NickName, 1, 0, isReplace: desensitizationModel.IsNickName);
                        o.UserMobile = DesensitizationUtil.ReplaceWithSpecialChars(o.UserMobile, 3, 4, isReplace: desensitizationModel.IsSMobile);
                    }
                    catch { }
                    if (o.TuanType == Enum.TuanType.Group && o.GroupId > 0)
                    {
                        if (o.GroupMasterPrice > 0)
                        {
                            o.IsGroupMaster = true;
                            o.GroupDiscount = ((o.TuanPrice - o.GroupMasterPrice) * o.BuyCount).ToString() + "(拼主)";
                        }
                        else
                        {
                            o.IsGroupMaster = false;
                            o.GroupDiscount = ((o.TuanPrice - o.GroupPrice) * o.BuyCount).ToString();
                        }
                    }

                    //会员优惠
                    if (o.TuanType != TuanType.Group)
                    {
                        //会员优惠
                        if (oe.MemberDiscountPrice > 0)
                        {
                            o.MemberLevelDiscount = ((o.TuanPrice - oe.MemberDiscountPrice) * o.BuyCount).ToString();
                        }
                        //付费会员优惠
                        if (oe.PaidMemberDiscountPrice > 0)
                        {
                            o.MemberLevelDiscount = ((o.TuanPrice - oe.PaidMemberDiscountPrice) * o.BuyCount).ToString();
                        }
                    }

                    o.GroupStatusDesc = GetGroupStatusDesc(o.GroupStatus);
                    o.ScoreStatusDesc = GetScoreStatusDesc(o.ScoreStatus);
                    o.OrderStatusDesc = GetOrderStatusDesc(o.OrderStatus);
                    o.ShareStatusDesc = oe.ShareStatus != TuanShareStatus.None ? oe.ShareStatus.GetDesc() : "--";

                    List<OrderRefundStatus> allowOrderStatus = new List<OrderRefundStatus> { OrderRefundStatus.AuditSuccess, OrderRefundStatus.WaitRefund, OrderRefundStatus.Refunded, OrderRefundStatus.ManualRefund };

                    var currentRefundOrders = refundOrderList.Where(a => a.OrderId == o.ID && allowOrderStatus.Contains(a.RefundStatus));

                    /* decimal refundTotalCash = 0;
                     decimal returnTotalScore = 0;
                     o.RefundStatusDesc = "未退款";
                     if (currentRefundOrders != null && currentRefundOrders.Count() > 0)
                     {
                         refundTotalCash = currentRefundOrders.Sum(p => p.Cash);
                         returnTotalScore = currentRefundOrders.Sum(p => p.Score);
                         o.RefundDesc = "是";
                     }
                     o.RefundCash = refundTotalCash;
                     o.ReturnScore = returnTotalScore;*/

                    switch (o.RefundStatus)
                    {
                        case OrderRefundStatus.None:
                            o.RefundCash = 0;
                            o.ReturnScore = 0;
                            o.RefundStatusDesc = "未退款";
                            break;
                        case OrderRefundStatus.Refunded:
                            o.RefundCash = o.ItemCash;
                            o.ReturnScore = o.ItemScore;
                            o.RefundStatusDesc = "已退款";
                            break;
                        case OrderRefundStatus.AuditFail:
                            o.RefundCash = 0;
                            o.ReturnScore = 0;
                            o.RefundStatusDesc = "退款审核驳回";
                            break;
                        case OrderRefundStatus.Auditing:
                            o.RefundCash = o.ItemCash;
                            o.ReturnScore = o.ItemScore;
                            o.RefundStatusDesc = "退款审核中";
                            break;
                        default:
                            o.RefundCash = o.ItemCash;
                            o.ReturnScore = o.ItemScore;
                            o.RefundStatusDesc = "退款中";
                            break;
                    }

                    o.PayCash = o.ItemCash;
                    o.UsedScore = long.Parse(o.ItemScore + "");


                    //发券信息

                    /*//获取订单所属订单项
                    var currentOrderItems = orderItemList.Where(p => p.OrderId == o.ID).ToList();
                    //获取订单子项Ids
                    var currentOrderItemIds = currentOrderItems.Select(p => p.ID).ToList();*/
                    //获取订单下所有的商品信息
                    //var currentOrderGoodsInfo = orderGoodsInfoList.Where(p => currentOrderItemIds.Contains(p.OrderItemId)).ToList();

                    var currentOrderGoodsInfo = orderGoodsInfoList.Where(p => p.OrderItemId == o.OrderItemId).ToList();

                    var totalCouponNum = 0;
                    var sendedCouponNum = 0;
                    //子订单数量
                   // var orderItemNum = currentOrderItems.Count;

                    o.SendCouponDesc = "--";
                    o.SendCouponStatusDesc = "--";
                    o.ChannelDesc = "--";

                    if (o.OrderStatus == OrderStatus.Payed)
                    {
                        totalCouponNum = currentOrderGoodsInfo.Count();
                        sendedCouponNum = currentOrderGoodsInfo.Where(p => p.CouponId > 0).Count();
                        o.SendCouponDesc = sendedCouponNum.ToString() + "/" + totalCouponNum.ToString();
                        o.SendCouponStatusDesc = o.SendCouponStatus.GetDescription();
                        o.ChannelDesc = GetPayChannelDesc(channelInfoList, o.PayChannel);
                    }

                });
            }
            var tids = list.Select(o => o.TuanId);
            if (tids.Any())
            {
                var tuans = await _tuanRep.GetByIds(tids);
                var categoryIds = tuans.Select(t => t.CategoryId).ToList();
                if (categoryIds.Any())
                {
                    var tuanCategories = await _categoryRep.GetByIds(categoryIds);
                    list.ForEach(o =>
                    {
                        var tuan = tuans.FirstOrDefault(t => t.ID == o.TuanId);
                        if (tuan != null)
                        {
                            var category = tuanCategories.FirstOrDefault(tc => tc.ID == tuan.CategoryId);
                            o.TuanCategoryName = category?.Name;
                        }
                    });
                }
            }
        }



        /// <summary>
        /// 获取支付渠道描述
        /// </summary>
        /// <param name="channelList"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private string GetPayChannelDesc(List<AllClientService.Entity.Pay.SupportPayChannelModel> channelList, int channel)
        {
            string channelDesc = "--";
            if (channel <= 0)
            {
                return channelDesc;
            }
            if (channelList == null && channelList.Count <= 0)
            {
                return channel.ToString();
            }
            var payChannelInfo = channelList.Where(p => p.Channel == channel).FirstOrDefault();
            if (payChannelInfo != null && !string.IsNullOrEmpty(payChannelInfo.ChannelName))
            {
                return payChannelInfo.ChannelName;
            }
            else
            {
                return channel.ToString();
            }
        }


        /// <summary>
        /// 获取拼团状态描述
        /// </summary>
        /// <param name="groupStatus"></param>
        /// <param name="orderRefundStatus"></param>
        /// <returns></returns>
        private string GetGroupStatusDesc(Enum.GroupStatus groupStatus)
        {
            string groupStatusDesc = "--";
            switch (groupStatus)
            {
                case GroupStatus.WaitOpen:
                case GroupStatus.Spelling:
                    groupStatusDesc = GroupStatus.Spelling.GetDesc();
                    break;
                case GroupStatus.SpellSuccess:
                    groupStatusDesc = GroupStatus.SpellSuccess.GetDesc();
                    break;
                case GroupStatus.SpellFailed:
                    groupStatusDesc = GroupStatus.SpellFailed.GetDesc();
                    break;
                default:
                    groupStatusDesc = "--";
                    break;
            }
            return groupStatusDesc;
        }

        /// <summary>
        /// 获取扣积分状态描述
        /// </summary>
        /// <param name="scoreStatus"></param>
        /// <returns></returns>
        private string GetScoreStatusDesc(OrderResourceStatus scoreStatus)
        {
            string scoreStatusDesc = "";
            switch (scoreStatus)
            {
                case OrderResourceStatus.Returned:
                    scoreStatusDesc = "已退还";
                    break;
                case OrderResourceStatus.Consumed:
                    scoreStatusDesc = "已扣减";
                    break;
                case OrderResourceStatus.ConsumeFailed:
                    scoreStatusDesc = "扣减失败";
                    break;
                default:
                    scoreStatusDesc = "--";
                    break;
            }
            return scoreStatusDesc;
        }
        private string GetOrderStatusDesc(OrderStatus orderStatus)
        {
            string orderStatusDesc = "";
            switch (orderStatus)
            {
                case OrderStatus.Created:
                    orderStatusDesc = OrderStatus.Created.GetDesc();
                    break;
                case OrderStatus.UserCanceled:
                case OrderStatus.Expire:
                case OrderStatus.ScoreDeductFailed:
                case OrderStatus.GroupExpire:
                case OrderStatus.OpenGroupExpire:
                    orderStatusDesc = OrderStatus.UserCanceled.GetDesc();
                    break;
                case OrderStatus.Payed:
                case OrderStatus.WaitDelivery:
                case OrderStatus.Deliveried:
                case OrderStatus.DeliveryFailed:
                    orderStatusDesc = OrderStatus.Payed.GetDesc();
                    break;
                default:
                    break;
            }
            return orderStatusDesc;
        }
    }
}
