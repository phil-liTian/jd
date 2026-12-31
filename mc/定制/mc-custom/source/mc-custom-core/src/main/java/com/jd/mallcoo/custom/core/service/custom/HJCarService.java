package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.CarOrderStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.hjcar.CreateOrderRequest;
import com.jd.mallcoo.custom.contract.request.hjcar.GetMenuInfoRequest;
import com.jd.mallcoo.custom.contract.request.hjcar.GetOrderDetailRequest;
import com.jd.mallcoo.custom.contract.request.hjcar.GetOrderListRequest;
import com.jd.mallcoo.custom.contract.response.hjcar.*;
import com.jd.mallcoo.custom.contract.response.xingheCZK.CreatePayOrderResponse;
import com.jd.mallcoo.custom.core.client.invoice.InvoiceClient;
import com.jd.mallcoo.custom.core.client.invoice.dto.BusinessOrderModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.CreateInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.InvoiceProjectModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.QueryInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.car.HJCarConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.car.HJMonthCardOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.car.HJMonthCarAgreementAuthRepository;
import com.jd.mallcoo.custom.contract.request.hjcar.SaveMonthCarAuthRequest;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard.HJMonthCarAgreementAuth;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard.HJMonthCardOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

@Service
@Component
public class HJCarService extends ServiceBase {

    @Autowired
    private ClientPay clientPay;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private InvoiceClient invoiceClient;
    @Autowired
    private HJCarConfigRepository carConfigRepository;
    @Autowired
    private HJMonthCardOrderRepository orderRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;
    @Autowired
    private HJMonthCarAgreementAuthRepository monthCarAuthRepository;


    /**
     * 查询月租车配置
     */
    public GetCarConfigResponse getCarConfig(BaseMallIDRequest request){

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = carConfigRepository.queryOne(carConfigWhere);
        if(baseConfig != null){
            return ModelConverterUtil.toVo(baseConfig, GetCarConfigResponse.class);
        }
        return null;
    }

    /**
     * 查询套餐信息
     */
    public MenuInfoResponse getMenuInfoConfig(GetMenuInfoRequest request){

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = carConfigRepository.queryOne(carConfigWhere);
        if(baseConfig != null && !CollectionUtils.isEmpty(baseConfig.getMenuList())){
          var menuInfo = baseConfig.getMenuList().stream().filter(x -> x.getRuleID().equals(request.getRuleID())).findFirst().orElse(null);
          if(menuInfo != null){
              var data = ModelConverterUtil.toVo(menuInfo, MenuInfoResponse.class);
              data.setDay(baseConfig.getDay());
              return data;
          }
        }
        return null;
    }


