package com.jd.mallcoo.invitelease.service.core.service;

import com.jd.mallcoo.invitelease.common.enums.lease.LeaseItemStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseOrderStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseRemindType;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseConfig;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseOrder;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseItemInfo;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.StockAddress;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseOrderRecordLog;
import com.jd.mallcoo.invitelease.service.contract.request.AppPayNotify;
import com.jd.mallcoo.invitelease.service.contract.request.AppRefundNotify;
import com.jd.mallcoo.invitelease.service.contract.response.ResponseModel;
import com.jd.mallcoo.invitelease.common.enums.CodeEnum;
import com.jd.mallcoo.invitelease.service.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.SendMessageResponse;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.OrderCollection;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.invitelease.service.core.client.paycenter.ClientPay;
import com.jd.mallcoo.invitelease.service.core.client.paycenter.dto.*;
import com.jd.mallcoo.invitelease.service.core.client.user.ClientUser;
import com.jd.mallcoo.invitelease.service.core.client.user.dto.*;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.LeaseConfigRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.LeaseItemInfoRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.LeaseOrderRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.BookStatisticsRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ThreadLocalRandom;
import java.util.stream.Collectors;

/**
 * 物品租借服务
 * 
 * 转换说明：
 * - C# 静态类 → Java 实例类（添加 @Service）
 * - C# 静态字段 → Java 实例字段 + @Autowired
 * - C# ServiceContainer.Resolve → Spring 依赖注入
 * - C# async/await → Java 同步调用
 * - C# DateTime → Java LocalDateTime
 * - C# decimal → Java BigDecimal
 * - C# 枚举 → Java Integer
 * - C# Task<T> → Java T
 * - C# Task → Java void
 */
@Service
public class LeaseService {

    private static final Logger logger = LoggerFactory.getLogger(LeaseService.class);

    private static final String SERVICE_UPDATOR = "定制站点服务";
    private static final Long SERVICE_UPDATOR_ID = 0L;

    @Autowired
    private LeaseConfigRepository leaseConfigRepo;

    @Autowired
    private LeaseItemInfoRepository leaseItemInfoRepo;

    @Autowired
    private LeaseOrderRepository leaseOrderRepo;

    @Autowired
    private BookStatisticsRepository bookStatisticsRepo;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepo;

    @Autowired
    private ClientPay payServiceClient;

    @Autowired
    private ClientUser userServiceClient;

    @Autowired
    private MessageCenterClient messageServiceClient;

    /**
     * 归还物品
     *
     * @param order 订单信息
     * @return 响应结果
     */
    public ResponseModel<Integer> remandItem(LeaseOrder order) {
        ResponseModel<Integer> result = new ResponseModel<>();
        LeaseConfig config = leaseConfigRepo.GetAsync(order.getMallId());
        
        if (order == null) {
            result.setCode(0);
            result.setMessage("订单不存在");
            return result;
        }
        
        // 存在支付信息
        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
            // 退款
            order.setStatus(LeaseOrderStatus.Refunding.getValue()); // LeaseOrderStatus.Refunding
            String refundOrderID = "ZJ_refund_" + order.getOrderNo();
            order.setRefundOrderId(refundOrderID);

            // 调用支付服务退款
            RefundRequest refundRequest = new RefundRequest();
            refundRequest.Amount = order.getAmount();
            refundRequest.OperatorName = "自动退还押金";
            refundRequest.OperatorUserId = 0L;
            refundRequest.OrderNo = order.getPayOrderId();
            refundRequest.RefundDes = "订单完成,退还押金";
            refundRequest.RefundNo = refundOrderID;

            try {
                var refundRes = payServiceClient.createRefund(refundRequest);
                if (refundRes == null || refundRes.getData() == null || refundRes.getCode() != 1) {
                    order.setStatus(LeaseOrderStatus.RefundFailed.getValue()); // LeaseOrderStatus.RefundFailed
                    order.getLogs().add(new LeaseOrderRecordLog(
                            "C端",
                            String.format("退款失败，订单状态变更为:退款失败，%s:%s", refundRes.getCode(), refundRes.getMessage()),
                            0L,
                            "自动退还押金"
                    ));
                    leaseOrderRepo.RefundFaild(order);

                    // 发送归还退押金通知
                    if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                        sendMessage(config, order, 2); // LeaseRemindType.Remand
                    }

                    result.setCode(0);
                    result.setMessage(refundRes != null ? refundRes.getMessage() : "退款失败");
                    return result;
                }
                // 退款成功，设置归还时间并调用退款处理
                order.setRemandTime(LocalDateTime.now());
                order.getLogs().add(new LeaseOrderRecordLog(
                        "C端",
                        "确认归还，订单状态变更为:退款中",
                        0L,
                        "自动退还押金"
                ));
                leaseOrderRepo.Refund(order);
            } catch (Exception e) {
                order.setStatus(LeaseOrderStatus.RefundFailed.getValue()); // LeaseOrderStatus.RefundFailed
                order.getLogs().add(new LeaseOrderRecordLog(
                        "C端",
                        String.format("退款异常，订单状态变更为:退款失败，%s", e.getMessage()),
                        0L,
                        "自动退还押金"
                ));
                leaseOrderRepo.RefundFaild(order);

                // 发送归还退押金通知
                if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                    sendMessage(config, order, LeaseRemindType.Remand.getValue()); // LeaseRemindType.Remand
                }

