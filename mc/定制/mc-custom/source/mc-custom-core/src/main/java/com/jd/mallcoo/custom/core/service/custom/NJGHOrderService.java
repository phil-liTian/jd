package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.njgh.NJGHOrderStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.dto.njgh.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.njgh.*;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.PaymentBaseResponse;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderResponse;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderStatus;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundResponse;
import com.jd.mallcoo.custom.core.client.ucode.UcodeClient;
import com.jd.mallcoo.custom.core.client.ucode.dto.UcodeByIDsResponse;
import com.jd.mallcoo.custom.core.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.core.repository.mongo.njgh.*;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.*;
import com.mongodb.client.result.UpdateResult;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

/**
 * 南京光环来宾楼 - 预约订单 Service
 *
 * @author liuxiaoqing45
 */
@Service
public class NJGHOrderService extends ServiceBase {

    @Autowired
    private NJGHReservationOrderRepository reservationOrderRepository;
    @Autowired
    private NJGHReservationColumnRepository columnRepository;
    @Autowired
    private NJGHReservationPageConfigRepository pageConfigRepository;
    @Autowired
    private NJGHReservationTicketRepository ticketRepository;
    @Autowired
    private NJGHReservationTimeSlotRepository timeSlotRepository;
    @Autowired
    private NJGHReservationDailyStockRepository dailyStockRepository;
    @Autowired
    private NJGHTicketVerificationLogRepository ticketVerificationLogRepository;
    @Autowired
    private ClientPay clientPay;

    @Autowired
    private UcodeClient ucodeClient;
    @Autowired
    private NJGHReservationSubOrderRepository subOrderRepository;
    @Autowired
    private NJGHReservationSubOrderCodeRepository subOrderCodeRepository;

    @Autowired
    @Qualifier("CustomRedissonClient")
    private RedissonClient redissonClient;

    // region 支付/退款回调

    /**
     * 支付成功回调（幂等）
     *
     * 状态前置校验：仅当订单为「待支付」时才更新为「待核销」，否则直接返回成功（幂等）
     */
    public PayNotifyResponse payNotify(PayNotifyRequest request) {
        NJGHReservationOrder order = reservationOrderRepository.queryOne(
            Criteria.where("OrderNo").is(request.getOrderNo())
        );
        if (order == null) {
            return new PayNotifyResponse(0, "订单不存在: " + request.getOrderNo());
        }

        // 幂等：已支付成功 / 已核销 / 已退款，直接返回成功
        if (order.getOrderStatus() != NJGHOrderStatusEnum.PENDING_PAYMENT.getCode()) {
            logger.info("NJGH payNotify 幂等返回, OrderNo={}, OrderStatus={}", order.getOrderNo(), order.getOrderStatus());
            return new PayNotifyResponse(1);
        }

        NJGHReservationOrder update = order.CreateEntity();
        update.setOrderStatus(NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode());
        update.setPayTime(LocalDateTime.now());
        update.setOutTradeNo(request.getPayOrderId());
        reservationOrderRepository.saveEntity(update);

        // 同步更新子单状态
        updateSubOrderStatus(order.getId(), NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode());

        // 支付成功：从主单同步手机号和支付时间到子单
        syncSubOrderPayInfo(order.getId(), order.getMobile(), LocalDateTime.now());

        logger.info("NJGH payNotify 支付成功, OrderNo={}, OutTradeNo={}", order.getOrderNo(), request.getPayOrderId());
        return new PayNotifyResponse(1);
    }

    /**
     * 退款成功回调（幂等）- 子单维度
     *
     * 退款单号格式：NJGHLBLREFUND{orderNo去掉NJGHLBL}{subOrderId}
     * 通过支付中心返回的 RefundId 查找对应子单，更新为已退款(6)，然后更新主单状态
     */
    public PayNotifyResponse refundNotify(RefundNotifyDto request) {
        // 用退款单号 RefundNo 查子单（创建退款时已回写到子单 RefundNo 字段）
        String refundNo = request.getRefundNo();
        NJGHReservationSubOrder subOrder = subOrderRepository.findByRefundNo(refundNo);
        if (subOrder == null) {
            logger.warn("NJGH refundNotify 子单不存在, RefundNo={}", refundNo);
            return new PayNotifyResponse(0, "子单不存在: " + refundNo);
        }

        long subOrderId = subOrder.getId();
        Integer orderStatus = subOrder.getOrderStatus();
        long orderId = subOrder.getOrderId();

        // 幂等：子单已退款直接返回成功
        if (orderStatus != null && orderStatus == NJGHOrderStatusEnum.REFUNDED.getCode()) {
            logger.info("NJGH refundNotify 幂等返回, SubOrderId={}, 已退款", subOrderId);
            return new PayNotifyResponse(1);
        }

        // 退款成功：子单状态从已取消(4)更新为已退款(6)，记录退款时间和退款金额
        if (request.getSuccess() != null && request.getSuccess()) {
            subOrderRepository.updateStatus(
                    subOrderId,
                    NJGHOrderStatusEnum.CANCELLED.getCode(),
                    NJGHOrderStatusEnum.REFUNDED.getCode(),
                    null,
                    LocalDateTime.now(),
                    subOrder.getAmount());

            // 同步更新该子单下所有码记录状态为已退款
            subOrderCodeRepository.updateStatusBySubOrderId(
                    subOrderId,
                    NJGHOrderStatusEnum.REFUNDED.getCode(),
                    null,
                    LocalDateTime.now());

            logger.info("NJGH refundNotify 子单退款成功, SubOrderId={}, RefundNo={}", subOrderId, refundNo);
        } else {
            logger.warn("NJGH refundNotify 退款失败, SubOrderId={}, ErrMsg={}", subOrderId, request.getErrMsg());
            return new PayNotifyResponse(1);
        }

        // 更新主单状态
        updateMainOrderStatus(orderId);

        return new PayNotifyResponse(1);
    }

    // endregion

    // region 超时取消

    /**
     * 超时未支付自动取消（扫描过期订单）
     *
     * 查找所有「待支付」且 ExpireTime 已过的订单，批量更新为「已取消」并释放时间段名额
     */
    public int cancelTimeoutOrders() {
        LocalDateTime now = LocalDateTime.now();
        List<NJGHReservationOrder> timeoutOrders = reservationOrderRepository.query(
            Criteria.where("OrderStatus").is(NJGHOrderStatusEnum.PENDING_PAYMENT.getCode())
                .and("ExpireTime").lt(now)
        );

        if (timeoutOrders == null || timeoutOrders.isEmpty()) {
            return 0;
        }

        int count = 0;
        for (NJGHReservationOrder order : timeoutOrders) {
            NJGHReservationOrder update = order.CreateEntity();
            update.setOrderStatus(NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode());
            update.setCancelTime(now);
            reservationOrderRepository.saveEntity(update);
            // 同步取消子单（状态 + 取消时间）
            cancelSubOrders(order.getId(), now);
            // 回滚时间段已预约名额
            rollbackBookedCount(order.getSlotId(), order.getReserveDate(), order.getQuantity());
            count++;
            logger.info("NJGH cancelTimeoutOrders 超时取消, OrderNo={}, ExpireTime={}", order.getOrderNo(), order.getExpireTime());
        }

        return count;
    }

    /**
     * 超时未使用自动过期
     *
     * 查找所有「待核销」且时段已结束的订单（SlotEndTime < 当前时间），
     * 批量更新为「已过期」并释放时间段名额，已支付子单发起退款。
     */
    public int expireTimeoutOrders() {
        LocalDateTime now = LocalDateTime.now();

        // 查询未终结且时段已结束的订单：
        // 待核销(2)、部分取消(7)、部分退款(8)、部分核销(10) 这些状态说明还有子单未核销，需过期处理
        List<NJGHReservationOrder> expiredOrders = reservationOrderRepository.query(
            Criteria.where("OrderStatus").in(
                    NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode(),
                    NJGHOrderStatusEnum.PARTIALLY_CANCELLED.getCode(),
                    NJGHOrderStatusEnum.PARTIAL_REFUND.getCode(),
                    NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode()
            ).and("SlotEndTime").lt(now)
        );

        if (expiredOrders == null || expiredOrders.isEmpty()) {
            return 0;
        }

        int count = 0;
        for (NJGHReservationOrder order : expiredOrders) {
            try {
                // 处理子单：仅将待核销子单置为已过期（跳过已核销/已取消/已退款等终态子单）
                int expiredSubCount = expireSubOrders(order, now);

                // 回滚时间段已预约名额（按实际过期的子单数回滚，避免部分核销/部分取消场景下重复回滚）
                rollbackBookedCount(order.getSlotId(), order.getReserveDate(), expiredSubCount);

                count++;
                logger.info("NJGH expireTimeoutOrders 超时过期, OrderNo={}, OrderStatus={}, ReserveDate={}",
                        order.getOrderNo(), order.getOrderStatus(), order.getReserveDate());
            } catch (Exception e) {
                logger.error("NJGH expireTimeoutOrders 处理订单异常, OrderNo={}, Err={}", order.getOrderNo(), e.getMessage(), e);
            }
        }

        return count;
    }

