package com.jd.mallcoo.invitelease.service.core.service;

import com.jd.mallcoo.invitelease.common.enums.lease.LeaseDateLimitType;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseOrderStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseRemindType;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.common.utils.TimeSpanUtil;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.BookStatistics;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseConfig;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseItemInfo;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseOrder;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseOrderRecordLog;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.StockAddress;
import com.jd.mallcoo.invitelease.service.contract.model.leaseoa.GetCheckLeaseItemModel;
import com.jd.mallcoo.invitelease.service.contract.model.leaseoa.LeaseConfigModel;
import com.jd.mallcoo.invitelease.service.contract.model.leaseoa.LeaseOrderModel;
import com.jd.mallcoo.invitelease.service.contract.model.leaseoa.PayLeaseItemInfoModel;
import com.jd.mallcoo.invitelease.service.contract.model.leaseoa.StockAddressModel;
import com.jd.mallcoo.invitelease.service.contract.request.BaseIDRequest;
import com.jd.mallcoo.invitelease.service.contract.request.BaseMallIdRequest;
import com.jd.mallcoo.invitelease.service.contract.request.leaseoa.OAGetOrderListRequest;
import com.jd.mallcoo.invitelease.service.contract.request.leaseoa.OALeaseRemandItemRequest;
import com.jd.mallcoo.invitelease.service.contract.request.leaseoa.OARetryRefundRequest;
import com.jd.mallcoo.invitelease.service.contract.response.ResponseModel;
import com.jd.mallcoo.invitelease.service.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.OrderCollection;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.invitelease.service.core.client.paycenter.ClientPay;
import com.jd.mallcoo.invitelease.service.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.invitelease.service.core.client.user.ClientUser;
import com.jd.mallcoo.invitelease.service.core.client.user.dto.BonusGetRequest;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.BookStatisticsRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.LeaseConfigRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.LeaseItemInfoRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.lease.LeaseOrderRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.Duration;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * OA租借服务实现类
 * 用于后台管理端租借物品管理
 * 
 * 转换说明：
 * - C# 静态类 → Java 实例类（添加 @Service）
 * - C# ServiceContainer.Resolve → Spring 依赖注入
 * - C# async/await → Java 同步调用
 * - C# Task<T> → Java T
 * - C# DateTime → Java LocalDateTime
 * - C# decimal → Java BigDecimal
 */
@Service
public class LeaseOAService {

    private static final Logger logger = LoggerFactory.getLogger(LeaseOAService.class);
    private static final String OPERATOR_NAME = "猫管家";

    @Autowired
    private LeaseConfigRepository configRepository;

    @Autowired
    private LeaseItemInfoRepository itemInfoRepository;

    @Autowired
    private LeaseOrderRepository orderRepository;

    @Autowired
    private BookStatisticsRepository bookRepository;

    @Autowired
    private ClientPay payServiceClient;

    @Autowired
    private ClientUser userServiceClient;
    @Autowired
    private MessageCenterClient messageServiceClient;