                result.setCode(0);
                result.setMessage("退款异常：" + e.getMessage());
                return result;
            }

        } else if (!config.isOnlyReservation() && order.getAmount() == 0) {
            order.getLogs().add(new LeaseOrderRecordLog(
                    "C端",
                    "确认归还，订单状态变更为:已完成",
                    0L,
                    "0押金"
            ));
            leaseOrderRepo.UpdateOneAsync(
                    Criteria.where(DBConsts.ID).is(order.getId()),
                    Update.update("Status", LeaseOrderStatus.Success.getValue()).set("Logs", order.getLogs())
            );
        } else {
            order.setStatus(LeaseOrderStatus.Success.getValue()); // LeaseOrderStatus.Success
            order.getLogs().add(new LeaseOrderRecordLog(
                    "C端",
                    "确认归还，订单状态变更为:已完成",
                    0L,
                    "自动退还押金"
            ));
        }

        // 发送归还退押金通知
        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
            sendMessage(config, order, LeaseRemindType.Remand.getValue()); // LeaseRemindType.Remand
        }

        result.setCode(1);
        return result;
    }


    /**
     * 恢复库存
     *
     * @param config 租借配置
     * @param order 订单信息
     * @param addressId 地址ID
     */
    public void revertStock(LeaseConfig config, LeaseOrder order, String addressId) {
        // 查询租借物品
        LeaseItemInfo dbLeaseItem = leaseItemInfoRepo.GetAsync(
                Criteria.where(DBConsts.MAll_ID).is(order.getMallId()).and(DBConsts.ID).is(order.getLid())
        );
        
        if (dbLeaseItem != null) {
            StockAddress address = dbLeaseItem.getStockAddressList().stream()
                    .filter(d -> d.getAddressId().equals(addressId))
                    .findFirst()
                    .orElse(null);
            
            leaseItemInfoRepo.IncInventory(order.getLid(), order.getNum(), address);
            
            // 租借数量限制
            if (dbLeaseItem.getLeaseLimit() > 0) {
                bookStatisticsRepo.UpdateBookCount(order.getMallId(), order.getLid(), order.getUid(), -order.getNum());
            }
            if (config.getLeaseCountLimit() > 0) {
                bookStatisticsRepo.UpdateAllBookCount(order.getMallId(), order.getUid(), -order.getNum());
            }
        }
    }

    // ==================== 支付中心回调 ====================

    /**
     * 支付回调（押金支付）
     *
     * @param notify 支付通知参数
     * @return 响应结果
     */
    public ResponseModel<Integer> payBookOrderNotify(AppPayNotify notify) {
        ResponseModel<Integer> result = new ResponseModel<>();
        LeaseOrder order = leaseOrderRepo.GetAsync(
                Criteria.where("OrderNo").is(notify.getOrderNo()).and("PayOrderID").is(notify.getPayOrderId())
        );
        String desc = "";
        
        if (order == null) {
            desc = String.format("支付中心 ---> 订单号:%s,支付单号:%s的待支付的订单未找到", notify.getOrderNo(), notify.getPayOrderId());
            result.setCode(0);
            result.setMessage(desc);
            return result;
        }

        if (BigDecimal.valueOf(order.getAmount()).compareTo(notify.getAmount()) != 0) {
            desc = String.format("支付中心 ---> 支付完成,但订单支付金额%s不等于订单金额%s", notify.getAmount(), order.getAmount());
            order.getLogs().add(new LeaseOrderRecordLog(
                    desc,
                    LocalDateTime.now(),
                    "支付回调"
            ));
            leaseOrderRepo.FindOneAndUpdateAsync(
                    Criteria.where(DBConsts.ID).is(order.getId()),
                    Update.update("Logs", order.getLogs())
            );
            result.setCode(0);
            result.setMessage(desc);
            return result;
        }

        // 支付时间
        order.setPayTime(notify.getPaymentTime());

        order.getLogs().add(new LeaseOrderRecordLog(
                "支付中心 ---> 支付完成,订单状态变更内容变更为:已支付待出借",
                LocalDateTime.now(),
                "支付回调"
        ));

        leaseOrderRepo.FindOneAndUpdateAsync(
                Criteria.where(DBConsts.ID).is(order.getId()),
                Update.update("PaymentPlatformTradeNo", notify.getTransactionId())
                        .set("Status", LeaseOrderStatus.WaitLend.getValue()) // LeaseOrderStatus.WaitLend
                        .set("Logs", order.getLogs())
                        .set("PayTime", notify.getPaymentTime())
                        .set("PayType", notify.getPayChannel())
                        .set("UpdateTime", LocalDateTime.now())
        );
        
        result.setCode(1);

        LeaseConfig config = leaseConfigRepo.GetAsync(Criteria.where(DBConsts.MAll_ID).is(order.getMallId()));
        if (!config.isOnlyReservation()) {
            // 押金支付成功，待出借，发消息
            sendMessage(config, order, LeaseRemindType.WaitLend.getValue()); // LeaseRemindType.WaitLend
        }

        return result;
    }

    /**
     * 使用费支付回调
     *
     * @param notify 支付通知参数
     * @return 响应结果
     */
    public ResponseModel<Integer> payUseFeeNotify(AppPayNotify notify) {
        ResponseModel<Integer> result = new ResponseModel<>();
        LeaseOrder order = leaseOrderRepo.GetAsync(
                Criteria.where("UFOrderNo").is(notify.getOrderNo()).and("UFPayOrderID").is(notify.getPayOrderId())
        );
        String desc = "";

        if (order == null) {
            desc = String.format("支付中心 ---> 订单号:%s,使用费支付单号:%s的待支付的订单未找到", notify.getOrderNo(), notify.getPayOrderId());
            result.setCode(0);
            result.setMessage(desc);
            return result;
        }

        if (BigDecimal.valueOf(order.getUfAmount()).compareTo(notify.getAmount()) != 0) {
            desc = String.format("支付中心 ---> 支付完成,但订单支付金额%s不等于订单金额%s", notify.getAmount(), order.getUfAmount());
            order.getLogs().add(new LeaseOrderRecordLog(
                    desc,
                    LocalDateTime.now(),
                    "支付回调"
            ));
            leaseOrderRepo.FindOneAndUpdateAsync(
                    Criteria.where(DBConsts.ID).is(order.getId()),
                    Update.update("Logs", order.getLogs())
            );
            result.setCode(0);
            result.setMessage(desc);
            return result;
        }

        if (order.getUfStatus() == LeaseOrderStatus.Success.getValue()) { // LeaseOrderStatus.Success
            result.setCode(1);
            return result;
        }

        // 支付时间
        order.setUfPayTime(notify.getPaymentTime());

        order.getLogs().add(new LeaseOrderRecordLog(
                "支付中心 ---> 支付完成,订单状态变更内容变更为:已支付使用费",
                LocalDateTime.now(),
                "支付回调"
        ));

        leaseOrderRepo.FindOneAndUpdateAsync(
                Criteria.where(DBConsts.ID).is(order.getId()),
                Update.update("UFPaymentPlatformTradeNo", notify.getTransactionId())
                        .set("UFStatus", LeaseOrderStatus.Success.getValue()) // LeaseOrderStatus.Success
                        .set("Logs", order.getLogs())
                        .set("UFPayTime", notify.getPaymentTime())
                        .set("UFPayType", notify.getPayChannel())
                        .set("UpdateTime", LocalDateTime.now())
        );

        // 查询配置
        LeaseConfig config = leaseConfigRepo.GetAsync(Criteria.where(DBConsts.MAll_ID).is(order.getMallId()));
        revertStock(config, order, order.getRemandAddress().getAddressId());

        // 退押金
        remandItem(order);

        result.setCode(1);
        return result;
    }

    /**
     * 退款回调
     *
     * @param notify 退款通知参数
     * @return 响应结果
     */
    public ResponseModel<Integer> refundCallBackNotify(AppRefundNotify notify) {
        ResponseModel<Integer> result = new ResponseModel<>();
        
        if (notify.getRefundNo() == null || notify.getRefundNo().isEmpty()) {
            result.setCode(0);
            result.setMessage("无效的参数");
            return result;
        }

        LeaseOrder order = leaseOrderRepo.GetAsync(
                Criteria.where("refundOrderId").is(notify.getRefundNo())
        );
        String desc = "";

        if (order == null) {
            desc = String.format("退款单号为:%s的退款订单未找到", notify.getRefundNo());
            result.setCode(0);
            result.setMessage(desc);
            return result;
        }

        if (notify.isSuccess()) {
            if (order.getStatus() != LeaseOrderStatus.Refunding.getValue() && order.getStatus() != LeaseOrderStatus.RefundFailed.getValue()) { // Refunding && RefundFailed
                result.setCode(0);
                result.setMessage("订单状态不是退款中");
                return result;
            }

            // 判断订单是完成还是关闭
            if (order.getRemandTime() != null) {
                // 已完成订单退款
                order.setStatus(LeaseOrderStatus.Success.getValue()); // LeaseOrderStatus.Success
            } else {
                // 未完成订单退款
                order.setStatus(LeaseOrderStatus.Close.getValue()); // LeaseOrderStatus.Close
            }
            order.setRefundTime(LocalDateTime.now());
            order.setUpdateTime(LocalDateTime.now());
            order.getLogs().add(new LeaseOrderRecordLog(
                    "支付中心 ---> 退款完成,收到支付中心退款结果通知，退款结果：成功",
                    LocalDateTime.now(),
                    "退款回调"
            ));
            LeaseConfig config = leaseConfigRepo.GetAsync(Criteria.where(DBConsts.MAll_ID).is(order.getMallId()));
            leaseOrderRepo.UpdateOneAsync(
                    Criteria.where("refundOrderId").is(notify.getRefundNo()),
                    new Update()
                            .set("Status", order.getStatus())
                            .set("UpdateTime", order.getUpdateTime())
                            .set("Logs", order.getLogs())
                            .set("RefundTime", order.getRefundTime())
            );
        } else {
            // TODO: 序列化通知对象
            String failBody = notify.toString();
            desc = String.format("退款失败,支付中心退款报文：%s", failBody);
            order.setStatus(LeaseOrderStatus.RefundFailed.getValue()); // LeaseOrderStatus.RefundFailed
            order.setUpdateTime(LocalDateTime.now());
            order.getLogs().add(new LeaseOrderRecordLog(
                    String.format("支付中心 ---> %s", desc),
                    LocalDateTime.now(),
                    "退款回调"
            ));
            leaseOrderRepo.UpdateOneAsync(
                    Criteria.where("refundOrderId").is(notify.getRefundNo()),
                    new Update()
                            .set("Status", order.getStatus())
                            .set("UpdateTime", order.getUpdateTime())
                            .set("Logs", order.getLogs())
            );
        }
        
        result.setCode(1);
        return result;
    }

    // ==================== 订单周期任务 ====================

    /**
     * 订单管理任务
     */
    @Async
    public void orderManagerJob() {
        List<LeaseConfig> configs = leaseConfigRepo.GetListAsync(Criteria.where(DBConsts.MAll_ID).gt(0L));
        
        // 异步处理
        CompletableFuture.runAsync(() -> {
            for (LeaseConfig config : configs) {
                // 处理未支付订单
                notPayOrder(config);
                // 处理使用费未支付订单
                ufNotPayOrder(config);
                // 处理未出借订单
                notLeaseOrder(config);
                // 处理归还逾期订单
                notRemandOrder(config);
            }
        });
    }

    /**
     * 未支付订单
     *
     * @param config 租借配置
     */
    private void notPayOrder(LeaseConfig config) {
        LocalDateTime tagTime = LocalDateTime.now().minusMinutes(20);
        List<LeaseOrder> orders = leaseOrderRepo.GetListAsync(
                Criteria.where(DBConsts.MAll_ID).is(config.getMallId()).and("Status").is(LeaseOrderStatus.WaitPay.getValue()) // WaitPay
        );
        
        for (LeaseOrder order : orders) {
            // 关闭逾期未支付订单
            if (order.getCreateTime().isBefore(tagTime)) {
                order.setStatus(LeaseOrderStatus.Close.getValue()); // LeaseOrderStatus.Close
                order.getLogs().add(new LeaseOrderRecordLog("业务系统", "支付超时，订单状态变更为:已关闭", SERVICE_UPDATOR));
                leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
                
                if (order.getReceivekAddress() != null) {
                    revertStock(config, order, order.getReceivekAddress().getAddressId());
                }
            }
        }
    }

    /**
     * 使用费未支付订单
     *
     * @param config 租借配置
     */
    private void ufNotPayOrder(LeaseConfig config) {
        LocalDateTime tagTime = LocalDateTime.now().minusMinutes(20);
        LocalDateTime retryTime = LocalDateTime.now().minusMinutes(35); // 重试失败15次，停止重试
        List<LeaseOrder> orders = leaseOrderRepo.GetListAsync(
                Criteria.where(DBConsts.MAll_ID).is(config.getMallId()).and("UFStatus").is(LeaseOrderStatus.WaitPay.getValue()) // WaitPay
        );
        
        for (LeaseOrder order : orders) {
            // 关闭逾期未支付使用费订单
            if (order.getUfCreateTime() != null && order.getUfCreateTime().isBefore(tagTime)) {
                order.setUfStatus(LeaseOrderStatus.Close.getValue()); // LeaseOrderStatus.Close
                order.getLogs().add(new LeaseOrderRecordLog("业务系统", "使用费支付超时，使用费订单状态变更为:已关闭", SERVICE_UPDATOR));
                
                if (order.isOpenBonusExchange() && order.getUfUseBonus() != null && order.getUfUseBonus() > 0) {
                    // 调用用户服务回滚积分
                    ModifyVipBonusRevokeRequest bonusRequest = new ModifyVipBonusRevokeRequest();
                    bonusRequest.setUserID(order.getUid());
                    bonusRequest.setMallID(order.getMallId());
                    bonusRequest.setRefID(order.getUfOrderNo());
                    bonusRequest.setBonusAction(1); // BonusAction.GoodsLease_Redu
                    bonusRequest.setBonus(order.getUfUseBonus());
                    bonusRequest.setRollBackRefID(order.getUfOrderNo() + "_Revoke");

                    try {
                        var bonusResult = userServiceClient.ModifyVipBonusRevoke(bonusRequest);

                        if (bonusResult != null && bonusResult.getCode() == 1) {
                            order.setUfUseBonus(0D); // 还原已使用积分
                            order.getLogs().add(new LeaseOrderRecordLog("业务系统", "使用费支付超时，已抵扣积分回滚成功", SERVICE_UPDATOR));
                            leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                        } else {
                            if (order.getUfCreateTime().isBefore(retryTime)) {
                                order.setUfStatus(LeaseOrderStatus.Close.getValue()); // LeaseOrderStatus.Close
                                order.getLogs().add(new LeaseOrderRecordLog("业务系统", "使用费支付超时，回滚积分多次失败，订单状态变更为：已关闭", SERVICE_UPDATOR));
                                leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                            } else {
                                order.setUfStatus(LeaseOrderStatus.WaitPay.getValue()); // LeaseOrderStatus.WaitPay - 状态不变，继续退积分
                                order.getLogs().add(new LeaseOrderRecordLog("业务系统", "使用费支付超时，已抵扣积分回滚失败", SERVICE_UPDATOR));
                                leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                            }
                        }
                    } catch (Exception e) {
                        logger.error("积分回滚异常", e);
                        if (order.getUfCreateTime().isBefore(retryTime)) {
                            order.setUfStatus(LeaseOrderStatus.Close.getValue()); // LeaseOrderStatus.Close
                            order.getLogs().add(new LeaseOrderRecordLog("业务系统", "使用费支付超时，回滚积分多次失败，订单状态变更为：已关闭", SERVICE_UPDATOR));
                            leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                        } else {
                            order.setUfStatus(LeaseOrderStatus.WaitPay.getValue()); // LeaseOrderStatus.WaitPay - 状态不变，继续退积分
                            order.getLogs().add(new LeaseOrderRecordLog("业务系统", "使用费支付超时，已抵扣积分回滚失败", SERVICE_UPDATOR));
                            leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                        }
                    }
                } else {
                    // 未抵扣积分，直接变更状态
                    leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                }
            }
        }
    }

    /**
     * 未出借订单
     *
     * @param config 租借配置
     */
    private void notLeaseOrder(LeaseConfig config) {
        LocalDateTime tagTime = LocalDateTime.now().minusMinutes((long) (config.getDeliveryDeadline() * 60));
        List<LeaseOrder> orders = leaseOrderRepo.GetListAsync(
                Criteria.where(DBConsts.MAll_ID).is(config.getMallId())
                        .orOperator(
                                Criteria.where("Status").is(LeaseOrderStatus.WaitLend.getValue()), // WaitLend
                                Criteria.where("Status").is(LeaseOrderStatus.Reservation.getValue())  // Reservation
                        )
        );
        
        for (LeaseOrder order : orders) {
            switch (order.getStatus()) {
                case 6: // Reservation
                    if (order.getCreateTime().isBefore(tagTime)) {
                        order.setStatus(LeaseOrderStatus.Close.getValue()); // LeaseOrderStatus.Close
                        order.getLogs().add(new LeaseOrderRecordLog("业务系统", "提货超时，订单状态变更为:已关闭", SERVICE_UPDATOR));
                        // 更新库存
                        if (order.getReceivekAddress() != null) {
                            revertStock(config, order, order.getReceivekAddress().getAddressId());
                        }
                        leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
                    }
                    break;
                case 7: // WaitLend
                    if (order.getPayTime().isBefore(tagTime)) {
                        order.setStatus(LeaseOrderStatus.Refunding.getValue()); // Refunding
                        
                        // 存在支付信息
                        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                            // 退款
                            order.setStatus(LeaseOrderStatus.Refunding.getValue()); // Refunding
                            String refundOrderID = "ZJ_refund_" + order.getOrderNo();
                            order.setRefundOrderId(refundOrderID);

                            // 调用支付服务退款
                            RefundRequest refundRequest = new RefundRequest();
                            refundRequest.Amount = order.getAmount();
                            refundRequest.OperatorName = SERVICE_UPDATOR;;
                            refundRequest.OperatorUserId = 0L;
                            refundRequest.OrderNo = order.getPayOrderId();
                            refundRequest.RefundDes = "提货超时,退还押金";
                            refundRequest.RefundNo = refundOrderID;

                              try {
                                  var refundRes = payServiceClient.createRefund(refundRequest);

                                  order.getLogs().add(new LeaseOrderRecordLog("业务系统", "提货超时，订单状态变更为:退款中", SERVICE_UPDATOR));

                                  if (refundRes == null || refundRes.getData() == null || refundRes.getCode() != 1) {
                                      order.setStatus(LeaseOrderStatus.RefundFailed.getValue()); // RefundFailed
                                      order.getLogs().add(new LeaseOrderRecordLog("业务系统", String.format("退款失败，订单状态变更为:退款失败，%s:%s", refundRes != null ? refundRes.getCode() : "null", refundRes != null ? refundRes.getMessage() : "null"), SERVICE_UPDATOR));
                                      leaseOrderRepo.RefundFaild(order);
                                  } else {
                                      // 退款成功
                                      leaseOrderRepo.Refund(order);
                                  }
                                  // 更新库存
                                  if (order.getReceivekAddress() != null) {
                                      revertStock(config, order, order.getReceivekAddress().getAddressId());
                                  }
                              } catch (Exception e) {
                                 order.setStatus(LeaseOrderStatus.RefundFailed.getValue()); // RefundFailed
                                 order.getLogs().add(new LeaseOrderRecordLog("业务系统", String.format("退款异常，订单状态变更为:退款失败，%s", e.getMessage()), SERVICE_UPDATOR));
                                 leaseOrderRepo.RefundFaild(order);
                                 logger.error("提货超时退款异常", e);
                                 // 更新库存
                                 if (order.getReceivekAddress() != null) {
                                     revertStock(config, order, order.getReceivekAddress().getAddressId());
                                 }
                             }
                       }
                   } else {
                       order.setStatus(LeaseOrderStatus.Close.getValue()); // Close
                       order.getLogs().add(new LeaseOrderRecordLog("业务系统", "提货超时，订单状态变更为:已关闭", SERVICE_UPDATOR));
                       // 更新库存
                       if (order.getReceivekAddress() != null) {
                           revertStock(config, order, order.getReceivekAddress().getAddressId());
                       }
                       leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
                   }
                   break;
            }
        }
    }

    /**
     * 未归还订单
     *
     * @param config 租借配置
     */
    private void notRemandOrder(LeaseConfig config) {
        LocalDateTime now = LocalDateTime.now();
        List<LeaseOrder> orders = leaseOrderRepo.GetListAsync(
                Criteria.where(DBConsts.MAll_ID).is(config.getMallId())
                        .and("Status").is(LeaseOrderStatus.WaitRemand.getValue()) // WaitRemand
                        .and("RemandLimitTime").exists(true)
                        .and("RemandLimitTime").lte(now)
        );
        
        if (orders != null && !orders.isEmpty()) {
            for (LeaseOrder order : orders) {
                order.setStatus(LeaseOrderStatus.TimeOutWaitRemand.getValue()); // LeaseOrderStatus.TimeOutWaitRemand
                order.getLogs().add(new LeaseOrderRecordLog("业务系统", "归还超时，订单状态变更为:待归还(已超时)", SERVICE_UPDATOR));
                leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
            }
        }
    }

    // ==================== 库存提醒周期任务 ====================

    /**
     * 库存提醒周期任务
     */
    @Async
    public void reminderJob() {
        // 异步处理
        CompletableFuture.runAsync(() -> {
            // 开启库存提醒的商场
            List<LeaseConfig> configs = leaseConfigRepo.GetListAsync(
                    Criteria.where("IsInventoryReminder").is(true)
            );

            if (configs != null && !configs.isEmpty()) {
                for (LeaseConfig config : configs) {
                    // 当前时间
                    int nowHour = LocalDateTime.now().getHour();
                    // 在配置的时间段开始和结束各处理一次
                    if (config.getReminderBegin() == nowHour || config.getReminderEnd() == nowHour) {
                        // 查询低库存物品
                        List<LeaseItemInfo> items = leaseItemInfoRepo.GetListAsync(
                                Criteria.where("IsShow").is(true)
                                        .and("Status").is(LeaseItemStatus.OnShelves.getValue()) // OnShelves
                                        .and("Inventory").lte(config.getInventoryLowNum())
                        );
                        
                         if (!items.isEmpty()) {
                             String[] mobiles = config.getReminderMobiles().split(",");

                             try {
                                 String itemName = items.stream()
                                         .map(LeaseItemInfo::getName)
                                         .collect(Collectors.joining("、"));

                                 // 构建消息请求
                                 SendMessageRequest sendMessageRequest = new SendMessageRequest();
                                 sendMessageRequest.MallId = config.getMallId();
                                 sendMessageRequest.Module = "LeaseItem";
                                 sendMessageRequest.Event = "LeaseLeaseInventoryReminder";
                                 sendMessageRequest.Parameters = new HashMap<String, String>() {{
                                     put("ItemName", itemName);
                                 }};

                                 // 循环发送消息
                                 for (String mobile : mobiles) {
                                     UserAuth userAuth = new UserAuth();
                                     userAuth.Mobile = mobile;
                                     sendMessageRequest.UserAuth = userAuth;
                                     var response2 = messageServiceClient.sendMessage(sendMessageRequest);
                                     logger.info("库存提醒：发送短信给 " + mobiles.length + " 个手机号，结果：" + response2.getCode());
                                 }
                             } catch (Exception e) {
                                 logger.error("库存提醒发送失败", e);
                             }
                         }
                    }
                }
            }
        });
    }

    // ==================== 订单通知周期任务 ====================

    /**
     * 订单通知周期任务
     */
    @Async
    public void orderReminderJob() {
        List<LeaseConfig> configs = leaseConfigRepo.GetListAsync(Criteria.where(DBConsts.MAll_ID).gt(0L));
        Map<Long, LeaseConfig> configDic = configs.stream()
                .collect(Collectors.toMap(LeaseConfig::getMallId, config -> config));

        // 异步处理
        CompletableFuture.runAsync(() -> {
            LocalDateTime now = LocalDateTime.now().withSecond(0).withNano(0);
            LocalDateTime reminderStartTime;
            LocalDateTime reminderEndTime;

            // 待出借通知
            for (LeaseConfig config : configs) {
                // 30分钟提醒
                reminderStartTime = now.plusMinutes(30).minusMinutes((long) (config.getDeliveryDeadline() * 60));
                reminderEndTime = reminderStartTime.plusMinutes(1);
                // 需通知订单 - 仅预约
                List<LeaseOrder> _orders = leaseOrderRepo.GetListAsync(
                        Criteria.where(DBConsts.MAll_ID).is(config.getMallId())
                                .and("Status").is(LeaseOrderStatus.Reservation.getValue()) // Reservation
                                .and("CreateTime").gte(reminderStartTime)
                                .and("CreateTime").lt(reminderEndTime)
                );
                // 发送待出借通知
                sendMitleMessage(config, _orders, LeaseRemindType.WaitLend.getValue()); // WaitLend
                _orders.clear();

                // 需通知订单 - 普通
                _orders = leaseOrderRepo.GetListAsync(
                        Criteria.where(DBConsts.MAll_ID).is(config.getMallId())
                                .and("Status").is(LeaseOrderStatus.WaitLend.getValue()) // WaitLend
                                .and("PayTime").gte(reminderStartTime)
                                .and("PayTime").lt(reminderEndTime)
                );
                // 发送待出借通知
                sendMitleMessage(config, _orders, LeaseRemindType.WaitLend.getValue()); // WaitLend
                _orders.clear();

                // 10分钟提醒
                reminderStartTime = now.plusMinutes(10).minusMinutes((long) (config.getDeliveryDeadline() * 60));
                reminderEndTime = reminderStartTime.plusMinutes(1);
                // 需通知订单 - 仅预约
                _orders = leaseOrderRepo.GetListAsync(
                        Criteria.where(DBConsts.MAll_ID).is(config.getMallId())
                                .and("Status").is(LeaseOrderStatus.Reservation.getValue()) // Reservation
                                .and("CreateTime").gte(reminderStartTime)
                                .and("CreateTime").lt(reminderEndTime)
                );
                // 发送待出借通知
                sendMitleMessage(config, _orders, LeaseRemindType.WaitLend.getValue()); // WaitLend
                _orders.clear();

                // 需通知订单 - 普通
                _orders = leaseOrderRepo.GetListAsync(
                        Criteria.where(DBConsts.MAll_ID).is(config.getMallId())
                                .and("Status").is(LeaseOrderStatus.WaitLend.getValue()) // WaitLend
                                .and("PayTime").gte(reminderStartTime)
                                .and("PayTime").lt(reminderEndTime)
                );
                // 发送待出借通知
                sendMitleMessage(config, _orders, LeaseRemindType.WaitLend.getValue()); // WaitLend
                _orders.clear();
            }

            // 待归还通知 - 一天和一小时
            reminderStartTime = now.plusHours(1);
            reminderEndTime = now.plusHours(1).plusMinutes(1);
            List<LeaseOrder> orders = leaseOrderRepo.GetWaitRemandList(reminderStartTime, reminderEndTime);
            // 发送待归还通知
            sendMitleMessage(configDic, orders, LeaseRemindType.WaitRemand.getValue()); // WaitRemand
            orders.clear();

            reminderStartTime = now.plusDays(1);
            reminderEndTime = now.plusDays(1).plusMinutes(1);
            orders = leaseOrderRepo.GetWaitRemandList(reminderStartTime, reminderEndTime);
            // 发送待归还通知
            sendMitleMessage(configDic, orders, LeaseRemindType.WaitRemand.getValue()); // WaitRemand
        });
    }

    // ==================== 发消息通知 ====================

    private void sendMitleMessage(Map<Long, LeaseConfig> leaseConfigDic, List<LeaseOrder> orders, Integer type){
        sendMitleMessage(leaseConfigDic, orders, type, 5);
    }

    /**
     * 发多条消息，控制并发数，会更改leaseConfigDic，不可在leaseConfigDic的foreach中调用
     *
     * @param leaseConfigDic 商场配置字典
     * @param orders 订单集合
     * @param type 消息类型
     * @param threads 并发数
     */
    private void sendMitleMessage(Map<Long, LeaseConfig> leaseConfigDic, List<LeaseOrder> orders, Integer type, int threads) {
        int i = 0;
        List<CompletableFuture<Void>> tasks = new ArrayList<>();
        // 去重
        orders = orders.stream()
                .collect(Collectors.toMap(
                        LeaseOrder::getOrderNo,
                        order -> order,
                        (a, b) -> a
                ))
                .values()
                .stream()
                .collect(Collectors.toList());

        for (LeaseOrder order : orders) {
            i++;
            if (!leaseConfigDic.containsKey(order.getMallId())) {
                LeaseConfig leaseConfig = leaseConfigRepo.GetAsync(Criteria.where(DBConsts.MAll_ID).is(order.getMallId()));
                leaseConfigDic.put(order.getMallId(), leaseConfig);
            }
            
            final LeaseConfig config = leaseConfigDic.get(order.getMallId());
            final LeaseOrder finalOrder = order;
            
            tasks.add(CompletableFuture.runAsync(() -> {
                sendMessage(config, finalOrder, type);
            }));

            if (tasks.size() == threads || i == orders.size()) {
                CompletableFuture.allOf(tasks.toArray(new CompletableFuture[0])).join();
                tasks.clear();
            }
        }
    }

    /**
     * 发多条消息，控制并发数
     *
     * @param leaseConfig 商场配置
     * @param orders 订单集合
     * @param type 消息类型
     * @param threads 并发数
     */
    private void sendMitleMessage(LeaseConfig leaseConfig, List<LeaseOrder> orders, Integer type, int threads) {
        int i = 0;
        List<CompletableFuture<Void>> tasks = new ArrayList<>();
        // 去重
        orders = orders.stream()
                .collect(Collectors.toMap(
                        LeaseOrder::getOrderNo,
                        order -> order,
                        (a, b) -> a
                ))
                .values()
                .stream()
                .collect(Collectors.toList());

        for (LeaseOrder order : orders) {
            i++;
            final LeaseOrder finalOrder = order;
            
            tasks.add(CompletableFuture.runAsync(() -> {
                sendMessage(leaseConfig, finalOrder, type);
            }));

            if (tasks.size() == threads || i == orders.size()) {
                CompletableFuture.allOf(tasks.toArray(new CompletableFuture[0])).join();
                tasks.clear();
            }
        }
    }

    /**
     * 发送消息（使用默认线程数）
     *
     * @param leaseConfig 租借配置
     * @param orders 订单列表
     * @param type 消息类型
     */
    private void sendMitleMessage(LeaseConfig leaseConfig, List<LeaseOrder> orders, Integer type) {
        // 使用默认线程数 5
        sendMitleMessage(leaseConfig, orders, type, 5);
    }

    /**
     * 发送消息
     *
     * @param leaseConfig 租借配置
     * @param order 订单信息
     * @param type 消息类型
     */
    public void sendMessage(LeaseConfig leaseConfig, LeaseOrder order, Integer type) {
        String businessModuleId = "LeaseItem";
        String businessNodeId = null;
        boolean sendSMS = false;

        switch (type) {
            case 1: // WaitLend
                // 待出借
                businessNodeId = "LeaseWaitLend";
                break;
            case 2: // WaitRemand
                // 待归还
                businessNodeId = "LeaseWaitRemand";
                break;
            default:
                return;
        }

        try {
            // 需支付押金时，预约时间同步为支付时间
            if (!leaseConfig.isOnlyReservation() && order.getPayTime() != null) {
                order.setReservationTime(order.getPayTime());
            }

            // 基础参数字典
            Map<String, String> parameters = new HashMap<>();
            parameters.put("LName", order.getLName());
            parameters.put("Address", leaseConfig.getAddress());
            parameters.put("OrderNo", order.getOrderNo());
            parameters.put("OrderTime", order.getCreateTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            parameters.put("ReservationTime", order.getReservationTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            // 提货截止时间
            parameters.put("LeaseLimitTime", order.getReservationTime().plusMinutes((long)(leaseConfig.getDeliveryDeadline() * 60)).format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));

            if (order.getLeaseTime() != null) {
                parameters.put("LeaseTime", order.getLeaseTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
            if (order.getRemandLimitTime() != null) {
                parameters.put("RemandLimitTime", order.getRemandLimitTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
            // 归还时间
            if (order.getRemandTime() != null) {
                parameters.put("RemandTime", order.getRemandTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }

            // 构建消息请求
            SendMessageRequest sendMessageRequest = new SendMessageRequest();
            sendMessageRequest.MallId = order.getMallId();
            sendMessageRequest.Module = businessModuleId;
            sendMessageRequest.Event = businessNodeId;
            sendMessageRequest.Parameters = parameters;

            // 构建用户认证信息
            UserAuth userAuth = new UserAuth();
            userAuth.UserId = order.getUid();
            sendMessageRequest.UserAuth = userAuth;

            // 构建订单集合信息
            OrderCollection orderCollection = new OrderCollection();
            orderCollection.BusinessId = order.getOrderNo();
            sendMessageRequest.Order = orderCollection;

            try {
                // 调用消息服务发送消息
                var response2 = messageServiceClient.sendMessage(sendMessageRequest);
                logger.info("发送消息成功: OrderNo={}, Type={}, Result={}", order.getOrderNo(), type, response2 != null ? response2.getCode() : "null");
            } catch (Exception e) {
                logger.error("发送消息失败: OrderNo=" + order.getOrderNo(), e);
            }

        } catch (Exception ex) {
            StringBuilder exceptionStr = new StringBuilder();
            if (leaseConfig != null) {
                exceptionStr.append("MallID:【").append(leaseConfig.getMallId()).append("】；");
            }
            if (order != null) {
                exceptionStr.append("Order:【").append(order.getId()).append("】【").append(order.getMallId()).append("】【").append(order.getStatus()).append("】；");
            }
            exceptionStr.append("错误原因：").append(ex.getMessage());

            logger.error(exceptionStr.toString());
//            exceptionLogRepo.InsertAsync(new ExceptionLog(
//                    LocalDateTime.now(),
//                    exceptionStr.toString(),
//                    BusinessLogType.LeaseException.getValue(),
//                    BusinessLogType.LeaseException.getDesc()
//            ));
        }
    }
}