    /**
     * 将预约日期(yyyy-MM-dd)和时段时间(HH:mm)组合为LocalDateTime
     */
    private LocalDateTime buildSlotDateTime(String reserveDate, String time) {
        return LocalDateTime.parse(reserveDate + "T" + time + ":00",
            DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss"));
    }

    /**
     * 批量过期子单：仅将待核销子单置为已过期，跳过已核销/已取消/已退款等终态子单（超时未使用不退款）
     *
     * @return 实际过期的子单数量
     */
    private int expireSubOrders(NJGHReservationOrder order, LocalDateTime expireTime) {
        List<NJGHReservationSubOrder> subOrders = subOrderRepository.query(
            Criteria.where("OrderId").is(order.getId()));
        if (subOrders == null || subOrders.isEmpty()) {
            return 0;
        }

        int expiredCount = 0;
        for (NJGHReservationSubOrder sub : subOrders) {
            // 跳过已终结状态的子单（已核销/已取消/已退款/已过期）
            if (sub.getOrderStatus() != null && (
                    sub.getOrderStatus().equals(NJGHOrderStatusEnum.VERIFIED.getCode()) ||
                    sub.getOrderStatus().equals(NJGHOrderStatusEnum.CANCELLED.getCode()) ||
                    sub.getOrderStatus().equals(NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode()) ||
                    sub.getOrderStatus().equals(NJGHOrderStatusEnum.REFUNDED.getCode()) ||
                    sub.getOrderStatus().equals(NJGHOrderStatusEnum.EXPIRED.getCode()))) {
                continue;
            }

            // 部分核销的子单：只过期其未核销的code，子单本身状态不变（核销优先级高于过期）
            if (sub.getOrderStatus() != null &&
                    sub.getOrderStatus().equals(NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode())) {
                subOrderCodeRepository.updateActiveStatusBySubOrderId(
                        sub.getId(),
                        NJGHOrderStatusEnum.EXPIRED.getCode(),
                        expireTime,
                        null);
                continue;
            }

            NJGHReservationSubOrder subUpdate = sub.CreateEntity();
            subUpdate.setOrderStatus(NJGHOrderStatusEnum.EXPIRED.getCode());
            subUpdate.setCancelTime(expireTime);
            subOrderRepository.saveEntity(subUpdate);

            // 同步更新该子单下未终结状态的码记录为已过期（跳过已核销/已取消/已退款的码）
            subOrderCodeRepository.updateActiveStatusBySubOrderId(
                    sub.getId(),
                    NJGHOrderStatusEnum.EXPIRED.getCode(),
                    expireTime,
                    null);

            expiredCount++;
        }

        // 更新主单最终状态（根据子单状态汇总：可能变为已过期/部分取消/部分退款等）
        updateMainOrderStatus(order.getId());

        logger.info("NJGH expireSubOrders 子单过期处理, OrderId={}, ExpiredCount={}", order.getId(), expiredCount);
        return expiredCount;
    }

    // endregion

    // region 部分核销子单状态修正

    /**
     * 刷新子单状态（C端专用接口）
     *
     * 根据子单下所有code记录的实际状态，修正子单的真实状态，并同步更新主单状态。
     * 仅对状态为"部分核销(10)"的子单生效，其他状态不做处理。
     *
     * @param subOrderId 子单ID
     * @param userId     用户ID（校验归属）
     * @return 刷新后的子单状态码；若子单不存在或不归属当前用户则返回null
     */
    public Integer refreshSubOrderStatus(Long subOrderId, Long userId) {
        if (subOrderId == null || subOrderId <= 0) {
            throw new BizException(0, "子单ID不能为空");
        }
        if (userId == null || userId <= 0) {
            throw new BizException(0, "用户未登录");
        }
        NJGHReservationSubOrder subOrder = subOrderRepository.findById(subOrderId);
        if (subOrder == null) {
            throw new BizException(0, "子单不存在");
        }
        if (!userId.equals(subOrder.getUserId())) {
            throw new BizException(0, "无权操作该子单");
        }
        boolean changed = fixPartiallyVerifiedStatus(subOrder);
        if (changed) {
            // 子单状态已修正，同步更新主单状态
            updateMainOrderStatus(subOrder.getOrderId());
        }
        return subOrder.getOrderStatus();
    }

    /**
     * 修正部分核销子单的真实状态
     *
     * 当子单状态为"部分核销(10)"时，根据其下所有code记录的实际状态重新判定子单状态：
     * - 所有code都已核销 → 子单应变为"已核销(3)"
     * - 所有code都已取消/已退款/已过期 → 子单应变为"已取消(4)"（若存在退款则"已退款(6)"）
     * - 仍有code待核销 → 保持"部分核销(10)"不变
     *
     * 说明：由于MongoDB主从复制延迟，核销/过期/取消操作更新子单状态后，
     * C端查询从从库读到的子单状态可能滞后于code的实际状态，需要查询时修正。
     *
     * @param subOrder 子单实体（会被直接修改其orderStatus/verifyTime等字段）
     * @return true=状态发生了变更并已持久化；false=无需修正或仍为部分核销
     */
    private boolean fixPartiallyVerifiedStatus(NJGHReservationSubOrder subOrder) {
        if (subOrder == null || subOrder.getOrderStatus() == null) {
            return false;
        }
        // 仅对部分核销状态的子单进行修正
        if (!subOrder.getOrderStatus().equals(NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode())) {
            return false;
        }

        Long subOrderId = subOrder.getId();

        // 强制主库读code统计，避免主从延迟导致判断错误
        long[] verifiedCounts = subOrderCodeRepository.countByStatusAndTotalOnPrimary(
                subOrderId, NJGHOrderStatusEnum.VERIFIED.getCode());
        long verifiedCodes = verifiedCounts[0];
        long totalCodes = verifiedCounts[1];

        if (totalCodes == 0) {
            return false;
        }

        if (verifiedCodes >= totalCodes) {
            // 所有code都已核销 → 子单应变为"已核销"
            // 持久化修正（CAS：仅从部分核销→已核销，防止并发回退）
            LocalDateTime now = LocalDateTime.now();
            subOrderRepository.updateStatus(subOrderId,
                    NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode(),
                    NJGHOrderStatusEnum.VERIFIED.getCode(),
                    now, null);
            // 更新内存中的子单对象，供后续DTO组装使用
            subOrder.setOrderStatus(NJGHOrderStatusEnum.VERIFIED.getCode());
            subOrder.setVerifyTime(now);
            logger.info("NJGH fixPartiallyVerifiedStatus 子单所有code已核销，修正状态→已核销, SubOrderId={}", subOrderId);
            return true;
        }

        // 统计已取消/已退款/已过期的code数
        long cancelledCodes = subOrderCodeRepository.countBySubOrderIdAndStatus(
                subOrderId, NJGHOrderStatusEnum.CANCELLED.getCode());
        long refundedCodes = subOrderCodeRepository.countBySubOrderIdAndStatus(
                subOrderId, NJGHOrderStatusEnum.REFUNDED.getCode());
        long expiredCodes = subOrderCodeRepository.countBySubOrderIdAndStatus(
                subOrderId, NJGHOrderStatusEnum.EXPIRED.getCode());

        long terminalCodes = verifiedCodes + cancelledCodes + refundedCodes + expiredCodes;

        if (terminalCodes >= totalCodes) {
            // 所有code都已到终态（核销/取消/退款/过期），没有待核销的code了
            // 判断子单最终状态：有退款→已退款，否则→已取消
            LocalDateTime now = LocalDateTime.now();
            if (refundedCodes > 0) {
                subOrderRepository.updateStatus(subOrderId,
                        NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode(),
                        NJGHOrderStatusEnum.REFUNDED.getCode(),
                        null, now);
                subOrder.setOrderStatus(NJGHOrderStatusEnum.REFUNDED.getCode());
                subOrder.setRefundTime(now);
                logger.info("NJGH fixPartiallyVerifiedStatus 子单所有code已终态(含退款)，修正状态→已退款, SubOrderId={}", subOrderId);
            } else {
                subOrderRepository.updateStatus(subOrderId,
                        NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode(),
                        NJGHOrderStatusEnum.CANCELLED.getCode(),
                        null, now);
                subOrder.setOrderStatus(NJGHOrderStatusEnum.CANCELLED.getCode());
                subOrder.setCancelTime(now);
                logger.info("NJGH fixPartiallyVerifiedStatus 子单所有code已终态(无退款)，修正状态→已取消, SubOrderId={}", subOrderId);
            }
            return true;
        }
        // else: 仍有code待核销，保持"部分核销"不变
        return false;
    }

    // endregion

    // region C端查询 / 取消预约

    /**
     * 查询我的预约订单列表（C端）
     *
     * 直接从子单表查询，按子单维度返回，不含唯一码列表。
     * 唯一码需通过 GetSubOrderCodes 接口按子单ID单独获取。
     */
    public List<NJGHReservationSubOrderDto> queryMyOrders(GetMyReservationOrdersRequest request) {
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(0, "用户未登录");
        }
        // 直接查子单表
        Criteria criteria = Criteria.where("UserId").is(request.getUserId())
                .and("MallID").is(request.getMallID());
        if (request.getOrderStatus() != null) {
            criteria = criteria.and("OrderStatus").is(request.getOrderStatus());
        }
        List<NJGHReservationSubOrder> subOrders = subOrderRepository.query(criteria);
        if (subOrders == null || subOrders.isEmpty()) {
            return new ArrayList<>();
        }

        // 过滤掉待支付和取消支付的订单（不展示在"我的订单"列表中）
        subOrders = subOrders.stream()
                .filter(s -> s.getOrderStatus() != null
                        && s.getOrderStatus() != NJGHOrderStatusEnum.PENDING_PAYMENT.getCode()
                        && s.getOrderStatus() != NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode())
                .collect(Collectors.toList());
        if (subOrders.isEmpty()) {
            return new ArrayList<>();
        }

        logger.info("NJGH queryMyOrders 查询子单, UserId={}, MallID={}, SubOrderCount={}", request.getUserId(), request.getMallID(), subOrders.size());

        // 组装子单 DTO（不含码记录）
        List<NJGHReservationSubOrderDto> result = new ArrayList<>();
        for (NJGHReservationSubOrder subOrder : subOrders) {
            NJGHReservationSubOrderDto dto = new NJGHReservationSubOrderDto();
            dto.setId(subOrder.getId());
            dto.setOrderId(subOrder.getOrderId());
            dto.setOrderNo(subOrder.getOrderNo());
            dto.setColumnId(subOrder.getColumnId());
            dto.setColumnName(subOrder.getColumnName());
            dto.setTicketId(subOrder.getTicketId());
            dto.setTicketName(subOrder.getTicketName());
            dto.setUserId(subOrder.getUserId());
            dto.setReserveDate(subOrder.getReserveDate());
            dto.setSlotId(subOrder.getSlotId());
            dto.setTimeSlotText(subOrder.getTimeSlotText());
            dto.setPersonCount(subOrder.getPersonCount());
            dto.setOrderStatus(subOrder.getOrderStatus());
            dto.setOrderStatusText(getOrderStatusText(subOrder.getOrderStatus()));
            dto.setVerifyTime(subOrder.getVerifyTime());
            result.add(dto);
        }
        return result;
    }

