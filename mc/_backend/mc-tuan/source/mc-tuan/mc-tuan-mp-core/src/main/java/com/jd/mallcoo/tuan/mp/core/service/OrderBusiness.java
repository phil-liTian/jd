package com.jd.mallcoo.tuan.mp.core.service;

import cn.hutool.core.util.DesensitizedUtil;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.config.StringNumberComparer;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.utils.*;
import com.jd.mallcoo.tuan.mp.contract.model.DesensitizationModel;
import com.jd.mallcoo.tuan.mp.contract.request.GetGroupOrderListRequest;
import com.jd.mallcoo.tuan.mp.contract.request.OrderListViewRequest;
import com.jd.mallcoo.tuan.mp.contract.request.RefundOrderListViewRequest;
import com.jd.mallcoo.tuan.mp.contract.response.*;
import com.jd.mallcoo.tuan.mp.core.client.UserApiClient;
import com.jd.mallcoo.tuan.mp.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.mp.core.client.dto.SubsidyReturnEntity;
import com.jd.mallcoo.tuan.mp.core.client.request.BonusPostRequest;
import com.jd.mallcoo.tuan.mp.core.client.request.NewRefundRequest;
import com.jd.mallcoo.tuan.mp.core.client.request.RefundRequest;
import com.jd.mallcoo.tuan.mp.core.client.response.BonusPostCModel;
import com.jd.mallcoo.tuan.mp.core.client.response.GetRuleByPutIDsModel;
import com.jd.mallcoo.tuan.mp.core.client.response.RefundResponse;
import com.jd.mallcoo.tuan.mp.core.client.response.SupportPayChannelModel;
import com.jd.mallcoo.tuan.mp.core.objmapping.*;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.*;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.*;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class OrderBusiness {

    private static final Logger logger = LoggerFactory.getLogger(OrderBusiness.class);
    @Value("${url.config.CardVoucherMP}")
    private String CardVoucherMP;

    @Autowired
    private ExportTaskRepository exportRep;
    @Autowired
    private OrderRepository orderRep;
    @Autowired
    private OrderExtendRepository orderExtendRep;
    @Autowired
    private RefundOrderRepository refundOrderRep;
    @Autowired
    private OrderItemRepository orderItemRep;
    @Autowired
    private OrderGoodsInfoRepository orderGoodsInfoRep;
    @Autowired
    private PayService payService;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private CategoryRepository categoryRep;
    @Autowired
    private RefundOrderItemRepository refundOrderItemRep;
    @Autowired
    private UserApiClient userApiClient;
    @Autowired
    private OrderService orderService;
    @Autowired
    private GroupFoundRepository groupOrderRep;
    @Autowired
    private TaskCenter taskCenter;

    /**
     * 同样条件，同样任务导出间隔限制
     */
    private static final int ExportMinsLimit = 30;

    public void saveTask(ExportTask task) {
        LocalDateTime lastTime = LocalDateTime.now().minusMinutes(ExportMinsLimit);
        ExportTask originTask = exportRep.getByCreatorAndQuery(task.getMallId(), task.getCreatorId(),
                task.getQueryModel(), task.getExportType(), lastTime);
        if (originTask != null) {
            throw new BizException(CodeEnum.FAIL.getCode(), String.format("%d分钟内已导出过,请到下载页面进行下载", ExportMinsLimit));
        }
        exportRep.insert(task);
    }


    public List<OrderItem> getOrderItemListByOrderIdList(List<String> oids) {
        return orderItemRep.getlistByOrderIds(oids);
    }

    /**
     * 订单分页
     */
    public Pager<OrderViewModel> getList(long mallID, OrderListViewRequest request, DesensitizationModel desensitizationModel) {
        Page<Order> page = orderRep.getList(mallID, request);
        List<OrderViewModel> list = OrderMapping.INSTANCE.toViewDto(page.getRecords());
        List<String> oids = list.stream().map(OrderDto::getId).collect(Collectors.toList());
        if (!oids.isEmpty()) {
            List<OrderExtend> orderExtends = orderExtendRep.getByIds(oids);
            //获取订单所属退款单
            List<RefundOrder> refundOrderList = refundOrderRep.getByMallIdAndOrderIds(oids, mallID);
            //获取订单明细表
            List<OrderItem> orderItemList = orderItemRep.getlistByOrderIds(oids);
            //获取订单子项Ids
            List<String> orderItemIds = orderItemList.stream().map(OrderItem::getId).collect(Collectors.toList());
            //获取订单商品信息表
            List<OrderGoodsInfo> orderGoodsInfoList = orderGoodsInfoRep.getList(orderItemIds);

            //获取支付渠道信息列表
            List<SupportPayChannelModel> channelInfoList = payService.getPayChannelSupportList();

            list.forEach(o -> {
                OrderExtend oe = orderExtends.stream().filter(a -> a.getId().equals(o.getId())).findFirst().orElse(null);
                o.setBuyerMessage(oe != null ? oe.getBuyerMessage() : "");
                o.setPayOrderId(oe != null ? oe.getPayOrderId() : "");
                o.setTotalAmount(o.getTuanPrice().multiply(BigDecimal.valueOf(o.getBuyCount())));
                if (o.getTuanType() == TuanType.Group.getCode() && o.getGroupId() > 0) {
                    if (o.getGroupMasterPrice() != null && o.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0) {
                        o.setIsGroupMaster(true);
                        o.setGroupDiscount(String.valueOf((o.getTuanPrice().subtract(o.getGroupMasterPrice())).multiply(BigDecimal.valueOf(o.getBuyCount()))));
                    } else {
                        o.setIsGroupMaster(false);
                        o.setGroupDiscount(String.valueOf((o.getTuanPrice().subtract(o.getGroupPrice())).multiply(BigDecimal.valueOf(o.getBuyCount()))));
                    }
                } else {
                    o.setGroupDiscount("--");
                }

                o.setMemberLevelDiscount("--");

                if (o.getTuanType() != TuanType.Group.getCode()) {
                    //会员优惠
                    if (oe != null && oe.getMemberDiscountPrice() != null && oe.getMemberDiscountPrice().compareTo(BigDecimal.ZERO) > 0) {
                        o.setMemberLevelDiscount(String.valueOf((o.getTuanPrice().subtract(oe.getMemberDiscountPrice())).multiply(BigDecimal.valueOf(o.getBuyCount()))));
                    }
                    //付费会员优惠
                    if (oe != null && oe.getPaidMemberDiscountPrice() != null && oe.getPaidMemberDiscountPrice().compareTo(BigDecimal.ZERO) > 0) {
                        o.setMemberLevelDiscount(String.valueOf((o.getTuanPrice().subtract(oe.getPaidMemberDiscountPrice())).multiply(BigDecimal.valueOf(o.getBuyCount()))));
                    }
                }
                o.setScoreStatusDesc(getScoreDeductStatusDesc(o.getScoreStatus()));
                o.setGroupStatusDesc(getGroupStatusDesc(o.getGroupStatus()));
                o.setOrderStatusDesc(getOrderStatusDesc(o.getOrderStatus()));

                o.setShareStatusDesc(oe != null && oe.getShareStatus() != null && oe.getShareStatus() != TuanShareStatus.None.getCode() ? CommonEnum.getEnum(oe.getShareStatus(), TuanShareStatus.class).getDesc() : "--");

                //退单信息
                List<Integer> allowOrderStatus = Arrays.asList(OrderRefundStatus.AuditSuccess.getCode(), OrderRefundStatus.WaitRefund.getCode(),
                        OrderRefundStatus.Refunded.getCode(), OrderRefundStatus.ManualRefund.getCode());
                List<RefundOrder> currentRefundOrders = refundOrderList.stream().filter(a -> a.getOrderId().equals(o.getId()) && allowOrderStatus.contains(a.getRefundStatus())).collect(Collectors.toList());

                BigDecimal refundTotalCash = BigDecimal.ZERO;
                BigDecimal returnTotalScore = BigDecimal.ZERO;
                o.setRefundDesc("否");
                if (!CollectionUtils.isEmpty(currentRefundOrders)) {
                    refundTotalCash = currentRefundOrders.stream().map(RefundOrder::getCash).reduce(BigDecimal.ZERO, BigDecimal::add);
                    returnTotalScore = currentRefundOrders.stream().map(RefundOrder::getScore).reduce(BigDecimal.ZERO, BigDecimal::add);
                    o.setRefundDesc("是");
                }
                o.setRefundCash(refundTotalCash);
                o.setReturnScore(returnTotalScore);

                //发券信息
                //获取订单所属订单项
                List<OrderItem> currentOrderItems = orderItemList.stream().filter(p -> p.getOrderId().equals(o.getId())).collect(Collectors.toList());
                //获取订单子项Ids
                List<String> currentOrderItemIds = currentOrderItems.stream().map(OrderItem::getId).collect(Collectors.toList());
                //获取订单下所有的商品信息
                List<OrderGoodsInfo> currentOrderGoodsInfo = orderGoodsInfoList.stream().filter(p -> currentOrderItemIds.contains(p.getOrderItemId())).collect(Collectors.toList());

                int totalCouponNum = 0;
                int sendedCouponNum = 0;
                //子订单数量
                int orderItemNum = currentOrderItems.size();

                o.setSendCouponDesc("--");
                o.setSendCouponStatusDesc("--");

                if (o.getOrderStatus() == OrderStatus.Payed.getCode()) {
                    totalCouponNum = currentOrderGoodsInfo.size();
                    sendedCouponNum = (int) currentOrderGoodsInfo.stream().filter(p -> p.getCouponId() > 0).count();
                    o.setSendCouponDesc(sendedCouponNum + "/" + totalCouponNum);
                    o.setSendCouponStatusDesc(CommonEnum.getEnum(o.getSendCouponStatus(), SendCouponStatus.class).getDesc());
                }

                o.setChannelDesc(getPayChannelDesc(channelInfoList, o.getPayChannel()));
                o.setUserName(DesensitizationUtil.desensitized(o.getUserName(), DesensitizedUtil.DesensitizedType.USER_ID, desensitizationModel.getIsNickName()));
                o.setUserMobile(DesensitizationUtil.desensitized(o.getUserMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));

            });
        }
        List<Long> tids = list.stream().map(OrderDto::getTuanId).collect(Collectors.toList());
        if (!tids.isEmpty()) {
            List<TuanOffer> tuans = tuanRep.getByIds(tids);
            List<Long> categoryIds = tuans.stream().map(TuanOffer::getCategoryId).collect(Collectors.toList());
            if (!categoryIds.isEmpty()) {
                List<Category> tuanCategories = categoryRep.getByIds(categoryIds);
                list.forEach(o -> {
                    TuanOffer tuan = tuans.stream().filter(t -> t.getId() == o.getTuanId()).findFirst().orElse(null);
                    if (tuan != null) {
                        Category category = tuanCategories.stream().filter(tc -> tc.getId() == tuan.getCategoryId()).findFirst().orElse(null);
                        o.setTuanCategoryName(category != null ? category.getName() : null);
                    }
                });
            }
        }
        return new Pager<>(request.getPageIndex(), request.getPageSize(), page.getTotal(), list);
    }

    public Pager<GroupFound> getGroupOrderList(GetGroupOrderListRequest request) {
        return groupOrderRep.getGroupOrderList(request);
    }

    /**
     * 退款订单分页
     */
    public Pager<RefundOrderViewModel> getRefundOrderList(long mallID, RefundOrderListViewRequest request, DesensitizationModel desensitizationModel) {
        Page<RefundOrder> page = refundOrderRep.getList(mallID, request);
        List<RefundOrderViewModel> list = RefundOrderMapping.INSTANCE.toViewDto(page.getRecords());

        List<Long> tids = list.stream()
                .map(RefundOrderViewModel::getTuanId)
                .distinct()
                .collect(Collectors.toList());

        if (!tids.isEmpty()) {
            List<TuanOffer> tuans = tuanRep.getByIds(tids);
            List<Long> categoryIds = tuans.stream()
                    .map(TuanOffer::getCategoryId)
                    .collect(Collectors.toList());

            List<SupportPayChannelModel> channelInfoList = payService.getPayChannelSupportList();
            List<Category> tuanCategories = new ArrayList<>();

            if (!categoryIds.isEmpty()) {
                tuanCategories = categoryRep.getByIds(categoryIds);
            }

            List<Category> finalTuanCategories = tuanCategories;
            list.forEach(o -> {
                TuanOffer tuan = tuans.stream().filter(t -> t.getId() == o.getTuanId()).findFirst().orElse(null);

                if (tuan != null && !finalTuanCategories.isEmpty()) {
                    Category category = finalTuanCategories.stream().filter(tc -> tc.getId() == tuan.getCategoryId()).findFirst().orElse(null);
                    o.setTuanCategoryName(category != null ? category.getName() : null);
                }

                o.setScoreRefundStatusDesc(getScoreDeductStatusDesc(o.getScoreRefundStatus()));
                o.setCashRefundStatusDesc(getCashRefundStatusDesc(o.getRefundStatus()));
                o.setChannelDesc(getPayChannelDesc(channelInfoList, o.getPayChannel()));
                o.setRefundStatusDesc(EnumUtil.getDesc(o.getRefundStatus(), OrderRefundStatus.class));
                o.setUserName(DesensitizationUtil.desensitized(o.getUserName(), DesensitizedUtil.DesensitizedType.USER_ID, desensitizationModel.getIsNickName()));
                o.setUserMobile(DesensitizationUtil.desensitized(o.getUserMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));

            });
        }

        return new Pager<>(request.getPageIndex(), request.getPageSize(), page.getTotal(), list);
    }

    public List<RefundOrderItemDto> getRefundOrderItemList(String orderId) {
        List<RefundOrderItem> list = refundOrderItemRep.getList(orderId);
        return RefundOrderItemMapping.INSTANCE.toDto(list);
    }

    public boolean declareMallHasRefundOrder(String id, long mallId) {
        RefundOrder refundOrder = refundOrderRep.getById(id);
        return refundOrder != null && refundOrder.getMallId() == mallId;
    }

    /**
     * 团购退款订单审核
     */
    public boolean doRefundAudit(String id, Integer status, long auditUserId, String auditUser) {
        RefundOrder refundOrder = refundOrderRep.getById(id);
        if (refundOrder == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), "该团购退款单不存在");
        }
        List<OrderItem> orderItems = orderItemRep.getListByRefundOrderId(refundOrder.getOrderId(), id);
        if (orderItems == null || orderItems.isEmpty()) {
            throw new BizException(CodeEnum.FAIL.getCode(), "订单不存在");
        }
        LocalDateTime nowTime = LocalDateTime.now();
        boolean isReturnScore = false;
        String content = "";

        // FullScore 无现金时直接标为已退款
        Integer currentStatus = status;
        if (status == OrderRefundStatus.AuditSuccess.getCode() && refundOrder.getCash().compareTo(BigDecimal.ZERO) <= 0
                && refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
            currentStatus = OrderRefundStatus.Refunded.getCode();
        }

        // 只需执行一次的外部调用及 refundOrder 字段更新
        if (status == OrderRefundStatus.AuditFail.getCode()) {
            content = String.format("%s 审核驳回", auditUser);
            if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                refundOrder.setScoreRefundStatus(OrderResourceStatus.None.getCode());
            }
        } else if (status == OrderRefundStatus.Refunded.getCode()) {
            if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode())
                throw new IllegalStateException("请使用支付中心退款");
            refundOrder.setRefundTime(nowTime);
            if (refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                content = String.format("%s 审核成功并退券成功", auditUser);
            } else {
                content = String.format("%s 审核成功并系统退款成功", auditUser);
            }
        } else if (status == OrderRefundStatus.AuditSuccess.getCode()) {
            if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
                commitRefund(refundOrder, auditUser, auditUserId);
                content = String.format("%s 审核成功,提交支付中心退款成功", auditUser);
            } else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                content = String.format("%s 审核成功,提交用户中心退积分成功", auditUser);
            } else {
                throw new BizException(CodeEnum.FAIL.getCode(), "请使用团购手动退款");
            }
            if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
                isReturnScore = commitReturnScore(refundOrder);
            }
        }

        // 构建 refundOrderLog（在修改 refundOrder.status 之前捕获旧状态）
        RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
        refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());
        refundOrderLog.setNewOrderRefundStatus(currentStatus);
        refundOrderLog.setContent(content);

        // 积分退还：更新 refundOrder 积分状态并在 log 中记录（只需一次）
        if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 && status != OrderRefundStatus.AuditFail.getCode()) {
            refundOrderLog.setOldScoreRefundStatus(refundOrder.getScoreRefundStatus());
            if (isReturnScore) {
                refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                refundOrder.setScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                    refundOrder.setRefundTime(nowTime);
                }
            } else {
                refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
                refundOrder.setScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
            }
        }

        // 设置 refundOrder 最终状态（只设一次）
        refundOrder.setAuditUser(auditUser);
        refundOrder.setAuditUserId(auditUserId);
        refundOrder.setAuditTime(nowTime);
        refundOrder.setRefundStatus(currentStatus);

        // 循环：逐项处理每个 OrderItem 的外部调用和日志收集
        List<OrderItem> updatedOrderItems = new ArrayList<>();
        List<OrderItemLog> orderItemLogs = new ArrayList<>();

        for (OrderItem orderItem : orderItems) {
            if (status == OrderRefundStatus.AuditFail.getCode()) {
                coupon2Service.freezeCouponV2(false, refundOrder.getMallId(), refundOrder.getUserId(), orderItem.getId(),
                        auditUserId, auditUser, false);
            } else if (status == OrderRefundStatus.Refunded.getCode()) {
                if (refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                    checkAndCancelCoupon(refundOrder.getMallId(), refundOrder.getUserId(), orderItem.getId(), auditUser, auditUserId);
                }
                orderItem.setRefundTime(nowTime);
            }

            OrderItemLog orderItemLog = new OrderItemLog(orderItem);
            orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
            orderItemLog.setNewRefundStatus(currentStatus);
            orderItemLog.setContent(content);

            // 每项积分状态
            if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 && status != OrderRefundStatus.AuditFail.getCode()) {
                orderItemLog.setOldScoreStatus(orderItem.getScoreStatus());
                if (orderItem.getItemScore().compareTo(BigDecimal.ZERO) > 0) {
                    if (isReturnScore) {
                        orderItemLog.setNewScoreStatus(OrderResourceStatus.Returned.getCode());
                        orderItem.setScoreStatus(OrderResourceStatus.Returned.getCode());
                        if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                            orderItem.setRefundTime(nowTime);
                        }
                    } else {
                        orderItemLog.setNewScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
                        orderItem.setScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
                    }
                }
            }

            orderItem.setRefundStatus(currentStatus);
            updatedOrderItems.add(orderItem);
            orderItemLogs.add(orderItemLog);

            if (status == OrderRefundStatus.AuditSuccess.getCode() && refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()
                    && refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                coupon2Service.deleteCouponV2(refundOrder.getMallId(), refundOrder.getUserId(), orderItem.getId(),
                        refundOrder.getAuditUser(), refundOrder.getAuditUserId());
            }
        }

        // 一次性写库
        try {
            orderService.refundSuccessBatch(updatedOrderItems, orderItemLogs, refundOrder, refundOrderLog);
        } catch (Exception ignore) {
        }

        if (status == OrderRefundStatus.AuditSuccess.getCode() && refundOrder.getPayChannel() == PayChannel.WxBusinessCirclePay.getCode()) {
            OrderExtend orderExtend = orderExtendRep.get(refundOrder.getOrderId());
            addOrderShareRefundHandleTask(refundOrder.getMallId(), refundOrder.getOrderId(), refundOrder.getId(), orderExtend);
        }
        return true;
    }


    /**
     * 批量退款处理
     *
     * @param ids         退款单ID数组
     * @param auditUserId 审核人ID
     * @param auditUser   审核人
     * @return 处理结果字典
     */
    public Map<String, String> batchRefund(String[] ids, long auditUserId, String auditUser) {
        Map<String, String> resultMap = new HashMap<>();

        // 获取退款单信息
        List<RefundOrder> refundOrders = refundOrderRep.listByIds(Arrays.asList(ids));

        // 检查未找到的退款单
        List<String> notExistsIds = Arrays.stream(ids)
                .filter(id -> !refundOrders.stream().map(RefundOrder::getId).collect(Collectors.toList()).contains(id))
                .collect(Collectors.toList());
        notExistsIds.forEach(id -> resultMap.put(id, "未找到退款单"));

        List<String> rids = refundOrders.stream().map(RefundOrder::getId).collect(Collectors.toList());
        List<String> oids = refundOrders.stream().map(RefundOrder::getOrderId).collect(Collectors.toList());

        // 获取订单项
        List<OrderItem> orderItems = orderItemRep.getByRefundOrderIds(oids, rids);

        // 获取订单扩展信息
        List<OrderExtend> orderExtends = orderExtendRep.getByIds(oids);

        OrderRefundStatus status = OrderRefundStatus.AuditSuccess;

        for (RefundOrder refundOrder : refundOrders) {
            boolean isReturnScore = false;

            // 检查退款流程
            if (refundOrder.getRefundFlow() != OrderRefundFlow.PayCenter.getCode()
                    && refundOrder.getRefundFlow() != OrderRefundFlow.FullScore.getCode()) {
                resultMap.put(refundOrder.getId(), "请使用团购手动退款");
                continue;
            }

            // 检查退款状态
            if (refundOrder.getRefundStatus() != OrderRefundStatus.Auditing.getCode()) {
                resultMap.put(refundOrder.getId(), "退款单状态不正确");
                continue;
            }

            // 获取对应订单项
            OrderItem orderItem = orderItems.stream().filter(x -> x.getOrderId().equals(refundOrder.getOrderId())
                            && x.getRefundOrderId().equals(refundOrder.getId())).findFirst()
                    .orElse(null);

            if (orderItem == null) {
                resultMap.put(refundOrder.getId(), "未找到订单项");
                continue;
            }

            try {
                String content = "";

                // 支付中心退款
                if (refundOrder.getRefundFlow() == OrderRefundFlow.PayCenter.getCode()) {
                    commitRefund(refundOrder, auditUser, auditUserId);
                    content = String.format("%s 审核成功,提交支付中心退款成功", auditUser);
                }
                // 全积分退款
                else if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                    content = String.format("%s 审核成功,提交用户中心退积分成功", auditUser);
                }

                // 创建订单项日志
                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
                orderItemLog.setContent(content);

                OrderRefundStatus currentStatus = status;

                // 全积分且无现金退款,直接完成
                if (refundOrder.getCash().compareTo(BigDecimal.ZERO) <= 0 && refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                    currentStatus = OrderRefundStatus.Refunded;
                }

                orderItemLog.setNewRefundStatus(currentStatus.getCode());
                orderItem.setRefundStatus(currentStatus.getCode());

                // 创建退款单日志
                RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());
                refundOrderLog.setNewOrderRefundStatus(currentStatus.getCode());
                refundOrderLog.setContent(content);

                // 更新退款单信息
                refundOrder.setAuditUser(auditUser);
                refundOrder.setAuditUserId(auditUserId);
                refundOrder.setAuditTime(LocalDateTime.now());
                refundOrder.setRefundStatus(currentStatus.getCode());

                // 退积分处理
                if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0 && !isReturnScore) {
                    isReturnScore = commitReturnScore(refundOrder);

                    if (isReturnScore) {
                        refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                        refundOrder.setScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                        orderItemLog.setNewScoreStatus(OrderResourceStatus.Returned.getCode());
                        orderItem.setScoreStatus(OrderResourceStatus.Returned.getCode());

                        if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                            orderItem.setRefundTime(LocalDateTime.now());
                            refundOrder.setRefundTime(LocalDateTime.now());
                        }
                    } else {
                        refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
                        refundOrder.setScoreRefundStatus(OrderResourceStatus.ReturnFailed.getCode());
                        orderItemLog.setNewScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
                        orderItem.setScoreStatus(OrderResourceStatus.ReturnFailed.getCode());
                    }
                }

                // 保存处理结果
                try {
                    orderService.refundSuccess(orderItem, orderItemLog, refundOrder, refundOrderLog);
                } catch (Exception ignore) {
                }

                // 全积分用户退款删除卡券
                if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode() && refundOrder.getRefundType() == OrderRefundType.User.getCode()) {
                    coupon2Service.deleteCouponV2(refundOrder.getMallId(), refundOrder.getUserId(),
                            orderItem.getId(), refundOrder.getAuditUser(), refundOrder.getAuditUserId());
                }

                resultMap.put(refundOrder.getId(), "审核成功");

            } catch (Exception ex) {
                resultMap.put(refundOrder.getId(), ex.getMessage());
            }

            // 微信商圈支付添加分账退款任务
            if (refundOrder.getPayChannel() == PayChannel.WxBusinessCirclePay.getCode()) {
                OrderExtend orderExtend = orderExtends.stream().filter(p -> p.getId().equals(refundOrder.getOrderId()))
                        .findFirst().orElse(new OrderExtend());
                addOrderShareRefundHandleTask(refundOrder.getMallId(), refundOrder.getOrderId(),
                        refundOrder.getId(), orderExtend);
            }
        }

        return resultMap;
    }

    public CouponsViewResponse couponsView(String orderId, String orderItemId, String refundOrderId) {
        CouponsViewResponse response = new CouponsViewResponse();
        List<OrderItem> orderItemList = orderItemRep.getList(orderId);
        if (!StringUtils.hasText(orderItemId)) {
            orderItemId = orderItemList.stream().min(Comparator.comparing(OrderItem::getId)).map(OrderItem::getId)
                    .orElse(null);
        }

        Order order = getOrder(orderId);
        boolean isCanReDelivery = orderItemList.stream().anyMatch(p -> p.getOrderStatus() == OrderStatus.DeliveryFailed.getCode())
                && order != null
                && !StringUtils.hasText(order.getSystemRefundOrderId())
                && (order.getSendCouponStatus() == SendCouponStatus.Fail.getCode()
                || order.getSendCouponStatus() == SendCouponStatus.Partial.getCode());
        response.setIsCanReDelivery(isCanReDelivery);
        String finalOrderItemId = orderItemId;
        OrderItem orderItem = orderItemList.stream().filter(o -> o.getId().equals(finalOrderItemId)).findFirst()
                .orElse(null);

        List<OrderGoodsInfo> coupons = getCoupons(orderId, orderItem, refundOrderId);

        response.setOrderItemList(OrderItemMapping.INSTANCE.toDto(orderItemList).stream()
                .sorted(Comparator.comparing(OrderItemDto::getId, new StringNumberComparer()))
                .collect(Collectors.toList()));
        response.setCoupons(OrderGoodsInfoMapping.INSTANCE.toDto(coupons));
        response.setCurrentOrderItemId(orderItemId);
        response.setOrderAmount(orderItemList.stream().filter(o -> o.getId().equals(finalOrderItemId)).map(OrderItem::getItemCash).findFirst()
                .orElse(null));

        if (orderItem == null) {
            response.setRefundAble(false);
        } else {
            boolean refundAble = orderItem.isCanRefund()
                    && orderItem.getRefundStatus() == OrderRefundStatus.None.getCode()
                    && !coupons.isEmpty()
                    && coupons.stream()
                    .allMatch(c ->
                                    c.getExtended().get("CouponState") != null &&
                            Objects.equals(UseCouponState.Expire.getCode(), c.getExtended().get("CouponState")));
            response.setRefundAble(refundAble);

            String status = "";
            if (!refundAble && !coupons.isEmpty()) {
                if (orderItem.getRefundStatus() != OrderRefundStatus.None.getCode()) {
                    status = CommonEnum.getEnum(orderItem.getRefundStatus(), OrderRefundStatus.class).getDesc();
                } else if (!orderItem.isCanRefund()) {
                    status = "不可退款";
                }
            }
            response.setRefundStatus(status);
        }

        String groupCouponTxt = "";
        if (coupons.isEmpty() && order != null && order.getTuanType() == TuanType.Group.getCode()) {
            if (order.getGroupStatus() == GroupStatus.SpellFailed.getCode()) {
                groupCouponTxt = "拼单失败";
            } else if (order.getGroupStatus() == GroupStatus.Spelling.getCode()) {
                groupCouponTxt = "拼单中,未发券";
            }
        }

        response.setGroupCouponTxt(groupCouponTxt);
        return response;
    }

    /**
     * 获取团购券信息
     *
     * @param orderId       订单ID
     * @param orderItem     订单项
     * @param refundOrderId 退款单ID
     * @return 订单商品信息列表
     */
    public List<OrderGoodsInfo> getCoupons(String orderId, OrderItem orderItem, String refundOrderId) {
        List<OrderGoodsInfo> orderGoodList = new ArrayList<>();

        // 获取订单项信息
        if (orderItem == null) {
            orderItem = orderItemRep.getByRefundOrderId(orderId, refundOrderId);
            if (orderItem == null) {
                return orderGoodList;
            }
        }

        // 获取订单信息
        Order order = orderRep.getById(orderId);
        if (order == null) {
            return orderGoodList;
        }

        String orderItemId = orderItem.getId();

        // 获取订单项商品信息
        orderGoodList = orderGoodsInfoRep.getListByOrderItemId(orderItemId);
        if (CollectionUtils.isEmpty(orderGoodList)) {
            return orderGoodList;
        }

        // 获取券信息
        List<GetCouponListByBusinessIDsOut> resCoupon = coupon2Service.getCouponList(order.getMallId(), order.getUserId(), orderItemId);

        // 券投放Id集合
        List<Long> putIds = orderGoodList.stream().map(OrderGoodsInfo::getCouponPutId).collect(Collectors.toList());

        List<GetRuleByPutIDsModel> resCouponRuleDatas = coupon2Service.getRuleByMallIdAndPutIds(order.getMallId(), putIds);

        // 为订单商品信息赋值
        for (OrderGoodsInfo itemOrderGoods : orderGoodList) {
            Map<String, Object> extended = new HashMap<>();
            itemOrderGoods.setExtended(extended);

            extended.put("CouponRuleNo", "--");
            extended.put("CouponListMpUrl", "");
            extended.put("CouponDetailMpUrl", "");

            // 处理已发放的券
            if (itemOrderGoods.getCouponId() > 0) {
                if (resCoupon != null) {
                    GetCouponListByBusinessIDsOut coupon = resCoupon.stream().filter(x -> x.getCouponId() == itemOrderGoods.getCouponId()).findFirst()
                            .orElse(null);

                    if (coupon != null) {
                        itemOrderGoods.setCouponName(coupon.getName());
                        extended.put("CouponType", CommonEnum.getEnum(coupon.getType(), CardVoucherType.class).getDesc());
                        extended.put("CouponState", coupon.getUseState());
                        extended.put("CouponStatus", CommonEnum.getEnum(coupon.getUseState(), UseCouponState.class).getDesc());
                        extended.put("CouponRuleNo", coupon.getCouponRuleNo());
                    }
                }
                extended.put("DeliveryCouponStatus", "发券成功");
                extended.put("DeliveryCouponState", OrderStatus.Deliveried.getCode());
            }
            // 处理未发放的券
            else {
                if (resCouponRuleDatas != null) {
                    GetRuleByPutIDsModel couponRule = resCouponRuleDatas.stream().filter(x -> x.getPicmId() == itemOrderGoods.getCouponPutId())
                            .findFirst().orElse(null);

                    if (couponRule != null) {
                        itemOrderGoods.setCouponName(couponRule.getName());
                        extended.put("CouponType", CommonEnum.getEnum(couponRule.getType(), CardVoucherType.class).getDesc());
                        extended.put("CouponRuleNo", couponRule.getRuleNo());
                    }
                    extended.put("CouponState", UseCouponState.None.getCode());
                    extended.put("CouponStatus", "--");
                }

                // 设置发券状态
                switch (CommonEnum.getEnum(orderItem.getOrderStatus(), OrderStatus.class)) {
                    case Payed:
                        extended.put("DeliveryCouponStatus", "未发券");
                        extended.put("DeliveryCouponState", OrderStatus.Payed.getCode());
                        break;
                    case Delivering:
                        extended.put("DeliveryCouponStatus", "发券中");
                        extended.put("DeliveryCouponState", OrderStatus.Delivering.getCode());
                        break;
                    case DeliveryFailed:
                        extended.put("DeliveryCouponStatus", "发券失败");
                        extended.put("DeliveryCouponState", OrderStatus.DeliveryFailed.getCode());
                        break;
                    default:
                        extended.put("DeliveryCouponStatus", "--");
                        extended.put("DeliveryCouponState", OrderStatus.Init.getCode());
                }
            }

            // 设置券相关URL
            if (!"--".equals(extended.get("CouponRuleNo"))) {

                extended.put("CouponListMpUrl", String.format("%sCardVoucher/CardVoucherList?mallID=%d&cvTypeID=0&groupID=1&ruleNo=%s",
                        CardVoucherMP, order.getMallId(), extended.get("CouponRuleNo")));

                if (itemOrderGoods.getCouponId() > 0) {
                    extended.put("CouponDetailMpUrl", String.format("%sCardVoucher/VoucherDetailsList?mallID=%d&groupID=1&ruleNo=%s&businessID=%s",
                            CardVoucherMP, order.getMallId(), extended.get("CouponRuleNo"), orderItem.getId()));
                }
            }
        }

        return orderGoodList;
    }

    /**
     * 添加发券任务
     */
    public boolean doReDeliveryCoupon(String orderId, long mallId) {
        Order order = orderRep.getById(orderId);
        if (order == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), "订单不存在");
        }

        if (StringUtils.hasText(order.getSystemRefundOrderId())) {
            throw new BizException(CodeEnum.FAIL.getCode(), "已存在系统退款单，无法再重试发券");
        }

        //获取订单子项列表
        List<OrderItem> orderItemList = orderItemRep.getList(orderId);

        if (orderItemList == null || orderItemList.isEmpty()) {
            throw new BizException(CodeEnum.FAIL.getCode(), "订单项数据不存在");
        }

        List<OrderItem> toDeliveryItemList = orderItemList.stream()
                .filter(p -> p.getOrderStatus() == OrderStatus.Delivering.getCode())
                .collect(Collectors.toList());

        if (toDeliveryItemList.isEmpty()) {
            throw new BizException(CodeEnum.FAIL.getCode(), "子订单均已发券成功，无法进行重试发券");
        }

        //插入发券任务
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.DeliveryCouponTaskKey);
        taskInfo.setId(orderId);
        return taskCenter.createTask(taskInfo);
    }

    /**
     * 提交退款申请
     *
     * @param mallId       商场ID
     * @param opid         操作人ID
     * @param orderId      订单号
     * @param orderItemId  子订单号
     * @param refundReason 退款原因
     * @param opName       操作人姓名
     * @return 退款结果，成功返回"退款申请成功"，否则返回具体的错误信息
     */
    public String applyRefundOrderItem(long mallId, long opid, String orderId, String orderItemId, String refundReason, String opName) {
        /* 参数校验 */
        if (mallId <= 0)
            return "请传入商场ID";
        if (!StringUtils.hasText(orderId))
            return "请传入订单号";
        if (!StringUtils.hasText(orderItemId))
            return "请传入子订单号";
        if (!StringUtils.hasText(refundReason))
            return "请输入退款原因";
        if (refundReason.length() > 200)
            return "退款原因长度超过200字";

        /* 订单校验 */
        Order order = orderRep.getById(orderId);
        if (order == null)
            return "未找到订单";
        if (order.getOrderStatus() != OrderStatus.Payed.getCode())
            return "订单未支付";
        if (order.getRefundAvailableTime().isAfter(TimeUtil.MinValue) && order.getRefundAvailableTime().isBefore(LocalDateTime.now()))
            return "订单超出退款时间限制";

        /* 订单详情校验 */
        OrderItem orderItem = orderItemRep.getById(orderItemId);
        if (orderItem == null)
            return "未找到订单子项";
        if (orderItem.getOrderStatus() != OrderStatus.Deliveried.getCode() && orderItem.getOrderStatus() != OrderStatus.DeliveryFailed.getCode())
            return "订单状态不正确";
        if (orderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode())
            return "订单已退款";
        if (orderItem.getRefundStatus() == OrderRefundStatus.Auditing.getCode() || orderItem.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode()
                || orderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() || orderItem.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode())
            return "订单退款中";

        /* 冻结卡券 */
        if (orderItem.getCouponStatus() == CouponStatus.Unknow.getCode())
            return "卡券状态错误";
        try {
            boolean freezeSuccess = coupon2Service.freezeCouponV2(true, mallId, order.getUserId(), orderItemId, opid, opName, false);
            if (!freezeSuccess)
                return "冻结卡券失败";
        } catch (Exception ex) {
            OrderItemLog log = new OrderItemLog();
            log.setOrderId(orderItem.getOrderId());
            log.setOrderItemId(orderItem.getId());
            log.setOldCouponStatus(orderItem.getCouponStatus());
            log.setNewCouponStatus(CouponStatus.Unknow.getCode());
            log.setVersion(orderItem.getVersion() + 1);
            String msg = String.format("冻结卡券异常，%s", ex.getMessage());
            if (msg.length() > 200)
                msg = msg.substring(0, 200);
            log.setContent(msg);
            orderItem.setCouponStatus(CouponStatus.Unknow.getCode());
            boolean flag = false;
            try {
                flag = orderService.updateOrderItem(orderItem, log);
            } catch (Exception ignore) {
            }
            if (flag) {
                addFreezeCouponTask(false, mallId, order.getUserId(), orderItemId);
            }
            return ex.getMessage();
        }

        /* 创建退款单 */
        RefundOrder refundOrder = new RefundOrder();
        refundOrder.setRefundType(OrderRefundType.User.getCode());
        refundOrder.setApplyTime(LocalDateTime.now());
        refundOrder.setCash(orderItem.getItemCash());
        refundOrder.setScore(orderItem.getItemScore());
        refundOrder.setRefundTarget(OrderRefundTarget.PayChannel.getCode());
        refundOrder.setRefundStatus(OrderRefundStatus.Auditing.getCode());
        refundOrder.setRefundReason(refundReason);
        refundOrder.populateOrderInfo(order);

        //判断退款流程
        if (refundOrder.getCash().compareTo(BigDecimal.ZERO) > 0) {
            refundOrder.setRefundFlow(order.isPayOrderCreated() ? OrderRefundFlow.PayCenter.getCode() : OrderRefundFlow.TuanManual.getCode());
        } else {
            refundOrder.setRefundFlow(OrderRefundFlow.FullScore.getCode());
        }

        String refundOrderId = IdBuilderUtil.createRefundOrderId(refundOrder.getId(), refundOrder.getUserId());
        refundOrder.setId(refundOrderId);

        RefundOrderItem refundOrderItem = new RefundOrderItem();
        refundOrderItem.setOrderItemId(orderItem.getId());
        refundOrderItem.setRefundOrderId(refundOrderId);

        OrderItemLog orderItemLog = new OrderItemLog();
        orderItemLog.setOrderId(order.getId());
        orderItemLog.setOrderItemId(orderItem.getId());
        orderItemLog.setOldRefundOrderId(orderItem.getRefundOrderId());
        orderItemLog.setNewRefundOrderId(refundOrderId);
        orderItemLog.setOldRefundStatus(orderItem.getRefundStatus());
        orderItemLog.setNewRefundStatus(OrderRefundStatus.Auditing.getCode());
        orderItemLog.setVersion(orderItem.getVersion() + 1);

        orderItem.setRefundOrderId(refundOrderId);
        orderItem.setRefundStatus(OrderRefundStatus.Auditing.getCode());

        /* 写入数据库 */
        boolean insertSuccess = false;
        try {
            insertSuccess = orderService.insertRefundOrder(refundOrder, refundOrderItem, orderItem, orderItemLog);
        } catch (Exception ignore) {
        }
        if (insertSuccess) {
            boolean result = doRefundAudit(refundOrder.getId(), OrderRefundStatus.AuditSuccess.getCode(), opid, opName);
            if (result)
                return "";
            else
                return "审核退款失败";
        } else {
            return "写入数据库失败";
        }

    }

    /**
     * 重试退积分
     */
    public boolean reTryReturnScore(String id) {
        RefundOrder refundOrder = refundOrderRep.getById(id);
        if (refundOrder == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), "团购退单不存在");
        }

        List<OrderItem> refundOrderItems = orderItemRep.getListByRefundOrderId(refundOrder.getOrderId(), refundOrder.getId());

        List<OrderItem> returnScoreItems = new ArrayList<>();
        if (refundOrderItems != null) {
            returnScoreItems = refundOrderItems.stream()
                    .filter(it -> it.getItemScore().compareTo(BigDecimal.ZERO) > 0)
                    .collect(Collectors.toList());
        }

        if (returnScoreItems.isEmpty()) {
            throw new BizException(CodeEnum.FAIL.getCode(), "未找到订单子项");
        }

        boolean isReturn = commitReturnScore(refundOrder);
        if (isReturn) {
            for (OrderItem item : refundOrderItems) {
                OrderItemLog itemLog = new OrderItemLog(item);
                itemLog.setContent("积分抵团购退还积分");
                itemLog.setOldScoreStatus(item.getScoreStatus());
                itemLog.setNewScoreStatus(OrderResourceStatus.Returned.getCode());
                item.setScoreStatus(OrderResourceStatus.Returned.getCode());

                RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                refundOrderLog.setOldScoreRefundStatus(refundOrder.getScoreRefundStatus());
                refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                refundOrderLog.setContent("重试退积分成功");

                if (refundOrder.getRefundFlow() == OrderRefundFlow.FullScore.getCode()) {
                    item.setRefundTime(LocalDateTime.now());
                }
                refundOrder.setScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                try {
                    orderService.refundSuccess(item, itemLog, refundOrder, refundOrderLog);
                } catch (Exception ignore) {
                }
            }
        }
        return isReturn;
    }

    /**
     * 团购退单后续处理
     * 标记退款完成
     */
    public boolean signReturnResult(String id) {
        RefundOrder refundOrder = refundOrderRep.getById(id);
        if (refundOrder == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), "团购退单不存在");
        }

        // 如果已经退款完成则直接返回
        if (refundOrder.getScoreRefundStatus() == OrderResourceStatus.Returned.getCode()
                && refundOrder.getRefundStatus() == OrderRefundStatus.Refunded.getCode()) {
            return true;
        }

        // 获取退款订单项
        List<OrderItem> refundOrderItems = orderItemRep.getListByRefundOrderId(
                refundOrder.getOrderId(), refundOrder.getId());
        if (refundOrderItems == null || refundOrderItems.isEmpty()) {
            throw new BizException(CodeEnum.FAIL.getCode(), "未找到订单子项");
        }

        for (OrderItem item : refundOrderItems) {
            OrderItemLog itemLog = new OrderItemLog(item);
            itemLog.setContent("标记退款成功");

            RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);

            // 处理积分退还
            if (item.getItemScore().compareTo(BigDecimal.ZERO) > 0 && item.getScoreStatus() != OrderResourceStatus.Returned.getCode()) {
                itemLog.setOldScoreStatus(item.getScoreStatus());
                itemLog.setNewScoreStatus(OrderResourceStatus.Returned.getCode());
                item.setScoreStatus(OrderResourceStatus.Returned.getCode());

                refundOrderLog.setOldScoreRefundStatus(refundOrder.getScoreRefundStatus());
                refundOrderLog.setNewScoreRefundStatus(OrderResourceStatus.Returned.getCode());
                refundOrder.setScoreRefundStatus(OrderResourceStatus.Returned.getCode());
            }

            // 处理退款状态
            if (item.getRefundStatus() != OrderRefundStatus.Refunded.getCode()) {
                item.setRefundStatus(OrderRefundStatus.Refunded.getCode());
                refundOrderLog.setOldOrderRefundStatus(refundOrder.getRefundStatus());
                refundOrderLog.setNewOrderRefundStatus(OrderRefundStatus.Refunded.getCode());
                refundOrder.setRefundStatus(OrderRefundStatus.Refunded.getCode());
            }

            refundOrderLog.setContent("标记退款成功");
            try {
                orderService.refundSuccess(item, itemLog, refundOrder, refundOrderLog);
            } catch (Exception ignore) {
            }
        }

        return true;
    }

    /**
     * 获取导出任务列表
     */
    public Pager<ExportTaskDto> getExportList(Long mallId, Long uid,
                                              Integer type, Integer status, LocalDateTime startTime, LocalDateTime endTime,
                                              int pageIndex, int pageSize) {

        Pair<List<ExportTask>, Long> list = exportRep.getListPage(mallId, uid, type, status,
                startTime, endTime, pageIndex, pageSize);
        List<ExportTaskDto> result = ExportTaskMapping.INSTANCE.toDto(list.getFirst());

//        result.forEach(task -> {
//            if (StringUtils.hasText(task.getDownloadUrl())) {
//                task.setDownloadUrl(task.getDownloadUrl().replace("http://", "https://"));
//            }
//        });
        return new Pager<>(pageIndex, pageSize, list.getSecond(), result);
    }

    /**
     * 修改RefundOrderItem数据
     */
    public void refreshRefundOrder() {
        long executeMixId = 0L;
        boolean executeStatus = true;

        while (executeStatus) {
            // 分页批量获取数据
            List<RefundOrderItem> list = refundOrderItemRep.getAllByPageBatch(executeMixId, 1000);

            if (list != null && !list.isEmpty()) {
                // 获取最后一条记录的ID
                executeMixId = list.get(list.size() - 1).getId();

                // 获取不重复的RefundOrderId列表
                List<String> itemIdList = list.stream()
                        .map(RefundOrderItem::getRefundOrderId)
                        .distinct()
                        .collect(Collectors.toList());

                // 根据ID列表获取RefundOrder
                List<RefundOrder> itemList = refundOrderRep.getlistByIds(itemIdList);

                // 处理每个RefundOrder
                for (RefundOrder item : itemList) {
                    List<RefundOrderItem> upList = list.stream()
                            .filter(x -> x.getRefundOrderId().equals(item.getId()))
                            .collect(Collectors.toList());

                    if (!upList.isEmpty()) {
                        refundOrderItemRep.modifyInfoMall(upList, item.getMallId());
                    }
                }

                try {
                    Thread.sleep(200);
                } catch (InterruptedException e) {
                    Thread.currentThread().interrupt();
                    executeStatus = false;
                }

            } else {
                executeStatus = false;
            }
        }
    }

    public void refreshOrderInfo() {
        long executeMixId = 11700000L;
        boolean executeStatus = true;

        while (executeStatus) {
            // 分页批量获取订单商品信息
            List<OrderGoodsInfo> list = orderGoodsInfoRep.getAllByPageBatch(executeMixId, 1000);

            if (list != null && !list.isEmpty()) {
                // 获取最后一条记录ID
                executeMixId = list.get(list.size() - 1).getId();

                // 过滤MallId小于1的记录
                List<OrderGoodsInfo> filteredList = list.stream()
                        .filter(x -> x.getMallId() < 1)
                        .collect(Collectors.toList());

                if (!filteredList.isEmpty()) {
                    // 获取不重复的OrderItemId列表
                    List<String> itemIdList = filteredList.stream()
                            .map(OrderGoodsInfo::getOrderItemId)
                            .distinct()
                            .collect(Collectors.toList());

                    // 获取OrderItem列表
                    List<OrderItem> itemList = orderItemRep.getListByIds(itemIdList);

                    if (itemList != null && !itemList.isEmpty()) {
                        // 处理每个OrderItem
                        for (OrderItem item : itemList) {
                            List<OrderGoodsInfo> upList = filteredList.stream()
                                    .filter(x -> x.getOrderItemId().equals(item.getId()))
                                    .collect(Collectors.toList());

                            if (!upList.isEmpty()) {
                                orderGoodsInfoRep.modifyInfoMall(upList, item.getMallId());
                            }
                        }

                        try {
                            Thread.sleep(200);
                        } catch (InterruptedException e) {
                            Thread.currentThread().interrupt();
                            executeStatus = false;
                        }
                    }
                }
            } else {
                executeStatus = false;
            }
        }
    }


    public boolean addFreezeCouponTask(boolean isFreeze, long mallId, long userId, String orderItemId) {
        TaskInfo task = new TaskInfo();
        task.setId(orderItemId);
        task.setKey(isFreeze ? TaskConstant.FreezeCouponTaskKey : TaskConstant.UnFreezeCouponTaskKey);

        Map<String, Object> context = new HashMap<>();
        context.put("mallId", mallId);
        context.put("userId", userId);
        task.setContext(context);

        return taskCenter.createTask(task);
    }

    /**
     * 获取扣积分状态描述
     */
    private String getScoreDeductStatusDesc(Integer scoreStatus) {
        OrderResourceStatus anEnum = CommonEnum.getEnum(scoreStatus, OrderResourceStatus.class);
        String scoreStatusDesc;
        switch (anEnum) {
            case Returned:
                scoreStatusDesc = "已退还";
                break;
            case Consumed:
                scoreStatusDesc = "已扣减";
                break;
            case ConsumeFailed:
                scoreStatusDesc = "扣减失败";
                break;
            case WaitReturn:
                scoreStatusDesc = "待退还";
                break;
            case Returning:
                scoreStatusDesc = "退还中";
                break;
            case ReturnFailed:
                scoreStatusDesc = "退还失败";
                break;
            default:
                scoreStatusDesc = "--";
                break;
        }
        return scoreStatusDesc;
    }

    /**
     * 获取现金退款状态描述
     */
    private String getCashRefundStatusDesc(Integer refundStatus) {
        OrderRefundStatus anEnum = CommonEnum.getEnum(refundStatus, OrderRefundStatus.class);
        String cashStatusDesc;
        switch (anEnum) {
            case AuditSuccess:
                cashStatusDesc = "退款中";
                break;
            case Refunded:
                cashStatusDesc = "已退款";
                break;
            case Auditing:
            case RefundApplying:
                cashStatusDesc = "待退款";
                break;
            default:
                cashStatusDesc = "--";
                break;
        }
        return cashStatusDesc;
    }

    /**
     * 获取拼团状态描述
     */
    private String getGroupStatusDesc(Integer groupStatus) {
        GroupStatus anEnum = CommonEnum.getEnum(groupStatus, GroupStatus.class);
        String groupStatusDesc;
        switch (anEnum) {
            case WaitOpen:
            case Spelling:
                groupStatusDesc = GroupStatus.Spelling.getDesc();
                break;
            case SpellSuccess:
                groupStatusDesc = GroupStatus.SpellSuccess.getDesc();
                break;
            case SpellFailed:
                groupStatusDesc = GroupStatus.SpellFailed.getDesc();
                break;
            default:
                groupStatusDesc = "--";
                break;
        }
        return groupStatusDesc;
    }

    /**
     * 获取支付状态
     */
    private String getOrderStatusDesc(Integer orderStatus) {
        OrderStatus anEnum = CommonEnum.getEnum(orderStatus, OrderStatus.class);

        String orderStatusDesc = "";
        switch (anEnum) {
            case Created:
                orderStatusDesc = OrderStatus.Created.getDesc();
                break;
            case UserCanceled:
            case Expire:
            case ScoreDeductFailed:
            case GroupExpire:
            case OpenGroupExpire:
                orderStatusDesc = OrderStatus.UserCanceled.getDesc();
                break;
            case Payed:
            case WaitDelivery:
            case Deliveried:
            case DeliveryFailed:
                orderStatusDesc = OrderStatus.Payed.getDesc();
                break;
            default:
                break;
        }
        return orderStatusDesc;
    }

    /**
     * 获取支付渠道描述
     */
    private String getPayChannelDesc(List<SupportPayChannelModel> channelList, int channel) {
        String channelDesc = "--";
        if (channel <= 0) {
            return channelDesc;
        }
        if (CollectionUtils.isEmpty(channelList)) {
            return String.valueOf(channel);
        }
        SupportPayChannelModel payChannelInfo = channelList.stream().filter(p -> p.getChannel() == channel).findFirst().orElse(null);
        if (payChannelInfo != null && StringUtils.hasText(payChannelInfo.getChannelName())) {
            return payChannelInfo.getChannelName();
        } else {
            return String.valueOf(channel);
        }
    }

    /**
     * 删除券
     */
    private void checkAndCancelCoupon(long mallId, long uid, String businessId, String changePeople, long changePeopleId) {
        List<GetCouponListByBusinessIDsOut> coupons = coupon2Service.getCouponList(mallId, uid, businessId);
        if (coupons != null && coupons.stream().allMatch(c -> c.getUseState() == UseCouponState.GroupbuyCancel.getCode()))
            return;
        ResponseModel<Integer> res = coupon2Service.canReturnCoupon(mallId, uid, businessId);

        if (res.getCode() == 1) {
            boolean flag = coupon2Service.deleteCouponV2(mallId, uid, businessId, changePeople, changePeopleId);

            if (!flag) {
                throw new BizException(res.getCode(), res.getMessage());
            }
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }
    }

    /**
     * 提交退款
     */
    private void commitRefund(RefundOrder refundOrder, String opName, long opId) {
        //合单支付，支持分账,采用聚合退款
        if (refundOrder.getPayChannel() == PayChannel.WxBusinessCirclePay.getCode()) {
            NewRefundRequest request = new NewRefundRequest();
            request.setRefundNo(refundOrder.getId());
            request.setOrderNo(refundOrder.getOrderId());
            request.setAmount(refundOrder.getCash());
            request.setOperatorUserId(opId);
            request.setOperatorName(opName);
            request.setRefundDes(refundOrder.getRefundReason());
            request.setSharingReturnData(new ArrayList<>());
            request.setSubsidyReturnEntity(new SubsidyReturnEntity());

            ResponseModel<RefundResponse> res = payService.refund(request);
            if (res.getCode() != ResponseCode.Success.getCode()) {
                throw new BizException(CodeEnum.FAIL.getCode(), String.format("创建支付中心退款单失败,%s,%s", res.getCode(), res.getMessage()));
            }
            if (res.getCode() == ResponseCode.Success.getCode() && res.getData() != null) {
                refundOrder.setRefundNumber(res.getData().getRefundId());
            }
        } else {
            RefundRequest request = new RefundRequest();
            request.setRefundNo(refundOrder.getId());
            request.setOrderNo(refundOrder.getOrderId());
            request.setAmount(refundOrder.getCash());
            request.setOperatorUserId(opId);
            request.setOperatorName(opName);
            request.setRefundDes(refundOrder.getRefundReason());

            ResponseModel<RefundResponse> res = payService.refund(request);
            if (res.getCode() != ResponseCode.Success.getCode()) {
                throw new BizException(CodeEnum.FAIL.getCode(), String.format("创建支付中心退款单失败,%s,%s", res.getCode(), res.getMessage()));
            }
            if (res.getCode() == ResponseCode.Success.getCode() && res.getData() != null) {
                refundOrder.setRefundNumber(res.getData().getRefundId());
            }
        }
    }

    /**
     * 调用退积分接口
     */
    private boolean commitReturnScore(RefundOrder refundOrder) {
        boolean isDeductScore = false;

        Integer[] allowRefundStatus = {OrderResourceStatus.ReturnFailed.getCode(), OrderResourceStatus.Returning.getCode(), OrderResourceStatus.WaitReturn.getCode(), OrderResourceStatus.None.getCode()};
        if (refundOrder.getScore().compareTo(BigDecimal.ZERO) > 0) {
            if (refundOrder.getScoreRefundStatus() == OrderResourceStatus.Returned.getCode()) {
                isDeductScore = true;
            } else if (Arrays.asList(allowRefundStatus).contains(refundOrder.getScoreRefundStatus())) {
                int i = 0;
                do {
                    i++;
                    try {
                        BonusPostRequest bonusRequest = new BonusPostRequest();
                        bonusRequest.setMallId(refundOrder.getMallId());
                        bonusRequest.setBonus(refundOrder.getScore().doubleValue());
                        bonusRequest.setUserId(refundOrder.getUserId());
                        bonusRequest.setBonusAction(BonusAction.Groupon_Redu_Return.getCode());
                        bonusRequest.setBonusTime(LocalDateTime.now());
                        bonusRequest.setRefId(refundOrder.getId());
                        bonusRequest.setReason("积分抵团购退还");

                        //退还积分接口
                        ResultVO<BonusPostCModel> bonusResponse = userApiClient.modifyVipBonus(bonusRequest);
                        if (bonusResponse.code == CodeClientEnum.Success.getCode() || bonusResponse.code == CodeClientEnum.RepeatSubmit.getCode()) {
                            isDeductScore = true;
                            break;
                        }
                    } catch (Exception ignore) {
                    }
                } while (i < 2);
            }
        }
        return isDeductScore;
    }

    /**
     * 添加分账订单退款任务
     *
     * @param mallId        商城ID
     * @param orderId       订单ID
     * @param refundOrderId 退款单ID
     * @param orderExtend   订单扩展信息
     * @return 是否添加成功
     */
    private boolean addOrderShareRefundHandleTask(long mallId, String orderId, String refundOrderId, OrderExtend orderExtend) {
        try {
            LocalDateTime runTime = LocalDateTime.now().plusMinutes(5);
            int autoShareHours = Math.max(orderExtend.getAutoShareHours(), 0);

            TaskInfo task = new TaskInfo();
            task.setKey(TaskConstant.OrderShareRefundHandleTaskKey);
            task.setId(refundOrderId);
            task.setContext(new HashMap<>());
            task.setCustomRunTime(runTime.plusHours(autoShareHours));

            task.getContext().put("mallId", mallId);
            task.getContext().put("orderId", orderId);

            return taskCenter.createTask(task);
        } catch (Exception ex) {
            logger.error("添加分账退款任务异常:{}", ex.getMessage());
        }
        return false;
    }

    private Order getOrder(String orderId) {
        if (StringUtils.hasText(orderId)) {
            return orderRep.getById(orderId);
        }
        return null;
    }
}