    /**
     * 获取租借配置
     *
     * @param request 请求参数
     * @return 租借配置实体
     */
    public LeaseConfigModel getLeaseConfig(BaseMallIdRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallid());
        LeaseConfig config = configRepository.queryOne(criteria);
        if(config != null){
            return ModelConverterUtil.toVo(config, LeaseConfigModel.class);
        }
        return null;
    }

    /**
     * 获取剩余库存
     *
     * @param request 请求参数
     * @return 库存地址列表
     */
    public List<StockAddressModel> getStockCount(BaseIDRequest request) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getID())
                .and(DBConsts.MAll_ID).is(request.getMallid());
        LeaseItemInfo itemInfo = itemInfoRepository.queryOne(criteria);
        if (itemInfo != null) {
            return ModelConverterUtil.toVos(itemInfo.getStockAddressList(), StockAddressModel.class);
        } else {
            return null;
        }
    }

    /**
     * 获取订单列表
     *
     * @param request 请求参数
     * @return 订单列表响应
     */
    public ResponseModel<List<LeaseOrderModel>> getOrderList(OAGetOrderListRequest request) {
        String mobile = "";
        String orderNo = "";
        if (request.getQuery() != null && !request.getQuery().isEmpty()) {
            if (request.getQuery().startsWith("ZJ")) {
                orderNo = request.getQuery();
            } else {
                mobile = request.getQuery();
            }
        }

        List<LeaseOrderStatus> statusList = new ArrayList<>();
        // 不传状态时，仅查询需要显示的
        if (request.getStatus() == null || request.getStatus().isEmpty()) {
            statusList = Arrays.asList(
                    LeaseOrderStatus.Reservation,
                    LeaseOrderStatus.WaitLend,
                    LeaseOrderStatus.WaitRemand,
                    LeaseOrderStatus.Refunding,
                    LeaseOrderStatus.RefundFailed,
                    LeaseOrderStatus.TimeOutWaitRemand
            );
        } else {
            try {
                String[] statusArray = request.getStatus().split(",");
                for (String statusStr : statusArray) {
                    statusList.add(LeaseOrderStatus.valueOf(String.valueOf(Integer.parseInt(statusStr))));
                }
            } catch (Exception e) {
                return ResponseModel.error("订单状态不正确");
            }
        }

        Criteria filterOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());

        if (statusList != null && !statusList.isEmpty()) {
            List<Integer> statusValues = statusList.stream()
                    .map(LeaseOrderStatus::getValue)
                    .collect(Collectors.toList());
            filterOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("Status").in(statusValues);
        }
        if (orderNo != null && !orderNo.isEmpty()) {
            filterOrder = filterOrder.and("OrderNo").is(orderNo);
        }
        if (mobile != null && !mobile.isEmpty()) {
            filterOrder = filterOrder.and("Mobile").is(mobile);
        }

        Query query = new Query(filterOrder);
        Sort sort = Sort.by(Sort.Direction.DESC, "CreateTime");
        query.with(sort);
        query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());

        List<LeaseOrder> list = configRepository.getMongoTemplate().find(query, LeaseOrder.class);

        List<LeaseOrderModel> data = ModelConverterUtil.toVos(list, LeaseOrderModel.class);
        ResponseModel<List<LeaseOrderModel>> response = new ResponseModel<>();
        response.setCode(1);
         response.setData(data);
        return response;
    }

    /**
     * 获取支付租借物品信息
     *
     * @param request 请求参数
     * @return 支付租借物品信息响应
     */
    public ResponseModel<PayLeaseItemInfoModel> getPayLeaseItemInfo(OALeaseRemandItemRequest request) {
        ResponseModel<PayLeaseItemInfoModel> result = new ResponseModel<>();

        PayLeaseItemInfoModel model = new PayLeaseItemInfoModel();
        LeaseOrder orderInfo = orderRepository.queryOne(
                Criteria.where("OrderNo").is(request.getOrderNo())
        );
        if (orderInfo == null) {
            result.setCode(0);
            result.setMessage("订单信息不存在");
            return result;
        }
        if (orderInfo.getLeaseTime() == null) {
            result.setCode(0);
            result.setMessage("订单租借信息异常");
            return result;
        }

        // 判断状态
        if (orderInfo.getStatus() == LeaseOrderStatus.WaitUFPay.getValue()
                || orderInfo.getStatus() == LeaseOrderStatus.Refunding.getValue()
                || orderInfo.getStatus() == LeaseOrderStatus.Success.getValue()) {
            result.setCode(2);
            result.setMessage("当前订单已完结，请勿重复操作");
            return result;
        }
        if (orderInfo.getStatus() != LeaseOrderStatus.TimeOutWaitRemand.getValue()
                && orderInfo.getStatus() != LeaseOrderStatus.WaitRemand.getValue()) {
            result.setCode(2);
            result.setMessage("当前订单非待归还状态，请勿重复操作");
            return result;
        }

        LeaseItemInfo leaseItemInfo = itemInfoRepository.queryOne(
                Criteria.where(DBConsts.ID).is(orderInfo.getLid())
        );
        LeaseConfig globalConfig = configRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
        );

        //  调用用户服务获取积分信息
        BonusGetRequest bonusGetRequest = new BonusGetRequest();
        bonusGetRequest.setMallID(request.getMallID());
        bonusGetRequest.setUserID(orderInfo.getUid());
        var userBonus = userServiceClient.GetBonus(bonusGetRequest);

        if (userBonus != null && userBonus.getCode() == 1)
            model.setTotleBonus(userBonus.getData().getTotleBonus());

        // 实现对象转换
         model.setServiceCharge(ModelConverterUtil.toVo(orderInfo.getServiceCharge(), PayLeaseItemInfoModel.ServiceChargeModel.class));

        model.setBonusExchange(globalConfig.getBonusExchange());
        model.setLID(leaseItemInfo.getId());
        model.setUseEndTime(LocalDateTime.now());
        model.setUseStartTime(orderInfo.getLeaseTime());

        long hours = Duration.between(model.getUseStartTime(), model.getUseEndTime()).toHours();
        model.setUseTime(BigDecimal.valueOf(hours).setScale(2, RoundingMode.HALF_UP));

        model.setOpenBonusExchange(leaseItemInfo.isOpenBonusExchange());
        model.setAmount(orderInfo.getAmount());
        model.setNum(orderInfo.getNum());
        model.setStatus(orderInfo.getStatus());

        PayLeaseItemInfoModel.ServiceChargeModel serviceCharge = model.getServiceCharge();
        if (serviceCharge != null && serviceCharge.getServiceType() == 1) {
            // 按时长计算
            long minutes = Duration.between(model.getUseStartTime(), model.getUseEndTime()).toMinutes();
            model.setUseTime(BigDecimal.valueOf(minutes / 30.0));
            model.setUseMoney(model.getUseTime().multiply(serviceCharge.getMoney()));
        } else {
            // 按次计算
            if (serviceCharge != null) {
                model.setUseMoney(serviceCharge.getMoney());
            }
        }

        // 判断超时
        if (LocalDateTime.now().isAfter(orderInfo.getRemandLimitTime())) {
            BigDecimal overtimeMinutes = BigDecimal.valueOf(
                    Duration.between(orderInfo.getRemandLimitTime(), LocalDateTime.now()).toMinutes() / 30.0
            );
            if (overtimeMinutes.compareTo(BigDecimal.ONE) <= 0) {
                model.setOverTime(BigDecimal.valueOf(Math.floor(overtimeMinutes.doubleValue())));
            } else {
                model.setOverTime(BigDecimal.valueOf(Math.ceil(overtimeMinutes.doubleValue())));
            }
            model.setOverMoney(
                    model.getOverTime().multiply(leaseItemInfo.getOverTimeMoney())
                            .setScale(2, RoundingMode.HALF_UP)
            );
            model.setOverTime(model.getOverTime().divide(BigDecimal.valueOf(2), 2, RoundingMode.HALF_UP));
        }

        // 计算可用积分和金额
        BigDecimal totalMoney = model.getUseMoney().add(model.getOverMoney() != null ? model.getOverMoney() : BigDecimal.ZERO);
        // 积分兑换逻辑待实现
        if (model.getBonusExchange() > 0 && leaseItemInfo.isOpenBonusExchange() &&
                totalMoney.multiply(BigDecimal.valueOf(model.getBonusExchange())).compareTo(BigDecimal.valueOf(model.getTotleBonus())) > 0) {
            model.setAvailableBonus(model.getTotleBonus() / model.getBonusExchange() * model.getBonusExchange());
        } else if (model.getBonusExchange() > 0 && leaseItemInfo.isOpenBonusExchange()) {
            model.setAvailableBonus(Math.floor(totalMoney.multiply(BigDecimal.valueOf(model.getBonusExchange())).doubleValue()));
        }
        model.setTotalMoney(totalMoney);

        // 归还点
        if (leaseItemInfo.getStockAddressList() != null && !leaseItemInfo.getStockAddressList().isEmpty()) {
            StockAddress addressInfo = leaseItemInfo.getStockAddressList().stream()
                    .filter(d -> d.getAddressId().equals(request.getAddressId()))
                    .findFirst()
                    .orElse(null);
            // 记录归还点
            orderInfo.setRemandAddress(addressInfo);

            // 20230831已归还，待支付
            if (totalMoney.compareTo(BigDecimal.ZERO) > 0) {
                // 修改订单状态
                orderInfo.setStatus(LeaseOrderStatus.WaitUFPay.getValue());
                orderInfo.getLogs().add(new LeaseOrderRecordLog(
                        "猫管家",
                        "客服台归还，订单状态变更为:已归还，待支付",
                        request.getUpdatorID(),
                        request.getUpdator()
                ));
            } else {
                orderInfo.getLogs().add(new LeaseOrderRecordLog(
                        "猫管家",
                        "客服台归还，查询使用费",
                        request.getUpdatorID(),
                        request.getUpdator()
                ));
            }
            orderRepository.RemandUpdateOrderStatusAsync(orderInfo);
        }

        result.setCode(1);
        result.setData(model);
        return result;
    }

    /**
     * 确认出借
     *
     * @param request 请求参数
     * @return 响应结果
     */
    public ResponseModel leaseItem(OALeaseRemandItemRequest request) {
        ResponseModel response = new ResponseModel();
        LeaseOrder entity = orderRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and("OrderNo").is(request.getOrderNo())
        );
        if (entity == null) {
            response.setCode(0);
            response.setMessage("订单不存在");
            return response;
        }
        LeaseConfig config = configRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(entity.getMallId())
        ); // 获取配置
        if (config == null) {
            response.setCode(0);
            response.setMessage("配置不存在");
            return response;
        }

        // 判断时间
        LocalDateTime tagTime = LocalDateTime.now().minusMinutes((long) (config.getDeliveryDeadline() * 60));
        switch (entity.getStatus()) {
            case 6: // Reservation
                if (entity.getCreateTime().isBefore(tagTime)) {
                    response.setCode(0);
                    response.setMessage("租借到期,不再出借");
                    return response;
                }
                break;
            case 7: // WaitLend
                if (entity.getPayTime() != null && entity.getPayTime().isBefore(tagTime)) {
                    response.setCode(0);
                    response.setMessage("租借到期,不再出借");
                    return response;
                }
                break;
            default:
                response.setCode(0);
                response.setMessage("该订单不支持出借");
                return response;
        }

        entity.setStatus(LeaseOrderStatus.WaitRemand.getValue());
        entity.getLogs().add(new LeaseOrderRecordLog(
                "猫管家",
                "确认出借，订单状态变更为:待归还",
                request.getUpdatorID(),
                request.getUpdator()
        ));
        orderRepository.LeaseByOrderNoAsync(entity);

        response.setCode(1);
        return response;
    }

    /**
     * 验证出借
     *
     * @param request 请求参数
     * @return 验证结果响应
     */
    public ResponseModel<GetCheckLeaseItemModel> checkLeaseItem(OALeaseRemandItemRequest request) {
        ResponseModel<GetCheckLeaseItemModel> result = new ResponseModel<>();

        LeaseConfig config = configRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
        ); // 获取配置
        if (config == null) {
            result.setCode(0);
            result.setMessage("配置不存在");
            return result;
        }
        LeaseOrder entity = orderRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and("OrderNo").is(request.getOrderNo())
        );
        if (entity == null) {
            result.setCode(0);
            result.setMessage("订单不存在");
            return result;
        }

        // 判断时间
        LocalDateTime tagTime = LocalDateTime.now().minusMinutes((long) (config.getDeliveryDeadline() * 60));
        switch (entity.getStatus()) {
            case 6: // Reservation
                if (entity.getCreateTime().isBefore(tagTime)) {
                    result.setCode(0);
                    result.setMessage("租借到期,不再出借");
                    return result;
                }
                break;
            case 7: // WaitLend
                if (entity.getPayTime() != null && entity.getPayTime().isBefore(tagTime)) {
                    result.setCode(0);
                    result.setMessage("租借到期,不再出借");
                    return result;
                }
                break;
            default:
                result.setCode(0);
                result.setMessage("该订单不支持出借");
                return result;
        }

        LocalDateTime remandTime = null;
        LocalDateTime now = LocalDateTime.now();
        java.time.Duration entityTimeLimit = TimeSpanUtil.parse(entity.getLeaseTimeLimit());
        if (entity.getDateLimitType() == LeaseDateLimitType.FixedTimeInterval.getValue()) {
            if (entityTimeLimit != null) {
                remandTime = now.toLocalDate().atStartOfDay().plus(entityTimeLimit);
            }
        }
        if (entity.getDateLimitType() == LeaseDateLimitType.EffectiveTime.getValue()) {
            if (entityTimeLimit != null) {
                remandTime = now.plus(entityTimeLimit);
            }
        }

        result.setCode(1);
        GetCheckLeaseItemModel data = new GetCheckLeaseItemModel();

        BaseIDRequest stockRequest = new BaseIDRequest();
        stockRequest.setMallid(request.getMallID());
        stockRequest.setID(entity.getLid());
        List<StockAddressModel> stock = getStockCount(stockRequest);

        if (stock != null) {
            data.setStock(stock);
        }

        if (Duration.between(remandTime, now).toMinutes() <= 1) {
            data.setSoonRemand(true);
            result.setData(data);
            return result;
        }

        data.setSoonRemand(false);
        result.setData(data);
        return result;
    }

    /**
     * 确认归还(无使用费归还)
     *
     * @param request 请求参数
     * @return 响应结果
     */
    public ResponseModel remandItem(OALeaseRemandItemRequest request) {
        ResponseModel result = new ResponseModel();

        if (request.getOrderNo() == null || request.getOrderNo().isEmpty()) {
            result.setCode(0);
            result.setMessage("OrderNo为空");
            return result;
        }
        if (request.getAddressId() == null || request.getAddressId().isEmpty()) {
            result.setCode(0);
            result.setMessage("AddressId为空");
            return result;
        }

        LeaseConfig config = configRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
        ); // 获取配置
        if (config == null) {
            result.setCode(0);
            result.setMessage("配置不存在");
            return result;
        }
        LeaseOrder order = orderRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and("OrderNo").is(request.getOrderNo())
        );
        if (order == null) {
            result.setCode(0);
            result.setMessage("订单不存在");
            return result;
        }

        // 判断状态
        if (order.getStatus() != LeaseOrderStatus.TimeOutWaitRemand.getValue()
                && order.getStatus() != LeaseOrderStatus.WaitRemand.getValue()) {
            result.setCode(2);
            result.setMessage("该订单不支持做归还操作");
            return result;
        }

        // 存在支付信息
        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
            // 退款
            order.setStatus(LeaseOrderStatus.Refunding.getValue());
            String refundOrderID = "ZJ_refund_" + order.getOrderNo();
            order.setRefundOrderId(refundOrderID);

            RefundRequest refundRequest = new RefundRequest();
            refundRequest.Amount = order.getAmount();
            refundRequest.OperatorName = request.getUpdator();
            refundRequest.OperatorUserId = request.getUpdatorID();
            refundRequest.OrderNo = order.getPayOrderId();
            refundRequest.RefundDes = "订单完成,退还押金";
            refundRequest.RefundNo = refundOrderID;

            order.getLogs().add(new LeaseOrderRecordLog(
                    "猫管家",
                    "确认归还，订单状态变更为:退款中",
                    request.getUpdatorID(),
                    request.getUpdator()
            ));

            var refundRes = payServiceClient.createRefund(refundRequest);
            if (refundRes != null && refundRes.getData() != null && refundRes.getCode() == 1) {
                orderRepository.Refund(order);
            } else {
                order.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                order.getLogs().add(new LeaseOrderRecordLog(
                        "猫管家",
                        String.format("退款失败，订单状态变更为:退款失败，%s:%s",
                                refundRes != null ? refundRes.getCode() : "null",
                                refundRes != null ? refundRes.getMessage() : "null"),
                        request.getUpdatorID(),
                        request.getUpdator()
                ));
                orderRepository.RefundFaild(order);

                // 恢复库存
                revertStock(config, order, request.getAddressId());
                // 归还物品
                orderRepository.RemandByOrderNoAsync(order);
                // 发送归还退押金通知
                if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                    sendMessage(config, order, LeaseRemindType.Remand);
                }
                result.setCode(0);
                result.setMessage(refundRes != null ? refundRes.getMessage() : "退款失败");
                return result;
            }

            // 退款回调需单独处理归还时的退款，默认为取消订单的退款
        } else {
            order.setStatus(LeaseOrderStatus.Success.getValue());
            order.getLogs().add(new LeaseOrderRecordLog(
                    "猫管家",
                    "确认归还，订单状态变更为:已完成",
                    request.getUpdatorID(),
                    request.getUpdator()
            ));
            // 更新库存
        }

        // 恢复库存
        revertStock(config, order, request.getAddressId());
        // 归还物品
        orderRepository.RemandByOrderNoAsync(order);
        // 发送归还退押金通知
        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
            sendMessage(config, order, LeaseRemindType.Remand);
        }
        result.setCode(1);
        return result;
    }

    /**
     * 退款-重试
     *
     * @param request 请求参数
     * @return 响应结果
     */
    public ResponseModel retryRemand(OARetryRefundRequest request) {
        ResponseModel result = new ResponseModel();
        LeaseOrder entity = orderRepository.queryOne(
                Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                        .and("OrderNo").is(request.getOrderNo())
        );
        if (entity == null) {
            result.setCode(0);
            result.setMessage("订单不存在");
            return result;
        }

        switch (entity.getStatus()) {
            case 3: // RefundFailed
                break;
            case 4: // Refunding
                result.setCode(0);
                result.setMessage("退款中，无法重复申请");
                return result;
            default:
                result.setCode(0);
                result.setMessage("该笔订单无法退款");
                return result;
        }

        // 存在支付信息
        if (entity.getPayOrderId() != null && !entity.getPayOrderId().isEmpty()) {
            // 退款
            entity.setStatus(LeaseOrderStatus.Refunding.getValue());

            // 退款单号结构 "ZJ_refund_" + LeaseOrder.OrderNo
            // 重试的退款单号结构 "ZJ_refund_" + LeaseOrder.OrderNo + "_" + 增量
            // 旧退款单号
            String oldRefundOrderID = entity.getRefundOrderId();

            // 重试的退款单号
            String newRefundOrderID = "";
            if (oldRefundOrderID != null) {
                String[] refundOrderID_temp = oldRefundOrderID.split("_");
                if (refundOrderID_temp.length < 4) {
                    newRefundOrderID = oldRefundOrderID + "_1";
                } else {
                    int _intParse = 0;
                    try {
                        _intParse = Integer.parseInt(refundOrderID_temp[3]);
                    } catch (NumberFormatException e) {
                        _intParse = 0;
                    }
                    refundOrderID_temp[3] = String.valueOf(++_intParse);
                    newRefundOrderID = String.join("_", refundOrderID_temp);
                }
            }
            entity.setRefundOrderId(newRefundOrderID);

            RefundRequest refundRequest = new RefundRequest();
            refundRequest.Amount = entity.getAmount();
            refundRequest.OperatorName = request.getUpdator();
            refundRequest.OperatorUserId = request.getUpdatorID();
            refundRequest.OrderNo = entity.getPayOrderId();
            refundRequest.RefundDes = "退款失败，";
            refundRequest.RefundNo = newRefundOrderID;

            entity.getLogs().add(new LeaseOrderRecordLog(
                    "猫管家",
                    String.format("重新退款，订单状态变更为:退款中，旧退款单号：%s", oldRefundOrderID),
                    request.getUpdatorID(),
                    request.getUpdator()
            ));

            try {
                var refundRes = payServiceClient.createRefund(refundRequest);
                if (refundRes != null && refundRes.getData() != null && refundRes.getCode() == 1) {
                    orderRepository.Refund(entity);
                    result.setCode(1);
                    return result;
                } else {
                    entity.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                    entity.getLogs().add(new LeaseOrderRecordLog(
                            "猫管家",
                            String.format("重新退款失败，订单状态变更为:退款失败，%s:%s",
                                    refundRes != null ? refundRes.getCode() : "null",
                                    refundRes != null ? refundRes.getMessage() : "null"),
                            request.getUpdatorID(),
                            request.getUpdator()
                    ));
                    orderRepository.RefundFaild(entity);

                    result.setCode(0);
                    result.setMessage(refundRes != null ? refundRes.getMessage() : "退款失败");
                    return result;
                }
            } catch (Exception e) {
                entity.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                entity.getLogs().add(new LeaseOrderRecordLog(
                        "猫管家",
                        String.format("重新退款失败，订单状态变更为:退款失败，%s", e.getMessage()),
                        request.getUpdatorID(),
                        request.getUpdator()
                ));
                orderRepository.RefundFaild(entity);

                result.setCode(0);
                result.setMessage("退款异常：" + e.getMessage());
                return result;
            }
            // 退款回调需单独处理归还时的退款，默认为取消订单的退款
        } else {
            result.setCode(0);
            result.setMessage("无支付信息");
            return result;
        }
    }

    /**
     * 租借流程-恢复库存
     *
     * @param config 租借配置
     * @param order 订单
     * @param addressId 地址ID
     */
    public void revertStock(LeaseConfig config, LeaseOrder order, String addressId) {
        LeaseItemInfo leaseItem = itemInfoRepository.IncInventory(order.getLid(), order.getNum(), addressId);
        if (config.getLeaseCountLimit() > 0) {
            bookRepository.UpdateAllBookCount(order.getMallId(), order.getUid(), -order.getNum());
        }
        // 租借数量限制
        if (leaseItem.getLeaseLimit() > 0) {
            bookRepository.UpdateBookCount(order.getMallId(), order.getLid(), order.getUid(), -order.getNum());
        }
    }

    /**
     * 发送消息
     *
     * @param leaseConfig 租借配置
     * @param order 订单
     * @param type 消息类型
     */
    public void sendMessage(LeaseConfig leaseConfig, LeaseOrder order, LeaseRemindType type) {
        String businessModuleId = "LeaseItem";
        String businessNodeId = null;

        switch (type.getValue()) {
            case 1: // WaitLend
                // 待出借
                businessNodeId = "LeaseWaitLend";
                break;
            case 2: // WaitRemand
                // 待归还
                businessNodeId = "LeaseWaitRemand";
                break;
            case 3: // Remand
                // 已归还
                businessNodeId = "LeaseRemand";
                break;
            default:
                return;
        }

        // 需支付押金时，预约时间同步为支付时间
        if (!leaseConfig.isOnlyReservation()) {
            order.setReservationTime(order.getPayTime());
        }

        // 基础参数字典
        Map<String, String> parameters = new HashMap<>();
        parameters.put("LName", order.getLName());
        parameters.put("Address", leaseConfig.getAddress());
        parameters.put("OrderNo", order.getOrderNo());
        parameters.put("OrderTime", order.getCreateTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        if (order.getReservationTime() != null) {
            parameters.put("ReservationTime", order.getReservationTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            // 提货截止时间
            LocalDateTime leaseLimitTime = order.getReservationTime().plusMinutes((long)(leaseConfig.getDeliveryDeadline() * 60));
            parameters.put("LeaseLimitTime", leaseLimitTime.format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        }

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

        try {
            // 调用消息中心服务发送消息
            // 构建消息请求
            SendMessageRequest sendMessageRequest = new SendMessageRequest();
            sendMessageRequest.MallId = order.getMallId();
            sendMessageRequest.Module = businessModuleId;
            sendMessageRequest.Event = businessNodeId;
            sendMessageRequest.Parameters = parameters;

            // 构建用户认证信息
            UserAuth userAuth = new UserAuth();
            userAuth.UserId = order.getUid();
            userAuth.Mobile = order.getMobile();
            sendMessageRequest.UserAuth = userAuth;

            OrderCollection orderCollection = new OrderCollection();
            orderCollection.BusinessId = order.getOrderNo();
            orderCollection.RelationId = String.valueOf(order.getId());
            sendMessageRequest.Order = orderCollection;

            // 调用消息服务发送消息
            var response2 = messageServiceClient.sendMessage(sendMessageRequest);
            // 类似 LeaseService 中的 sendMessage 方法
            logger.info("发送消息: OrderNo={}, Type={}", order.getOrderNo(), type);
        } catch (Exception ex) {
            StringBuilder exceptionStr = new StringBuilder();
            if (leaseConfig != null) {
                exceptionStr.append("MallID:【").append(leaseConfig.getMallId()).append("】；");
            }
            if (order != null) {
                exceptionStr.append("Order:【").append(order.getId()).append("】【")
                        .append(order.getMallId()).append("】【").append(order.getStatus()).append("】；");
            }
            exceptionStr.append("错误原因：").append(ex.getMessage());

            logger.error(exceptionStr.toString());
        }
    }
}