    /**
     * 按子单ID查询唯一码列表（C端）
     *
     * 校验子单归属当前用户，返回该子单下所有未删除的码记录。
     */
    public List<NJGHReservationSubOrderCodeDto> getSubOrderCodes(GetSubOrderCodesRequest request) {
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(0, "用户未登录");
        }
        if (request.getSubOrderId() == null || request.getSubOrderId() <= 0) {
            throw new BizException(0, "子单ID不能为空");
        }
        // 查询子单并校验归属
        NJGHReservationSubOrder subOrder = subOrderRepository.findById(request.getSubOrderId());
        if (subOrder == null) {
            throw new BizException(0, "子单不存在");
        }
        if (!request.getUserId().equals(subOrder.getUserId())) {
            throw new BizException(0, "无权查看该子单");
        }
        // 查询子单下所有未删除的码记录
        List<NJGHReservationSubOrderCode> codes = subOrderCodeRepository.query(
                Criteria.where("SubOrderId").is(request.getSubOrderId())
                        .and("IsDel").ne(true));
        // 组装 DTO
        List<NJGHReservationSubOrderCodeDto> result = new ArrayList<>();
        if (codes != null) {
            for (NJGHReservationSubOrderCode code : codes) {
                NJGHReservationSubOrderCodeDto codeDto = new NJGHReservationSubOrderCodeDto();
                codeDto.setId(code.getId());
                codeDto.setSubOrderId(code.getSubOrderId());
                codeDto.setUniqueCode(code.getUniqueCode());
                codeDto.setVerifyTime(code.getVerifyTime());
                codeDto.setStatus(code.getStatus());
                codeDto.setStatusText(getOrderStatusText(code.getStatus()));
                codeDto.setCancelTime(code.getCancelTime());
                codeDto.setRefundTime(code.getRefundTime());
                result.add(codeDto);
            }
        }
        return result;
    }

    /**
     * 查询订单详情（C端）
     *
     * 按订单号查询，校验订单归属当前用户，返回订单完整信息（含支付单号）
     */
    public NJGHOrderDetailDto getOrderDetail(GetOrderDetailRequest request) {
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(0, "用户未登录");
        }
        if (request.getOrderNo() == null || request.getOrderNo().trim().isEmpty()) {
            throw new BizException(0, "订单号不能为空");
        }
        List<NJGHReservationOrder> orders = reservationOrderRepository.query(
                Criteria.where("OrderNo").is(request.getOrderNo()));
        if (orders == null || orders.isEmpty()) {
            throw new BizException(0, "订单不存在");
        }
        NJGHReservationOrder order = orders.get(0);
        if (!request.getUserId().equals(order.getUserId())) {
            throw new BizException(0, "无权查看该订单");
        }
        NJGHOrderDetailDto dto = ModelConverterUtil.toVo(order, NJGHOrderDetailDto.class);
        dto.setOrderStatusText(getOrderStatusText(order.getOrderStatus()));
        // 查询页面配置，返回参观须知（每 mallId 一条）
        NJGHReservationPageConfig pageConfig = pageConfigRepository.queryOne(
                Criteria.where("MallID").is(order.getMallid())
                        .and("Status").is(1));
        if (pageConfig != null) {
            dto.setVisitNotice(pageConfig.getVisitNotice());
            dto.setPurchaseNotice(pageConfig.getPurchaseNotice());
        }
        return dto;
    }

    /**
     * 查询子单详情（C端）
     *
     * 按子单ID查询，校验子单归属当前用户，返回子单完整信息（含单价、码记录、参观须知）
     */
    public NJGHSubOrderDetailDto getSubOrderDetail(GetSubOrderDetailRequest request) {
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(0, "用户未登录");
        }
        if (request.getSubOrderId() == null || request.getSubOrderId() <= 0) {
            throw new BizException(0, "子单ID不能为空");
        }
        // 查询子单并校验归属
        NJGHReservationSubOrder subOrder = subOrderRepository.findById(request.getSubOrderId());
        if (subOrder == null) {
            throw new BizException(0, "子单不存在");
        }
        if (!request.getUserId().equals(subOrder.getUserId())) {
            throw new BizException(0, "无权查看该子单");
        }
        // 查询关联主单（获取单价unitPrice）
        NJGHReservationOrder order = reservationOrderRepository.findById(subOrder.getOrderId());
        if (order == null) {
            throw new BizException(0, "关联主单不存在");
        }
        // 组装 DTO
        NJGHSubOrderDetailDto dto = new NJGHSubOrderDetailDto();
        dto.setId(subOrder.getId());
        dto.setOrderId(subOrder.getOrderId());
        dto.setOrderNo(subOrder.getOrderNo());
        dto.setColumnId(subOrder.getColumnId());
        dto.setColumnName(subOrder.getColumnName());
        dto.setTicketId(subOrder.getTicketId());
        dto.setTicketName(subOrder.getTicketName());
        dto.setUserId(subOrder.getUserId());
        dto.setReserveDate(subOrder.getReserveDate());
        dto.setSlotId(subOrder.getSlotId());
        dto.setTimeSlotText(subOrder.getTimeSlotText());
        dto.setSlotStartTime(subOrder.getSlotStartTime());
        dto.setSlotEndTime(subOrder.getSlotEndTime());
        dto.setPersonCount(subOrder.getPersonCount());
        dto.setAmount(subOrder.getAmount());
        dto.setUnitPrice(order.getUnitPrice());
        dto.setOrderStatus(subOrder.getOrderStatus());
        dto.setOrderStatusText(getOrderStatusText(subOrder.getOrderStatus()));
        dto.setVerifyTime(subOrder.getVerifyTime());
        dto.setRefundTime(subOrder.getRefundTime());
        dto.setCancelTime(subOrder.getCancelTime());
        // 查询子单下所有未删除的码记录
        List<NJGHReservationSubOrderCode> codes = subOrderCodeRepository.query(
                Criteria.where("SubOrderId").is(request.getSubOrderId())
                        .and("IsDel").ne(true));
        List<NJGHReservationSubOrderCodeDto> codeDtos = new ArrayList<>();
        if (codes != null) {
            for (NJGHReservationSubOrderCode code : codes) {
                NJGHReservationSubOrderCodeDto codeDto = new NJGHReservationSubOrderCodeDto();
                codeDto.setId(code.getId());
                codeDto.setSubOrderId(code.getSubOrderId());
                codeDto.setUniqueCode(code.getUniqueCode());
                codeDto.setVerifyTime(code.getVerifyTime());
                codeDto.setStatus(code.getStatus());
                codeDto.setStatusText(getOrderStatusText(code.getStatus()));
                codeDto.setCancelTime(code.getCancelTime());
                codeDto.setRefundTime(code.getRefundTime());
                codeDtos.add(codeDto);
            }
        }
        dto.setCodes(codeDtos);
        // 查询页面配置，返回参观须知和购票须知
        NJGHReservationPageConfig pageConfig = pageConfigRepository.queryOne(
                Criteria.where("MallID").is(order.getMallid())
                        .and("Status").is(1));
        if (pageConfig != null) {
            dto.setVisitNotice(pageConfig.getVisitNotice());
            dto.setPurchaseNotice(pageConfig.getPurchaseNotice());
        }
        return dto;
    }

    /**
     * 取消预约（C端）- 子单维度
     *
     * 前置校验：
     * 1. 子单存在且归属当前用户
     * 2. 子单状态为「待支付」或「待核销」
     *
     * 操作：
     * - 免费子单：直接取消，子单状态→已取消(4)
     * - 收费子单（已支付/待核销且金额>0）：发起退款，子单先→已取消(4)，退款回调后→已退款(6)
     * - 取消后检查主单下所有子单状态，决定主单状态：
     *   全部取消且全免费→已取消(4)，全部取消且全收费→已退款(6)，部分取消→部分取消(7)
     * - 回滚时间段已预约名额（每个子单回滚1个名额）
     */
    public void cancelReservation(CancelReservationRequest request) {
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(0, "用户未登录");
        }
        if (request.getSubOrderId() == null || request.getSubOrderId() <= 0) {
            throw new BizException(0, "子单ID不能为空");
        }

        // 查子单
        NJGHReservationSubOrder subOrder = subOrderRepository.queryById(request.getSubOrderId());
        if (subOrder == null) {
            throw new BizException(0, "子单不存在");
        }
        // 归属校验
        if (!request.getUserId().equals(subOrder.getUserId())) {
            throw new BizException(0, "无权操作他人子单");
        }
        // 状态机校验：仅「待支付」「待核销」「部分核销」可取消
        Integer status = subOrder.getOrderStatus();
        if (status != NJGHOrderStatusEnum.PENDING_PAYMENT.getCode()
                && status != NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode()
                && status != NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode()) {
            throw new BizException(0, "当前子单状态不可取消");
        }

        // 查主单
        NJGHReservationOrder order = reservationOrderRepository.queryById(subOrder.getOrderId());
        if (order == null) {
            throw new BizException(0, "主订单不存在");
        }

        // 待核销（已支付）且金额>0：发起退款
        if (status == NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode()
                && subOrder.getAmount() != null && subOrder.getAmount().compareTo(BigDecimal.ZERO) > 0) {
            // 退款单号：NJGHLBLREFUND + 主单号去掉NJGHLBL前缀 + 子单ID
            String orderNoSuffix = order.getOrderNo().replaceFirst("NJGHLBL", "");
            String refundNo = "NJGHLBLREFUND" + orderNoSuffix + subOrder.getId();
            RefundRequest refundRequest = new RefundRequest(
                    subOrder.getAmount().doubleValue(),
                    request.getUserId(),
                    order.getOutTradeNo(),   // 支付单号（从主单获取）
                    "南京光环来宾楼-取消子单退款",
                    refundNo                  // 退款单号
            );
            PaymentBaseResponse<RefundResponse> refResult;
            try {
                refResult = clientPay.createRefund(refundRequest);
            } catch (Exception e) {
                logger.error("NJGH cancelReservation 创建退款单异常, SubOrderId={}, Err={}", subOrder.getId(), e.getMessage(), e);
                throw new BizException(0, "创建退款单异常：" + e.getMessage());
            }

            if (refResult == null || refResult.getCode() != 1 || refResult.getData() == null) {
                String errMsg = refResult != null ? refResult.getMessage() : "支付中心无响应";
                logger.error("NJGH cancelReservation 创建退款单失败, SubOrderId={}, Err={}", subOrder.getId(), errMsg);
                throw new BizException(0, "创建退款单失败：" + errMsg);
            }

            // 退款单创建成功：子单先设为已取消(4)，记录 RefundId 和 RefundNo，等待 refundNotify 回调更新为已退款(6)
            NJGHReservationSubOrder subUpdate = subOrder.CreateEntity();
            subUpdate.setOrderStatus(NJGHOrderStatusEnum.CANCELLED.getCode());
            subUpdate.setCancelTime(LocalDateTime.now());
            subUpdate.setRefundId(refResult.getData().RefundId);
            subUpdate.setRefundNo(refundNo);
            subOrderRepository.saveEntity(subUpdate);

            // 回滚时间段已预约名额（每子单1个名额）
            rollbackBookedCount(subOrder.getSlotId(), subOrder.getReserveDate(), 1);

            logger.info("NJGH cancelReservation 已支付子单取消并发起退款, SubOrderId={}, RefundId={}, UserId={}",
                    subOrder.getId(), refResult.getData().RefundId, request.getUserId());
        } else {
            // 待支付（未支付）：取消支付状态；免费子单待核销取消：已取消
            NJGHReservationSubOrder subUpdate = subOrder.CreateEntity();
            if (status == NJGHOrderStatusEnum.PENDING_PAYMENT.getCode()) {
                subUpdate.setOrderStatus(NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode());
            } else {
                subUpdate.setOrderStatus(NJGHOrderStatusEnum.CANCELLED.getCode());
            }
            subUpdate.setCancelTime(LocalDateTime.now());
            subOrderRepository.saveEntity(subUpdate);

            // 回滚时间段已预约名额（每子单1个名额）
            rollbackBookedCount(subOrder.getSlotId(), subOrder.getReserveDate(), 1);

            logger.info("NJGH cancelReservation 子单取消, SubOrderId={}, UserId={}, OrderStatus={}",
                    subOrder.getId(), request.getUserId(), status);
        }

        // 同步更新该子单下码记录状态
        // 部分核销子单取消时，只取消未核销的code（已核销的code保留）；其他情况全部取消
        Integer codeStatus = (status == NJGHOrderStatusEnum.PENDING_PAYMENT.getCode())
                ? NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode()
                : NJGHOrderStatusEnum.CANCELLED.getCode();
        if (status == NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode()) {
            // 部分核销：只更新未终结状态的code（跳过已核销的code）
            subOrderCodeRepository.updateActiveStatusBySubOrderId(
                    subOrder.getId(),
                    codeStatus,
                    LocalDateTime.now(),
                    null);
        } else {
            subOrderCodeRepository.updateStatusBySubOrderId(
                    subOrder.getId(),
                    codeStatus,
                    LocalDateTime.now(),
                    null);
        }

        // 更新主单状态
        updateMainOrderStatus(order.getId());
    }

    /**
     * 主单取消支付（C端）- 按主订单号取消整单
     *
     * 前置校验：
     * 1. 主单存在且归属当前用户
     * 2. 主单状态为「待支付」
     *
     * 操作：
     * - 主单状态 → 取消支付(9)
     * - 所有子单状态 → 取消支付(9)
     * - 所有子单下码记录状态 → 取消支付(9)
     * - 回滚时间段已预约名额
     */
    public void cancelMainOrderPayment(CancelMainOrderPaymentRequest request) {
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(0, "用户未登录");
        }
        if (request.getOrderNo() == null || request.getOrderNo().trim().isEmpty()) {
            throw new BizException(0, "订单号不能为空");
        }

        // 查主单
        List<NJGHReservationOrder> orders = reservationOrderRepository.query(
                Criteria.where("OrderNo").is(request.getOrderNo()));
        if (orders == null || orders.isEmpty()) {
            throw new BizException(0, "订单不存在");
        }
        NJGHReservationOrder order = orders.get(0);

        // 归属校验
        if (!request.getUserId().equals(order.getUserId())) {
            throw new BizException(0, "无权操作他人订单");
        }

        // 状态校验：仅「待支付」可取消支付
        if (order.getOrderStatus() == null || order.getOrderStatus() != NJGHOrderStatusEnum.PENDING_PAYMENT.getCode()) {
            throw new BizException(0, "当前订单状态不可取消支付");
        }

        // 查询支付中心订单状态，确认仍为待支付才允许取消
        if (order.getOutTradeNo() != null && !order.getOutTradeNo().trim().isEmpty()) {
            PaymentBaseResponse<PayOrderStatus> payStateResp;
            try {
                payStateResp = clientPay.orderStateQuery(
                        new OrderQueryRequest(order.getMallid(), order.getOrderNo()));
            } catch (Exception e) {
                logger.error("NJGH cancelMainOrderPayment 查询支付中心状态异常, OrderNo={}, OutTradeNo={}, Err={}",
                        order.getOrderNo(), order.getOutTradeNo(), e.getMessage(), e);
                throw new BizException(0, "查询支付中心状态异常：" + e.getMessage());
            }
            if (payStateResp != null && payStateResp.getData() != null) {
                int payOrderState = payStateResp.getData().PayOrderState;
                // 1=待支付 才允许取消；3=支付完成 则不可取消，需走退款流程
                if (payOrderState == 3) {
                    throw new BizException(0, "订单已支付完成，无法取消支付，请走退款流程");
                }
                if (payOrderState != 1) {
                    throw new BizException(0, "支付中心订单状态非待支付(PayOrderState=" + payOrderState + ")，无法取消支付");
                }
            }
        }

        LocalDateTime now = LocalDateTime.now();

        // 1. 主单状态 → 取消支付(9)
        NJGHReservationOrder orderUpdate = order.CreateEntity();
        orderUpdate.setOrderStatus(NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode());
        orderUpdate.setCancelTime(now);
        reservationOrderRepository.saveEntity(orderUpdate);

        // 2. 所有子单状态 → 取消支付(9)
        cancelSubOrders(order.getId(), now);

        // 3. 回滚时间段已预约名额
        rollbackBookedCount(order.getSlotId(), order.getReserveDate(), order.getQuantity());

        logger.info("NJGH cancelMainOrderPayment 主单取消支付成功, OrderNo={}, UserId={}", order.getOrderNo(), request.getUserId());
    }

    /**
     * 统一下单入口（C端）
     *
     * 编排逻辑：
     * 1. 校验票种存在且启用
     * 2. 原子扣减时间段名额
     * 3. 生成订单号（NJGH+yyMMddHHmmss+6位随机）
     * 4. 免费场景：直接落库，状态=待核销
     * 5. 收费场景：创建支付单（仅 createOrder，支付参数由 C 端封装组件自行获取）→ 落库，状态=待支付
     * 6. 收费场景失败：回滚名额 + 置订单已取消 + 抛异常
     */
    public SubmitReservationResponse submitReservation(SubmitReservationRequest request) {
        // 分布式锁：按 UserId + SlotId + ReservationDate 维度防并发
        String lockKey = "NJGH:SubmitReservation:" + request.getMallID()
                + ":" + request.getUserId()
                + ":" + request.getTimeSlotId()
                + ":" + request.getReservationDate();
        RLock lock = redissonClient.getLock(lockKey);
        try {
            if (!lock.tryLock(15, TimeUnit.SECONDS)) {
                throw new BizException(0, "操作繁忙，请稍后重试");
            }
            return doSubmitReservation(request);
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            throw new BizException(0, "预约提交失败: " + e.getMessage());
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 提交预约核心逻辑（已加分布式锁保护）
     */
    private SubmitReservationResponse doSubmitReservation(SubmitReservationRequest request) {
        // 1. 校验票种
        NJGHReservationTicket ticket = ticketRepository.queryById(request.getTicketId());
        if (ticket == null) {
            throw new BizException(0, "票种不存在");
        }
        if (ticket.getStatus() == null || ticket.getStatus() != 1) {
            throw new BizException(0, "票种已禁用");
        }

        // 2. 校验时段配置
        NJGHReservationTimeSlot slot = timeSlotRepository.queryById(request.getTimeSlotId());
        if (slot == null) {
            throw new BizException(0, "预约时段不存在");
        }
        if (slot.getStatus() == null || slot.getStatus() != 1) {
            throw new BizException(0, "预约时段已禁用");
        }

        // 2.1 校验预约日期+时段是否已过期
        LocalDateTime slotEndTime = buildSlotDateTime(request.getReservationDate(), slot.getEndTime());
        if (slotEndTime.isBefore(LocalDateTime.now())) {
            throw new BizException(0, "预约时段已过期，请重新选择");
        }

        // 2.2 校验每单预约张数是否超过限制
        if (slot.getMaxPerOrder() != null && slot.getMaxPerOrder() > 0
                && request.getTicketCount() != null && request.getTicketCount() > slot.getMaxPerOrder()) {
            throw new BizException(0, "每单最多预约" + slot.getMaxPerOrder() + "张");
        }

        // 3. 按「时段 + 预约日期」维度原子扣减每日库存
        boolean deducted;
        if (slot.getLimitType() != null && slot.getLimitType() == 1) {
            // 限量：以 maxCapacity 作为当日名额上限
            deducted = dailyStockRepository.deductLimited(request.getMallID(), request.getTicketId(),
                    request.getTimeSlotId(), request.getReservationDate(),
                    request.getTicketCount(), slot.getMaxCapacity());
        } else {
            // 不限量：仅累加当日已预约数
            deducted = dailyStockRepository.deductUnlimited(request.getMallID(), request.getTicketId(),
                    request.getTimeSlotId(), request.getReservationDate(), request.getTicketCount());
        }
        if (!deducted) {
            throw new BizException(0, "名额不足");
        }
        logger.info("NJGH submitReservation 名额扣减成功, SlotId={}, ReserveDate={}, Quantity={}, LimitType={}",
                request.getTimeSlotId(), request.getReservationDate(), request.getTicketCount(), slot.getLimitType());

        // 4. 查栏目（用于冗余存储栏目名称）
        NJGHReservationColumn column = columnRepository.queryById(ticket.getColumnId());

        // 5. 生成订单号
        String orderNo = generateOrderNo();

        // 6. 分支：免费 / 收费
        if (ticket.getPriceType() == null || ticket.getPriceType() == 0) {
            // 免费场景：直接落库，状态=待核销
            return doSubmitFreeReservation(request, ticket, slot, column, orderNo);
        } else {
            // 收费场景：创建支付单（支付参数由 C 端封装组件自行获取）
            return doSubmitPaidReservation(request, ticket, slot, column, orderNo);
        }
    }

    /**
     * 免费场景：直接落库，状态=待核销
     */
    private SubmitReservationResponse doSubmitFreeReservation(SubmitReservationRequest request,
                                                               NJGHReservationTicket ticket,
                                                               NJGHReservationTimeSlot slot,
                                                               NJGHReservationColumn column,
                                                               String orderNo) {
        NJGHReservationOrder order = new NJGHReservationOrder();
        order.setMallid(request.getMallID());
        order.setOrderNo(orderNo);
        order.setColumnId(ticket.getColumnId());
        order.setColumnName(column != null ? column.getColumnName() : null);
        order.setTicketId(request.getTicketId());
        order.setTicketName(ticket.getTicketName());
        order.setSlotId(request.getTimeSlotId());
        order.setTimeSlotText(slot.getStartTime() + "-" + slot.getEndTime());
            order.setSlotStartTime(buildSlotDateTime(request.getReservationDate(), slot.getStartTime()));
            order.setSlotEndTime(buildSlotDateTime(request.getReservationDate(), slot.getEndTime()));
        order.setUserId(request.getUserId());
        order.setMobile(getCurrUserMobile(request));
        order.setReserveDate(request.getReservationDate());
        order.setQuantity(request.getTicketCount());
        order.setPersonCount(ticket.getPersonCount());
        order.setAmount(BigDecimal.ZERO);
        order.setUnitPrice(BigDecimal.ZERO);
        order.setOrderStatus(NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode());
        order.setQrCodeContent(orderNo); // 核销码暂用订单号
        reservationOrderRepository.saveEntity(order);

        // 拆子单 + 获取UCode唯一码
        createSubOrdersAndFetchUcode(order, ticket, slot, request);

        logger.info("NJGH submitReservation 免费预约成功, OrderNo={}, UserId={}", orderNo, request.getUserId());

        SubmitReservationResponse response = new SubmitReservationResponse();
        response.setOrderNo(orderNo);
        response.setOrderStatus(NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode());
        response.setPayOrderId(null);
        response.setExpireTime(null);
        return response;
    }

    /**
     * 收费场景：先落库订单（锁定票）→ 再创建支付单 → 失败则取消订单+回滚名额
     */
    private SubmitReservationResponse doSubmitPaidReservation(SubmitReservationRequest request,
                                                               NJGHReservationTicket ticket,
                                                               NJGHReservationTimeSlot slot,
                                                               NJGHReservationColumn column,
                                                               String orderNo) {
        // 计算金额
        BigDecimal amount = ticket.getPrice().multiply(BigDecimal.valueOf(request.getTicketCount()));
        LocalDateTime expireTime = LocalDateTime.now().plusMinutes(20);

        // 1. 先落库订单（状态=待支付），锁定票
        NJGHReservationOrder order = new NJGHReservationOrder();
        order.setMallid(request.getMallID());
        order.setOrderNo(orderNo);
        order.setColumnId(ticket.getColumnId());
        order.setColumnName(column != null ? column.getColumnName() : null);
        order.setTicketId(request.getTicketId());
        order.setTicketName(ticket.getTicketName());
        order.setSlotId(request.getTimeSlotId());
        order.setTimeSlotText(slot.getStartTime() + "-" + slot.getEndTime());
            order.setSlotStartTime(buildSlotDateTime(request.getReservationDate(), slot.getStartTime()));
            order.setSlotEndTime(buildSlotDateTime(request.getReservationDate(), slot.getEndTime()));
        order.setUserId(request.getUserId());
        order.setMobile(getCurrUserMobile(request));
        order.setReserveDate(request.getReservationDate());
        order.setQuantity(request.getTicketCount());
        order.setPersonCount(ticket.getPersonCount());
        order.setAmount(amount);
        order.setUnitPrice(ticket.getPrice());
        order.setOrderStatus(NJGHOrderStatusEnum.PENDING_PAYMENT.getCode());
        order.setExpireTime(expireTime);
        order.setQrCodeContent(orderNo);
        try {
            reservationOrderRepository.saveEntity(order);
        } catch (Exception e) {
            // 落库失败：回滚名额 + 抛异常
            logger.error("NJGH submitReservation 落库订单失败, OrderNo={}, Err={}", orderNo, e.getMessage(), e);
            rollbackBookedCount(request.getTimeSlotId(), request.getReservationDate(), request.getTicketCount());
            throw new BizException(0, "订单落库失败，已回滚名额：" + e.getMessage());
        }
        logger.info("NJGH submitReservation 订单已落库（锁定票）, OrderNo={}, UserId={}", orderNo, request.getUserId());

        // 2. 创建支付单
        PayOrderRequest payRequest = new PayOrderRequest(orderNo,
                amount, request.getMallID(),
                "南京光环来宾楼-预约参观",
                request.getUserId(),
                20, // 过期时间（分钟）
                42, // payTarget，参考既有定制业务取值
                request.getReturnUrl());
        PaymentBaseResponse<PayOrderResponse> payResult;
        try {
            payResult = clientPay.createOrder(payRequest);
        } catch (Exception e) {
            // 创建支付单异常：取消订单 + 回滚名额 + 抛异常
            logger.error("NJGH submitReservation 创建支付单异常, OrderNo={}, Err={}", orderNo, e.getMessage(), e);
            cancelOrderAndRollback(order, request, orderNo, null);
            throw new BizException(0, "创建支付单异常：" + e.getMessage());
        }

        if (payResult == null || payResult.getCode() != 1 || payResult.getData() == null) {
            // 支付单创建失败：取消订单 + 回滚名额 + 抛异常
            String errMsg = payResult != null ? payResult.getMessage() : "支付中心无响应";
            logger.error("NJGH submitReservation 创建支付单失败, OrderNo={}, Err={}", orderNo, errMsg);
            cancelOrderAndRollback(order, request, orderNo, null);
            throw new BizException(0, "创建支付单失败：" + errMsg);
        }

        // 3. 支付单创建成功：更新订单的 OutTradeNo
        String payOrderId = payResult.getData().PayOrderId;
        try {
            NJGHReservationOrder update = order.CreateEntity();
            update.setOutTradeNo(payOrderId);
            reservationOrderRepository.saveEntity(update);
        } catch (Exception e) {
            // 更新 OutTradeNo 失败：不回滚名额（订单已落库且有支付单），仅记录告警
            logger.error("NJGH submitReservation 更新OutTradeNo失败, OrderNo={}, PayOrderId={}, Err={}", orderNo, payOrderId, e.getMessage(), e);
        }

        // 拆子单 + 获取UCode唯一码
        createSubOrdersAndFetchUcode(order, ticket, slot, request);

        logger.info("NJGH submitReservation 收费预约成功, OrderNo={}, PayOrderId={}, UserId={}", orderNo, payOrderId, request.getUserId());

        SubmitReservationResponse response = new SubmitReservationResponse();
        response.setOrderNo(orderNo);
        response.setOrderStatus(NJGHOrderStatusEnum.PENDING_PAYMENT.getCode());
        response.setPayOrderId(payOrderId);
        response.setExpireTime(expireTime);
        return response;
    }

    /**
     * 取消已落库订单 + 回滚名额（创建支付单失败时调用）
     *
     * @param order      已落库的订单（含 id，CGLIB代理对象）
     * @param request    预约请求（含 SlotId/ReserveDate/Quantity）
     * @param orderNo    订单号
     * @param payOrderId 支付单ID（可能为null）
     */
    private void cancelOrderAndRollback(NJGHReservationOrder order,
                                        SubmitReservationRequest request,
                                        String orderNo,
                                        String payOrderId) {
        // 回滚名额
        rollbackBookedCount(request.getTimeSlotId(), request.getReservationDate(), request.getTicketCount());

        // 置订单已取消
        try {
            NJGHReservationOrder update = order.CreateEntity();
            update.setOrderStatus(NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode());
            update.setCancelTime(LocalDateTime.now());
            if (payOrderId != null) {
                update.setOutTradeNo(payOrderId);
            }
            reservationOrderRepository.saveEntity(update);
        } catch (Exception e) {
            logger.error("NJGH submitReservation 取消订单失败, OrderNo={}", orderNo, e);
        }
    }

    /**
     * 构建失败订单（用于支付单创建失败时落库记录）
     */
    private NJGHReservationOrder buildFailOrder(SubmitReservationRequest request,
                                                  NJGHReservationTicket ticket,
                                                  NJGHReservationTimeSlot slot,
                                                  NJGHReservationColumn column,
                                                  String orderNo,
                                                  BigDecimal amount,
                                                  LocalDateTime expireTime) {
        NJGHReservationOrder order = new NJGHReservationOrder();
        order.setMallid(request.getMallID());
        order.setOrderNo(orderNo);
        order.setColumnId(ticket.getColumnId());
        order.setColumnName(column != null ? column.getColumnName() : null);
        order.setTicketId(request.getTicketId());
        order.setTicketName(ticket.getTicketName());
        order.setSlotId(request.getTimeSlotId());
        order.setTimeSlotText(slot.getStartTime() + "-" + slot.getEndTime());
            order.setSlotStartTime(buildSlotDateTime(request.getReservationDate(), slot.getStartTime()));
            order.setSlotEndTime(buildSlotDateTime(request.getReservationDate(), slot.getEndTime()));
        order.setUserId(request.getUserId());
        order.setMobile(getCurrUserMobile(request));
        order.setReserveDate(request.getReservationDate());
        order.setQuantity(request.getTicketCount());
        order.setPersonCount(ticket.getPersonCount());
        order.setAmount(amount);
        order.setUnitPrice(ticket.getPrice());
        order.setOrderStatus(NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode());
        order.setCancelTime(LocalDateTime.now());
        order.setExpireTime(expireTime);
        return order;
    }

    /**
     * 根据子单状态更新主单状态
     *
     * 规则：
     * - 全部子单已核销 → 主单已核销(3)
     * - 全部子单已退款 → 主单已退款(6)
     * - 有子单已退款（但不是全部）→ 主单部分退款(8)
     * - 全部子单已取消（无退款）→ 全免费则主单已取消(4)，有收费子单则主单已退款(6)
     * - 部分子单已取消（无退款），还有未取消子单 → 主单部分取消(7)
     * - 全部子单已过期 → 主单已过期(5)
     * - 有子单已过期（但不是全部）→ 归入部分取消逻辑（过期不退款）
     * - 其他情况 → 不改变主单状态
     *
     * @param orderId 主订单ID
     */
    private void updateMainOrderStatus(Long orderId) {
        List<NJGHReservationSubOrder> allSubOrders = subOrderRepository.findAllByOrderId(orderId);
        if (allSubOrders == null || allSubOrders.isEmpty()) {
            return;
        }

        int cancelledCount = 0;   // 已取消(4)（不含已退款、取消支付）
        int cancelledPaymentCount = 0;  // 取消支付(9)（待支付状态下取消）
        int refundedCount = 0;    // 已退款(6)
        int verifiedCount = 0;    // 已核销(3)
        int expiredCount = 0;     // 已过期(5)
        boolean hasRefundableSub = false;  // 是否有收费子单（amount>0）
        BigDecimal refundAmountTotal = BigDecimal.ZERO;  // 已退款子单金额合计（回写主单 RefundAmount）
        int total = allSubOrders.size();

        // 汇总子单退款信息
        BigDecimal totalRefundAmount = BigDecimal.ZERO;
        LocalDateTime latestRefundTime = null;

        for (NJGHReservationSubOrder subOrder : allSubOrders) {
            Integer subStatus = subOrder.getOrderStatus();
            if (subStatus != null) {
                if (subStatus == NJGHOrderStatusEnum.CANCELLED.getCode()) {
                    cancelledCount++;
                } else if (subStatus == NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode()) {
                    cancelledPaymentCount++;
                } else if (subStatus == NJGHOrderStatusEnum.REFUNDED.getCode()) {
                    refundedCount++;
                    // 汇总已退款子单的金额和时间
                    if (subOrder.getAmount() != null) {
                        refundAmountTotal = refundAmountTotal.add(subOrder.getAmount());
                    }
                    if (subOrder.getRefundTime() != null) {
                        if (latestRefundTime == null || subOrder.getRefundTime().isAfter(latestRefundTime)) {
                            latestRefundTime = subOrder.getRefundTime();
                        }
                    }
                } else if (subStatus == NJGHOrderStatusEnum.VERIFIED.getCode()) {
                    verifiedCount++;
                } else if (subStatus == NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode()) {
                    // 部分核销也视为已核销计数（主单维度：只要有核销行为就算）
                    verifiedCount++;
                } else if (subStatus == NJGHOrderStatusEnum.EXPIRED.getCode()) {
                    expiredCount++;
                }
            }
            if (subOrder.getAmount() != null && subOrder.getAmount().compareTo(BigDecimal.ZERO) > 0) {
                hasRefundableSub = true;
            }
        }

        // 已取消 + 取消支付 + 已退款 + 已过期的合计（所有终结状态）
        int terminatedCount = cancelledCount + cancelledPaymentCount + refundedCount + expiredCount;

        // 判断主单最终状态
        Integer mainStatus = null;
        if (verifiedCount == total) {
            // 全部已核销
            mainStatus = NJGHOrderStatusEnum.VERIFIED.getCode();
        } else if (refundedCount == total) {
            // 全部子单已退款 → 主单已退款
            mainStatus = NJGHOrderStatusEnum.REFUNDED.getCode();
        } else if (expiredCount == total) {
            // 全部子单已过期 → 主单已过期
            mainStatus = NJGHOrderStatusEnum.EXPIRED.getCode();
        } else if (cancelledPaymentCount == total) {
            // 全部子单取消支付（待支付状态下取消）→ 主单取消支付
            mainStatus = NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode();
        } else if (refundedCount > 0) {
            // 有部分子单已退款（但不是全部）→ 主单部分退款
            mainStatus = NJGHOrderStatusEnum.PARTIAL_REFUND.getCode();
        } else if (terminatedCount == total) {
            // 全部子单已终结（无退款）：已取消+取消支付+已过期
            // 有收费子单→主单已退款；全免费→主单已取消
            if (hasRefundableSub) {
                mainStatus = NJGHOrderStatusEnum.REFUNDED.getCode();
            } else {
                mainStatus = NJGHOrderStatusEnum.CANCELLED.getCode();
            }
        } else if (terminatedCount > 0 && terminatedCount < total) {
            // 部分终结（无退款子单）：含已取消/取消支付/已过期
            mainStatus = NJGHOrderStatusEnum.PARTIALLY_CANCELLED.getCode();
        }

        if (mainStatus != null) {
            NJGHReservationOrder order = reservationOrderRepository.findById(orderId);
            if (order != null) {
                NJGHReservationOrder update = order.CreateEntity();
                update.setOrderStatus(mainStatus);

                // 状态变化时才需要更新；取消/退款字段缺失时也触发补写
                boolean needSave = order.getOrderStatus() == null || !order.getOrderStatus().equals(mainStatus);

                LocalDateTime now = LocalDateTime.now();
                // 已取消/部分取消/已退款/部分退款 均发生过取消动作：补记主单取消时间（仅首次写入，保留首次取消时间）
                if (mainStatus == NJGHOrderStatusEnum.CANCELLED.getCode()
                        || mainStatus == NJGHOrderStatusEnum.PARTIALLY_CANCELLED.getCode()
                        || mainStatus == NJGHOrderStatusEnum.REFUNDED.getCode()
                        || mainStatus == NJGHOrderStatusEnum.PARTIAL_REFUND.getCode()) {
                    if (order.getCancelTime() == null) {
                        update.setCancelTime(now);
                        needSave = true;
                    }
                }

                // 已有实际退款的子单：回写主单退款时间与累计退款金额（覆盖状态未变但金额变化的场景，如退款回调后状态仍为6）
                if (refundedCount > 0
                        && (order.getRefundAmount() == null || order.getRefundAmount().compareTo(refundAmountTotal) != 0)) {
                    update.setRefundTime(latestRefundTime != null ? latestRefundTime : now);
                    update.setRefundAmount(refundAmountTotal);
                    needSave = true;
                }

                if (needSave) {
                    reservationOrderRepository.saveEntity(update);
                    logger.info("NJGH updateMainOrderStatus 主单状态更新, OrderId={}, MainStatus={}, CancelTime={}, RefundTime={}, RefundAmount={}",
                            orderId, mainStatus, update.getCancelTime(), update.getRefundTime(), update.getRefundAmount());
                }
            }
        }
    }

    /**
     * 批量更新主订单下所有子单的订单状态
     *
     * @param orderId     主订单ID
     * @param orderStatus 目标状态
     */
    private void updateSubOrderStatus(Long orderId, Integer orderStatus) {
        try {
            List<NJGHReservationSubOrder> subOrders = subOrderRepository.query(
                    Criteria.where("OrderId").is(orderId));
            if (subOrders == null || subOrders.isEmpty()) {
                return;
            }
            for (NJGHReservationSubOrder sub : subOrders) {
                NJGHReservationSubOrder update = sub.CreateEntity();
                update.setOrderStatus(orderStatus);
                subOrderRepository.saveEntity(update);
            }
        } catch (Exception e) {
            logger.error("NJGH updateSubOrderStatus 同步子单状态失败, OrderId={}, OrderStatus={}", orderId, orderStatus, e);
        }
    }

    /**
     * 支付成功后，从主单同步手机号和支付时间到所有子单
     *
     * @param orderId  主订单ID
     * @param mobile   主单手机号
     * @param payTime  支付完成时间
     */
    private void syncSubOrderPayInfo(Long orderId, String mobile, LocalDateTime payTime) {
        try {
            List<NJGHReservationSubOrder> subOrders = subOrderRepository.query(
                    Criteria.where("OrderId").is(orderId));
            if (subOrders == null || subOrders.isEmpty()) {
                return;
            }
            for (NJGHReservationSubOrder sub : subOrders) {
                NJGHReservationSubOrder update = sub.CreateEntity();
                update.setMobile(mobile);
                update.setPayTime(payTime);
                subOrderRepository.saveEntity(update);
            }
            logger.info("NJGH syncSubOrderPayInfo 同步子单支付信息完成, OrderId={}, Mobile={}, PayTime={}", orderId, mobile, payTime);
        } catch (Exception e) {
            logger.error("NJGH syncSubOrderPayInfo 同步子单支付信息失败, OrderId={}", orderId, e);
        }
    }

    /**
     * 同步取消子单（更新状态为已取消 + 设置取消时间）
     *
     * @param orderId     主订单ID
     * @param cancelTime  取消时间
     */
    private void cancelSubOrders(Long orderId, LocalDateTime cancelTime) {
        try {
            List<NJGHReservationSubOrder> subOrders = subOrderRepository.query(
                    Criteria.where("OrderId").is(orderId));
            if (subOrders == null || subOrders.isEmpty()) {
                return;
            }
            for (NJGHReservationSubOrder sub : subOrders) {
                NJGHReservationSubOrder update = sub.CreateEntity();
                update.setOrderStatus(NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode());
                update.setCancelTime(cancelTime);
                subOrderRepository.saveEntity(update);

                // 同步更新该子单下所有码记录状态为取消支付
                subOrderCodeRepository.updateStatusBySubOrderId(
                        sub.getId(),
                        NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode(),
                        cancelTime,
                        null);
            }
        } catch (Exception e) {
            logger.error("NJGH cancelSubOrders 同步取消子单失败, OrderId={}", orderId, e);
        }
    }

    /**
     *
     * 按 TicketCount（购票张数）拆子单，每张票一个子单：
     * 每个子单再按 PersonCount（票种人数）创建对应数量的唯一码记录（NJGHReservationSubOrderCode，每行一个码）。
     * 1. 循环创建子单实体并落库（拿自增ID）
     * 2. 每个子单按 personCount 创建 code 记录并落库（拿自增ID）
     * 3. 收集所有 code 记录ID，拼接为逗号分隔的 ids
     * 4. 调 UcodeClient.getUniqueCodeByIDs(ucType=961, ids, category=10) 批量获取唯一码
     * 5. 将返回的唯一码回写各 code 记录的 uniqueCode 字段
     *
     * @param order   主订单（已落库，含自增ID）
     * @param ticket  票种
     * @param slot    时段
     * @param request 下单请求（含 TicketCount、MallID、UserId 等）
     */
    private void createSubOrdersAndFetchUcode(NJGHReservationOrder order,
                                               NJGHReservationTicket ticket,
                                               NJGHReservationTimeSlot slot,
                                               SubmitReservationRequest request) {
        int ticketCount = request.getTicketCount();
        int personCount = ticket.getPersonCount() != null ? ticket.getPersonCount() : 1;
        String timeSlotText = slot.getStartTime() + "-" + slot.getEndTime();

        // 计算单个子单金额 = 主单总额 / 购票数量
        BigDecimal subOrderAmount = BigDecimal.ZERO;
        if (order.getAmount() != null && order.getAmount().compareTo(BigDecimal.ZERO) > 0 && ticketCount > 0) {
            subOrderAmount = order.getAmount().divide(BigDecimal.valueOf(ticketCount), 2, BigDecimal.ROUND_HALF_UP);
        }

        // 1. 循环创建子单并落库（拿自增ID）
        List<NJGHReservationSubOrder> subOrders = new ArrayList<>();
        for (int i = 0; i < ticketCount; i++) {
            NJGHReservationSubOrder subOrder = new NJGHReservationSubOrder();
            subOrder.setMallid(request.getMallID());
            subOrder.setOrderId(order.getId());
            subOrder.setOrderNo(order.getOrderNo());
            subOrder.setColumnId(ticket.getColumnId());
            subOrder.setColumnName(order.getColumnName());
            subOrder.setTicketId(request.getTicketId());
            subOrder.setTicketName(ticket.getTicketName());
            subOrder.setUserId(request.getUserId());
            subOrder.setReserveDate(request.getReservationDate());
            subOrder.setSlotId(request.getTimeSlotId());
            subOrder.setTimeSlotText(timeSlotText);
            subOrder.setSlotStartTime(order.getSlotStartTime());
            subOrder.setSlotEndTime(order.getSlotEndTime());
            subOrder.setPersonCount(personCount);
            subOrder.setOrderStatus(order.getOrderStatus());
            subOrder.setAmount(subOrderAmount);
            subOrder.setMobile(order.getMobile());
            subOrderRepository.saveEntity(subOrder);
            subOrders.add(subOrder);
        }
        logger.info("NJGH createSubOrdersAndFetchUcode 子单落库完成, OrderNo={}, SubOrderCount={}", order.getOrderNo(), subOrders.size());

        // 2. 每个子单按 personCount 创建 code 记录并落库（拿自增ID）
        List<NJGHReservationSubOrderCode> codeRecords = new ArrayList<>();
        for (NJGHReservationSubOrder subOrder : subOrders) {
            for (int j = 0; j < personCount; j++) {
                NJGHReservationSubOrderCode codeRecord = new NJGHReservationSubOrderCode();
                codeRecord.setMallid(request.getMallID());
                codeRecord.setOrderId(order.getId());
                codeRecord.setOrderNo(order.getOrderNo());
                codeRecord.setSubOrderId(subOrder.getId());
                codeRecord.setUserId(request.getUserId());
                codeRecord.setReserveDate(request.getReservationDate());
                codeRecord.setStatus(NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode());
                subOrderCodeRepository.saveEntity(codeRecord);
                codeRecords.add(codeRecord);
            }
        }
        logger.info("NJGH createSubOrdersAndFetchUcode 码记录落库完成, OrderNo={}, CodeCount={}", order.getOrderNo(), codeRecords.size());

        // 3. 收集所有 code 记录ID，拼接为逗号分隔的 ids
        String ids = codeRecords.stream()
                .map(code -> String.valueOf(code.getId()))
                .collect(Collectors.joining(","));

        // 4. 调 UcodeClient 批量获取唯一码
        UcodeByIDsResponse ucodeResponse;
        try {
            ucodeResponse = ucodeClient.getUniqueCodeByIDs(961, ids, "Num10");
        } catch (Exception e) {
            logger.error("NJGH createSubOrdersAndFetchUcode 调用UCode异常, OrderNo={}, ids={}", order.getOrderNo(), ids, e);
            throw new BizException(0, "获取唯一码异常：" + e.getMessage());
        }

        if (ucodeResponse == null || !ucodeResponse.isSuccess() || ucodeResponse.getD() == null) {
            String errMsg = ucodeResponse != null ? ucodeResponse.getE() : "UCode服务无响应";
            logger.error("NJGH createSubOrdersAndFetchUcode UCode返回失败, OrderNo={}, ids={}, Err={}", order.getOrderNo(), ids, errMsg);
            throw new BizException(0, "获取唯一码失败：" + errMsg);
        }

        // 5. 将唯一码回写各 code 记录
        for (NJGHReservationSubOrderCode codeRecord : codeRecords) {
            String code = ucodeResponse.getD().get(String.valueOf(codeRecord.getId()));
            if (code == null || code.isEmpty()) {
                logger.warn("NJGH createSubOrdersAndFetchUcode 码记录未获取到唯一码, CodeId={}", codeRecord.getId());
                continue;
            }
            NJGHReservationSubOrderCode update = codeRecord.CreateEntity();
            update.setUniqueCode(code);
            subOrderCodeRepository.saveEntity(update);
        }
        logger.info("NJGH createSubOrdersAndFetchUcode 唯一码回写完成, OrderNo={}, ids={}", order.getOrderNo(), ids);
    }

    /**
     * 生成订单号：NJGH + yyMMddHHmmss + 6位随机数
     */
    private String generateOrderNo() {
        java.time.format.DateTimeFormatter formatter = java.time.format.DateTimeFormatter.ofPattern("yyMMddHHmmss");
        String timestamp = LocalDateTime.now().format(formatter);
        int random = new java.util.Random().nextInt(900000) + 100000; // 100000-999999
        return "NJGHLBL" + timestamp + random;
    }

    // endregion

    // region 私有辅助方法

    /**
     * 获取当前登录用户手机号
     */
    private String getCurrUserMobile(BaseUserIdRequest request) {
        try {
            UserCModel user = getCurrUser(request, false);
            return user != null ? user.getMobile() : null;
        } catch (Exception e) {
            logger.warn("NJGH getCurrUserMobile 获取手机号失败, UserId={}", request.getUserId(), e);
            return null;
        }
    }

    /**
     * 回滚「时段 + 日期」已预约名额（原子操作，带下限保护）
     *
     * 使用 findAndModify + BookedCount >= qty 条件防止并发扣减为负数
     */
    private void rollbackBookedCount(Long slotId, String reserveDate, Integer quantity) {
        if (slotId == null || reserveDate == null || reserveDate.isEmpty() || quantity == null || quantity <= 0) {
            return;
        }
        NJGHReservationDailyStock stock = dailyStockRepository.rollback(slotId, reserveDate, quantity);
        if (stock == null) {
            logger.warn("NJGH rollbackBookedCount 名额回滚失败（可能已为0或并发冲突）, SlotId={}, ReserveDate={}, Quantity={}",
                    slotId, reserveDate, quantity);
        } else {
            logger.info("NJGH rollbackBookedCount 名额回滚成功, SlotId={}, ReserveDate={}, Quantity={}, NewBookedCount={}",
                    slotId, reserveDate, quantity, stock.getBookedCount());
        }
    }

    private String getOrderStatusText(Integer status) {
        if (status == null) {
            return "";
        }
        switch (status) {
            case 1: return "待支付";
            case 2: return "待核销";
            case 3: return "已核销";
            case 4: return "已取消";
            case 5: return "已过期";
            case 6: return "已退款";
            case 7: return "部分取消";
            case 8: return "部分退款";
            case 9: return "取消支付";
            case 10: return "部分核销";
            default: return "未知";
        }
    }

    // endregion

    // region 门票核销

    /**
     * 门票核销（对外接口，幂等）
     *
     * 核销维度：按子单唯一码（UCode）核销，每次核销一个码。
     * 1. 通过 QrCodeContent（唯一码）查询 SubOrderCode 记录
     * 2. 查对应子单
     * 3. 重复核销校验：Code已核销则返回失败
     * 4. 更新码记录状态：待核销 → 已核销
     * 5. 根据子单下code核销情况更新子单状态：
     *    - 所有code都已核销 → 子单状态变为"已核销"
     *    - 还有code未核销   → 子单状态变为"部分核销"
     * 6. 调用 updateMainOrderStatus 更新主单状态
     * 7. 写成功日志
     */
    public VerifyTicketResponse verifyTicket(VerifyTicketRequest request) {
        String ucode = request.getQrCodeContent();

        // 1. 通过唯一码查询 SubOrderCode 记录
        NJGHReservationSubOrderCode codeRecord = subOrderCodeRepository.findByUniqueCode(ucode);
        if (codeRecord == null) {
            return failAndLog(request, null, null, null, "唯一码不存在: " + ucode);
        }

        Long codeId = codeRecord.getId();
        Long subOrderId = codeRecord.getSubOrderId();
        Long orderId = codeRecord.getOrderId();
        String orderNo = codeRecord.getOrderNo();

        // 分布式锁：按子单维度防并发，避免同一子单下多个code并发核销导致状态竞争
        String lockKey = "NJGH:VerifyTicket:SubOrder:" + subOrderId;
        RLock lock = redissonClient.getLock(lockKey);
        try {
            if (!lock.tryLock(15, TimeUnit.SECONDS)) {
                throw new BizException(0, "核销操作繁忙，请稍后重试");
            }
            return doVerifyTicket(request, codeRecord, subOrderId, orderId, orderNo);
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            throw new BizException(0, "核销失败: " + e.getMessage());
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 门票核销核心逻辑（已加分布式锁保护）
     */
    private VerifyTicketResponse doVerifyTicket(VerifyTicketRequest request,
            NJGHReservationSubOrderCode codeRecord, Long subOrderId, Long orderId, String orderNo) {
        String ucode = codeRecord.getUniqueCode();
        Long codeId = codeRecord.getId();

        // 2. 查子单
        NJGHReservationSubOrder subOrder = subOrderRepository.findById(subOrderId);
        if (subOrder == null) {
            return failAndLog(request, orderNo, orderId, subOrderId, "子单不存在: " + subOrderId);
        }

        Integer subStatus = subOrder.getOrderStatus();

        // 3. Code已核销，返回失败（重复核销）
        Integer codeStatus = codeRecord.getStatus();
        if (codeStatus != null && codeStatus == NJGHOrderStatusEnum.VERIFIED.getCode()) {
            logger.info("NJGH verifyTicket Code已核销（重复核销）, OrderNo={}, SubOrderId={}, UCode={}",
                    orderNo, subOrderId, ucode);
            return failAndLog(request, orderNo, orderId, subOrderId,
                    "该码已核销，不可重复核销");
        }

        // Code状态不允许核销（非待核销）
        if (codeStatus == null || codeStatus != NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode()) {
            return failAndLog(request, orderNo, orderId, subOrderId,
                    "码状态不允许核销，当前状态：" + getOrderStatusText(codeStatus));
        }

        // 子单状态校验：子单必须是待核销、部分核销或已核销（已核销/部分核销说明同子单其他Code已核销过，仍允许当前Code核销）
        if (subStatus != null && subStatus == NJGHOrderStatusEnum.VERIFIED.getCode()) {
            // 子单已核销，说明同子单其他Code已核销，当前Code仍可继续核销
            logger.info("NJGH verifyTicket 子单已核销但Code未核销，继续核销, OrderNo={}, SubOrderId={}, UCode={}",
                    orderNo, subOrderId, ucode);
        } else if (subStatus != null && subStatus == NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode()) {
            // 子单部分核销，说明同子单部分Code已核销，当前Code仍可继续核销
            logger.info("NJGH verifyTicket 子单部分核销，继续核销, OrderNo={}, SubOrderId={}, UCode={}",
                    orderNo, subOrderId, ucode);
        } else if (subStatus == null || subStatus != NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode()) {
            // 子单非待核销也非已核销也非部分核销，不允许核销
            return failAndLog(request, orderNo, orderId, subOrderId,
                    "子单状态不允许核销，当前状态：" + getOrderStatusText(subStatus));
        }

        // 4. 校验是否在预约时间内（参观日期 + 参观时间段）
        String reserveDate = subOrder.getReserveDate();
        String timeSlotText = subOrder.getTimeSlotText();
        LocalDateTime checkNow = LocalDateTime.now();
        String today = checkNow.toLocalDate().toString(); // yyyy-MM-dd
        if (reserveDate == null || !reserveDate.equals(today)) {
            return failAndLog(request, orderNo, orderId, subOrderId,
                    "核销失败：当前日期不在预约参观日期内，预约日期=" + reserveDate + "，当前日期=" + today);
        }
        // 解析时间段文本（格式如 "10:00-11:00"）
        if (timeSlotText != null && timeSlotText.contains("-")) {
            String[] parts = timeSlotText.split("-");
            String slotStart = parts[0].trim();   // e.g. "10:00"
            String slotEnd = parts[1].trim();      // e.g. "11:00"
            int nowMinutes = checkNow.getHour() * 60 + checkNow.getMinute();
            int[] startParts = parseTimeSlotToMinutes(slotStart);
            int[] endParts = parseTimeSlotToMinutes(slotEnd);
            if (startParts == null || endParts == null
                    || nowMinutes < startParts[0] || nowMinutes >= endParts[0]) {
                return failAndLog(request, orderNo, orderId, subOrderId,
                        "核销失败：当前时间不在预约时间段内，预约时段=" + timeSlotText
                                + "，当前时间=" + String.format("%02d:%02d", checkNow.getHour(), checkNow.getMinute()));
            }
        }

        LocalDateTime now = LocalDateTime.now();

        // 5. 更新码记录状态：待核销 → 已核销 + 核销时间（CAS条件更新，防止并发）
        UpdateResult casResult = subOrderCodeRepository.updateStatusWithCas(codeId,
                NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode(),
                NJGHOrderStatusEnum.VERIFIED.getCode(), now);
        if (casResult.getModifiedCount() == 0) {
            logger.warn("NJGH verifyTicket CAS更新失败（可能并发重复核销），OrderNo={}, SubOrderId={}, CodeId={}",
                    orderNo, subOrderId, codeId);
            return failAndLog(request, orderNo, orderId, subOrderId,
                    "码核销更新失败，可能已被其他操作处理");
        }

        // 6. 根据子单下code核销情况，更新子单状态
        //    - 所有code都已核销 → 子单状态变为"已核销"
        //    - 还有code未核销   → 子单状态变为"部分核销"
        //    注意：MongoDB连接串默认 readPreference=secondaryPreferred，CAS刚更新完立刻count
        //    若走从库可能因主从复制延迟读不到刚核销的码记录，导致算错子单状态；
        //    此处强制主库读（primaryPreferred），保证写后读一致性
        long[] codeCounts = subOrderCodeRepository.countByStatusAndTotalOnPrimary(subOrderId,
                NJGHOrderStatusEnum.VERIFIED.getCode());
        long verifiedCodes = codeCounts[0];
        long totalCodes = codeCounts[1];
        if (verifiedCodes >= totalCodes) {
            // 所有code都已核销 → 子单变为"已核销"
            // CAS条件更新：仅在子单状态为"待核销"或"部分核销"时才更新，防止并发回退
            subOrderRepository.updateStatus(subOrderId,
                    NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode(),
                    NJGHOrderStatusEnum.VERIFIED.getCode(), now, null);
            // 如果部分核销→已核销的CAS未命中，尝试待核销→已核销
            subOrderRepository.updateStatus(subOrderId,
                    NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode(),
                    NJGHOrderStatusEnum.VERIFIED.getCode(), now, null);
            logger.info("NJGH verifyTicket 子单所有code已核销，子单状态→已核销, OrderNo={}, SubOrderId={}",
                    orderNo, subOrderId);
        } else {
            // 还有code未核销 → 子单变为"部分核销"
            // CAS条件更新：仅在子单状态为"待核销"时才更新，防止并发回退（部分核销→部分核销无意义）
            subOrderRepository.updateStatus(subOrderId,
                    NJGHOrderStatusEnum.PENDING_VERIFICATION.getCode(),
                    NJGHOrderStatusEnum.PARTIALLY_VERIFIED.getCode(), now, null);
            logger.info("NJGH verifyTicket 子单部分code已核销({}/{})，子单状态→部分核销, OrderNo={}, SubOrderId={}",
                    verifiedCodes, totalCodes, orderNo, subOrderId);
        }

        // 7. 更新主单状态
        updateMainOrderStatus(orderId);

        // 8. 写成功日志
        NJGHTicketVerificationLog log = new NJGHTicketVerificationLog();
        log.setMallid(subOrder.getMallid());
        log.setOrderNo(orderNo);
        log.setOrderId(orderId);
        log.setSubOrderId(subOrderId);
        log.setUniqueCode(ucode);
        log.setOperatorName(request.getOperatorName());
        log.setOperatorId(request.getOperatorId());
        log.setVerifyTime(now);
        log.setResult(1);
        ticketVerificationLogRepository.saveEntity(log);

        logger.info("NJGH verifyTicket 核销成功, OrderNo={}, SubOrderId={}, UCode={}",
                orderNo, subOrderId, ucode);

        VerifyTicketResponse response = new VerifyTicketResponse();
        response.setOrderNo(orderNo);
        response.setVerifyTime(now.toString());
        return response;
    }

    /**
     * 写失败日志并抛出 BizException（由 Controller 层 BizResult 统一包装）
     */
    private VerifyTicketResponse failAndLog(VerifyTicketRequest request, String orderNo,
                                               Long orderId, Long subOrderId, String reason) {
        NJGHTicketVerificationLog log = new NJGHTicketVerificationLog();
        log.setMallid(request.getMallID());
        log.setOrderNo(orderNo != null ? orderNo : request.getQrCodeContent());
        log.setOrderId(orderId);
        log.setSubOrderId(subOrderId);
        log.setUniqueCode(request.getQrCodeContent());
        log.setOperatorName(request.getOperatorName());
        log.setOperatorId(request.getOperatorId());
        log.setVerifyTime(LocalDateTime.now());
        log.setResult(0);
        log.setFailReason(reason);
        ticketVerificationLogRepository.saveEntity(log);

        logger.warn("NJGH verifyTicket 核销失败, UCode={}, SubOrderId={}, Reason={}",
                request.getQrCodeContent(), subOrderId, reason);

        throw new BizException(0, reason);
    }

    /**
     * 将时间段文本（如 "10:00"）解析为分钟数 [hour*60+minute]
     * @return 解析成功返回 int[]{minutes}，失败返回 null
     */
    private int[] parseTimeSlotToMinutes(String timeStr) {
        if (timeStr == null || !timeStr.contains(":")) {
            return null;
        }
        String[] parts = timeStr.split(":");
        if (parts.length < 2) {
            return null;
        }
        try {
            int hour = Integer.parseInt(parts[0].trim());
            int minute = Integer.parseInt(parts[1].trim());
            return new int[]{hour * 60 + minute};
        } catch (NumberFormatException e) {
            return null;
        }
    }

    // endregion
}