    /**
     * 下单 购买套餐
     */
    //region V1 下单购买
    public CreatePayOrderResponse createOrderV1(CreateOrderRequest request) {

        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getMenuTitle()) || request.getEndDate() == null || request.getStartDate() == null
                || StringUtils.isEmpty(request.getCallbackUrl()) || StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(-2, "参数异常");
        }

        String redisKey = String.format("HuiJu_Car_CreateOrder:%d_%d", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }

        try {
            //region 查询是否有待支付订单 当前时间 前后一小时
            LocalDateTime eNow = LocalDateTime.now();
            LocalDateTime sNow = eNow.plusMinutes(-30);
            var orders = orderRepository.query(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("UserID").is(request.getUserId())
                            .andOperator(Criteria.where("CreateTime").gte(sNow).andOperator(Criteria.where("CreateTime").lte(eNow))));
            if (orders.stream().filter(x -> x.getOrderStatus().equals(CarOrderStatusEnum.WAIT_PAY.getCode())).count() > 0) {
                throw new BizException(0, "有未支付完成的订单");
            }
            //endregion

            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
            var dbConfig = carConfigRepository.queryOne(criteria);
            if(dbConfig == null || CollectionUtils.isEmpty(dbConfig.getMenuList())){
                throw new BizException(0, "未查到相关套餐配置");
            }
            var menuInfo = dbConfig.getMenuList().stream().filter(x -> x.getTitle().equals(request.getMenuTitle())).findFirst().orElse(null);
            if(menuInfo == null){
                throw new BizException(-2, "未查到相关套餐配置");
            }

            //region 查询 当前车牌 已有 套餐、生效时间
            List<Integer> stateList = new ArrayList<>(){{
                add(CarOrderStatusEnum.WAIT_PAY.getCode());
                add(CarOrderStatusEnum.WAIT_USE.getCode());
                add(CarOrderStatusEnum.USING.getCode());
            }};
            //生效开始时间、截止时间
            LocalDateTime sDate = LocalDateTime.of(request.getStartDate().toLocalDate(), LocalTime.of(0, 0, 0));
            LocalDateTime eDate = LocalDateTime.of(request.getEndDate().toLocalDate(), LocalTime.of(23, 59, 59));

            long daysBetween = ChronoUnit.DAYS.between(sDate, eDate);
            if(daysBetween + 1 != dbConfig.getDay()){
                throw new BizException(-3, "购买套餐选择日期异常");
            }

            // 库存上限校验：统计所选日期范围内有重叠的有效订单数
            if (dbConfig.getStockLimit() != null && dbConfig.getStockLimit() > 0) {
                List<Integer> stockCheckStatesV1 = new ArrayList<>() {{
                    add(CarOrderStatusEnum.WAIT_PAY.getCode());
                    add(CarOrderStatusEnum.WAIT_USE.getCode());
                    add(CarOrderStatusEnum.USING.getCode());
                }};
                long occupiedCountV1 = orderRepository.count(
                        Criteria.where("MallID").is(request.getMallID())
                                .and("OrderStatus").in(stockCheckStatesV1)
                                .and("StartDate").lte(eDate)
                                .and("EndDate").gte(sDate)
                );
                if (occupiedCountV1 >= dbConfig.getStockLimit()) {
                    throw new BizException(-6, "当前时段车位库存不足，无法购买");
                }
            }

            Criteria whereOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("PlateNo").is(request.getPlateNo())
//                    .and("RuleID").is(menuInfo.getRuleID()) //同一个套餐规则，同一车牌，生效时间冲突，不允许重复购买 //20250314 在一个时间段内，只能有一种套餐
                    .and("OrderStatus").in(stateList);
            Criteria endTime = Criteria.where("EndDate").gte(sDate); //截止时间 大于等于 当前时间
            Criteria startTime = Criteria.where("StartDate").lte(eDate); //开始时间 小于等于 当前时间
            whereOrder.andOperator(endTime, startTime);
            var orderList = orderRepository.query(whereOrder, true);
            if(!CollectionUtils.isEmpty(orderList)){
                throw new BizException(-4, "当前车牌已有指定有效期的套餐订单");
            }
            //endregion

            // 查询车辆是否在场
            boolean isVehicleInside = checkVehicleInside(request.getMallID(), request.getPlateNo());
            if (isVehicleInside) {
                throw new BizException(10004, "车辆在场内，需要将车辆开出场后再进行购买");
            }

            //region 创建订单
            //查询用户信息
            var userCard = getMallcard(request, true);
            //订单金额
            BigDecimal orderAmount = new BigDecimal(menuInfo.getAmount()).setScale(2, RoundingMode.FLOOR);//保留两位

            HJMonthCardOrder order = HJMonthCardOrder.CreateEntity(HJMonthCardOrder.class);
            var orderNo = autoIncrementedStringRepository.getNextCode("HJ_C"+request.getMallID(), request.getMallID(), HJMonthCardOrder.class.getName()
                    , "OrderNo", 0L, "0000000000");
            order.setMallid(request.getMallID());
            order.setOrderNo(orderNo);
            order.setUserID(userCard.getUID());
            order.setMobile(userCard.getMobile());
            order.setCardNo(userCard.getCardNo());
            order.setTitle(menuInfo.getTitle());
            order.setRuleID(menuInfo.getRuleID());
            order.setOrderAmount(orderAmount.toString());
            order.setPayAmount(orderAmount);
            order.setPlateNo(request.getPlateNo());
            order.setDay(dbConfig.getDay());
            order.setStartDate(sDate);
            order.setEndDate(eDate);
            order.setCardTitle(userCard.getCardTitle());
            order.setCardTypeID(userCard.getCardTypeID());
            order.setCardLevel(userCard.getCardLevel());
            order.setOrderStatus(CarOrderStatusEnum.None.getCode());
            order.setPayStatus(PayStatusEnum.PAY_UNPAID.getCode());
            //endregion
            logAndSave(order, order.getMobile(), "用户创建月租车订单");
            var dbOrder = orderRepository.saveEntity(order);
            //region 现金支付

            //region 创建支付单
            var payResult = clientPay
                    .createOrder(new PayOrderRequest(orderNo,
                            order.getPayAmount(), order.getMallid(),
                            String.format("月租车-%s", order.getTitle()).concat(orderNo),
                            order.getUserID(),
                            15,
                            38, //支付类型 - 定制月租车
                            request.getCallbackUrl() + orderNo));
            if (payResult.getCode() == 1) {
                HJMonthCardOrder orderEntity = dbOrder.CreateEntity();
                orderEntity.setOrderStatus(CarOrderStatusEnum.WAIT_PAY.getCode());
                orderEntity.setPayOrderID(payResult.getData().PayOrderId);
                orderEntity.setPaymentPlatformTradeNo(payResult.getData().TransactionId);
                orderRepository.saveEntity(orderEntity);
                logAndSave(order, order.getMobile(), "用户创建月租车支付单成功");
                return new CreatePayOrderResponse(order.getId(), orderNo, PayStatusEnum.PAY_UNPAID.getCode(), orderEntity.getPayOrderID(), order.getPayAmount());

            }

            //创建支付单失败，还原库存 // 还原
            HJMonthCardOrder orderEntity = dbOrder.CreateEntity();
            orderEntity.setOrderStatus(CarOrderStatusEnum.CLOSE.getCode());
            orderEntity.setPayStatus(PayStatusEnum.PAY_FAIL.getCode());
            orderRepository.saveEntity(orderEntity);
            logAndSave(order, order.getMobile(), String.format("用户创建月租车支付订单失败：%s", payResult.getMessage()));
            throw new BizException(0, payResult.getMessage());
            //endregion
            //endregion

        }finally {
            redisTemplate.remove(redisKey);
        }

    }

    //endregion

    //region V2 下单购买
    public CreatePayOrderResponse createOrder(CreateOrderRequest request, Integer orderType) {

        //非 续费订单 查询车辆是否在场
        if(orderType != 2){
            boolean isVehicleInside = checkVehicleInside(request.getMallID(), request.getPlateNo());
            if (isVehicleInside) {
                throw new BizException(10004, "车辆在场内，需要将车辆开出场后再进行购买");
            }
        }

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var dbConfig = carConfigRepository.queryOne(criteria);
        if(dbConfig == null || CollectionUtils.isEmpty(dbConfig.getMenuList())){
            throw new BizException(-2, "未查到相关套餐配置");
        }
        var menuInfo = dbConfig.getMenuList().stream().filter(x -> x.getTitle().equals(request.getMenuTitle())).findFirst().orElse(null);
        if(menuInfo == null){
            throw new BizException(-2, "未查到相关套餐配置");
        }

        //生效开始时间、截止时间
        LocalDateTime sDate = LocalDateTime.of(request.getStartDate().toLocalDate(), LocalTime.of(0, 0, 0));
        LocalDateTime eDate = LocalDateTime.of(request.getEndDate().toLocalDate(), LocalTime.of(23, 59, 59));

        long daysBetween = ChronoUnit.DAYS.between(sDate, eDate);
        if(daysBetween + 1 != dbConfig.getDay()){
            throw new BizException(-3, "购买套餐选择日期异常");
        }

        // 库存上限校验：统计所选日期范围内有重叠的有效订单数
        if (dbConfig.getStockLimit() != null && dbConfig.getStockLimit() > 0) {
            List<Integer> stockCheckStates = new ArrayList<>() {{
                add(CarOrderStatusEnum.WAIT_PAY.getCode());
                add(CarOrderStatusEnum.WAIT_USE.getCode());
                add(CarOrderStatusEnum.USING.getCode());
            }};
            long occupiedCount = orderRepository.count(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("OrderStatus").in(stockCheckStates)
                            .and("StartDate").lte(eDate)
                            .and("EndDate").gte(sDate)
            );
            if (occupiedCount >= dbConfig.getStockLimit()) {
                throw new BizException(-6, "当前时段车位库存不足，无法购买");
            }
        }

        //region 创建订单
        //查询用户信息
        var userCard = getMallcard(request, true);
        //订单金额
        BigDecimal orderAmount = new BigDecimal(menuInfo.getAmount()).setScale(2, RoundingMode.FLOOR);//保留两位

        HJMonthCardOrder order = HJMonthCardOrder.CreateEntity(HJMonthCardOrder.class);
        var orderNo = autoIncrementedStringRepository.getNextCode("HJ_C"+request.getMallID(), request.getMallID(), HJMonthCardOrder.class.getName()
                , "OrderNo", 0L, "0000000000");
        order.setMallid(request.getMallID());
        order.setOrderNo(orderNo);
        order.setUserID(userCard.getUID());
        order.setMobile(userCard.getMobile());
        order.setCardNo(userCard.getCardNo());
        order.setTitle(menuInfo.getTitle());
        order.setRuleID(menuInfo.getRuleID());
        order.setOrderAmount(orderAmount.toString());
        order.setPayAmount(orderAmount);
        order.setPlateNo(request.getPlateNo());
        order.setDay(dbConfig.getDay());
        order.setStartDate(sDate);
        order.setEndDate(eDate);
        order.setCardTitle(userCard.getCardTitle());
        order.setCardTypeID(userCard.getCardTypeID());
        order.setCardLevel(userCard.getCardLevel());
        order.setOrderStatus(CarOrderStatusEnum.None.getCode());
        order.setPayStatus(PayStatusEnum.PAY_UNPAID.getCode());
        order.setOrderType(orderType);
        //endregion
        logAndSave(order, order.getMobile(), "用户创建月租车订单");
        var dbOrder = orderRepository.saveEntity(order);
        //region 创建支付单

        var payResult = clientPay
                .createOrder(new PayOrderRequest(orderNo,
                        order.getPayAmount(), order.getMallid(),
                        String.format("月租车-%s", order.getTitle()).concat(orderNo),
                        order.getUserID(),
                        15,
                        38, //支付类型 - 定制月租车
                        request.getCallbackUrl() + orderNo));
        if (payResult.getCode() == 1) {
            HJMonthCardOrder orderEntity = dbOrder.CreateEntity();
            orderEntity.setOrderStatus(CarOrderStatusEnum.WAIT_PAY.getCode());
            orderEntity.setPayOrderID(payResult.getData().PayOrderId);
            orderEntity.setPaymentPlatformTradeNo(payResult.getData().TransactionId);
            orderRepository.saveEntity(orderEntity);
            logAndSave(order, order.getMobile(), "用户创建月租车支付单成功");
            return new CreatePayOrderResponse(order.getId(), orderNo, PayStatusEnum.PAY_UNPAID.getCode(), orderEntity.getPayOrderID(), order.getPayAmount());

        }

        //创建支付单失败，还原库存 // 还原
        HJMonthCardOrder orderEntity = dbOrder.CreateEntity();
        orderEntity.setOrderStatus(CarOrderStatusEnum.CLOSE.getCode());
        orderEntity.setPayStatus(PayStatusEnum.PAY_FAIL.getCode());
        orderRepository.saveEntity(orderEntity);
        logAndSave(order, order.getMobile(), String.format("用户创建月租车支付订单失败：%s", payResult.getMessage()));
        throw new BizException(0, payResult.getMessage());
        //endregion

    }

    /**
     * 下单V2
     */
    public CreatePayOrderResponse createOrderV2(CreateOrderRequest request) {
        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getMenuTitle()) || request.getEndDate() == null || request.getStartDate() == null
                || StringUtils.isEmpty(request.getCallbackUrl()) || StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(-2, "参数异常");
        }

        String redisKey = String.format("HuiJu_Car_CreateOrderV2:%d_%d", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }

        String redisKeyPlate = String.format("HuiJu_CarPlate_CreateOrderV2:%d_%s", request.getMallID(), request.getPlateNo());
        if(!redisTemplate.getLock(redisKeyPlate, request.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }


        try {

            //region 查询是否有待支付订单 当前时间 前半小时
            LocalDateTime eNow = LocalDateTime.now();
            LocalDateTime sNow = eNow.plusMinutes(-30);

            var pendingOrders = orderRepository.query(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("UserID").is(request.getUserId())
                            .and("OrderStatus").is(CarOrderStatusEnum.WAIT_PAY.getCode())
                            .andOperator(Criteria.where("CreateTime").gte(sNow).andOperator(Criteria.where("CreateTime").lte(eNow))));
            if (!pendingOrders.isEmpty()) {
                throw new BizException(10001, "有未支付完成的订单");
            }

            //endregion


            //region 查询该车牌是否有订单 已完成（租期完成【已失效】）、待生效、生效中
            List<Integer> stateList = new ArrayList<>(){{
//                add(CarOrderStatusEnum.SUCCESS.getCode());
                add(CarOrderStatusEnum.WAIT_PAY.getCode());
                add(CarOrderStatusEnum.WAIT_USE.getCode());
                add(CarOrderStatusEnum.USING.getCode());
            }};
            var existingOrders = orderRepository.query(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("PlateNo").is(request.getPlateNo())
                            .and("OrderStatus").in(stateList));

            if (!existingOrders.isEmpty()) {
                var waitOrder = existingOrders.stream()
                        .filter(o -> o.getOrderStatus().equals(CarOrderStatusEnum.WAIT_PAY.getCode()))
                        .findFirst();
                if (waitOrder.isPresent()) {
                    throw new BizException(10005, "当前车牌有未支付完成的订单");
                }

                //todo 有待生效订单 - 有生效中的
                var pendingOrder = existingOrders.stream()
                        .filter(o -> o.getOrderStatus().equals(CarOrderStatusEnum.WAIT_USE.getCode()))
                        .findFirst();
                var activeOrder = existingOrders.stream()
                        .filter(o -> o.getOrderStatus().equals(CarOrderStatusEnum.USING.getCode()))
                        .findFirst();
                if(pendingOrder.isPresent() && activeOrder.isPresent()){
                    throw new BizException(10006, "当前车牌只能续费一次");
                }

                if (pendingOrder.isPresent()) {
                    if(request.getUserId() != null && !Objects.equals(pendingOrder.get().getUserID(), request.getUserId())){
                        throw new BizException(10008, "温馨提示：已有会员给此车牌购买停车套餐，谢谢！");
                    }
                    throw new BizException(10003, "有待生效订单，需要先取消订单后再购买");
                }

                if (activeOrder.isPresent()) {
                    //续费订单，校验用户
                    if(request.getUserId() != null && !Objects.equals(activeOrder.get().getUserID(), request.getUserId())){
                        throw new BizException(10007, "温馨提示：已有会员给此车牌购买停车套餐，续费仅限原购买者续费进行，谢谢！");
                    }
                    throw new BizException(10002, String.valueOf(activeOrder.get().getId()));//返回生效中订单ID
                }

            }
            //endregion

            // 创建新订单
            return createOrder(request, 1);
        } finally {
            redisTemplate.remove(redisKey, redisKeyPlate);
        }
    }

    /**
     * 订单续费
     */
    public CreatePayOrderResponse orderRenewalFee(CreateOrderRequest request) {
        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(-2, "参数异常");
        }

        String redisKeyRenewal = String.format("HuiJu_Car_RenewalFee:%d_%d", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKeyRenewal, request.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }

        String redisKeyRenewalPlate = String.format("HuiJu_CarPlate_RenewalFee:%d_%s", request.getMallID(), request.getPlateNo());
        if(!redisTemplate.getLock(redisKeyRenewalPlate, request.getUserId(), 5000L)){
            redisTemplate.remove(redisKeyRenewal);
            throw new BizException(0, "操作频繁，稍后再试");
        }

        try {
        // 查询该车牌的生效中订单
        var activeOrder = orderRepository.queryOne(
                Criteria.where("MallID").is(request.getMallID())
                        .and("PlateNo").is(request.getPlateNo())
                        .and("OrderStatus").is(CarOrderStatusEnum.USING.getCode()));

        if (activeOrder == null) {
            throw new BizException(0, "没有找到可续费的生效中订单");
        }

        // 查询该车牌的待生效订单
        var waitOrder = orderRepository.queryOne(
                Criteria.where("MallID").is(request.getMallID())
                        .and("PlateNo").is(request.getPlateNo())
                        .and("OrderStatus").is(CarOrderStatusEnum.WAIT_USE.getCode()));

        if (waitOrder != null) {
            throw new BizException(0, "已有待生效订单");
        }

        //region 查询是否有待支付订单 当前时间 前半小时
        LocalDateTime eNow = LocalDateTime.now();
        LocalDateTime sNow = eNow.plusMinutes(-30);

        var pendingOrders = orderRepository.query(
                Criteria.where("MallID").is(request.getMallID())
                        .and("UserID").is(request.getUserId())
                        .and("OrderStatus").is(CarOrderStatusEnum.WAIT_PAY.getCode())
                        .andOperator(Criteria.where("CreateTime").gte(sNow).andOperator(Criteria.where("CreateTime").lte(eNow))));
        if (!CollectionUtils.isEmpty(pendingOrders)) {
            throw new BizException(10001, "有未支付完成的订单");
        }
        //endregion


        // 设置新的开始时间和结束时间
        LocalDateTime newStartDate =  LocalDateTime.of(activeOrder.getEndDate().plusDays(1).toLocalDate(), LocalTime.of(0, 0, 0));
        LocalDateTime newEndDate = LocalDateTime.of(newStartDate.plusDays(activeOrder.getDay() - 1).toLocalDate(), LocalTime.of(23, 59, 59));

        // 创建新的续费订单请求
        CreateOrderRequest renewalRequest = new CreateOrderRequest();
        renewalRequest.setMallID(request.getMallID());
        renewalRequest.setUserId(activeOrder.getUserID());
        renewalRequest.setPlateNo(activeOrder.getPlateNo());
        renewalRequest.setMenuTitle(activeOrder.getTitle());
        renewalRequest.setStartDate(newStartDate);
        renewalRequest.setEndDate(newEndDate);
        renewalRequest.setCallbackUrl(request.getCallbackUrl());

        // 调用createOrder方法创建新订单
        return createOrder(renewalRequest, 2);
        } finally {
            redisTemplate.remove(redisKeyRenewal, redisKeyRenewalPlate);
        }
    }

    /**
     * 重新下单
     */
    public CreatePayOrderResponse reCreateOrder(CreateOrderRequest request) {

        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getMenuTitle()) || request.getEndDate() == null || request.getStartDate() == null
                || StringUtils.isEmpty(request.getCallbackUrl()) || StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(-2, "参数异常");
        }

        String redisKey = String.format("HuiJu_Car_ReCreateOrder:%d_%d", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }
        try {
            //region 查询是否有待支付订单 当前时间 前半小时
            LocalDateTime eNow = LocalDateTime.now();
            LocalDateTime sNow = eNow.plusMinutes(-30);

            var pendingOrders = orderRepository.query(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("UserID").is(request.getUserId())
                            .and("OrderStatus").is(CarOrderStatusEnum.WAIT_PAY.getCode())
                            .andOperator(Criteria.where("CreateTime").gte(sNow).andOperator(Criteria.where("CreateTime").lte(eNow))));
            if (!pendingOrders.isEmpty()) {
                throw new BizException(10001, "有未支付完成的订单");
            }
            //endregion

            // 查询该车牌的待生效订单
            var pendingOrder = orderRepository.queryOne(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("PlateNo").is(request.getPlateNo())
                            .and("OrderStatus").is(CarOrderStatusEnum.WAIT_USE.getCode()));

            if (pendingOrder == null) {
                throw new BizException(0, "没有找到待生效的订单");
            }

            //todo 有待生效订单 - 有生效中的
            var activeOrder = orderRepository.queryOne(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("PlateNo").is(request.getPlateNo())
                            .and("OrderStatus").is(CarOrderStatusEnum.USING.getCode()));

            if (activeOrder != null) {
                throw new BizException(10006, "当前车牌只能续费一次");
            }

            // 执行退款操作
            GetOrderDetailRequest refundRequest = new GetOrderDetailRequest();
            refundRequest.setMallID(request.getMallID());
            refundRequest.setId(pendingOrder.getId());
            boolean refundSuccess = refundOrder(refundRequest);
            if (!refundSuccess) {
                throw new BizException(0, "退款失败，无法重新下单");
            }

            // 创建新订单
            return createOrder(request, 1);
        } finally {
            redisTemplate.remove(redisKey);
        }
    }

    /**
     * 实现检查车辆是否在场的逻辑
     * @param mallId
     * @param plateNo
     * @return
     */
    private boolean checkVehicleInside(long mallId, String plateNo) {
        // 实现检查车辆是否在场的逻辑
        // 这里需要调用相关的API或查询数据库来确定车辆是否在场
        var carRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(mallId);
            setMethod("GetCarInfo");
            setArgs(new ArrayList<>() {{
                add(plateNo);
            }});
        }});
        if(carRes.getCode() == 1){
            return true;
        }
        //车辆不在场
        return false;
    }

    //endregion


    /**
     * 查询订单列表
     */
    public Pager<GetCarOrderResponse> getOrderList(GetOrderListRequest request){
        request.setUserId(LoginUtil.getUserId());
        if(request.getMallID() <= 0 || request.getUserId() == 0){
            throw new BizException(0, "参数异常");
        }

        Pager<GetCarOrderResponse> pageInfo = orderRepository.qryOrderListPage(request);

        return pageInfo;
    }

    /**
     * 查询订单详情
     */
    public GetCarOrderResponse getOrderDetail(GetOrderDetailRequest request){
        if(request.getMallID() <= 0 ){
            throw new BizException(0, "参数异常");
        }

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var order = orderRepository.queryOne(criteria);
        if(order == null){
            throw new BizException(0, "查询订单失败");
        }

        var result = ModelConverterUtil.toVo(order, GetCarOrderResponse.class);;
        // 查询该车牌的待生效订单
        var waitOrder = orderRepository.queryOne(
                Criteria.where("MallID").is(request.getMallID())
                        .and("PlateNo").is(order.getPlateNo())
                        .and("OrderStatus").is(CarOrderStatusEnum.WAIT_USE.getCode()));

        if (waitOrder != null) {
            result.setHasRenewal(true);
        }
        return result;

    }

    /**
     * 用户取消订单
     */
    public Boolean cancelOrder(GetOrderDetailRequest request){
        if(request.getMallID() <= 0){
            throw new BizException(0, "参数异常");
        }
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var order = orderRepository.queryOne(criteria);
        if(order == null){
            throw new BizException(0, "查询订单失败");
        }
        if(!order.getOrderStatus().equals(CarOrderStatusEnum.WAIT_PAY.getCode())){
            throw new BizException(0, "订单状态不支持取消");
        }

        HJMonthCardOrder dbOrder = order.CreateEntity();
        dbOrder.setOrderStatus(CarOrderStatusEnum.CLOSE.getCode());
        orderRepository.saveEntity(dbOrder);

        logAndSave(order, order.getMobile(), "用户取消订单");

        return true;
    }

    /**
     * 用户退款
     */
    public Boolean refundOrder(GetOrderDetailRequest request){
        if(request.getMallID() <= 0){
            throw new BizException(0, "参数异常");
        }
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var order = orderRepository.queryOne(criteria);
        if(order == null){
            throw new BizException(0, "查询订单失败");
        }

        if(!order.getOrderStatus().equals(CarOrderStatusEnum.WAIT_USE.getCode()) && !order.getOrderStatus().equals(CarOrderStatusEnum.CREATE_REFUND_FAILED.getCode())){
            throw new BizException(0, "订单状态不支持退款");
        }
        if(order.getOrderType().equals(2)){
            throw new BizException(0, "续费订单不支持退款");
        }
        logAndSave(order, order.getMobile(), "用户主动退款");

        HJMonthCardOrder dbOrder = order.CreateEntity();

        if(order.getOrderStatus().equals(CarOrderStatusEnum.CREATE_REFUND_FAILED.getCode())){

            //todo 创建退款单
            var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(), order.getUserID(), order.getPayOrderID(),
                    "月租车，用户主动发起退款操作", String.format("Refund_%s", order.getOrderNo())));
            if (refResult.getCode() == 1) {

                dbOrder.setOrderStatus(CarOrderStatusEnum.REFUNDING.getCode());
                dbOrder.setRefundOrderID(refResult.getData().RefundId);
                orderRepository.saveEntity(dbOrder);

                logAndSave(order, order.getMobile(), "已受理退款，钱款将在1-7个工作日内返还您的账户");

                return true;
            }
            var message = String.format("创建退款订单失败:%s", refResult.getMessage());
            logAndSave(order, order.getMobile(), message);

            dbOrder.setOrderStatus(CarOrderStatusEnum.CREATE_REFUND_FAILED.getCode());
            orderRepository.saveEntity(dbOrder);

            throw new BizException(0, message);

        }else{
            //todo 先同步月租车，删除已有套餐
            var createOrderRes = deleteCarOrder(order, order);

            if(createOrderRes.getBizCode() == 1){
                //删除成功
                //todo 创建退款单
                var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(), order.getUserID(), order.getPayOrderID(),
                        "月租车，用户主动发起退款操作", String.format("Refund_%s", order.getOrderNo())));
                if (refResult.getCode() == 1) {

                    dbOrder.setOrderStatus(CarOrderStatusEnum.REFUNDING.getCode());
                    dbOrder.setRefundOrderID(refResult.getData().RefundId);
                    orderRepository.saveEntity(dbOrder);

                    logAndSave(order, order.getMobile(), "已受理退款，钱款将在1-7个工作日内返还您的账户");

                    return true;
                }
                dbOrder.setOrderStatus(CarOrderStatusEnum.CREATE_REFUND_FAILED.getCode());
                orderRepository.saveEntity(dbOrder);

                var message = String.format("创建退款订单失败:%s", refResult.getMessage());
                logAndSave(order, order.getMobile(), message);
                throw new BizException(0, message);
            }
            throw new BizException(0, createOrderRes.msg);

        }

    }


    /**
     * 开票
     */
    public InvoicingResponse invoicing(InvoicingRequest request) {
        if(CollectionUtils.isEmpty(request.getOrderIds()) && CollectionUtils.isEmpty(request.getOrderNos())){
            throw new BizException(0, "订单参数异常");
        }
        Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if(!CollectionUtils.isEmpty(request.getOrderNos())){
            orderCriteria.and("OrderNo").in(request.getOrderNos());
        }
        if(!CollectionUtils.isEmpty(request.getOrderIds())){
            orderCriteria.and(DBConsts.ID).in(request.getOrderIds());
        }
        var orderList = orderRepository.query(orderCriteria);
        if(!CollectionUtils.isEmpty(request.getOrderIds())){
            if (orderList.size() != request.getOrderIds().size()) {
                throw new BizException(0, "部分订单未找到");
            }
        }
        if(!CollectionUtils.isEmpty(request.getOrderNos())){
            if (orderList.size() != request.getOrderNos().size()) {
                throw new BizException(0, "部分订单未找到");
            }
        }
        if (orderList.stream().anyMatch(x -> x.getOrderStatus() != 1 && x.getOrderStatus() != 5)) {
            throw new BizException(0, "部分订单状态不支持开票");
        }
        if (orderList.stream().filter(x -> x.getPayAmount().compareTo(BigDecimal.ZERO) <= 0).count() > 0) {
            throw new BizException(0, "实付零元订单不支持开票");
        }


        var businessOrderNo = autoIncrementedStringRepository.getNextCode("HJ_Car", 1000000, XHStoredOrder.class.getName(), "HJCarBusinessOrderNo", "000000000000000");

        BigDecimal TotalAmount = BigDecimal.ZERO;
        List<BusinessOrderModel> orderModels = new ArrayList<>();
        for (var orderModel : orderList) {
            if (!StrUtil.isEmpty(orderModel.getInvoiceNo())) {
                var queryInvoiceResult = invoiceClient.queryInvoiceOrder(new QueryInvoiceOrderRequest(orderModel.getMallid(), orderModel.getInvoiceNo()));
                if (queryInvoiceResult.getCode() == 1) {
                    if (queryInvoiceResult.getData().InvoiceStatus == 1 || queryInvoiceResult.getData().InvoiceStatus == 2 || queryInvoiceResult.getData().InvoiceStatus == 3) {
                        CompletableFuture.runAsync(() -> {
                            var invoiceOrders = orderRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("InvoiceNo").is(orderModel.getInvoiceNo()));
                            for (var orderInvoice : invoiceOrders) {
                                orderInvoice = orderInvoice.CreateEntity();
                                orderInvoice.setInvoiceStatus(queryInvoiceResult.getData().InvoiceStatus);
                                orderRepository.saveEntity(orderInvoice);
                            }
                        });
                        //以后申请单
                        businessOrderNo = queryInvoiceResult.getData().BusinessOrderNo;
//                        throw new BizException(0, String.format("订单:%s已申请开票", orderModel.getOrderNo()));
                    }
                } else {
//                    throw new BizException(0, String.format("订单：%s已申请开票", orderModel.getOrderNo()));
                }
            }
            TotalAmount = TotalAmount.add(orderModel.getPayAmount());
            orderModels.add(new BusinessOrderModel(orderModel.getOrderNo(), orderModel.getPayOrderID(), ""));
        }

        //开票
        List<InvoiceProjectModel> invoiceConfigs = new ArrayList<>();
        invoiceConfigs.add(new InvoiceProjectModel(1, TotalAmount.doubleValue() * 100));

        LocalDateTime orderStartTime = orderList.stream()
                .map(HJMonthCardOrder::getStartDate)
                .min(Comparator.naturalOrder())
                .orElse(null);

        LocalDateTime orderEndTime = orderList.stream()
                .map(HJMonthCardOrder::getEndDate)
                .max(Comparator.naturalOrder())
                .orElse(null);

        CreateInvoiceOrderRequest invoiceOrderRequest = new CreateInvoiceOrderRequest(request.getMallID(),
                LoginUtil.getUserId(), 4, orderList.size(), (int) (TotalAmount.doubleValue() * 100), orderModels,
                invoiceConfigs, "", businessOrderNo, 10, orderStartTime);
        invoiceOrderRequest.UseIncoiceCenterGoodsConfig = true;
        invoiceOrderRequest.OrderEndTime = orderEndTime;

        var invoiceOrder = invoiceClient.createInvoiceOrder(invoiceOrderRequest);

        if (invoiceOrder.getCode() != 1) {
            throw new BizException(invoiceOrder.getCode(), invoiceOrder.getMessage());
        } else {
            for (var order : orderList) {

                HJMonthCardOrder dbOrder = order.CreateEntity();
                dbOrder.setInvoiceNo(invoiceOrder.getData().InvoiceOrderNo);
                if(order.getInvoiceStatus() == null){
                    dbOrder.setInvoiceStatus(1);
                    logAndSave(order, order.getMobile(), String.format("用户申请开票"));
                }
                orderRepository.saveEntity(dbOrder);

            }
        }
        return new InvoicingResponse(invoiceOrder.getData().InvoiceOrderNo, invoiceOrder.getData().BusinessOrderNo, invoiceOrder.getData().ReturnUrl);

    }


    //region service api

    //region 定时任务
    /**
     * 支付倒计时
     */
    public BizResult carOrderExpire() {

        CompletableFuture.runAsync(()->{

            var orders = orderRepository.query(Criteria.where("OrderStatus").in(CarOrderStatusEnum.WAIT_PAY.getCode()).and("PayStatus").is(PayStatusEnum.PAY_UNPAID.getCode()));
            orders = orders.stream().filter(x -> x.getCreateTime() != null && x.getCreateTime().isBefore(LocalDateTime.now().plusMinutes(-15))).collect(Collectors.toList());
            for (var order : orders) {
                String redisKey = String.format("HJ_Car_Order_Expire:%d_%s", order.getMallid(), order.getOrderNo());
                if(!redisTemplate.getLock(redisKey, order.getOrderNo(), 3000L)){
                   continue;
                }
                try {

                    if(StringUtils.isEmpty(order.getPayOrderID())){
                        continue;
                    }
                    //查询支付中心
                    var payState = clientPay.orderStateQuery(new OrderQueryRequest(order.getMallid(), order.getPayOrderID()));
                    if(payState.getCode() == 1 && payState.getData() != null){
                        if(payState.getData().PayOrderState == 1 || payState.getData().PayOrderState == 2){
                            //支付单 有效期内 或 支付中订单
                            continue;
                        }

                        HJMonthCardOrder dbOrder = order.CreateEntity();

                        if (payState.getData().PayOrderState == 4 || payState.getData().PayOrderState == 6) {
                            dbOrder.setOrderStatus(CarOrderStatusEnum.CLOSE.getCode());
                            dbOrder.setPayStatus(PayStatusEnum.PAY_FAIL.getCode());
                            orderRepository.saveEntity(dbOrder);
                            logAndSave(order, "定时任务", "订单支付失败，关闭订单");

                        } else if (payState.getData().PayOrderState == 3) {
                            //支付成功
                            if(order.getOrderStatus().equals(CarOrderStatusEnum.WAIT_PAY.getCode())){

                                DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
                                dbOrder.setPayTime(LocalDateTime.parse(payState.getData().PaymentTime.replace("T", " ").replace("+08:00", ""), df));
                                dbOrder.setOrderStatus(CarOrderStatusEnum.WAIT_USE.getCode()); //支付成功 待生效
                                dbOrder.setPayStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                                orderRepository.saveEntity(dbOrder);


                                logAndSave(order, "定时任务", "支付中心 ---> 支付完成,订单状态变更内容变更为:待生效");
                                //region 同步月租车
                                createCarOrder(order);
                                //endregion
                            }
                        }
                    }
                }finally {
                    redisTemplate.remove(redisKey);
                }
            }
        });

        return BizResultUtil.success();
    }


    /**
     * 每晚执行，变更订单状态【生效中、已完成】
     */

    /**
     * 变更订单状态/每晚处理
     */
    public BizResult changeOrderStatus() {

        CompletableFuture.runAsync(()->{
            //todo 变更订单状态 每日处理

//            List<Integer> stateList = new ArrayList<>(){{
//                add(CarOrderStatusEnum.WAIT_USE.getCode());
//                add(CarOrderStatusEnum.USING.getCode());
//            }};

            LocalDateTime nowDate = LocalDateTime.now();
            Criteria orderWhere = Criteria.where("PayStatus").is(PayStatusEnum.PAY_SUCCESS.getCode());
            orderWhere.orOperator(Criteria.where("OrderStatus").is(CarOrderStatusEnum.WAIT_USE.getCode()).and("StartDate").lte(nowDate),
                    Criteria.where("OrderStatus").is(CarOrderStatusEnum.USING.getCode()).and("EndDate").lt(nowDate));
            var orderList = orderRepository.query(orderWhere);
            if(!CollectionUtils.isEmpty(orderList)) {
                var nDate = LocalDateTime.now();
                for (HJMonthCardOrder orderInfo : orderList) {
                    HJMonthCardOrder dbOrder = orderInfo.CreateEntity();
                    if(orderInfo.getOrderStatus().equals(CarOrderStatusEnum.WAIT_USE.getCode())){
                        dbOrder.setOrderStatus(CarOrderStatusEnum.USING.getCode());
                        logAndSave(orderInfo, "周期任务", "待生效订单变更为生效中");
                    }else if(orderInfo.getOrderStatus().equals(CarOrderStatusEnum.USING.getCode())){
                        dbOrder.setOrderStatus(CarOrderStatusEnum.SUCCESS.getCode());
                        logAndSave(orderInfo, "周期任务", "生效中订单变更为已完成");
                    }
                    orderRepository.saveEntity(dbOrder);
                }
            }

        });

        return BizResultUtil.success();
    }


    //endregion


    //region 支付中心回调
    /**
     * 押金 支付成功通知
     */
    public PayNotifyResponse payNotify(PayNotifyRequest request){

        String redisKey = String.format("HJ_Car_Order_PayNotify:%s_%s", request.getOrderNo(), request.getPayOrderId());

        if(!redisTemplate.getLock(redisKey, request.getOrderNo(), 3000L)){
             return new PayNotifyResponse(0, "重复通知");
        }

        try{
            //押金回调
            var order = orderRepository.queryOne(Criteria.where("OrderNo").is(request.getOrderNo()).and("PayOrderID").is(request.getPayOrderId()));
            if(order == null){
                return new PayNotifyResponse(0, "订单未找到");
            }
            if (order.getPayAmount().doubleValue() != request.getAmount().doubleValue())
            {
                return new PayNotifyResponse(0, "支付金额异常");
            }

            HJMonthCardOrder dbOrder = order.CreateEntity();
            DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            dbOrder.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
            dbOrder.setPayChannel(request.getPayChannel());

            if(order.getOrderStatus().equals(CarOrderStatusEnum.CLOSE.getCode())){
                //订单超时，退款
                logAndSave(order, "支付回调", "支付中心 ---> 支付完成; 异常订单状态,已超时关闭;");

                var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(), order.getUserID(), order.getOrderNo(),
                        "订单状态异常，发起退款操作", String.format("Refund_%s", order.getOrderNo())));
                if (refResult.getCode() == 1) {

                    dbOrder.setOrderStatus(CarOrderStatusEnum.REFUNDING.getCode());
                    dbOrder.setRefundOrderID(refResult.getData().RefundId);
                    orderRepository.saveEntity(dbOrder);

                    logAndSave(order, order.getMobile(), "已受理退款，钱款将在1-7个工作日内返还您的账户");
                    return new PayNotifyResponse(1);

                }

                dbOrder.setOrderStatus(CarOrderStatusEnum.REFUND_FAILED.getCode());
                orderRepository.saveEntity(dbOrder);

                logAndSave(order, "支付回调", String.format("支付中心 ---> 创建退款订单失败:%s", refResult.getMessage()));

                return new PayNotifyResponse(1);

            }

            //todo 订单状态校验
            if(!order.getOrderStatus().equals(CarOrderStatusEnum.WAIT_PAY.getCode())){
                return new PayNotifyResponse(1);
            }

            dbOrder.setOrderStatus(CarOrderStatusEnum.WAIT_USE.getCode());
            dbOrder.setPayStatus(PayStatusEnum.PAY_SUCCESS.getCode());
            orderRepository.saveEntity(dbOrder);

            logAndSave(order, "支付回调", "支付中心 ---> 支付完成; 订单状态变更为:待生效;");

            //region 同步立方订单
            var livAtResult = new BizResult();
            try{
                if(order.getOrderType() == 2){
                    //续费订单，直接同步
                    order.setPayTime(dbOrder.getPayTime());
                    livAtResult = createCarOrder(order);
                }else{
                    //间断续费，先删除，在同步
                    //排序 查询最后一笔订单
                    Criteria orderWhere = Criteria.where("MallID").is(order.getMallid())
                            .and("PlateNo").is(order.getPlateNo())
                            .and("OrderStatus").is(CarOrderStatusEnum.SUCCESS.getCode());
                    var successOrder = orderRepository.queryOne(orderWhere, q -> q.with(Sort.by(Sort.Direction.DESC, "_id")));

                    if(successOrder != null){
                        livAtResult = deleteCarOrder(order, successOrder);
                        if(livAtResult.getBizCode() == 1){
                            livAtResult = createCarOrder(order);
                        }
                    }else{
                        livAtResult = createCarOrder(order);
                    }
                }
            }catch (Exception exception){
                logAndSave(order, order.getMobile(), String.format("月租车同步异常_%s", exception.getMessage()));
                livAtResult.setBizCode(2);//标记为异常，进行退款
            }


            if(livAtResult.getBizCode() == 2){
                HJMonthCardOrder dbCarOrder = order.CreateEntity();
                //todo 同步失败，进行退款操作
                var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(), order.getUserID(), order.getPayOrderID(),
                        "月租车同步失败，发起退款操作", String.format("Refund_%s", order.getOrderNo())));
                if (refResult.getCode() == 1) {

                    logAndSave(order, order.getMobile(), "已受理退款，钱款将在1-7个工作日内返还您的账户");

                    dbCarOrder.setOrderStatus(CarOrderStatusEnum.REFUNDING.getCode());
                    dbCarOrder.setRefundOrderID(refResult.getData().RefundId);
                    orderRepository.saveEntity(dbCarOrder);

                }else{
                    logAndSave(order, order.getMobile(), String.format("创建退款订单失败:%s", refResult.getMessage()));

                    dbCarOrder.setOrderStatus(CarOrderStatusEnum.CREATE_REFUND_FAILED.getCode());
                    orderRepository.saveEntity(dbCarOrder);
                }
            }
            //endregion

            return new PayNotifyResponse(1);

        }finally {
            redisTemplate.remove(redisKey);
        }

    }


    /**
     * 退款通知
     *
     */
    public PayNotifyResponse refundNotify(RefundNotifyDto request) {
        //只处理 退款中订单
        if (StringUtils.isEmpty(request.getRefundId())) {
            return new PayNotifyResponse(0, "无效的参数");
        }
        String redisKey = String.format("HJ_Car_Order_RefundNotify:%s_%s", request.getRefundNo(), request.getRefundId());
        if(!redisTemplate.getLock(redisKey, request.getRefundNo(), 5000L)){
            return new PayNotifyResponse(0, "重复通知");
        }

        try {
            var order = orderRepository.queryOne(Criteria.where("RefundOrderID").is(request.getRefundId()));
            if (order == null) {
                return new PayNotifyResponse(0, String.format("退款单号为:{0}的退款订单未找到", request.getRefundNo()));
            }
            HJMonthCardOrder dbOrder = order.CreateEntity();

            if (request.getSuccess()) {

                dbOrder.setRefundTime(LocalDateTime.now());
                dbOrder.setOrderStatus(CarOrderStatusEnum.REFUNDED.getCode());
                orderRepository.saveEntity(dbOrder);

                logAndSave(order, "退款回调", "支付中心 ---> 退款完成,收到支付中心退款结果通知，退款结果：成功;");

            }
            else
            {
                var fail_body = JsonUtil.obj2String(request);
                dbOrder.setOrderStatus(CarOrderStatusEnum.REFUND_FAILED.getCode());
                orderRepository.saveEntity(dbOrder);

                logAndSave(order, "退款回调", String.format("支付中心 ---> 退款失败,支付中心退款报文：{0}", fail_body));

            }

            return new PayNotifyResponse(1);
        }finally {
            redisTemplate.remove(redisKey);
        }

    }

    /**
     * 月租车信息同步
     * @param order
     * @return
     */
    private BizResult createCarOrder(HJMonthCardOrder order){

        var result = new BizResult();
        HJMonthCardOrder dbOrder = order.CreateEntity();
        //月租车 信息同步
        String amount = order.getPayAmount().movePointRight(2).toString();

        String carMsg = "新增_长期车同步接口";
        List<String> requestList = new ArrayList<>() {{
            add(order.getPlateNo());
            add(DateTimeUtil.getLocalDateTimeToStr(order.getStartDate(), ""));
            add(DateTimeUtil.getLocalDateTimeToStr(order.getEndDate(), ""));
            add("1");
            add("0");//新增
            add(order.getRuleID());
            add(amount);
            add("13");
        }};
        String methodString = "AddUserInfo";
        if(order.getOrderType() == 2){
            requestList = new ArrayList<>() {{
                add(order.getPlateNo());
                add(DateTimeUtil.getLocalDateTimeToStr(order.getPayTime(), ""));
                add(DateTimeUtil.getLocalDateTimeToStr(order.getEndDate(), ""));
                add(amount);
            }};
            methodString = "RenewalLongUser";
            carMsg = "长期车续费接口";
        }
        List<String> finalRequestList = requestList;
        String finalMethodString = methodString;
        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallid());
            setMethod(finalMethodString);
            setArgs(finalRequestList);
        }});
        String msg = StringUtils.isNotEmpty(deviceRes.getMessage()) ? deviceRes.getMessage() :  "";
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            //创建订单失败，退
            logAndSave(order, order.getMobile(), String.format("%s失败：%s", carMsg, msg));
            result.setBizCode(2);
            result.setMsg(deviceRes.getMessage());
            return result;
        }

        dbOrder.setOrderStatus(CarOrderStatusEnum.WAIT_USE.getCode());
        orderRepository.saveEntity(dbOrder);
        logAndSave(order, order.getMobile(), String.format("%s成功", carMsg));
        return result;

    }

    /**
     * 删除历史订单
     * @param order
     * @param delOrder
     * @return
     */
    private BizResult deleteCarOrder(HJMonthCardOrder order, HJMonthCardOrder delOrder){

        var result = new BizResult();
        //月租车 信息同步
        String carMsg = "删除_长期车同步接口";
        String amount = "-" + order.getPayAmount().movePointRight(2).toString();
        List<String> requestList = new ArrayList<>() {{
            add(delOrder.getPlateNo());
            add(DateTimeUtil.getLocalDateTimeToStr(delOrder.getStartDate(), ""));
            add(DateTimeUtil.getLocalDateTimeToStr(delOrder.getEndDate(), ""));
            add("1");
            add("2");//删除
            add(delOrder.getRuleID());
            add(amount);
            add("13");
        }};
        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallid());
            setMethod("AddUserInfo");
            setArgs(requestList);
        }});
        String msg = StringUtils.isNotEmpty(deviceRes.getMessage()) ? deviceRes.getMessage() :  "";
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            //失败，退
            logAndSave(order, order.getMobile(), String.format("%s:失败：%s", carMsg, msg));

//            if(deviceRes.getMessage().contains("第三方接口超时")){
//                return result;
//            }
            result.setBizCode(2);
            result.setMsg(deviceRes.getMessage());
            return result;
        }

        logAndSave(order, order.getMobile(), String.format("%s成功", carMsg));
        return result;

    }


    //endregion

    /**
     * 发票 状态变更
     */
    public Boolean invoiceCenterNotify(InvoiceCenterNotifyRequest request) {

        var order = orderRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("InvoiceNo").is(request.getOrderNo()));
        if (order == null) {
            throw new BizException(0, String.format("单号为:%s的订单未找到", request.getOrderNo()));
        }

        if(order.getInvoiceStatus() != null && request.getInvoiceStatus() != null && order.getInvoiceStatus().intValue() == request.getInvoiceStatus().intValue()){
            return true;
        }
        HJMonthCardOrder dbOrder = order.CreateEntity();
        dbOrder.setInvoiceNo(request.getOrderNo());
        dbOrder.setInvoiceStatus(request.getInvoiceStatus());
        logAndSave(order, "发票中心订阅通知", "开票状态变更为：".concat(request.getInvoiceStatusStr()));
        orderRepository.saveEntity(dbOrder);

        return true;

    }

    //endregion

    //region public method
    private int create4Code() {
        Random random = new Random();
        int randomNumber = random.nextInt(9000) + 1000; // 生成1000到9999之间的随机数
        return randomNumber;
    }

    /**
     * 保存月租车购买协议授权记录
     * @param request 授权请求
     * @return 是否保存成功
     */
    public Boolean saveMonthCarAuth(SaveMonthCarAuthRequest request) {
        request.setUserId(LoginUtil.getUserId());

        // 先验证是否已授权，已授权直接返回true
        Criteria checkCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("UserID").is(request.getUserId());
        var existAuth = monthCarAuthRepository.queryOne(checkCriteria);
        if (existAuth != null) {
            return true;
        }

        var userCard = getCurrUserCard(request);
        var userInfo = getCurrUser(request);

        HJMonthCarAgreementAuth entity = new HJMonthCarAgreementAuth();
        entity = entity.CreateEntity(true);
        entity.setMallid(request.getMallID());
        entity.setUserID(request.getUserId());
        entity.setAuthTime(LocalDateTime.now());
        entity.setNickName(request.getNickName());
        if (userCard != null) {
            entity.setMobile(userCard.getMobile());
            entity.setCardNo(userCard.getCardNo());
            entity.setNickName(userInfo.getNickName());
        }

        monthCarAuthRepository.saveEntity(entity);
        return true;
    }

    /**
     * 查询当前用户是否已完成月租车购买协议授权
     * @param request 请求参数
     * @return true=已授权, false=未授权
     */
    public Boolean checkMonthCarAuth(BaseUserIdRequest request) {
        request.setUserId(LoginUtil.getUserId());
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("UserID").is(request.getUserId());
        var auth = monthCarAuthRepository.queryOne(criteria);
        return auth != null;
    }

    private void logAndSave(HJMonthCardOrder orderInfo, String operatorName, String logMessage) {
        var log = new ConciseOperateLog(
                orderInfo.getUserID() == null ? 0 : orderInfo.getUserID(),
                operatorName,
                LocalDateTime.now(),
                logMessage
        );
        operateLogRepository.save(orderInfo.getMallid(), orderInfo.getOrderNo(), HJMonthCardOrder.class.getName(), log);
    }
    //endregion


}




