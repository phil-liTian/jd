package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.DeviceOrderStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.LeaseDeviceTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.LeaseOrderStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceOrderPayStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.hj.HJLeaseSuccessNotify;
import com.jd.mallcoo.custom.contract.request.hjLease.*;
import com.jd.mallcoo.custom.contract.response.hjLease.*;
import com.jd.mallcoo.custom.core.client.custom.CustomClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.LeaseItemModel;
import com.jd.mallcoo.custom.core.client.custom.dto.LeaseItemsByUIDRequest;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.lease.HJLeaseDeductionRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.lease.HJLeaseItemRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.lease.HJLeaseOrderMsgTaskRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.lease.HJLeaseOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.lease.HJLeaseOrderTaskRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceReceiveItemInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceReceiveOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple3;
import reactor.util.function.Tuples;

import java.math.BigDecimal;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

@Service
@Component
public class HJLeaseService extends ServiceBase {
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private HJLeaseItemRepository leaseItemRepository;
    @Autowired
    private HJLeaseOrderRepository leaseOrderRepository;
    @Autowired
    private HJLeaseDeductionRecordRepository leaseDeductionRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;

    @Autowired
    private HJLeaseOrderMsgTaskRepository orderMsgTaskRepository;
    @Autowired
    private HJLeaseOrderTaskRepository orderTaskRepository;

    public GetLeaseItemResponse getLeaseItemDetail(GetLeaseItemRequest request){

        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getDeviceNo())){
            throw new BizException(CodeEnum.FAIL.getCode(), "参数异常");
        }
        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetDeviceStatus");
            setArgs(new ArrayList<>() {{
                add(request.getDeviceNo());
            }});
        }});
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            throw new BizException(deviceRes.getCode(), deviceRes.getMessage());
        }
        var deviceStatusRes = deviceRes.getFormatData(GetDeviceStatusRes.class);
        if(deviceStatusRes != null ){
            //根据设备类型，查设备信息
            Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DeviceType").is(Integer.valueOf(deviceStatusRes.getDeviceType()));
            HJLeaseItem leaseItem = leaseItemRepository.queryOne(whereCriteria);
            if(leaseItem != null){
                var leaseResult = ModelConverterUtil.toVo(leaseItem, GetLeaseItemResponse.class);
                if(deviceStatusRes.getDeviceType() != null && deviceStatusRes.getDeviceType().equals("4") && !CollectionUtils.isEmpty(leaseResult.getServiceChargeList())){
                    for (var chargeModel : leaseResult.getServiceChargeList()) {
                        switch (chargeModel.getLockerType()){
                            case 1:
                                chargeModel.setLockerCount(Integer.valueOf(deviceStatusRes.getLargeCountCanUse()));
                                break;
                            case 2:
                                chargeModel.setLockerCount(Integer.valueOf(deviceStatusRes.getMediumCountCanUse()));
                                break;
                            case 3:
                                chargeModel.setLockerCount(Integer.valueOf(deviceStatusRes.getSmallCountCanUse()));
                                break;
                        }
                    }
                }
                leaseResult.setDeviceCanUseNumber(deviceStatusRes.getDeviceCanUseNumber());
                leaseResult.setAreaNo(deviceStatusRes.getAreaNo());
                leaseResult.setAreaName(deviceStatusRes.getAreaName());
                return leaseResult;
            }
        }

        //region test
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJLeaseItem leaseItem = leaseItemRepository.queryOne(whereCriteria);
        if(leaseItem != null){
            var leaseResult = ModelConverterUtil.toVo(leaseItem, GetLeaseItemResponse.class);
            return leaseResult;
        }
        //endregion test

        throw new BizException(0, "未查到设备信息");

    }


    public GetCabinetInfoModel getCabinetInfo(GetLeaseItemRequest request){
        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getDeviceNo())){
            throw new BizException(CodeEnum.FAIL.getCode(), "参数异常");
        }
        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetDeviceStatus");
            setArgs(new ArrayList<>() {{
                add(request.getDeviceNo());
            }});
        }});
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            throw new BizException(deviceRes.getCode(), deviceRes.getMessage());
        }
        var deviceStatusRes = deviceRes.getFormatData(GetCabinetInfoModel.class);
        if(deviceStatusRes != null ){
            return deviceStatusRes;
        }
        throw new BizException(0, "查询失败");
    }


    public LeaseItemResponse leaseItem(LeaseItemRequest request){
        LeaseItemResponse result = new LeaseItemResponse();

        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getDeviceNo()) || request.getDeviceType() == null || request.getDeviceType() <= 0){
            throw new BizException(-2, "参数异常");
        }
        if(request.getDeviceType().intValue() == 4){
            if(request.getCabinetType() == null || request.getCabinetType() <= 0){
                throw new BizException(-2, "储物柜参数异常");
            }
        }
        request.setUserId(LoginUtil.getUserId());
        if((request.getUserId() == null || request.getUserId() == 0) && (StringUtils.isEmpty(request.getUuid()) || request.getUuid().equals("undefined"))){
            throw new BizException(-2, "参数异常");
        }

        String redisKey = String.format("HJ_Lease:%d_%d_%s", request.getMallID(), request.getUserId(), request.getDeviceNo());
        if(request.getUserId() == null || request.getUserId() == 0){
            redisKey = String.format("HJ_Lease:%d_%s_%s", request.getMallID(), request.getUuid(), request.getDeviceNo());
        }
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 3000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }

        try{
            //查询会员，有会员才可以租借
            var userCard = getMallcard(request, true);

            //region 查询是否有【待支付押金】【待支付使用费】的订单
            List<Integer> orderStatusList = new ArrayList<>(){{
                add(LeaseOrderStatusEnum.WAIT_PAY.getCode());
                add(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode());
                add(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                add(LeaseOrderStatusEnum.WAIT_REMAND.getCode());
                add(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
                add(LeaseOrderStatusEnum.UF_PAYING.getCode());
                add(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode());
            }};
            List<Integer> deviceTypeList = new ArrayList<>(){{
               add(LeaseDeviceTypeEnum.CAR.getCode());
               add(LeaseDeviceTypeEnum.WHEELCHAIR.getCode());
               add(LeaseDeviceTypeEnum.UMBRELLA.getCode());
            }};

            Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderStatus").in(orderStatusList).and("DeviceType").in(deviceTypeList);

            if(request.getUserId() == null || request.getUserId() == 0){
                Criteria uuidCriteria = Criteria.where("UUID").is(request.getUuid());
                orderCriteria.andOperator(uuidCriteria).orOperator(Criteria.where("UserID").is(null), Criteria.where("UserID").is(0));
            }else{
                Criteria userCriteria = Criteria.where("UserID").is(LoginUtil.getUserId());
                orderCriteria.andOperator(userCriteria);
            }
            var orders = leaseOrderRepository.query(orderCriteria);
            if (!CollectionUtils.isEmpty(orders)) {
                throw new BizException(10000, "有未支付完成的订单，请先支付");
            }
            //endregion

            //region 查询物品
            Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DeviceType").is(request.getDeviceType()).and("Status").is(1);
            var leaseItem = leaseItemRepository.queryOne(whereCriteria);
            if(leaseItem == null){
                throw new BizException(0, "租借物品状态异常");
            }
            //endregion


            //region 校验是否可以创建 订单
            var checkRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("CheckCabinetCreateOrder");
                setArgs(new ArrayList<>() {{
                    add(request.getDeviceNo());
                    add(request.getDeviceType() == null ? "" : request.getDeviceType() .toString());
                    add(request.getCabinetType() == null || request.getCabinetType() == 0 ? "" : request.getCabinetType() .toString());
                }});
            }});
            if (checkRes.getCode() != 1 || checkRes.getData() == null){
                throw new BizException(0, StringUtils.isNotEmpty(checkRes.getMessage()) ? checkRes.getMessage() :  "租借物品状态异常");
            }
            var checkResData = checkRes.getFormatData(CheckCabinetCreateOrderRes.class);
            if(checkResData == null || checkResData.getResultStatus() == null){
                throw new BizException(0, "租借物品状态异常");
            }
            if(!checkResData.getResultStatus()){
                throw new BizException(0, StringUtils.isNotEmpty(checkResData.getFailReason()) ? checkResData.getFailReason() : "租借物品状态异常");
            }
            //endregion



            //region 创建订单
            HJLeaseOrder orderEntity = HJLeaseOrder.CreateEntity(HJLeaseOrder.class);
            var orderNo = autoIncrementedStringRepository.getNextCode("ZJ"+request.getMallID(), request.getMallID(), "HJLeaseOrder", "OrderNo", 0L, "00000000");
//            List<ConciseOperateLog> logs = new ArrayList<>();
            orderEntity.setMallid(request.getMallID());
            orderEntity.setOrderNo(orderNo);
            orderEntity.setItemTitle(leaseItem.getTitle());
            orderEntity.setDeviceType(request.getDeviceType());
            orderEntity.setSubDeviceType(request.getCabinetType());
            orderEntity.setDeviceNo(request.getDeviceNo());
            orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY.getCode());//默认待支付押金
            orderEntity.setReturnType(leaseItem.getReturnType());//归还方式
            orderEntity.setServiceType(leaseItem.getServiceType());
            orderEntity.setServiceChargeList(leaseItem.getServiceChargeList());

            if(request.getUserId() != null && request.getUserId() > 0){
                orderEntity.setUserID(request.getUserId());
            }
            if(userCard != null){
                var log = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户创建租借订单");
                operateLogRepository.save(request.getMallID(), orderNo, HJLeaseOrder.class.getName(), log);
//                logs.add(log);
                orderEntity.setUserID(userCard.getUID());
                orderEntity.setCardNo(userCard.getCardNo());
                orderEntity.setMobile(userCard.getMobile());
                //新增用户当前 卡级信息
                orderEntity.setCardTitle(userCard.getCardTitle());
                orderEntity.setCardTypeID(userCard.getCardTypeID());
                orderEntity.setCardLevel(userCard.getCardLevel());
            }else{
                var log = new ConciseOperateLog(0, "", LocalDateTime.now(), "用户创建租借订单");
                operateLogRepository.save(request.getMallID(), orderNo, HJLeaseOrder.class.getName(), log);
//                logs.add(log);
                orderEntity.setUuid(request.getUuid());
            }
            //endregion

            //region 无需归还 订单
            if(leaseItem.getReturnType().equals(0)){
                //无需归还
                orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode());
                orderEntity.setCreatePaymentTime(LocalDateTime.now());
                if(leaseItem.getServiceType().equals(0) && !CollectionUtils.isEmpty(leaseItem.getServiceChargeList())){
                    String ufOrderNo = String.format("U%s",orderNo);
                    orderEntity.setUfOrderNo(ufOrderNo);

                    //按次收费
                    ServiceChargeConfig serviceChargeConfigModel = leaseItem.getServiceChargeList().get(0);
                    orderEntity.setUfPayAmount(serviceChargeConfigModel.getAmount());
                    orderEntity.setUfOrderAmount(serviceChargeConfigModel.getAmount());

                    //region 选择使用会员抵扣 计算卡级优惠 已注释
//                    if(userCard != null && request.isHasMemberDiscount() && !CollectionUtils.isEmpty(serviceChargeConfigModel.getServiceAmountConfigs())){
//                        //开启会员限制
//                        if(leaseItem.isAllowMemberLimit() && leaseItem.getCumulativeDays() > 0 && leaseItem.getMemberLimit() > 0){
//                            LocalDateTime nowDate = LocalDateTime.now();
//                            LocalDateTime startDate = nowDate.plusDays(-leaseItem.getCumulativeDays());
//                            //查询 抵扣优惠次数
//                            Criteria memberDiscountCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(userCard.getUID()).and("DeviceType").is(request.getDeviceType())
//                                    .and("HasMemberDiscount").is(true).and("OrderStatus").in(LeaseOrderStatusEnum.SUCCESS.getCode(), LeaseOrderStatusEnum.WAIT_LEND.getCode(),
//                                            LeaseOrderStatusEnum.WAIT_REMAND.getCode(), LeaseOrderStatusEnum.WAIT_UF_PAY.getCode(), LeaseOrderStatusEnum.REFUNDING.getCode(),
//                                            LeaseOrderStatusEnum.REFUND_FAILED.getCode(), LeaseOrderStatusEnum.LOSS.getCode()).and("CreateTime").gte(startDate).lte(nowDate);
//
//                            Long memberDiscountCount = leaseOrderRepository.count(memberDiscountCriteria);
//                            if(memberDiscountCount < leaseItem.getMemberLimit()){
//                                //可用抵扣 //查询抵扣金额
//                                CardServiceAmountConfig cardServiceAmountConfig = serviceChargeConfigModel.getServiceAmountConfigs().stream()
//                                        .filter(x -> x.getCardTypeID().equals(userCard.getCardTypeID().longValue())).findFirst().orElse(null);// x.isAllowMemberDeduction() &&
//                                if(cardServiceAmountConfig != null){
//                                    orderEntity.setDiscountAmount(cardServiceAmountConfig.getAmount());
//                                    orderEntity.setHasMemberDiscount(true);
//                                    BigDecimal payAmount = serviceChargeConfigModel.getAmount().subtract(cardServiceAmountConfig.getAmount());
//                                    if(payAmount.compareTo(new BigDecimal("0")) <= 0){
//                                        orderEntity.setUfPayAmount(new BigDecimal("0"));
//                                    }else {
//                                        orderEntity.setUfPayAmount(payAmount);
//                                    }
//                                }
//                            }
//                        }else{
//                            //查询抵扣金额
//                            CardServiceAmountConfig cardServiceAmountConfig = serviceChargeConfigModel.getServiceAmountConfigs().stream()
//                                    .filter(x -> x.getCardTypeID().equals(userCard.getCardTypeID().longValue())).findFirst().orElse(null);// x.isAllowMemberDeduction() &&
//                            if(cardServiceAmountConfig != null){
//                                orderEntity.setDiscountAmount(cardServiceAmountConfig.getAmount());
//                                orderEntity.setHasMemberDiscount(true);
//                                BigDecimal payAmount = serviceChargeConfigModel.getAmount().subtract(cardServiceAmountConfig.getAmount());
//                                if(payAmount.compareTo(new BigDecimal("0")) <= 0){
//                                    orderEntity.setUfPayAmount(new BigDecimal("0"));
//                                }else {
//                                    orderEntity.setUfPayAmount(payAmount);
//                                }
//                            }
//                        }
//                        //todo 记录抵扣会员权益
//                        if(orderEntity.isHasMemberDiscount()){
//                            HJLeaseDeductionRecord record = HJLeaseDeductionRecord.CreateEntity(HJLeaseDeductionRecord.class);
////                            record.setOrderID(order.getId());
//                            record.setOrderNo(orderEntity.getOrderNo());
//                            record.setUserID(request.getUserId());
//                            record.setType(2);
//                            record.setAmount(orderEntity.getDiscountAmount());
//                            record.setTimeMinute(orderEntity.getDiscountDuration());
//                            record.setStatus(1);
//                            ConciseOperateLog log = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户权益扣减");
//                            operateLogRepository.save(request.getMallID(), orderNo, HJLeaseOrder.class.getName(), log);
//                            List<ConciseOperateLog> logList = new ArrayList<>(){{
//                                add(log);
//                            }};
//                            record.setLogs(logList);
//                            leaseDeductionRepository.saveEntity(record);
//                        }
//                    }
                    //endregion

                    //region 积分抵扣 是否使用积分抵扣  已注释
//                    if(userCard != null && request.getUseBonus() != null && request.getUseBonus().doubleValue() > 0 && leaseItem.isAllowDeductionPoints()) {
//                        if(request.getUseBonus().doubleValue() > userCard.getBonus()){
//                            throw new BizException(0, "会员可使用积分不足");
//                        }
//                        if(leaseItem.getDeductionBonus() != null && leaseItem.getDeductionAmount() != null &&
//                                leaseItem.getDeductionBonus().intValue() > 0 && leaseItem.getDeductionAmount().compareTo(new BigDecimal("0")) > 0){
//                            if(request.getUseBonus().intValue() % leaseItem.getDeductionBonus().intValue() != 0){
//                                throw new BizException(0, "租借使用积分抵扣比例异常");
//                            }
//                            //计算 积分抵扣金额 实际支付 使用费
//                            int multiple = request.getUseBonus().intValue() / leaseItem.getDeductionBonus().intValue();
//                            BigDecimal dAmount = leaseItem.getDeductionAmount().multiply(new BigDecimal(multiple));
//                            BigDecimal payAmount = orderEntity.getUfPayAmount().subtract(dAmount);
//                            if(payAmount.compareTo(new BigDecimal("0")) <= 0){
//                                orderEntity.setBonusDeductionAmount(orderEntity.getUfPayAmount());
//                                orderEntity.setUfPayAmount(new BigDecimal("0"));
//                            }else {
//                                orderEntity.setBonusDeductionAmount(dAmount);
//                                orderEntity.setUfPayAmount(payAmount);
//                            }
//
//                            //region 抵扣积分
//                            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
//                            String reduceFeeMsg = "";
//
//                            BonusPostRequest bonusPost = new BonusPostRequest();
//                            bonusPost.setBonus(-request.getUseBonus());
//                            bonusPost.setBonusAction(2000);
//                            bonusPost.setBonusTime(LocalDateTime.now());
//                            bonusPost.setCreatorID(userCard.getUID());
//                            bonusPost.setMallID(request.getMallID());
//                            bonusPost.setReason("租借-积分抵扣");
//                            bonusPost.setUserID(userCard.getUID());
//                            bonusPost.setCost(0);
//                            bonusPost.setPwd("");
//                            bonusPost.setRefID(orderEntity.getMallid() + "_" + userCard.getUID() + "_" + orderEntity.getUfOrderNo());
//
//                            orderEntity.setBonusRefID(bonusPost.getRefID());
//
//                            try {
//                                var log = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户发起积分扣减");
//                                operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log);
//                                logs.add(log);
//                                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
//                                if (bonusResult.getCode() != 1) {
//                                    reduceFeeStatus = ReduceFeeStatusEnum.Failed;
//                                    reduceFeeMsg = bonusResult.getMessage();
//                                }
//                            } catch (Exception ex) {
//                                reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
//                                reduceFeeMsg = ex.getMessage();
//                            }
//                            if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
//                                orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());//积分抵扣失败
//                                ConciseOperateLog log = new ConciseOperateLog(orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "积分抵扣失败".concat(reduceFeeMsg));
//                                operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log);
//                                logs.add(log);
//                                orderEntity.setLogs(logs);
//                                orderEntity.setBonusStatus(-1);
//
//                                leaseOrderRepository.saveEntity(orderEntity);
//                                throw new BizException(0, "积分抵扣失败");
//                            }
//                            //endregion
//                            orderEntity.setBonusStatus(1);
//                            var log1 = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "积分扣减成功");
//                            operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log1);
//                            logs.add(log1);
//
//                            //todo 记录抵扣 积分
//                            HJLeaseDeductionRecord record = HJLeaseDeductionRecord.CreateEntity(HJLeaseDeductionRecord.class);
//                            record.setOrderNo(orderEntity.getOrderNo());
//                            record.setUserID(request.getUserId());
//                            record.setType(1);
//                            record.setDeductionAmount(orderEntity.getBonusDeductionAmount());
//                            record.setDeductionBonus(orderEntity.getUfPayBonus());
//                            record.setRefID(orderEntity.getBonusRefID());
//                            record.setStatus(1);
//                            ConciseOperateLog log2 = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户积分扣减");
//                            List<ConciseOperateLog> logList = new ArrayList<>(){{
//                                add(log2);
//                            }};
//                            record.setLogs(logList);
//                            leaseDeductionRepository.saveEntity(record);
//                        }
//                    }
                    //endregion

                    //region 使用费 0元 单
                    if(orderEntity.getUfPayAmount().compareTo(new BigDecimal("0")) == 0){
                        //支付成功， 创建 物联网订单 //创建物联网 订单 + 开锁
                        var log1 = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "使用费0元，用户创建物联网订单");
                        operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log1);

                        //0元单 待出借
                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                        //region 创建订单
                        var createOrderRes = createDeviceOrder(orderEntity);
//                        logs.addAll(createOrderRes.getT2());

                        if(createOrderRes.getT3() == DeviceOrderStatusEnum.FAIL.getCode()){
//                            orderEntity.setLogs(logs);
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                            boolean refundRes = autoRefundBonus(orderEntity, false);

                            throw new BizException(0, String.format("创建订单失败"));
                        }
                        if(createOrderRes.getT3() == DeviceOrderStatusEnum.TIME_OUT.getCode()){
                            //超时 异常订单  //标记异常
//                            orderEntity.setLogs(logs);
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());
                            leaseOrderRepository.saveEntity(orderEntity);
                            throw new BizException(0, String.format("创建订单超时"));
                        }

                        var deviceResData = createOrderRes.getT1();
                        orderEntity.setRefOrderNo(deviceResData.getOrderNo());
                        orderEntity.setSubDeviceNo(deviceResData.getSubDeviceNo());
                        orderEntity.setCabinetNo(deviceResData.getCabinetNo());
                        orderEntity.setLeaseAddress(deviceResData.getBorrowAreaName());
                        orderEntity.setRemandAddress(deviceResData.getReturnAreaName());

                        if(StringUtils.isNotEmpty(deviceResData.getStartTime())){
                            var sTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getStartTime(), "");
                            orderEntity.setStartTime(sTime);
                        }
                        orderEntity.setDeviceNo(deviceResData.getDeviceNo());
                        if(StringUtils.isNotEmpty(deviceResData.getEndTime())){
                            var eTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getEndTime(), "");
                            orderEntity.setEndTime(eTime);
                        }
                        orderEntity.setUseMinutes(deviceResData.getUseMinutes() != null ? deviceResData.getUseMinutes().longValue() : 0);

                        if(createOrderRes.getT3() == 3){
                            //待查询
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                            leaseOrderRepository.saveEntity(orderEntity);

                            result.setOrderNo(orderEntity.getOrderNo());
                            result.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                            return result;
                        }

                        //endregion

                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
//                        orderEntity.setLogs(logs);
                        leaseOrderRepository.saveEntity(orderEntity);

                        result.setOrderNo(orderEntity.getOrderNo());
                        result.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                        return result;
                    }
                    //endregion

                    //region 待支付使用费，先创建使用费支付单  已注释
//                    var log2 = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "用户创建租借待支付使用费订单");
//                    operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log2);
//
//                    logs.add(log2);
//                    var payResult = clientPay
//                            .createOrder(new PayOrderRequest(ufOrderNo,
//                                    orderEntity.getUfPayAmount(), orderEntity.getMallid(),
//                                    String.format("租借-使用费-%s", orderEntity.getItemTitle()).concat(ufOrderNo),
//                                    orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(),
//                                    15,
//                                    37, //支付类型 定制租借
//                                    request.getCallbackUrl() + orderNo));
//                    if (payResult.getCode() == 1) {
//
//                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode());
//                        orderEntity.setUfPayOrderID(payResult.getData().PayOrderId);
//                        orderEntity.setUfPaymentPlatformTradeNo(payResult.getData().TransactionId);
//                        var operateLog = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "用户创建使用费支付订单成功");
//                        logs.add(operateLog);
//                        operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), operateLog);
//
//                        orderEntity.setLogs(logs);
//                        leaseOrderRepository.saveEntity(orderEntity);
//
//                        result.setOrderNo(orderEntity.getOrderNo());
//                        result.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode());
//                        result.setPayOrderID(orderEntity.getUfPayOrderID());
//                        return result;
//
//                    }
//
//                    //创建支付单失败
//                    var operateLog = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), String.format("用户创建使用费支付订单失败：%s", payResult.getMessage()));
//                    operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), operateLog);
//                    logs.add(operateLog);
//
//                    orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
//                    orderEntity.setLogs(logs);
//                    boolean bonusRefund = autoRefundBonus(orderEntity, false);
//
//                    throw new BizException(0, payResult.getMessage());
                    //endregion

                    orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode());
                    orderEntity.setCreatePaymentTime(LocalDateTime.now());
                    leaseOrderRepository.saveEntity(orderEntity);

                    result.setOrderNo(orderEntity.getOrderNo());
                    result.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode());
                    return result;


                }
            }
            //endregion

            //region 需归还 创建 押金 支付单
            if(leaseItem.getReturnType().equals(1)){
                orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY.getCode());
                if(!CollectionUtils.isEmpty(leaseItem.getDepositAmountConfigs())){
                    CardDepositAmountConfig amountConfig = leaseItem.getDepositAmountConfigs().stream().filter(x -> x.getCardTypeID().equals(0L)).findFirst().orElse(null);
                    if(amountConfig != null){
                        orderEntity.setPayAmount(amountConfig.getAmount());
                    }

                    if(userCard != null){
                        CardDepositAmountConfig memberAmountConfig = leaseItem.getDepositAmountConfigs().stream().filter(x -> x.getCardTypeID().equals(userCard.getCardTypeID().longValue())).findFirst().orElse(null);
                        if(memberAmountConfig != null){
                            orderEntity.setPayAmount(memberAmountConfig.getAmount());
                        }
                    }
                    //region 押金0元
                    if(orderEntity.getPayAmount().compareTo(new BigDecimal("0")) == 0){
                        var log = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "用户创建物联网订单");
//                        logs.add(log);
                        operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log);

                        //0押金 待出借
                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());

                        //region 创建订单
                        var createOrderRes = createDeviceOrder(orderEntity);
//                        logs.addAll(createOrderRes.getT2());
                        if(createOrderRes.getT3() == 0){
//                            orderEntity.setLogs(logs);
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                            leaseOrderRepository.saveEntity(orderEntity);

                            throw new BizException(0, String.format("创建订单失败"));
                        }
                        if(createOrderRes.getT3() == 4){
                            //超时 异常订单  //标记异常
//                            orderEntity.setLogs(logs);
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());
                            leaseOrderRepository.saveEntity(orderEntity);
                            throw new BizException(0, String.format("创建订单超时"));
                        }

                        //成功
                        var deviceResData = createOrderRes.getT1();
                        //endregion

                        orderEntity.setRefOrderNo(deviceResData.getOrderNo());
                        orderEntity.setSubDeviceNo(deviceResData.getSubDeviceNo());
                        orderEntity.setCabinetNo(deviceResData.getCabinetNo());
                        orderEntity.setLeaseAddress(deviceResData.getBorrowAreaName());
                        orderEntity.setRemandAddress(deviceResData.getReturnAreaName());

                        if(StringUtils.isNotEmpty(deviceResData.getStartTime())){
                            var sTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getStartTime(), "");
                            orderEntity.setStartTime(sTime);
                        }
                        orderEntity.setDeviceNo(deviceResData.getDeviceNo());
                        if(StringUtils.isNotEmpty(deviceResData.getEndTime())){
                            var eTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getEndTime(), "");
                            orderEntity.setEndTime(eTime);
                        }
                        orderEntity.setUseMinutes(deviceResData.getUseMinutes() != null ? deviceResData.getUseMinutes().longValue() : 0);

                        if(deviceResData.getOrderStatus() == 3){
                            //待查询
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                            leaseOrderRepository.saveEntity(orderEntity);

                            result.setOrderNo(orderEntity.getOrderNo());
                            result.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                            return result;
                        }

                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_REMAND.getCode());
//                        orderEntity.setLogs(logs);
                        leaseOrderRepository.saveEntity(orderEntity);

                        result.setOrderNo(orderEntity.getOrderNo());
                        result.setOrderStatus(LeaseOrderStatusEnum.WAIT_REMAND.getCode());
                        return result;

                    }
                    //endregion

                    //region 创建 押金支付单
                    orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY.getCode());
                    orderEntity.setCreatePaymentTime(LocalDateTime.now());
                    var log = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "用户创建押金支付订单");
//                    logs.add(log);
                    operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log);

                    var payResult = clientPay
                            .createOrder(new PayOrderRequest(orderNo,
                                    orderEntity.getPayAmount(), orderEntity.getMallid(),
                                    String.format("租借-押金-%s", orderEntity.getItemTitle()).concat(orderNo),
                                    orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(),
                                    15,
                                    37, //支付类型
                                    request.getCallbackUrl() + orderNo));
                    if (payResult.getCode() == 1) {

                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY.getCode());
                        orderEntity.setPayOrderID(payResult.getData().PayOrderId);
                        orderEntity.setPaymentPlatformTradeNo(payResult.getData().TransactionId);
                        var log4 = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "用户创建押金支付订单成功");
//                        logs.add(log4);
                        operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log4);

//                        orderEntity.setLogs(logs);
                        leaseOrderRepository.saveEntity(orderEntity);

                        result.setOrderNo(orderEntity.getOrderNo());
                        result.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY.getCode());
                        result.setPayOrderID(orderEntity.getPayOrderID());
                        return result;

                    }

                    //创建支付单失败
                    var log5 = new ConciseOperateLog(orderEntity.getUserID() == null ? 0 : orderEntity.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), String.format("用户创建押金支付订单失败：%s", payResult.getMessage()));
//                    logs.add(log5);
                    operateLogRepository.save(request.getMallID(), orderEntity.getOrderNo(), HJLeaseOrder.class.getName(), log5);

                    orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
//                    orderEntity.setLogs(logs);
                    leaseOrderRepository.saveEntity(orderEntity);

                    throw new BizException(0, payResult.getMessage());
                    //endregion

                }

            }
            //endregion
            throw new BizException(0, "租借操作异常");

        }finally {
            redisTemplate.remove(redisKey);
        }
    }


    /**
     * 储物柜开锁
     * @param request
     * @return
     */
    public Integer openCabinet(OpenCabinetRequest request){
        request.setUserId(LoginUtil.getUserId());
        if(request.getMallID() <= 0 || (StringUtils.isEmpty(request.getUuid()) && request.getUserId() == 0)){
            throw new BizException(0, "参数异常");
        }
        Criteria whereOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getOrderNo());
        HJLeaseOrder order = leaseOrderRepository.queryOne(whereOrder);
        if(order == null){
            throw new BizException(0, "订单异常");
        }
        boolean isMy = false;
        if(order.getUuid() != null && request.getUuid() != null && order.getUuid().equals(request.getUuid())){
            isMy = true;
        }
        if(request.getUserId() != null && order.getUserID() != null && request.getUserId() > 0 && request.getUserId().equals(order.getUserID())){
            isMy = true;
        }
        if(!isMy){
            throw new BizException(0, "订单信息未查到");
        }

        HJLeaseOrder orderEntity = order.CreateEntity();
//        List<ConciseOperateLog> logs = order.getLogs();

        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallid());
            setMethod("DeviceOpen"); //储物柜开锁
            setArgs(new ArrayList<>() {{
                add(order.getDeviceNo());
                add(order.getSubDeviceNo());
                add(order.getDeviceType() == null ? "" : order.getDeviceType().toString());
                add(order.getRefOrderNo());
                add(request.getOpenType() == null ? "" : request.getOpenType().toString());
            }});
        }});
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            var log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("用户开启储物柜失败：%s", deviceRes.getMessage()));
//            logs.add(log);
            operateLogRepository.save(request.getMallID(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

//            orderEntity.setLogs(logs);
            leaseOrderRepository.saveEntity(orderEntity);
            throw new BizException(0, "开锁失败");
        }
        var deviceResData = deviceRes.getFormatData(OpenDeviceRes.class);
        if(deviceResData == null || deviceResData.getOpenStatus() == null || deviceResData.getOpenStatus() == 0){
            //开锁失败
            var log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "用户开启储物柜失败");
//            logs.add(log);
            operateLogRepository.save(request.getMallID(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

//            orderEntity.setLogs(logs);
            leaseOrderRepository.saveEntity(orderEntity);
            throw new BizException(0, "开锁失败");
        }

        var log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "用户开启储物柜成功");
        operateLogRepository.save(request.getMallID(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

        return deviceResData.getOpenStatus();

    }


    /**
     * 雨伞归还
     */
    public Boolean returnUmbrella(ReturnUmbrellaRequest request){
        request.setUserId(LoginUtil.getUserId());
        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getOrderNo()) || (StringUtils.isEmpty(request.getUuid()) && request.getUserId() == 0)){
            throw new BizException(0, "参数异常");
        }

        Criteria whereOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getOrderNo());
        HJLeaseOrder order = leaseOrderRepository.queryOne(whereOrder);
        if(order == null){
            throw new BizException(0, "订单异常");
        }
        boolean isMy = false;
        if(order.getUuid() != null && request.getUuid() != null && order.getUuid().equals(request.getUuid())){
            isMy = true;
        }
        if(request.getUserId() != null && order.getUserID() != null && request.getUserId() > 0 && request.getUserId().equals(order.getUserID())){
            isMy = true;
        }
        if(!isMy){
            throw new BizException(0, "订单信息未查到");
        }
        HJLeaseOrder orderEntity = order.CreateEntity();
//        List<ConciseOperateLog> logs = order.getLogs();

        var umbrellaRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallid());
            setMethod("ReturnUmbrella"); //雨伞归还开锁
            setArgs(new ArrayList<>() {{
                add(order.getOrderNo());
            }});
        }});
        if (umbrellaRes.getCode() != 1 || umbrellaRes.getData() == null){
            var log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("用户雨伞开锁失败：%s", umbrellaRes.getMessage()));
//            logs.add(log);
            operateLogRepository.save(request.getMallID(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

//            orderEntity.setLogs(logs);
            leaseOrderRepository.saveEntity(orderEntity);
            throw new BizException(0, "开锁失败");
        }
        var umbrellaResData = umbrellaRes.getFormatData(CheckCabinetCreateOrderRes.class);
        if(umbrellaResData == null || umbrellaResData.getResultStatus() == null){
            var log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "用户雨伞开锁失败");
//            logs.add(log);
            operateLogRepository.save(request.getMallID(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

//            orderEntity.setLogs(logs);
            leaseOrderRepository.saveEntity(orderEntity);
            throw new BizException(0, "雨伞开锁异常");
        }
        if(!umbrellaResData.getResultStatus()){
            var msg = StringUtils.isNotEmpty(umbrellaResData.getFailReason()) ? umbrellaResData.getFailReason() : "雨伞开锁异常";
            var log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), msg);
//            logs.add(log);
            operateLogRepository.save(request.getMallID(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

//            orderEntity.setLogs(logs);
            leaseOrderRepository.saveEntity(orderEntity);

            throw new BizException(0, msg);
        }

        return umbrellaResData.getResultStatus();

    }



    /**
     * 根据设备类型获取某区域的设备可用情况
     */
    public List<CanUseNumberRes> canUseNumber(BaseUserIdRequest request){
        if(request.getMallID() <= 0){
            throw new BizException(0, "参数异常");
        }

        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("CanUseNumber");
            setArgs(new ArrayList<>() {{
                add("");
            }});
        }});
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            throw new BizException(0, StringUtils.isNotEmpty(deviceRes.getMessage()) ? deviceRes.getMessage() : "未查询到相关设备配置");
        }
        var numberResData = deviceRes.getFormatDataList(CanUseNumberRes.class);
        if(numberResData == null ){
            throw new BizException(0, "查询失败");
        }
        return numberResData;

    }

    /**
     * 获取区域设备列表
     */
    public List<GetDeviceStatusRes> getDeviceList(GetDeviceListRequest request){
        if(request.getMallID() <= 0){
            throw new BizException(0, "参数异常");
        }
        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetDeviceList");
            setArgs(new ArrayList<>() {{
                add(String.valueOf(request.getPageIndex()));
                add(String.valueOf(request.getPageSize()));
                add(StringUtils.isEmpty(request.getAreaNo()) ? "" : request.getAreaNo());
            }});
        }});
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            throw new BizException(0, StringUtils.isNotEmpty(deviceRes.getMessage()) ? deviceRes.getMessage() : "未查询到相关设备信息");
        }
        var deviceResData = deviceRes.getFormatDataList(GetDeviceStatusRes.class);
        if(deviceResData == null ){
            throw new BizException(0, "查询失败");
        }
        return deviceResData;

    }


    /**
     * 根据设备类型获取某区域的设备可用情况
     */
    public List<GetAreaDevicesRes> getAreaDevices(GetAreaDevicesRequest request){
        if(request.getMallID() <= 0){
            throw new BizException(0, "参数异常");
        }

        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetAreaDevices");
            setArgs(new ArrayList<>() {{
                add(request.getDeviceType() == null ? "" : request.getDeviceType().toString());
            }});
        }});
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            throw new BizException(0, StringUtils.isNotEmpty(deviceRes.getMessage()) ? deviceRes.getMessage() : "未查询到相关设备信息");
        }
        var deviceResData = deviceRes.getFormatDataList(GetAreaDevicesRes.class);
        if(deviceResData == null ){
            throw new BizException(0, "查询失败");
        }
        return deviceResData;

    }




    public Long orderCount(GetLeaseOrderCountRequest request){
        if(request.getMallID() <= 0 || (request.getUserId() <= 0 && StringUtils.isEmpty(request.getUuid()))){
            throw new BizException(0, "参数异常");
        }
        List<Integer> orderStatusList = new ArrayList<>(){{
            add(LeaseOrderStatusEnum.WAIT_PAY.getCode());
            add(LeaseOrderStatusEnum.WAIT_LEND.getCode());
            add(LeaseOrderStatusEnum.WAIT_REMAND.getCode());
            add(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
        }};
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("OrderStatus").in(orderStatusList);
        if(request.getUserId() <= 0){
            whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UUID").is(request.getUuid()).and("OrderStatus").in(orderStatusList)
                    .orOperator(Criteria.where("UserID").is(null), Criteria.where("UserID").is(0));
        }
        Long count = leaseOrderRepository.count(whereCriteria);
        return count;
    }

    public Pager<GetLeaseOrderListResponse> getLeaseOrder(GetLeaseOrderListRequest request){
        request.setUserId(LoginUtil.getUserId());
        if(request.getMallID() <= 0 || (StringUtils.isEmpty(request.getUuid()) && request.getUserId() == 0)){
            throw new BizException(0, "参数异常");
        }
        //同时有值 触发 UUID 和 UserID 绑定
        if(StringUtils.isNotEmpty(request.getUuid()) && request.getUserId() > 0){
            leaseOrderRepository.bindUserIDWithUUID(request.getMallID(), request.getUuid(), request.getUserId());
        }

        //非会员 可查
        Pager<GetLeaseOrderListResponse> pageInfo = leaseOrderRepository.qryLeaseOrderListPage(request);

        for (GetLeaseOrderListResponse orderInfo : pageInfo.getData()) {
            if(orderInfo.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_REMAND.getCode()) && orderInfo.getReturnType() == 1 && orderInfo.getStartTime() != null && (orderInfo.getUseMinutes() == null || orderInfo.getUseMinutes() == 0)){
                //计算使用时长
                ZonedDateTime startTime = orderInfo.getStartTime().atZone(ZoneId.systemDefault());
                Instant startInstant = startTime.toInstant();
                Instant nowInstant = Instant.now();
                Duration duration = Duration.between(startInstant, nowInstant);
                orderInfo.setUseMinutes(duration.toMinutes());
            }
        }

        return pageInfo;
    }


    public Boolean cancelLeaseOrder(GetLeaseOrderDetailRequest request){
        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getOrderNo()) || StringUtils.isEmpty(request.getUuid())){
            throw new BizException(0, "参数异常");
        }
        //查 提货卡 配置；获取 图片 和 副标题
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getOrderNo());

        if(LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0){
            Criteria userCriteria = Criteria.where("UserID").is(LoginUtil.getUserId());
            criteria.andOperator(userCriteria);
        }else{
            Criteria uuidCriteria = Criteria.where("UUID").is(request.getUuid());
            criteria.andOperator(uuidCriteria).orOperator(Criteria.where("UserID").is(null), Criteria.where("UserID").is(0));;
        }

        var order = leaseOrderRepository.queryOne(criteria);
        if(order == null){
            throw new BizException(0, "查询订单失败");
        }
        if(!order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY.getCode())
                && !order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())){
            throw new BizException(0, "订单状态不支持取消");
        }

        HJLeaseOrder dbOrder = order.CreateEntity();
//        dbOrder.setLogs(order.getLogs());
        dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
        var log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "用户取消订单");
//        dbOrder.getLogs().add(log);
        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

        leaseOrderRepository.saveEntity(dbOrder);
        return true;
    }



    public GetLeaseOrderDetailResponse getLeaseOrderDetail(GetLeaseOrderDetailRequest request){
        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getOrderNo()) || StringUtils.isEmpty(request.getUuid())){
            throw new BizException(0, "参数异常");
        }

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getOrderNo());

        if(LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0){
            Criteria userCriteria = Criteria.where("UserID").is(LoginUtil.getUserId());
            criteria.andOperator(userCriteria);
        }else{
            Criteria uuidCriteria = Criteria.where("UUID").is(request.getUuid());
            criteria.andOperator(uuidCriteria).orOperator(Criteria.where("UserID").is(null), Criteria.where("UserID").is(0));;
        }

        var order = leaseOrderRepository.queryOne(criteria);
        if(order == null){
            throw new BizException(0, "查询订单失败");
        }
        Criteria itemCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DeviceType").is(order.getDeviceType());
        var itemConfig = leaseItemRepository.queryOne(itemCriteria);
        if(itemConfig == null){
            throw new BizException(0, "查询订单物品失败");
        }

        if(order != null){

            if(order.getReturnType() == 1 && order.getStartTime() != null && (order.getUseMinutes() == null || order.getUseMinutes() == 0)){
                //计算使用时长
                ZonedDateTime startTime = order.getStartTime().atZone(ZoneId.systemDefault());
                Instant startInstant = startTime.toInstant();
                Instant nowInstant = Instant.now();
                Duration duration = Duration.between(startInstant, nowInstant);
                order.setUseMinutes(duration.toMinutes());
            }

            //todo 计算 订单待支付金额
            if(order.getOrderStatus() == LeaseOrderStatusEnum.WAIT_REMAND.getCode() ||
                order.getOrderStatus() == LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode() ||
                order.getOrderStatus() == LeaseOrderStatusEnum.WAIT_UF_PAY.getCode()){

                if(!CollectionUtils.isEmpty(order.getServiceChargeList())){
                    if(order.getServiceType() == 0){
                        //单次费用
                        var amountConfig = order.getServiceChargeList().get(0);
                        order.setUfOrderAmount(amountConfig.getAmount());

                    }else if(order.getServiceType() == 1){
                        //计时费用
                        var amountConfig = order.getServiceChargeList().get(0);
                        if(order.getDeviceType() != null && order.getDeviceType() == LeaseDeviceTypeEnum.CABINET.getCode() && order.getSubDeviceType() != null){
                            amountConfig = order.getServiceChargeList().stream().filter(x -> x.getLockerType() != null && x.getLockerType() == order.getSubDeviceType()).findFirst().orElse(null);
                        }
                        if(amountConfig != null){
                            Long useAmount = order.getUseMinutes() / amountConfig.getTimeMinute();
                            if(order.getUseMinutes() % amountConfig.getTimeMinute() != 0){
                                useAmount ++;
                            }
                            var ufAmount = amountConfig.getAmount().multiply(new BigDecimal(useAmount));
                            order.setUfOrderAmount(ufAmount);
                            if(amountConfig.getMaxMoney() != null && amountConfig.getMaxMoney().compareTo(BigDecimal.ZERO) > 0 && amountConfig.getMaxMoney().compareTo(order.getUfOrderAmount()) < 0){
                                order.setUfOrderAmount(amountConfig.getMaxMoney());
                            }
                            if(amountConfig.getFreeTimeMinute() != null && amountConfig.getFreeTimeMinute() > 0 && amountConfig.getFreeTimeMinute() >= order.getUseMinutes()){
                                //免费
                                order.setUfOrderAmount(BigDecimal.ZERO);
                            }
                        }
                    }
                }
            }

            return ModelConverterUtil.toVo(order, GetLeaseOrderDetailResponse.class);
        }
        throw new BizException(0, "查询订单失败");
    }


    public String getLeaseDescription(GetLeaseDescriptionRequest request){
        if(request.getMallID() <= 0 || request.getDeviceType() == null || request.getType() == null){
            throw new BizException(0, "参数异常");
        }
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DeviceType").is(request.getDeviceType()).and("Status").is(1);
        var leaseItem = leaseItemRepository.queryOne(whereCriteria);
        if(leaseItem != null && request.getType() != null){
            switch (request.getType()){
                case 1:
                    if(StringUtils.isNotEmpty(leaseItem.getItemDes())){
                        return leaseItem.getItemDes();
                    }
                    break;
                case 2:
                    if(StringUtils.isNotEmpty(leaseItem.getRentalTerms())){
                        return leaseItem.getRentalTerms();
                    }
                    break;
                case 3:
                    if(StringUtils.isNotEmpty(leaseItem.getUsageInstructions())){
                        return leaseItem.getUsageInstructions();
                    }
                    break;
                case 4:
                    if(StringUtils.isNotEmpty(leaseItem.getFeeDescription())){
                        return leaseItem.getFeeDescription();
                    }
                    break;
                case 5:
                    if(StringUtils.isNotEmpty(leaseItem.getRentalEndDescription())){
                        return leaseItem.getRentalEndDescription();
                    }
                    break;
            }
        }
        throw new BizException(0, "未查到数据");

    }


    public LeaseItemResponse payAmountByOrderNo(PayUseFeeRequest request){

        if(StringUtils.isEmpty(request.getOrderNo())){
            throw new BizException(-2, "参数异常");
        }
        var order = leaseOrderRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getOrderNo()));
        if(order == null){
            throw new BizException(0, "订单未找到");
        }

        //region 查询物品
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DeviceType").is(order.getDeviceType()).and("Status").is(1);
        var leaseItem = leaseItemRepository.queryOne(whereCriteria);
        if(leaseItem == null){
            throw new BizException(0, "租借物品状态异常");
        }
        //endregion

        //region 查 用户
        var userCard = getMallcard(request, false);
        //endregion

        LeaseItemResponse result = new LeaseItemResponse();
        //待支付押金
        if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY.getCode())){
            result.setOrderNo(order.getOrderNo());
            result.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY.getCode());
            result.setPayOrderID(order.getPayOrderID());
            return result;
        }
        //无需归还 待支付 使用费
        if(order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())) {
            result.setOrderNo(order.getOrderNo());
            result.setOrderStatus(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode());
            result.setPayOrderID(order.getUfPayOrderID());
            return result;
        }
//        if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())) {
//            result.setOrderNo(order.getOrderNo());
//            result.setOrderStatus(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode());
//            result.setPayOrderID(order.getUfPayOrderID());
//            return result;
//        }
        //已归还 使用费支付中
        if(order.getOrderStatus().equals(LeaseOrderStatusEnum.UF_PAYING.getCode())){
            result.setOrderNo(order.getOrderNo());
            result.setOrderStatus(LeaseOrderStatusEnum.UF_PAYING.getCode());
            result.setPayOrderID(order.getUfPayOrderID());
            return result;
        }

        //已归还，待支付 使用费  + 无需归还 待支付使用费
        if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())  ||
                (order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode()) && order.getUseMinutes() != null && order.getUseMinutes().longValue() > 0)){

            HJLeaseOrder orderEntity = order.CreateEntity();
//            orderEntity.setLogs(order.getLogs());
            if(userCard != null){
                orderEntity.setUserID(userCard.getUID());
                orderEntity.setCardNo(userCard.getCardNo());
                orderEntity.setMobile(userCard.getMobile());
                //新增用户当前 卡级信息
                orderEntity.setCardTitle(userCard.getCardTitle());
                orderEntity.setCardTypeID(userCard.getCardTypeID());
                orderEntity.setCardLevel(userCard.getCardLevel());
            }

            //先查询 当前支付单 支付中心 状态
            if(StringUtils.isNotEmpty(order.getUfPayOrderID())){
                var payState = clientPay.orderStateQuery(new OrderQueryRequest(order.getMallid(), order.getUfPayOrderID()));
                if(payState.getCode() == 1 && payState.getData() != null){
                    if(payState.getData().PayOrderState == 1 || payState.getData().PayOrderState == 2){
                        //支付单 有效期内 或 支付中订单
                        result.setOrderNo(order.getOrderNo());
                        result.setOrderStatus(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
                        result.setPayOrderID(order.getUfPayOrderID());
                        return result;
                    }
                }
            }

            if(!CollectionUtils.isEmpty(leaseItem.getServiceChargeList())){
                String ufOrder = String.format("U%s", order.getOrderNo());
                orderEntity.setUfOrderNo(ufOrder);
                if (StringUtils.isNotEmpty(order.getUfOrderNo()) || StringUtils.isNotEmpty(order.getUfPayOrderID())){
                    String ufOrderNo = String.format("%s_%d", order.getUfOrderNo(), create4Code());
                    orderEntity.setUfOrderNo(ufOrderNo);
                }

                //租借 普通物品
                ServiceChargeConfig serviceChargeConfigModel = leaseItem.getServiceChargeList().get(0);
                if(order.getDeviceType().equals(4)){
                    //租借储物柜
                    serviceChargeConfigModel = leaseItem.getServiceChargeList().stream().filter(x -> x.getLockerType().equals(order.getSubDeviceType())).findFirst().orElse(null);
                }
                if(serviceChargeConfigModel == null){
                    throw new BizException(0, "租借物品使用费配置异常");
                }
                //计算费用
                if(leaseItem.getServiceType().equals(1)){
                    //按时长 收费
                    int multiple = order.getUseMinutes().intValue() / serviceChargeConfigModel.getTimeMinute().intValue();
                    if(order.getUseMinutes().intValue() % serviceChargeConfigModel.getTimeMinute().intValue() != 0){
                        //有余数 费用增加
                        multiple ++;
                    }
                    BigDecimal ufOrderAmount = serviceChargeConfigModel.getAmount().multiply(new BigDecimal(multiple));
                    if(serviceChargeConfigModel.getMaxMoney() != null && serviceChargeConfigModel.getMaxMoney().compareTo(BigDecimal.ZERO) > 0 && serviceChargeConfigModel.getMaxMoney().compareTo(ufOrderAmount) < 0){
                        ufOrderAmount = serviceChargeConfigModel.getMaxMoney();
                    }
                    if(serviceChargeConfigModel.getFreeTimeMinute() != null && serviceChargeConfigModel.getFreeTimeMinute() > 0 && serviceChargeConfigModel.getFreeTimeMinute() >= order.getUseMinutes()){
                        //免费
                        ufOrderAmount = BigDecimal.ZERO;
                    }
                    orderEntity.setUfOrderAmount(ufOrderAmount);
                    orderEntity.setUfPayAmount(ufOrderAmount);
                }else {
                    //按次收费
                    orderEntity.setUfOrderAmount(serviceChargeConfigModel.getAmount());
                    orderEntity.setUfPayAmount(serviceChargeConfigModel.getAmount());
                }



                //region 选择使用会员抵扣 计算卡级优惠
                if(userCard != null && request.isHasMemberDiscount() && !CollectionUtils.isEmpty(serviceChargeConfigModel.getServiceAmountConfigs())){

                    boolean hasMemberDiscount = false;
                    //开启会员限制
                    if(leaseItem.isAllowMemberLimit() && leaseItem.getCumulativeDays() > 0 && leaseItem.getMemberLimit() > 0){
                        LocalDateTime nowDate = LocalDateTime.now();
                        LocalDateTime startDate = nowDate.plusDays(-leaseItem.getCumulativeDays());
                        //查询 抵扣优惠次数
                        Criteria memberDiscountCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(userCard.getUID()).and("DeviceType").is(order.getDeviceType())
                                .and("HasMemberDiscount").is(true).and("OrderStatus").in(LeaseOrderStatusEnum.SUCCESS.getCode(), LeaseOrderStatusEnum.WAIT_LEND.getCode(),
                                        LeaseOrderStatusEnum.WAIT_REMAND.getCode(), LeaseOrderStatusEnum.WAIT_UF_PAY.getCode(), LeaseOrderStatusEnum.REFUNDING.getCode(),
                                        LeaseOrderStatusEnum.REFUND_FAILED.getCode(), LeaseOrderStatusEnum.LOSS.getCode()).and("CreateTime").gte(startDate).lte(nowDate);

                        Long memberDiscountCount = leaseOrderRepository.count(memberDiscountCriteria);
                        if(memberDiscountCount < leaseItem.getMemberLimit()){
                            //可用抵扣 //查询抵扣金额
                            hasMemberDiscount = true;
                        }
                    }else{
                        //无限制 抵扣
                        hasMemberDiscount = true;
                    }

                    if(hasMemberDiscount){
                        //查询抵扣金额
                        CardServiceAmountConfig cardServiceAmountConfig = serviceChargeConfigModel.getServiceAmountConfigs().stream()
                                .filter(x -> x.getCardTypeID().equals(userCard.getCardTypeID().longValue())).findFirst().orElse(null); // x.isAllowMemberDeduction() &&
                        if(cardServiceAmountConfig != null){

                            if(leaseItem.getServiceType().equals(1)){
                                if(cardServiceAmountConfig.getTimeMinute() != null && cardServiceAmountConfig.getTimeMinute().intValue() > 0){
                                    //记录 抵扣时长
                                    orderEntity.setDiscountDuration(cardServiceAmountConfig.getTimeMinute());
                                    orderEntity.setHasMemberDiscount(true);
                                    //抵扣时长 大于 使用时长
                                    if(cardServiceAmountConfig.getTimeMinute().intValue() >= order.getUseMinutes().intValue()){
                                        orderEntity.setDiscountDuration(order.getUseMinutes().intValue());
                                        orderEntity.setUfPayAmount(new BigDecimal("0"));

                                    }else{
                                        int useMinutes = order.getUseMinutes().intValue() - cardServiceAmountConfig.getTimeMinute().intValue();
                                        int disMultiple = useMinutes / serviceChargeConfigModel.getTimeMinute().intValue();
                                        if(useMinutes % serviceChargeConfigModel.getTimeMinute().intValue() != 0){
                                            //有余数 费用增加
                                            disMultiple ++;
                                        }

                                        BigDecimal payAmount = serviceChargeConfigModel.getAmount().multiply(new BigDecimal(disMultiple));
                                        if(payAmount.compareTo(new BigDecimal("0")) <= 0){
                                            orderEntity.setUfPayAmount(new BigDecimal("0"));
                                        }else {
                                            orderEntity.setUfPayAmount(payAmount);
                                        }
                                    }
                                }

                            }else {
                                //记录 抵扣金额
                                if(cardServiceAmountConfig.getAmount() != null && cardServiceAmountConfig.getAmount().compareTo(BigDecimal.ZERO) > 0){
                                    orderEntity.setDiscountAmount(cardServiceAmountConfig.getAmount());
                                    orderEntity.setHasMemberDiscount(true);
                                    //抵扣时长 大于 使用时长
                                    if(cardServiceAmountConfig.getAmount().compareTo(orderEntity.getUfPayAmount()) >= 0){
                                        orderEntity.setDiscountAmount(orderEntity.getUfPayAmount());
                                        orderEntity.setUfPayAmount(new BigDecimal("0"));

                                    }else{
                                        BigDecimal payAmount = orderEntity.getUfPayAmount().subtract(cardServiceAmountConfig.getAmount());
                                        if(payAmount.compareTo(BigDecimal.ZERO) <= 0){
                                            orderEntity.setUfPayAmount(new BigDecimal("0"));
                                        }else {
                                            orderEntity.setUfPayAmount(payAmount);
                                        }
                                    }
                                }
                            }
                            //todo 记录抵扣会员权益
                            if(orderEntity.isHasMemberDiscount()){
                                HJLeaseDeductionRecord record = HJLeaseDeductionRecord.CreateEntity(HJLeaseDeductionRecord.class);
//                                record.setOrderID(order.getId());
                                record.setMallid(order.getMallid());
                                record.setOrderNo(order.getOrderNo());
                                record.setUserID(request.getUserId());
                                record.setType(2);
                                record.setAmount(orderEntity.getDiscountAmount());
                                record.setTimeMinute(orderEntity.getDiscountDuration());
                                record.setStatus(1);
                                ConciseOperateLog log = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户权益扣减");
                                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

                                List<ConciseOperateLog> logs = new ArrayList<>(){{
                                    add(log);
                                }};
                                record.setLogs(logs);
                                leaseDeductionRepository.saveEntity(record);
                            }

                        }
                    }
                }
                //endregion

                //region 积分抵扣 是否使用积分抵扣
                if(userCard != null && request.getUseBonus() != null && request.getUseBonus().doubleValue() > 0 && leaseItem.isAllowDeductionPoints()) {
                    if(request.getUseBonus().doubleValue() > userCard.getBonus()){
                        throw new BizException(0, "会员可使用积分不足");
                    }
                    if(leaseItem.getDeductionBonus() != null && leaseItem.getDeductionAmount() != null &&
                            leaseItem.getDeductionBonus().intValue() > 0 && leaseItem.getDeductionAmount().compareTo(new BigDecimal("0")) > 0){
                        if(request.getUseBonus().intValue() % leaseItem.getDeductionBonus().intValue() != 0){
                            throw new BizException(0, "租借使用积分抵扣比例异常");
                        }
                        //计算 积分抵扣金额 实际支付 使用费
                        int multipleBonus = request.getUseBonus().intValue() / leaseItem.getDeductionBonus().intValue();
                        BigDecimal dAmount = leaseItem.getDeductionAmount().multiply(new BigDecimal(multipleBonus));
                        BigDecimal payAmount = orderEntity.getUfPayAmount().subtract(dAmount);
                        if(payAmount.compareTo(new BigDecimal("0")) <= 0){
                            orderEntity.setBonusDeductionAmount(orderEntity.getUfPayAmount());
                            orderEntity.setUfPayAmount(new BigDecimal("0"));
                        }else {
                            orderEntity.setBonusDeductionAmount(dAmount);
                            orderEntity.setUfPayAmount(payAmount);
                        }

                        //region 抵扣积分
                        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
                        String reduceFeeMsg = "";

                        BonusPostRequest bonusPost = new BonusPostRequest();
                        bonusPost.setBonus(-request.getUseBonus());
                        bonusPost.setBonusAction(2000);
                        bonusPost.setBonusTime(LocalDateTime.now());
                        bonusPost.setCreatorID(userCard.getUID());
                        bonusPost.setMallID(request.getMallID());
                        bonusPost.setReason("租借-积分抵扣");
                        bonusPost.setUserID(userCard.getUID());
                        bonusPost.setCost(0);
                        bonusPost.setPwd("");
                        bonusPost.setRefID(order.getMallid() + "_" + userCard.getUID() + "_" + orderEntity.getUfOrderNo());

                        orderEntity.setBonusRefID(bonusPost.getRefID());
                        orderEntity.setUfPayBonus(request.getUseBonus().doubleValue());

                        try {
                            var log = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户发起积分扣减");
//                            orderEntity.getLogs().add(log);
                            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

                            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                            if (bonusResult.getCode() != 1) {
                                reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                                reduceFeeMsg = bonusResult.getMessage();
                            }
                        } catch (Exception ex) {
                            reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
                            reduceFeeMsg = ex.getMessage();
                        }
                        if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());//积分抵扣失败
                            ConciseOperateLog log = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "积分抵扣失败".concat(reduceFeeMsg));
                            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

//                            orderEntity.getLogs().add(log);
                            orderEntity.setBonusStatus(-1);

                            leaseOrderRepository.saveEntity(orderEntity);
                            throw new BizException(0, "积分抵扣失败");
                        }
                        //endregion
                        orderEntity.setBonusStatus(1);
                        var log1 = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "积分扣减成功");
//                        orderEntity.getLogs().add(log1);
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);


                        //todo 记录抵扣 积分
                        HJLeaseDeductionRecord record = HJLeaseDeductionRecord.CreateEntity(HJLeaseDeductionRecord.class);
                        record.setMallid(order.getMallid());
                        record.setOrderNo(order.getOrderNo());
                        record.setUserID(request.getUserId());
                        record.setType(1);
                        record.setDeductionAmount(orderEntity.getBonusDeductionAmount());
                        record.setDeductionBonus(orderEntity.getUfPayBonus());
                        record.setRefID(orderEntity.getBonusRefID());
                        record.setStatus(1);
                        ConciseOperateLog log = new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户积分扣减");
                        List<ConciseOperateLog> logs = new ArrayList<>(){{
                            add(log);
                        }};
                        record.setLogs(logs);
                        leaseDeductionRepository.saveEntity(record);

                    }
                }
                //endregion

                //region 使用费 0元 单
                if(orderEntity.getUfPayAmount().compareTo(new BigDecimal("0")) == 0){

                    if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())){
                        //无需归还订单，无需支付，直接待出借
                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                        orderEntity.setUfPayTime(LocalDateTime.now());
                        var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "使用费支付完成,订单状态变更内容变更为:待出借");
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                        var log3 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "物联网平台 ---> 创建物联网订单");
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);

                        //region 创建订单
                        var createOrderRes = createDeviceOrder(order);

                        if(createOrderRes.getT3() == 0){

                            // 退还使用费 更改订单状态 调整 数据进表顺序
                            //问题：原逻辑中 订单数据未能完成更新，导致无权益可退；
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                            leaseOrderRepository.saveEntity(orderEntity);

                            //退还权益
                            boolean refundRes = autoRefundBonus(orderEntity, true);

                            //0元单 不用退
//                            orderCloseRefundUFAmount(orderEntity, order, "使用费支付成功，开锁失败，退还使用费");

                            result.setOrderNo(order.getOrderNo());
                            result.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                            return result;
                        }
                        if(createOrderRes.getT3() == 4){
                            //超时 异常订单  //标记异常
                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());
                            leaseOrderRepository.saveEntity(orderEntity);

                            result.setOrderNo(order.getOrderNo());
                            result.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                            return result;
                        }
//                        if(createOrderRes.getT1() == null){
//                            if(createOrderRes.getT3() != null && createOrderRes.getT3()){
//                                //超时 异常订单  //标记异常
//                                orderEntity.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());
//
//                                leaseOrderRepository.saveEntity(orderEntity);
//
//                                result.setOrderNo(order.getOrderNo());
//                                result.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
//                                return result;
//                            }
//                            //退还权益
//                            boolean refundRes = autoRefundBonus(orderEntity, true);
//
//                            //todo 退还使用费 更改订单状态
//                            orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
//                            orderCloseRefundUFAmount(orderEntity, order, "使用费支付成功，开锁失败，退还使用费");
//
//                            result.setOrderNo(order.getOrderNo());
//                            result.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
//                            return result;
//                        }
                        //成功
                        var deviceResData = createOrderRes.getT1();
                        //endregion

                        orderEntity.setRefOrderNo(deviceResData.getOrderNo());
                        orderEntity.setSubDeviceNo(deviceResData.getSubDeviceNo());

                        if(StringUtils.isNotEmpty(deviceResData.getStartTime())){
                            var sTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getStartTime(), "");
                            orderEntity.setStartTime(sTime);
                        }
                        orderEntity.setDeviceNo(deviceResData.getDeviceNo());
                        if(StringUtils.isNotEmpty(deviceResData.getEndTime())){
                            var eTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getEndTime(), "");
                            orderEntity.setEndTime(eTime);
                        }
                        orderEntity.setUseMinutes(deviceResData.getUseMinutes() != null ? deviceResData.getUseMinutes().longValue() : 0);

                        //订单 - 租借成功
                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                        leaseOrderRepository.saveEntity(orderEntity);

                        result.setOrderNo(order.getOrderNo());
                        result.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                        return result;

                    }

                    orderEntity.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode());
                    orderEntity.setUfPayTime(LocalDateTime.now());

					//todo 荟聚 - 物品租借归还成功事件
                    HJLeaseSuccessNotify notifyRequest = new HJLeaseSuccessNotify();
                    notifyRequest.setMallID(order.getMallid());
                    notifyRequest.setUserId(order.getUserID());
                    notifyRequest.setLeaseType(2);
                    notifyRequest.setDeviceNo(order.getDeviceNo());
                    notifyRequest.setOrderNo(order.getOrderNo());
                    notifyRequest.setStatus(1);
                    notifyRequest.setItemTitle(order.getItemTitle());
//                    var leaseNotify = energyService.leaseSuccessNotify(notifyRequest);

                    //无需退款直接订单完成
                    if(order.getPayAmount() == null || order.getPayAmount().doubleValue() <= 0){
                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                        var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "使用费支付完成,订单状态变更内容变更为:交易完成");
//                        orderEntity.getLogs().add(log2);
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                        leaseOrderRepository.saveEntity(orderEntity);

                        result.setOrderNo(order.getOrderNo());
                        result.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                        return result;
                    }
                    var log3 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "使用费支付完成,订单状态变更内容变更为:退押金");
//                    orderEntity.getLogs().add(log3);
                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);

                    boolean refundRes = autoRefund(orderEntity, order, "订单完成，退还押金");
                    if(refundRes){
                        result.setOrderNo(order.getOrderNo());
                        result.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode());
                        return result;
                    }
                    result.setOrderNo(order.getOrderNo());
                    result.setOrderStatus(LeaseOrderStatusEnum.REFUND_FAILED.getCode());
                    return result;
                }
                //endregion

                var log4 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), orderEntity.getMobile(), LocalDateTime.now(), "用户创建租借使用费支付订单");
//                orderEntity.getLogs().add(log4);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log4);


                //region 待支付使用费，先创建使用费支付单
                var payResult = clientPay
                        .createOrder(new PayOrderRequest(orderEntity.getUfOrderNo(),
                                orderEntity.getUfPayAmount(), order.getMallid(),
                                String.format("租借-使用费-%s", order.getItemTitle()).concat(orderEntity.getUfOrderNo()),
                                order.getUserID() == null ? 0 : order.getUserID(),
                                15,
                                37, //支付类型 //定制租借
                                request.getCallbackUrl() + order.getOrderNo()));
                if (payResult.getCode() == 1) {

                    orderEntity.setOrderStatus(LeaseOrderStatusEnum.UF_PAYING.getCode());
                    result.setOrderStatus(LeaseOrderStatusEnum.UF_PAYING.getCode());

                    if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())){
                        orderEntity.setOrderStatus(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode());
                        result.setOrderStatus(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode());
                    }

                    orderEntity.setCreatePaymentTime(LocalDateTime.now());
                    orderEntity.setUfPayOrderID(payResult.getData().PayOrderId);
                    orderEntity.setUfPaymentPlatformTradeNo(payResult.getData().TransactionId);
                    var log5 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), "用户创建使用费支付订单成功");
//                    orderEntity.getLogs().add(log5);
                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log5);

                    leaseOrderRepository.saveEntity(orderEntity);

                    result.setOrderNo(order.getOrderNo());
                    result.setPayOrderID(orderEntity.getUfPayOrderID());
                    return result;

                }

                //创建支付单失败
                var log6 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("用户创建使用费支付订单失败：%s", payResult.getMessage()));
//                orderEntity.getLogs().add(log6);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log6);

                orderEntity.setOrderStatus(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());

                if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())){
                    orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                }

                boolean bonusRefund = autoRefundBonus(orderEntity, true);

                throw new BizException(0, payResult.getMessage());
                //endregion
            }

        }

        throw new BizException(0, "租借订单状态异常");
    }

    public PreUseFeeResponse preUsageFee(PreUseFeeRequest request){
        if(request.getMallID() <= 0 || StringUtils.isEmpty(request.getOrderNo())){
            throw new BizException(0, "参数异常");
        }
        //查 提货卡 配置；获取 图片 和 副标题
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getOrderNo());
        var order = leaseOrderRepository.queryOne(criteria);
        if(order == null){
            throw new BizException(0, "查询订单失败");
        }
        if(!order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode()) && !order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())){
            throw new BizException(0, "订单状态异常");
        }
        Criteria itemCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DeviceType").is(order.getDeviceType());
        var itemConfig = leaseItemRepository.queryOne(itemCriteria);
        if(itemConfig == null){
            throw new BizException(0, "查询订单物品失败");
        }

        //region 查 用户
        var userCard = getMallcard(request, false);
        //endregion

        PreUseFeeResponse result = new PreUseFeeResponse();
        result.setOrderNo(order.getOrderNo());
        result.setUfPayAmount(order.getUfOrderAmount());
        if(!CollectionUtils.isEmpty(order.getServiceChargeList())){
            order.setUfPayAmount(order.getUfOrderAmount());

            //region 选择使用会员抵扣 计算卡级优惠
            //租借 普通物品
            ServiceChargeConfig serviceChargeConfigModel = order.getServiceChargeList().get(0);
            if(order.getDeviceType().equals(4)){
                //租借储物柜
                serviceChargeConfigModel = order.getServiceChargeList().stream().filter(x -> x.getLockerType().equals(order.getSubDeviceType())).findFirst().orElse(null);
            }
            if(userCard != null && !CollectionUtils.isEmpty(serviceChargeConfigModel.getServiceAmountConfigs())){

                boolean hasMemberDiscount = false;
                //开启会员限制
                if(itemConfig.isAllowMemberLimit() && itemConfig.getCumulativeDays() > 0 && itemConfig.getMemberLimit() > 0){
                    LocalDateTime nowDate = LocalDateTime.now();
                    LocalDateTime startDate = nowDate.plusDays(-itemConfig.getCumulativeDays());
                    //查询 抵扣优惠次数
                    Criteria memberDiscountCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(userCard.getUID()).and("DeviceType").is(order.getDeviceType())
                            .and("HasMemberDiscount").is(true).and("OrderStatus").in(LeaseOrderStatusEnum.SUCCESS.getCode(), LeaseOrderStatusEnum.WAIT_LEND.getCode(),
                                    LeaseOrderStatusEnum.WAIT_REMAND.getCode(), LeaseOrderStatusEnum.WAIT_UF_PAY.getCode(), LeaseOrderStatusEnum.REFUNDING.getCode(),
                                    LeaseOrderStatusEnum.REFUND_FAILED.getCode(), LeaseOrderStatusEnum.LOSS.getCode()).and("CreateTime").gte(startDate).lte(nowDate);

                    Long memberDiscountCount = leaseOrderRepository.count(memberDiscountCriteria);
                    if(memberDiscountCount < itemConfig.getMemberLimit()){
                        //可用抵扣 //查询抵扣金额
                        hasMemberDiscount = true;
                    }
                }else{
                    //无限制 抵扣
                    hasMemberDiscount = true;
                }
                result.setHasMemberDiscount(hasMemberDiscount);

                //计算会员抵扣
                if(hasMemberDiscount && request.isHasMemberDiscount()){
                    //查询抵扣金额
                    CardServiceAmountConfig cardServiceAmountConfig = serviceChargeConfigModel.getServiceAmountConfigs().stream()
                            .filter(x -> x.getCardTypeID().equals(userCard.getCardTypeID().longValue())).findFirst().orElse(null); // x.isAllowMemberDeduction() &&
                    if(cardServiceAmountConfig != null){

                        if(order.getServiceType().equals(1)){
                            if(cardServiceAmountConfig.getTimeMinute() != null && cardServiceAmountConfig.getTimeMinute() > 0){
                                if(cardServiceAmountConfig.getTimeMinute() >= order.getUseMinutes().intValue()){
                                    result.setUfPayAmount(new BigDecimal("0"));
                                }else{
                                    int useMinutes = order.getUseMinutes().intValue() - cardServiceAmountConfig.getTimeMinute();
                                    int disMultiple = useMinutes / serviceChargeConfigModel.getTimeMinute();
                                    if(useMinutes % serviceChargeConfigModel.getTimeMinute() != 0){
                                        //有余数 费用增加
                                        disMultiple ++;
                                    }
                                    BigDecimal payAmount = serviceChargeConfigModel.getAmount().multiply(new BigDecimal(disMultiple));
                                    if(payAmount.compareTo(new BigDecimal("0")) <= 0){
                                        result.setUfPayAmount(new BigDecimal("0"));
                                    }else {
                                        result.setUfPayAmount(payAmount);
                                    }
                                }
                            }

                        }else {
                            //记录 抵扣金额
                            if(cardServiceAmountConfig.getAmount() != null && cardServiceAmountConfig.getAmount().compareTo(BigDecimal.ZERO) > 0){
                                //抵扣时长 大于 使用时长
                                if(cardServiceAmountConfig.getAmount().compareTo(order.getUfPayAmount()) >= 0){
                                    result.setUfPayAmount(new BigDecimal("0"));

                                }else{
                                    BigDecimal payAmount = order.getUfPayAmount().subtract(cardServiceAmountConfig.getAmount());
                                    if(payAmount.compareTo(BigDecimal.ZERO) <= 0){
                                        result.setUfPayAmount(new BigDecimal("0"));
                                    }else {
                                        result.setUfPayAmount(payAmount);
                                    }
                                }
                            }
                        }
                    }
                }

            }
            //endregion

            //region   计算 积分抵扣
            if(userCard != null && request.getUseBonus() != null && request.getUseBonus().doubleValue() > 0 && itemConfig.isAllowDeductionPoints()) {
                if(request.getUseBonus().doubleValue() > userCard.getBonus()){
                    throw new BizException(0, "会员可使用积分不足");
                }
                if(itemConfig.getDeductionBonus() != null && itemConfig.getDeductionAmount() != null &&
                        itemConfig.getDeductionBonus().intValue() > 0 && itemConfig.getDeductionAmount().compareTo(new BigDecimal("0")) > 0){
                    if(request.getUseBonus().intValue() % itemConfig.getDeductionBonus().intValue() != 0){
                        throw new BizException(0, "租借使用积分抵扣比例异常");
                    }
                    //计算 积分抵扣金额 实际支付 使用费
                    int multipleBonus = request.getUseBonus() / itemConfig.getDeductionBonus();
                    BigDecimal dAmount = itemConfig.getDeductionAmount().multiply(new BigDecimal(multipleBonus));
                    BigDecimal payAmount = result.getUfPayAmount().subtract(dAmount);
                    if(payAmount.compareTo(new BigDecimal("0")) <= 0){
                        result.setUfPayAmount(new BigDecimal("0"));
                    }else {
                        result.setUfPayAmount(payAmount);
                    }
                }

            }
            //endregion
        }
        return result;
    }

    public List<GetAreaListResponse> getAreaList(GetAreaListRequest request){
        var areaRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetAreaList");
            setArgs(new ArrayList<>() {{
                add(request.getAreaNo());
            }});
        }});
        if (areaRes.getCode() != 1 || areaRes.getData() == null){
            throw new BizException(areaRes.getCode(), areaRes.getMessage());
        }
        var areaList = areaRes.getFormatDataList(GetAreaListResponse.class);
        return areaList;
    }


    //region service api

    //region open api
    /**
     * 订单完结通知
     * @param request
     * @return
     */
    public BizResult<Boolean> leaseOrderNotify(LeaseOrderNotifyRequest request) {

        if(StringUtils.isEmpty(request.getOrderNo()) || StringUtils.isEmpty(request.getDeviceNo())
                || StringUtils.isEmpty(request.getStartTime()) || StringUtils.isEmpty(request.getEndTime())|| request.getUseMinutes() == null){
            return BizResultUtil.fail("参数异常");
        }

        var startTime = DateTimeUtil.rfc3339ToLocalDateTime(request.getStartTime(), "");
        var endTime = DateTimeUtil.rfc3339ToLocalDateTime(request.getEndTime(), "");
        if(startTime == null || endTime == null){
            return BizResultUtil.fail("日期参数异常");
        }
        String redisKey = String.format("HJ_Lease_Order_Notify:%d_%s", request.getMallID(), request.getOrderNo());
        if(!redisTemplate.getLock(redisKey, request.getOrderNo(), 3000L)){
            return BizResultUtil.fail("操作频繁,请稍后重试");
        }

        try {
            var order = leaseOrderRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RefOrderNo").is(request.getOrderNo()));
            if(order == null){
                return BizResultUtil.fail(0, "订单未找到");
            }


            List<Integer> orderStatusList = new ArrayList<>(){{
                add(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
                add(LeaseOrderStatusEnum.UF_PAYING.getCode());
                add(LeaseOrderStatusEnum.REFUNDING.getCode());
                add(LeaseOrderStatusEnum.REFUND_FAILED.getCode());
            }};
            if(orderStatusList.contains(order.getOrderStatus())){
                var log1 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "订单通知", LocalDateTime.now(), "已归还订单通知");
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);
                return BizResultUtil.success(true);
            }


            if(order.getOrderStatus().intValue() != LeaseOrderStatusEnum.WAIT_REMAND.getCode()){
                return BizResultUtil.fail(0, "订单状态异常");
            }

            //查 物品信息
            var itemConfig = leaseItemRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DeviceType").is(order.getDeviceType()));//查询上架状态的物品
            if(itemConfig == null){
                return BizResultUtil.fail(0, "订单物品未找到");
            }
            HJLeaseOrder dbOrder = order.CreateEntity();
//            dbOrder.setLogs(order.getLogs());
            dbOrder.setStartTime(startTime);
            dbOrder.setEndTime(endTime);
            dbOrder.setUseMinutes(request.getUseMinutes().longValue());
            dbOrder.setRemandAddress(request.getRemandAddress());

            if(itemConfig.getReturnType().equals(0)){
                //无需归还，租借时及支付使用费
                var log1 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "订单通知", LocalDateTime.now(), "交易完成");
//                dbOrder.getLogs().add(log1);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);

                dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
            }else{
                //都要收费
                var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "订单通知", LocalDateTime.now(), "物品已归还，待支付使用费");
//                dbOrder.getLogs().add(log2);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
                //todo 计算 待支付使用费
                if(!CollectionUtils.isEmpty(order.getServiceChargeList())){
                    if(order.getServiceType() == 0){
                        //单次费用
                        var amountConfig = order.getServiceChargeList().get(0);
                        dbOrder.setUfOrderAmount(amountConfig.getAmount());

                    }else if(order.getServiceType() == 1){
                        //计时费用
                        var amountConfig = order.getServiceChargeList().get(0);
                        if(order.getDeviceType() != null && order.getDeviceType() == LeaseDeviceTypeEnum.CABINET.getCode() && order.getSubDeviceType() != null){
                            amountConfig = order.getServiceChargeList().stream().filter(x -> x.getLockerType() != null && x.getLockerType() == order.getSubDeviceType()).findFirst().orElse(null);
                        }
                        if(amountConfig != null){
                            Long useAmount = dbOrder.getUseMinutes() / amountConfig.getTimeMinute();
                            if(dbOrder.getUseMinutes() % amountConfig.getTimeMinute() != 0){
                                useAmount ++;
                            }
                            var ufAmount = amountConfig.getAmount().multiply(new BigDecimal(useAmount));
                            dbOrder.setUfOrderAmount(ufAmount);
                            if(amountConfig.getMaxMoney() != null && amountConfig.getMaxMoney().compareTo(BigDecimal.ZERO) > 0 && amountConfig.getMaxMoney().compareTo(dbOrder.getUfOrderAmount()) < 0){
                                dbOrder.setUfOrderAmount(amountConfig.getMaxMoney());
                            }
                            if(amountConfig.getFreeTimeMinute() != null && amountConfig.getFreeTimeMinute() > 0 && amountConfig.getFreeTimeMinute() >= dbOrder.getUseMinutes()){
                                //免费
                                dbOrder.setUfOrderAmount(BigDecimal.ZERO);
                            }
                        }
                    }

                    if(dbOrder.getUfOrderAmount() == null || dbOrder.getUfOrderAmount().compareTo(BigDecimal.ZERO) == 0){
                        //无需支付，直接完结订单
                        var log1 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "订单通知", LocalDateTime.now(), String.format("订单未产生使用费用，系统自动结束订单"));
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);
//                    dbOrder.setUfPayTime(LocalDateTime.now());
                        dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode()); // 使用费 支付成功；待退回押金


                        //todo 荟聚 - 物品租借归还成功事件
                        HJLeaseSuccessNotify notifyRequest = new HJLeaseSuccessNotify();
                        notifyRequest.setMallID(order.getMallid());
                        notifyRequest.setUserId(order.getUserID());
                        notifyRequest.setLeaseType(2);
                        notifyRequest.setDeviceNo(order.getDeviceNo());
                        notifyRequest.setOrderNo(order.getOrderNo());
                        notifyRequest.setStatus(1);
                        notifyRequest.setItemTitle(order.getItemTitle());
//                        var leaseNotify = energyService.leaseSuccessNotify(notifyRequest);

                        if(order.getPayAmount() == null || order.getPayAmount().doubleValue() <= 0){
                            dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                            var log4 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "订单通知", LocalDateTime.now(), "订单未支付押金，无需退款；订单状态变更为：交易完成");
                            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log4);
                            leaseOrderRepository.saveEntity(dbOrder);

                            return BizResultUtil.success(true);
                        }

                        var log5 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "订单通知", LocalDateTime.now(), "订单状态变更内容变更为:退押金");
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log5);

                        boolean refundRes = autoRefund(dbOrder, order, "订单完成，退还押金");

                        return BizResultUtil.success(true);
                    }

                    dbOrder.setUfPayAmount(dbOrder.getUfOrderAmount());
                    if(dbOrder.getUfOrderAmount().compareTo(BigDecimal.ZERO) > 0 && order.getUserID() != null && order.getUserID() > 0){
                        sendMessage(order, dbOrder);

                        //创建 消息发送任务
                        var dbMsgTask = orderMsgTaskRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(order.getMallid())
                                .and("OrderNo").is(order.getOrderNo()));
                        if(dbMsgTask == null){
                            HJLeaseOrderMsgTask orderMsgTask = HJLeaseOrderMsgTask.CreateEntity(HJLeaseOrderMsgTask.class);
                            orderMsgTask.setMallid(order.getMallid());
                            orderMsgTask.setOrderNo(order.getOrderNo());
                            orderMsgTask.setTaskStatus(0);
                            orderMsgTask.setCount(0);
                            LocalDateTime taskTime = LocalDateTime.now().plusHours(24);
                            orderMsgTask.setTaskTime(taskTime);
                            orderMsgTaskRepository.saveEntity(orderMsgTask);
                        }
                    }
                }

            }
            leaseOrderRepository.saveEntity(dbOrder);

            return BizResultUtil.success(true);

        }finally {
            redisTemplate.remove(redisKey);
        }

    }
    //endregion

    //region 定时任务
    /**
     * 三秒一次
     * 重试7次
     */
    public BizResult leaseOrderTask() {

        CompletableFuture.runAsync(() ->{
            Criteria taskCriteria = Criteria.where("TaskStatus").is(DeviceOrderStatusEnum.WAIT_RETRY.getCode()).and("Count").lt(7);
            var taskOrders = orderTaskRepository.query(taskCriteria);
            if(!CollectionUtils.isEmpty(taskOrders)){
                for (var taskOrder : taskOrders) {

                    String redisKey = String.format("HJ_Lease_Order_Task:%d_%s", taskOrder.getMallid(), taskOrder.getOrderNo());
                    if(!redisTemplate.getLock(redisKey, taskOrder.getOrderNo(), 5000L)){
                        continue;
                    }

                    try{
                        //查询 待出借订单
                        Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(taskOrder.getMallid()).and("OrderNo").is(taskOrder.getOrderNo()).and("OrderStatus").is(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                        var orderInfo = leaseOrderRepository.queryOne(orderCriteria);
                        if(orderInfo == null){
                            HJLeaseOrderTask dbTaskOrder = taskOrder.CreateEntity();
                            dbTaskOrder.setTaskStatus(DeviceOrderStatusEnum.NOT_FOUND.getCode());
                            dbTaskOrder.setDesc(DeviceOrderStatusEnum.NOT_FOUND.getDesc());
                            orderTaskRepository.saveEntity(dbTaskOrder);
                            continue;
                        }

                        orderTaskRepository.incCount(taskOrder.getMallid(), taskOrder.getId());

                        //todo 查询 订单
                        var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                            setMallID(orderInfo.getMallid());
                            setMethod("GetDeviceOrder");
                            setArgs(new ArrayList<>() {{
                                add(orderInfo.getOrderNo());
                                add(orderInfo.getDeviceNo());
                            }});
                        }});
                        String queryMsg = StringUtils.isNotEmpty(queryRes.getMessage()) ? queryRes.getMessage() :  "";
                        if(queryRes.getCode() != 1 || queryRes.getData() == null){
                            if(queryRes.getMessage().contains("第三方接口超时")){
                                logAndSave(orderInfo, "定时任务", String.format("物联网平台 ---> 查询订单状态超时： %s", queryMsg));
                                continue;
                            }
                            logAndSave(orderInfo, "定时任务", String.format("物联网平台 ---> 查询订单状态失败： %s", queryMsg));
                            orderTaskRepository.updateTaskStatus(taskOrder.getMallid(), taskOrder.getId(), 0);//开锁失败，任务结束

                            //todo 更改订单状态
                            handleFailedQuery(orderInfo);

                            continue;
                        }

                        var queryResData = queryRes.getFormatData(CreateDeviceOrderRes.class);
                        if(queryResData == null || queryResData.getOrderStatus() == null){
                            //查询失败
                            logAndSave(orderInfo, "定时任务", String.format("物联网平台 ---> 查询订单失败： %s", queryMsg));
                            orderTaskRepository.updateTaskStatus(taskOrder.getMallid(), taskOrder.getId(), 0);//开锁失败，任务结束

                            //todo 更改订单状态
                            handleFailedQuery(orderInfo);

                            continue;
                        }
                        if(queryResData.getOrderStatus() != 1){
                            if(queryResData.getOrderStatus() == 3){
                                //下次重试 查询
                                //查询失败
                                logAndSave(orderInfo, "定时任务", String.format("物联网平台 ---> 查询订单状态异常"));
                                continue;
                            }
                            //查询失败
                            logAndSave(orderInfo, "定时任务", String.format("物联网平台 ---> 查询订单失败： %s", queryMsg));
                            orderTaskRepository.updateTaskStatus(taskOrder.getMallid(), taskOrder.getId(), 0);//开锁失败，任务结束

                            //todo 更改订单状态
                            handleFailedQuery(orderInfo);

                            continue;
                        }
                        //todo 查询成功，修改订单状态
                        logAndSave(orderInfo, "定时任务", "物联网平台 ---> 查询订单成功");

                        //订单任务状态变更
                        orderTaskRepository.updateTaskStatus(taskOrder.getMallid(), taskOrder.getId(), 1);// 开锁成功，任务完成 使用中

                        HJLeaseOrder dbOrder = orderInfo.CreateEntity();
                        dbOrder.setRefOrderNo(queryResData.getOrderNo());
                        dbOrder.setSubDeviceNo(queryResData.getSubDeviceNo());
                        dbOrder.setCabinetNo(queryResData.getCabinetNo()); //更新柜门号
                        dbOrder.setLeaseAddress(queryResData.getBorrowAreaName());
                        dbOrder.setRemandAddress(queryResData.getReturnAreaName());

                        if(StringUtils.isNotEmpty(queryResData.getStartTime())){
                            var sTime = DateTimeUtil.getLocalDateTimeFromStr(queryResData.getStartTime(), "");
                            dbOrder.setStartTime(sTime);
                        }
                        if(StringUtils.isNotEmpty(queryResData.getEndTime())){
                            var eTime = DateTimeUtil.getLocalDateTimeFromStr(queryResData.getEndTime(), "");
                            dbOrder.setEndTime(eTime);
                        }
                        dbOrder.setUseMinutes(queryResData.getUseMinutes() != null ? queryResData.getUseMinutes().longValue() : 0);
                        dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_REMAND.getCode());//待归还
                        //无需归还订单
                        if(orderInfo.getReturnType() == 0){
                            dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());//交易完成
                        }
                        leaseOrderRepository.saveEntity(dbOrder);

                    }catch (Exception exception){

                    }finally {
                        redisTemplate.remove(redisKey);
                    }

                }

            }
        });

        return BizResultUtil.success();
    }


    public BizResult leaseOrderExpire() {

        CompletableFuture.runAsync(()->{

            var orders = leaseOrderRepository.query(Criteria.where("OrderStatus").in(LeaseOrderStatusEnum.WAIT_PAY.getCode(),
                    LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode(), LeaseOrderStatusEnum.PAYING_USE_FEE.getCode(), LeaseOrderStatusEnum.UF_PAYING.getCode()));
            orders = orders.stream().filter(x -> x.getCreatePaymentTime() != null && x.getCreatePaymentTime().isBefore(LocalDateTime.now().plusMinutes(-15))).collect(Collectors.toList());
            for (var order : orders) {
                String redisKey = String.format("HJ_Lease_Order:%d_%s", order.getMallid(), order.getOrderNo());
                if(!redisTemplate.getLock(redisKey, order.getOrderNo(), 3000L)){
                   continue;
                }
                try {
//                    if(order.getLogs() == null || order.getLogs().isEmpty()){
//                        order.setLogs(new ArrayList<>());
//                    }
                    HJLeaseOrder dbOrder = order.CreateEntity();
//                    dbOrder.setLogs(order.getLogs());
                    if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY.getCode())){
                        var log1 = new ConciseOperateLog(0, "定时任务", LocalDateTime.now(), "订单押金超时未支付，取消订单");
//                        dbOrder.getLogs().add(log1);
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);

                        dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                        leaseOrderRepository.saveEntity(dbOrder);

                    }else if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())
                            || order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())){
                        var log2 = new ConciseOperateLog(0, "定时任务", LocalDateTime.now(), "订单使用费超时未支付，取消订单");
//                        dbOrder.getLogs().add(log2);
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                        dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                        leaseOrderRepository.saveEntity(dbOrder);

                    }else if(order.getOrderStatus().equals(LeaseOrderStatusEnum.UF_PAYING.getCode())){
                        var log3 = new ConciseOperateLog(0, "定时任务", LocalDateTime.now(), "订单使用费超时未支付");
//                        dbOrder.getLogs().add(log3);
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);

                        dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
                        //待支付使用费=订单金额
                        dbOrder.setUfPayAmount(order.getUfOrderAmount());

                        //todo 归还 积分
                        autoRefundBonus(dbOrder, true);

                    }

                }finally {
                    redisTemplate.remove(redisKey);
                }

            }

        });

        return BizResultUtil.success();
    }


    public BizResult leaseOrderMessageTask() {

        CompletableFuture.runAsync(()->{

            var orderMsgTasks = orderMsgTaskRepository.query(Criteria.where("TaskStatus").is(0)
                    .and("Count").lt(2).and("TaskTime").lte(LocalDateTime.now()));//下次执行时间小于当前时间
            for (var orderTask : orderMsgTasks) {
                String redisKey = String.format("HJ_Lease_Order_Msg_Task:%d_%s", orderTask.getMallid(), orderTask.getOrderNo());
                if(!redisTemplate.getLock(redisKey, orderTask.getOrderNo(), 3000L)){
                    continue;
                }
                try {
                    HJLeaseOrder orderEntity = leaseOrderRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(orderTask.getMallid()).and("OrderNo").is(orderTask.getOrderNo()));
                    if(orderEntity == null){
                        continue;
                    }
                    HJLeaseOrderMsgTask dbMsgTask = orderTask.CreateEntity();

                    List<Integer> orderStatusList = new ArrayList<>(){{
                        add(LeaseOrderStatusEnum.SUCCESS.getCode());
                        add(LeaseOrderStatusEnum.CLOSE.getCode());
                        add(LeaseOrderStatusEnum.REFUNDING.getCode());
                        add(LeaseOrderStatusEnum.REFUND_FAILED.getCode());
                        add(LeaseOrderStatusEnum.LOSS.getCode());
                    }};
                    if(orderStatusList.contains(orderEntity.getOrderStatus())){
                        //订单完结
                        dbMsgTask.setTaskStatus(1);
                        orderMsgTaskRepository.saveEntity(dbMsgTask);
                        continue;
                    }
                    sendMessage(orderEntity, orderEntity);

                    LocalDateTime taskTime = orderTask.getTaskTime().plusHours(48);
                    orderMsgTaskRepository.addTaskCount(orderTask.getId(), taskTime);

                }finally {
                    redisTemplate.remove(redisKey);
                }

            }

        });

        return BizResultUtil.success();
    }


    public BizResult queryPaymentCenterOrder() {

        CompletableFuture.runAsync(()->{

            var orders = leaseOrderRepository.query(Criteria.where("OrderStatus").in(LeaseOrderStatusEnum.WAIT_PAY.getCode(),
                    LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode(), LeaseOrderStatusEnum.PAYING_USE_FEE.getCode(), LeaseOrderStatusEnum.UF_PAYING.getCode()));

			var nowTime = LocalDateTime.now();
            orders = orders.stream().filter(x -> x.getCreatePaymentTime() != null && x.getCreatePaymentTime().isAfter(nowTime.plusMinutes(-15))
                    && x.getCreatePaymentTime().isBefore(nowTime.plusMinutes(-3))).collect(Collectors.toList());
            for (var order : orders) {
                String redisKey = String.format("HJ_Lease_Payment_Order:%d_%s", order.getMallid(), order.getOrderNo());
                if(!redisTemplate.getLock(redisKey, order.getOrderNo(), 5000L)){
                    throw new BizException(0, "订单操作频繁");
                }
                try {
                    String paymentID = order.getPayOrderID();
                    if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())
                            || order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())
                            || order.getOrderStatus().equals(LeaseOrderStatusEnum.UF_PAYING.getCode())){
                        paymentID = order.getUfPayOrderID();
                    }
                    if(StringUtils.isEmpty(paymentID)){
                        continue;
                    }
                    //查询支付中心
                    var payState = clientPay.orderStateQuery(new OrderQueryRequest(order.getMallid(), paymentID));
                    if(payState.getCode() == 1 && payState.getData() != null){
                        if(payState.getData().PayOrderState == 1 || payState.getData().PayOrderState == 2){
                            //支付单 有效期内 或 支付中订单
                            continue;
                        }
//                        if(order.getLogs() == null || order.getLogs().isEmpty()){
//                            order.setLogs(new ArrayList<>());
//                        }
                        HJLeaseOrder dbOrder = order.CreateEntity();
//                        dbOrder.setLogs(order.getLogs());

                        if (payState.getData().PayOrderState == 4 || payState.getData().PayOrderState == 6) {
                            var log1 = new ConciseOperateLog(0, "定时查询", LocalDateTime.now(), "订单支付失败，关闭订单");
//                            dbOrder.getLogs().add(log1);
                            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);

                            if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY.getCode())
                                    || order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())
                                    || order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())){

                                dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                                //待支付使用费=订单金额
                                dbOrder.setUfPayAmount(order.getUfOrderAmount());
                                if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())
                                        || order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())){
                                    //todo 归还 积分
                                    autoRefundBonus(dbOrder, true);
                                }else {
                                    leaseOrderRepository.saveEntity(dbOrder);
                                }
                            }else{
                                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
                                //待支付使用费=订单金额
                                dbOrder.setUfPayAmount(order.getUfOrderAmount());
                                //todo 归还 积分
                                autoRefundBonus(dbOrder, true);
                            }
                        }

                        //支付成功
                        if (payState.getData().PayOrderState == 3) {

                            if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY.getCode())){
                                //押金 支付成功
                                DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
                                dbOrder.setPayTime(LocalDateTime.parse(payState.getData().PaymentTime.replace("T", " ").replace("+08:00", ""), df));
                                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                                var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "定时查询", LocalDateTime.now(), "支付中心 ---> 押金支付完成,订单状态变更内容变更为:待出借");
//                                dbOrder.getLogs().add(log2);
                                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);
                                var log3 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "定时查询", LocalDateTime.now(), "物联网平台 ---> 创建物联网订单");
//                                dbOrder.getLogs().add(log3);
                                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);

                                //region 创建订单
                                var createOrderRes = createDeviceOrder(order);
//                                dbOrder.getLogs().addAll(createOrderRes.getT2());

                                if(createOrderRes.getT3() == DeviceOrderStatusEnum.FAIL.getCode()){
                                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                                    boolean refundRes = orderCloseRefundAmount(dbOrder, order, "创建订单失败，退还押金");
                                    continue;
                                }
                                if(createOrderRes.getT3() == DeviceOrderStatusEnum.TIME_OUT.getCode()){
                                    //超时 异常订单  //标记异常
                                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());
                                    leaseOrderRepository.saveEntity(dbOrder);
                                    continue;
                                }

                                //成功
                                var deviceResData = createOrderRes.getT1();
                                //endregion

                                dbOrder.setRefOrderNo(deviceResData.getOrderNo());
                                dbOrder.setSubDeviceNo(deviceResData.getSubDeviceNo());
                                dbOrder.setCabinetNo(deviceResData.getCabinetNo());
                                dbOrder.setLeaseAddress(deviceResData.getBorrowAreaName());
                                dbOrder.setRemandAddress(deviceResData.getReturnAreaName());

                                if(StringUtils.isNotEmpty(deviceResData.getStartTime())){
                                    var sTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getStartTime(), "");
                                    dbOrder.setStartTime(sTime);
                                }
                                dbOrder.setDeviceNo(deviceResData.getDeviceNo());
                                if(StringUtils.isNotEmpty(deviceResData.getEndTime())){
                                    var eTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getEndTime(), "");
                                    dbOrder.setEndTime(eTime);
                                }
                                dbOrder.setUseMinutes(deviceResData.getUseMinutes() != null ? deviceResData.getUseMinutes().longValue() : 0);

                                if(createOrderRes.getT3() == DeviceOrderStatusEnum.WAIT_RETRY.getCode()){
                                    //订单 - 租借中 - 待出借 - 待查询
                                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                                    leaseOrderRepository.saveEntity(dbOrder);

                                    continue;
                                }

                                //订单 - 租借成功 - 待归还
                                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_REMAND.getCode());
                                leaseOrderRepository.saveEntity(dbOrder);

                                continue;
                            }else if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY_USE_FEE.getCode())
                                    || order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())){
                                //无需归还 使用费 支付成功

                                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                                var log4 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "定时查询", LocalDateTime.now(), "支付中心 ---> 使用费支付完成,订单状态变更为:待出借");
//                                dbOrder.getLogs().add(log4);
                                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log4);
                                var log5 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "定时查询", LocalDateTime.now(), "物联网平台 ---> 创建物联网订单");
//                                dbOrder.getLogs().add(log5);
                                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log5);


                                //region 创建订单
                                var createOrderRes = createDeviceOrder(order);
//                                dbOrder.getLogs().addAll(createOrderRes.getT2());

                                if(createOrderRes.getT3() == DeviceOrderStatusEnum.FAIL.getCode()){
                                    //todo 退还权益
                                    boolean refundRes = autoRefundBonus(dbOrder, true);
                                    //todo 退还使用费
                                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                                    orderCloseRefundUFAmount(dbOrder, order, "使用费支付成功，开锁失败，退还使用费");

                                    continue;
                                }
                                if(createOrderRes.getT3() == DeviceOrderStatusEnum.TIME_OUT.getCode()){
                                    //超时 异常订单  //标记异常
                                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());
                                    leaseOrderRepository.saveEntity(dbOrder);
                                    continue;
                                }

                                //成功
                                var deviceResData = createOrderRes.getT1();
                                //endregion

                                dbOrder.setRefOrderNo(deviceResData.getOrderNo());
                                dbOrder.setSubDeviceNo(deviceResData.getSubDeviceNo());
                                dbOrder.setCabinetNo(deviceResData.getCabinetNo());
                                dbOrder.setLeaseAddress(deviceResData.getBorrowAreaName());
                                dbOrder.setRemandAddress(deviceResData.getReturnAreaName());


                                if(StringUtils.isNotEmpty(deviceResData.getStartTime())){
                                    var sTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getStartTime(), "");
                                    dbOrder.setStartTime(sTime);
                                }
                                dbOrder.setDeviceNo(deviceResData.getDeviceNo());
                                if(StringUtils.isNotEmpty(deviceResData.getEndTime())){
                                    var eTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getEndTime(), "");
                                    dbOrder.setEndTime(eTime);
                                }
                                dbOrder.setUseMinutes(deviceResData.getUseMinutes() != null ? deviceResData.getUseMinutes().longValue() : 0);

                                if(createOrderRes.getT3() == DeviceOrderStatusEnum.WAIT_RETRY.getCode()){
                                    //订单 - 租借中，待查询
                                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                                    leaseOrderRepository.saveEntity(dbOrder);

                                    continue;
                                }
                                //订单 - 租借成功
                                dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                                leaseOrderRepository.saveEntity(dbOrder);

                                continue;

                            }else if(order.getOrderStatus().equals(LeaseOrderStatusEnum.UF_PAYING.getCode())){
                                //归还，使用费 支付成功
                                dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode()); // 使用费 支付成功；待退回押金
                                //无需退款直接订单完成
                                if(dbOrder.getPayAmount() == null || dbOrder.getPayAmount().doubleValue() <= 0){
                                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                                    var log6 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "定时查询", LocalDateTime.now(), "支付中心 ---> 使用费支付完成,订单状态变更内容变更为:交易完成");
//                                    dbOrder.getLogs().add(log6);
                                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log6);

                                    leaseOrderRepository.saveEntity(dbOrder);

                                    continue;
                                }
                                var log7 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "定时查询", LocalDateTime.now(), "支付中心 ---> 使用费支付完成,订单状态变更内容变更为:退押金");
//                                dbOrder.getLogs().add(log7);
                                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log7);

                                boolean refundRes = autoRefund(dbOrder, order, "订单完成，退还押金");
                                continue;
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

    //endregion


    //region 支付中心回调
    /**
     * 押金 支付成功通知
     */
    public PayNotifyResponse zjPayNotify(PayNotifyRequest request){
        String redisKey = String.format("HJ_Lease_Order_ZJPayNotify:%s_%s", request.getOrderNo(), request.getPayOrderId());
        if(!redisTemplate.getLock(redisKey, request.getOrderNo(), 5000L)){
            return new PayNotifyResponse(0, "重复通知");
        }
        try{
            //押金回调
            var order = leaseOrderRepository.queryOne(Criteria.where("OrderNo").is(request.getOrderNo()).and("PayOrderID").is(request.getPayOrderId()));
            if(order == null){
                return new PayNotifyResponse(0, "押金订单未找到");
            }
            if (order.getPayAmount().doubleValue() != request.getAmount().doubleValue())
            {
                return new PayNotifyResponse(0, "押金支付金额异常");
            }

            HJLeaseOrder dbOrder = order.CreateEntity();
            DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            dbOrder.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
//            dbOrder.setLogs(order.getLogs());

            if(order.getOrderStatus().equals(LeaseOrderStatusEnum.CLOSE.getCode())){
                //订单超时，退款
                var log1 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 押金支付完成; 异常订单状态,已超时关闭;");
//                dbOrder.getLogs().add(log1);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);

                boolean refundRes = orderCloseRefundAmount(dbOrder, order, "订单超时关闭，退还押金");

                return new PayNotifyResponse(1);

            }

            //todo 订单状态校验
            if(!order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_PAY.getCode())){
                return new PayNotifyResponse(1);
            }

            dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
            var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 押金支付完成,订单状态变更内容变更为:待出借");
//            dbOrder.getLogs().add(log2);
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

            var log3 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "物联网平台 ---> 创建物联网订单");
//            dbOrder.getLogs().add(log3);
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);

            //region 创建订单
            var createOrderRes = createDeviceOrder(order);
//            dbOrder.getLogs().addAll(createOrderRes.getT2());

            if(createOrderRes.getT3() == DeviceOrderStatusEnum.FAIL.getCode()){
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                boolean refundRes = orderCloseRefundAmount(dbOrder, order, "创建订单失败，退还押金");

                return new PayNotifyResponse(1);
            }
            if(createOrderRes.getT3() == DeviceOrderStatusEnum.TIME_OUT.getCode()){
                //超时 异常订单  //标记异常
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());
                leaseOrderRepository.saveEntity(dbOrder);
                return new PayNotifyResponse(1);
            }

            //成功
            var deviceResData = createOrderRes.getT1();
            //endregion

            dbOrder.setRefOrderNo(deviceResData.getOrderNo());
            dbOrder.setSubDeviceNo(deviceResData.getSubDeviceNo());
            dbOrder.setCabinetNo(deviceResData.getCabinetNo());
            dbOrder.setLeaseAddress(deviceResData.getBorrowAreaName());
            dbOrder.setRemandAddress(deviceResData.getReturnAreaName());


            if(StringUtils.isNotEmpty(deviceResData.getStartTime())){
                var sTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getStartTime(), "");
                dbOrder.setStartTime(sTime);
            }
            dbOrder.setDeviceNo(deviceResData.getDeviceNo());
            if(StringUtils.isNotEmpty(deviceResData.getEndTime())){
                var eTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getEndTime(), "");
                dbOrder.setEndTime(eTime);
            }
            dbOrder.setUseMinutes(deviceResData.getUseMinutes() != null ? deviceResData.getUseMinutes().longValue() : 0);

            if(createOrderRes.getT3() == DeviceOrderStatusEnum.WAIT_RETRY.getCode()){
                //订单 - 租借中 - 待查询
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                leaseOrderRepository.saveEntity(dbOrder);

                return new PayNotifyResponse(1);
            }
            //订单 - 租借成功 - 待归还
            dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_REMAND.getCode());
            leaseOrderRepository.saveEntity(dbOrder);

            return new PayNotifyResponse(1);
        }finally {
            redisTemplate.remove(redisKey);
        }

    }
    /**
     *  使用费 支付成功通知
     */
    public PayNotifyResponse zjuPayNotify(PayNotifyRequest request) {
        String redisKey = String.format("HJ_Lease_Order_ZJUPayNotify:%s_%s", request.getOrderNo(), request.getPayOrderId());
        if(!redisTemplate.getLock(redisKey, request.getOrderNo(), 5000L)){
            return new PayNotifyResponse(0, "重复通知");
        }

        try{
            //使用费回调
            var order = leaseOrderRepository.queryOne(Criteria.where("UFOrderNo").is(request.getOrderNo()).and("UFPayOrderID").is(request.getPayOrderId()));
            if(order == null){
                return new PayNotifyResponse(0, "使用费订单未找到");
            }
            if (order.getUfPayAmount().doubleValue() != request.getAmount().doubleValue())
            {
                return new PayNotifyResponse(0, "费用支付金额异常");
            }

            HJLeaseOrder dbOrder = order.CreateEntity();
            DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            dbOrder.setUfPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
//            dbOrder.setLogs(order.getLogs());

            if(order.getReturnType() != null && order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode()) && order.getReturnType().equals(0)){
                //无需归还订单
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                var log1 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 使用费支付完成,订单状态变更为:待出借");
//                dbOrder.getLogs().add(log1);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);

                var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "物联网平台 ---> 创建物联网订单");
//                dbOrder.getLogs().add(log2);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                //region 创建订单
                var createOrderRes = createDeviceOrder(order);
//                dbOrder.getLogs().addAll(createOrderRes.getT2());

                if(createOrderRes.getT3() == DeviceOrderStatusEnum.FAIL.getCode()){
                    //退还权益
                    boolean refundRes = autoRefundBonus(dbOrder, true);

                    //todo 退还使用费 更改订单状态
                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                    orderCloseRefundUFAmount(dbOrder, order, "使用费支付成功，开锁失败，退还使用费");

                    return new PayNotifyResponse(1);
                }
                if(createOrderRes.getT3() == DeviceOrderStatusEnum.TIME_OUT.getCode()){
                    //超时 异常订单  //标记异常
                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.OPEN_DEVICE_TIMEOUT.getCode());

                    leaseOrderRepository.saveEntity(dbOrder);
                    return new PayNotifyResponse(1);
                }

                //成功
                var deviceResData = createOrderRes.getT1();
                //endregion

                dbOrder.setRefOrderNo(deviceResData.getOrderNo());
                dbOrder.setSubDeviceNo(deviceResData.getSubDeviceNo());
                dbOrder.setCabinetNo(deviceResData.getCabinetNo());
                dbOrder.setLeaseAddress(deviceResData.getBorrowAreaName());
                dbOrder.setRemandAddress(deviceResData.getReturnAreaName());


                if(StringUtils.isNotEmpty(deviceResData.getStartTime())){
                    var sTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getStartTime(), "");
                    dbOrder.setStartTime(sTime);
                }
                dbOrder.setDeviceNo(deviceResData.getDeviceNo());
                if(StringUtils.isNotEmpty(deviceResData.getEndTime())){
                    var eTime = DateTimeUtil.getLocalDateTimeFromStr(deviceResData.getEndTime(), "");
                    dbOrder.setEndTime(eTime);
                }
                dbOrder.setUseMinutes(deviceResData.getUseMinutes() != null ? deviceResData.getUseMinutes().longValue() : 0);

                if(createOrderRes.getT3() == DeviceOrderStatusEnum.WAIT_RETRY.getCode()){
                    //订单 - 租借中
                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_LEND.getCode());
                    leaseOrderRepository.saveEntity(dbOrder);

                    return new PayNotifyResponse(1);
                }
                //订单 - 租借成功
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                leaseOrderRepository.saveEntity(dbOrder);

                return new PayNotifyResponse(1);
            }

            //todo 支付成功 异常订单 已超时、已归还积分权益，退还使用费。。。。
            if(order.getOrderStatus().equals(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode())){
                //订单超时，退款
                var log3 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 使用费支付完成; 异常订单状态,已超时关闭;");
//                dbOrder.getLogs().add(log3);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);
                boolean refundRes = orderCloseRefundUFAmount(dbOrder, order, "使用费支付订超时关闭，退还使用费");

                return new PayNotifyResponse(1);
            }

            //todo 订单状态校验
            if(!order.getOrderStatus().equals(LeaseOrderStatusEnum.UF_PAYING.getCode())
                    && !order.getOrderStatus().equals(LeaseOrderStatusEnum.REFUND_FAILED.getCode())){

                return new PayNotifyResponse(1);
            }
//        dbOrder.setUfPayTime(DateTimeUtil.getLocalDateTimeFromStr(request.getPaymentTime(), ""));

            dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode()); // 使用费 支付成功；待退回押金


            //todo 荟聚 - 物品租借归还成功事件
            HJLeaseSuccessNotify notifyRequest = new HJLeaseSuccessNotify();
            notifyRequest.setMallID(order.getMallid());
            notifyRequest.setUserId(order.getUserID());
            notifyRequest.setLeaseType(2);
            notifyRequest.setDeviceNo(order.getDeviceNo());
            notifyRequest.setOrderNo(order.getOrderNo());
            notifyRequest.setStatus(1);
            notifyRequest.setItemTitle(order.getItemTitle());
//            var leaseNotify = energyService.leaseSuccessNotify(notifyRequest);

            //无需退款直接订单完成
            if(order.getPayAmount() == null || order.getPayAmount().doubleValue() <= 0){
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                var log4 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 使用费支付完成,订单状态变更内容变更为:交易完成");
//                dbOrder.getLogs().add(log4);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log4);

                leaseOrderRepository.saveEntity(dbOrder);
                return new PayNotifyResponse(1);
            }
            var log5 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 使用费支付完成,订单状态变更内容变更为:退押金");
//            dbOrder.getLogs().add(log5);
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log5);

            boolean refundRes = autoRefund(dbOrder, order, "订单完成，退还押金");
            if(refundRes){
                return new PayNotifyResponse(1);
            }

            return new PayNotifyResponse(0, "退款异常");
            //endregion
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
        String redisKey = String.format("HJ_Lease_Order_RefundNotify:%s_%s", request.getRefundNo(), request.getRefundId());
        if(!redisTemplate.getLock(redisKey, request.getRefundNo(), 5000L)){
            return new PayNotifyResponse(0, "重复通知");
        }

        try {

            //使用费退款单 - 【异常订单退款】 不做处理
            var ufOrder = leaseOrderRepository.queryOne(Criteria.where("UFRefundOrderID").is(request.getRefundId()));
            if(ufOrder != null){
                return new PayNotifyResponse(1);
            }

            var order = leaseOrderRepository.queryOne(Criteria.where("RefundOrderID").is(request.getRefundId()));
            if (order == null) {
                return new PayNotifyResponse(0, String.format("退款单号为:{0}的退款订单未找到", request.getRefundNo()));
            }
            HJLeaseOrder dbOrder = order.CreateEntity();
//            dbOrder.setLogs(order.getLogs());

            if (request.getSuccess()) {
                if (!order.getOrderStatus().equals(LeaseOrderStatusEnum.REFUNDING.getCode()) && !order.getOrderStatus().equals(LeaseOrderStatusEnum.REFUND_FAILED.getCode()))
                {
                    var log1 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "退款回调", LocalDateTime.now(), "支付中心 ---> 退款完成,收到支付中心退款结果通知，退款结果：成功");
//                    dbOrder.getLogs().add(log1);
                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);
//                    leaseOrderRepository.saveEntity(dbOrder);
                    return new PayNotifyResponse(1, "订单状态不是退款中");
                }
                //判断订单是完成还是关闭
                if (order.getStartTime() != null && order.getEndTime() != null) {
                    //已完成订单退款
                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                } else {
                    //未完成订单退款
                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());
                }
                dbOrder.setRefundTime(LocalDateTime.now());
                var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "退款回调", LocalDateTime.now(), "支付中心 ---> 退款完成,收到支付中心退款结果通知，退款结果：成功");
//                dbOrder.getLogs().add(log2);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                leaseOrderRepository.saveEntity(dbOrder);
            }
            else
            {
                var fail_body = JsonUtil.obj2String(request);
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUND_FAILED.getCode());
                var log3 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "退款回调", LocalDateTime.now(), String.format("支付中心 ---> 退款失败,支付中心退款报文：{0}", fail_body));
//                dbOrder.getLogs().add(log3);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);

                leaseOrderRepository.saveEntity(dbOrder);
            }

            return new PayNotifyResponse(1);
        }finally {
            redisTemplate.remove(redisKey);
        }

    }

    /**
     * 【押金支付成功通知】【异常订单】超时取消 退还押金
     */
    private boolean orderCloseRefundAmount(HJLeaseOrder dbOrder, HJLeaseOrder oldOrder, String refundDes){
        //region 退款单创建 / 退押金
        String refundOrderNo = String.format("%s_Refund",oldOrder.getOrderNo());
        if(oldOrder.getOrderStatus().equals(LeaseOrderStatusEnum.REFUND_FAILED.getCode())){
            refundOrderNo = String.format("%s_Refund_%d",oldOrder.getOrderNo(), create4Code());
        }
        var log1 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 创建押金退款单");
//        dbOrder.getLogs().add(log1);
        operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log1);

        var refResult = clientPay.createRefund(
                new RefundRequest(oldOrder.getPayAmount().doubleValue(), oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), oldOrder.getPayOrderID(),
                refundDes, refundOrderNo));
        if (refResult.getCode() == 1) {
            //创建退款单 成功； 押金退款中
            dbOrder.setRefundOrderID(refResult.getData().RefundId);
            var log2 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 已受理退款，钱款将在1-7个工作日内返还您的账户");
//            dbOrder.getLogs().add(log2);
            operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log2);

            leaseOrderRepository.saveEntity(dbOrder);
            return true;
        }
//        dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE_REFUND_FAILED.getCode());
        var log3 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(),
                String.format("支付中心 ---> 创建退款订单失败:%s", refResult.getMessage()));
//        dbOrder.getLogs().add(log3);
        operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log3);

        leaseOrderRepository.saveEntity(dbOrder);

        //endregion
        return false;
    }

    /**
     * 【使用费支付成功通知】【异常订单】超时取消，退还积分及权益 #退还使用费
     * 【无需归还订单】【开锁失败】 #退还使用费
     */
    private boolean orderCloseRefundUFAmount(HJLeaseOrder dbOrder, HJLeaseOrder oldOrder, String refundDes){
        //region 退款单创建 / 退押金
        String refundOrderNo = String.format("%s_Refund",oldOrder.getUfOrderNo());
        if(oldOrder.getOrderStatus().equals(LeaseOrderStatusEnum.REFUND_FAILED.getCode())){
            refundOrderNo = String.format("%s_Refund_%d",oldOrder.getUfOrderNo(), create4Code());
        }
        var log1 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 创建使用费退款单");
        operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log1);

        var refResult = clientPay.createRefund(
                new RefundRequest(oldOrder.getUfPayAmount().doubleValue(), oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), oldOrder.getUfPayOrderID(),
                        refundDes, refundOrderNo));
        if (refResult.getCode() == 1) {
            //创建退款单 成功； 押金退款中
            dbOrder.setUfRefundOrderID(refResult.getData().RefundId);
            var log2 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 已受理退款，钱款将在1-7个工作日内返还您的账户");
            operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log2);

            leaseOrderRepository.saveEntity(dbOrder);
            return true;
        }
        var log3 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(),
                String.format("支付中心 ---> 创建退款订单失败:%s", refResult.getMessage()));
        operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log3);

        leaseOrderRepository.saveEntity(dbOrder);

        //endregion
        return false;
    }

    /**
     * 订单完结 退还押金
     */
    private boolean autoRefund(HJLeaseOrder dbOrder, HJLeaseOrder oldOrder, String refundDes){
        //region 退款单创建 / 退押金
        String refundOrderNo = String.format("%s_Refund",oldOrder.getOrderNo());
        if(oldOrder.getOrderStatus().equals(LeaseOrderStatusEnum.REFUND_FAILED.getCode())){
            refundOrderNo = String.format("%s_Refund_%d",oldOrder.getOrderNo(), create4Code());
        }
        var refResult = clientPay.createRefund(new RefundRequest(oldOrder.getPayAmount().doubleValue(),oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), oldOrder.getPayOrderID(),
                refundDes, refundOrderNo));
        if (refResult.getCode() == 1) {
            //创建退款单 成功； 押金退款中
            dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode());
            dbOrder.setRefundOrderID(refResult.getData().RefundId);
            var log1 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(), "支付中心 ---> 已受理退款，钱款将在1-7个工作日内返还您的账户");
//            dbOrder.getLogs().add(log1);
            operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log1);

            leaseOrderRepository.saveEntity(dbOrder);
            return true;
        }
        dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUND_FAILED.getCode());
        var log2 = new ConciseOperateLog(oldOrder.getUserID() == null ? 0 : oldOrder.getUserID(), "支付回调", LocalDateTime.now(),
                String.format("支付中心 ---> 创建退款订单失败:%s", refResult.getMessage()));
//        dbOrder.getLogs().add(log2);
        operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log2);

        leaseOrderRepository.saveEntity(dbOrder);

        //endregion
        return false;
    }

    private boolean autoRefundBonus(HJLeaseOrder orderEntity, boolean queryOrder){

        HJLeaseOrder order = orderEntity;
        if(queryOrder && orderEntity.getId() > 0){
            Criteria criteria = Criteria.where(DBConsts.ID).is(order.getId());
             order = leaseOrderRepository.queryOne(criteria, true);
        }

        //todo 归还 会员权益、
        if(order.isHasMemberDiscount()){
            Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and("OrderNo").is(order.getOrderNo()).and("Type").is(2).and("Status").is(1);
            var deductionRecord = leaseDeductionRepository.queryOne(wherePoint);
            if(deductionRecord != null){
                ConciseOperateLog log = new ConciseOperateLog(order.getUserID() != null ? order.getUserID() : 0, "", LocalDateTime.now(), "返还会员权益");
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

                leaseDeductionRepository.changeRecordStatus(deductionRecord.getId(), 2, log);

                orderEntity.setHasMemberDiscount(false);
            }
        }
        //todo 归还积分
        if(order.getUfPayBonus() != null && order.getUfPayBonus().doubleValue() > 0 && order.getBonusStatus() == 1){
            //查抵扣记录
            Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and("OrderNo").is(order.getOrderNo()).and("Type").is(1).and("Status").is(1);
            var deductionRecord = leaseDeductionRepository.queryOne(wherePoint);

            if(deductionRecord != null){
                //region 回滚积分
                try {
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(order.getMallid());
                    modifyVipBonusRevokeRequest.setUserID(order.getUserID());
                    modifyVipBonusRevokeRequest.setBonusAction(2000);
                    modifyVipBonusRevokeRequest.setBonus(order.getUfPayBonus());
                    modifyVipBonusRevokeRequest.setRollBackRefID(order.getBonusRefID() + "_Revoke");
                    modifyVipBonusRevokeRequest.setRefID(order.getBonusRefID());
                    modifyVipBonusRevokeRequest.setReason("租借-积分抵扣回滚");
                    var revokeResult=clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if(revokeResult.getCode() == 1){
                        ConciseOperateLog log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "回滚积分成功");
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

                        orderEntity.setBonusStatus(2);
                        orderEntity.setUfPayBonus(null);
                        leaseOrderRepository.saveEntity(orderEntity);
                        if(deductionRecord != null){
                            leaseDeductionRepository.changeRecordStatus(deductionRecord.getId(), 2, log);
                        }
                        return true;
                    }else{
                        ConciseOperateLog log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "回滚积分失败-".concat(revokeResult.getMessage()));
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

                        orderEntity.setBonusStatus(-2);
                        if(deductionRecord != null){
                            leaseDeductionRepository.changeRecordStatus(deductionRecord.getId(), -2, log);
                        }
                    }
                }catch (Exception ex){
                    ConciseOperateLog log = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "回滚积分失败-".concat(ex.getMessage()));
                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

                    orderEntity.setBonusStatus(-2);
                    if(deductionRecord != null){
                        leaseDeductionRepository.changeRecordStatus(deductionRecord.getId(), -2, log);
                    }
                }
                //endregion
            }
        }
        leaseOrderRepository.saveEntity(orderEntity);
        return true;
    }

    private CreateDeviceOrderResponse createDeviceOrder(HJLeaseOrder order){

        var result = new CreateDeviceOrderResponse();
        List<ConciseOperateLog> logs = new ArrayList<>();
        //创建物联网 订单 + 开锁
        var deviceRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(order.getMallid());
            setMethod("CreateDeviceOrder");
            setArgs(new ArrayList<>() {{
                add(order.getDeviceNo());
                add(order.getOrderNo());
                add(order.getDeviceType() == null ? "" : order.getDeviceType() .toString());
                add(order.getSubDeviceType() == null ? "" : order.getSubDeviceType().toString());
            }});
        }});
        String msg = StringUtils.isNotEmpty(deviceRes.getMessage()) ? deviceRes.getMessage() :  "";
        if (deviceRes.getCode() != 1 || deviceRes.getData() == null){
            //创建订单失败，退
            var log1 =new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), String.format("物联网平台 ---> 创建订单失败 %s", msg));
            logs.add(log1);
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);


            if(deviceRes.getMessage().contains("第三方接口超时")){
                var log2 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 创建订单超时，补偿查询");
                logs.add(log2);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                //查询 订单
                var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(order.getMallid());
                    setMethod("GetDeviceOrder");
                    setArgs(new ArrayList<>() {{
                        add(order.getOrderNo());
                        add(order.getDeviceNo());
                    }});
                }});
                String queryMsg = StringUtils.isNotEmpty(queryRes.getMessage()) ? queryRes.getMessage() :  "";
                if(queryRes.getCode() != 1 || queryRes.getData() == null){
                    if(queryRes.getMessage().contains("第三方接口超时")){
                        var log3 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), String.format("物联网平台 ---> 查询超时，标记异常订单 %s", queryMsg));
                        logs.add(log3);
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);

                        result.setT2(logs);
                        result.setT3(DeviceOrderStatusEnum.TIME_OUT.getCode());
                        return result;
                    }
                    var log4 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), String.format("物联网平台 ---> 查询订单失败 %s", queryMsg));
                    logs.add(log4);
                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log4);


                    result.setT2(logs);
                    result.setT3(DeviceOrderStatusEnum.FAIL.getCode());
                    return result;
                }

                var queryResData = queryRes.getFormatData(CreateDeviceOrderRes.class);
                if(queryResData == null || queryResData.getOrderStatus() == null){
                    //查询失败
                    var log5 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 查询订单失败");
                    logs.add(log5);
                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log5);

                    result.setT2(logs);
                    result.setT3(DeviceOrderStatusEnum.FAIL.getCode());
                    return result;
                }
                if(queryResData.getOrderStatus() != 1){
                    //无需归还订单 纸巾机订单 状态2 ，已归还，特殊处理；
                    if(queryResData.getOrderStatus() == 2 && order.getReturnType() != null && order.getReturnType().equals(0)
                            && order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())){

                        var log10 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 查询订单成功");
                        logs.add(log10);
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log10);

                        result.setT1(queryResData);
                        result.setT2(logs);
                        result.setT3(DeviceOrderStatusEnum.IN_USE.getCode());
                        return result;
                    }

                    if(queryResData.getOrderStatus() == 3){
                        var log9 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 创建订单异常，待查询结果");
                        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log9);

                        //todo 雨伞开锁 特殊状态，需要反查订单状态
                        orderTaskRepository.addTask(order.getMallid(), order.getOrderNo());

                        //当做成功处理
                        result.setT1(queryResData);
                        result.setT2(logs);
                        result.setT3(DeviceOrderStatusEnum.WAIT_RETRY.getCode());
                        return result;
                    }

                    //创建订单失败，退押金
                    var log9 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 异常订单");
                    logs.add(log9);
                    operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log9);

                    result.setT2(logs);
                    result.setT3(DeviceOrderStatusEnum.FAIL.getCode());
                    return result;
                }
                var log6 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 查询订单成功");
                logs.add(log6);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log6);
//                order.setCabinetNo(queryResData.getCabinetNo());
//                leaseOrderRepository.updateCabinetNoByOrderNo(order.getMallid(), order.getOrderNo(), queryResData.getCabinetNo());

                result.setT1(queryResData);
                result.setT2(logs);
                result.setT3(DeviceOrderStatusEnum.IN_USE.getCode());
                return result;
            }
            result.setT2(logs);
            return result;
        }

        var deviceResData = deviceRes.getFormatData(CreateDeviceOrderRes.class);
        if(deviceResData == null || deviceResData.getOrderStatus() == null){
            //创建订单失败，退押金
            var log7 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 创建订单失败");
            logs.add(log7);
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log7);

            result.setT2(logs);
            result.setT3(DeviceOrderStatusEnum.FAIL.getCode());
            return result;
        }

        //todo 正常订单 返回1；雨伞订单返回3 ； 纸巾机订单返回2；
        if(deviceResData.getOrderStatus() != 1) {
            //无需归还订单
            //积分抵扣使用费订单 - 当前订单状态为     WAIT_PAY_USE_FEE(4, "无需归还，待支付费用"),
            //有使用费订单 - 当前订单状态为  PAYING_USE_FEE(14, "无需归还，使用费支付中"),
            //都是中间状态， 未及时更新数据表 - 进入下单逻辑，基本可以确认订单已完成支付；  不做状态判断 ： && order.getOrderStatus().equals(LeaseOrderStatusEnum.PAYING_USE_FEE.getCode())
            if(deviceResData.getOrderStatus() == 2 && order.getReturnType() != null && order.getReturnType().equals(0)){

                var log10 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 创建订单成功");
                logs.add(log10);
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log10);

                result.setT1(deviceResData);
                result.setT2(logs);
                result.setT3(DeviceOrderStatusEnum.IN_USE.getCode());
                return result;
            }

            if (deviceResData.getOrderStatus() == 3) {
                var log9 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 创建订单异常，待查询结果");
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log9);

                //todo 雨伞开锁 特殊状态，需要反查订单状态
                orderTaskRepository.addTask(order.getMallid(), order.getOrderNo());

                //当做成功处理
                result.setT1(deviceResData);
                result.setT2(logs);
                result.setT3(DeviceOrderStatusEnum.WAIT_RETRY.getCode());
                return result;
            }

            //创建订单失败，退押金
            var log7 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 创建订单异常");
            logs.add(log7);
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log7);

            result.setT2(logs);
            result.setT3(DeviceOrderStatusEnum.FAIL.getCode());
            return result;
        }


        var log8 = new ConciseOperateLog(order.getUserID() == null ? 0 : order.getUserID(), "", LocalDateTime.now(), "物联网平台 ---> 创建订单成功");
        logs.add(log8);
        operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log8);

//        order.setCabinetNo(deviceResData.getCabinetNo());
//        leaseOrderRepository.updateCabinetNoByOrderNo(order.getMallid(), order.getOrderNo(), deviceResData.getCabinetNo());

        result.setT1(deviceResData);
        result.setT2(logs);
        result.setT3(DeviceOrderStatusEnum.IN_USE.getCode());
        return result;

    }

    //endregion

    private int create4Code() {
        Random random = new Random();
        int randomNumber = random.nextInt(9000) + 1000; // 生成1000到9999之间的随机数
        return randomNumber;
    }

    //endregion

    //region 发消息
    private void sendMessage(final HJLeaseOrder finalOrder, final HJLeaseOrder finalDBOrder){
        //region 发消息模板 推送消息
        try {
            CompletableFuture.runAsync(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJu_Lease_OrderNotice";//订单通知

                Map<String, String> parameters = new HashMap<>();
                parameters.put("ItemTitle", Objects.requireNonNullElse(finalOrder.getItemTitle(), ""));//租借物品名称
                parameters.put("StartTime", Objects.requireNonNullElse(DateTimeUtil.getLocalDateTimeToStr(finalOrder.getStartTime(), null), ""));//开始时间
                parameters.put("EndTime", Objects.requireNonNullElse(DateTimeUtil.getLocalDateTimeToStr(finalDBOrder.getEndTime(), null), ""));//结束时间
                parameters.put("UseMinutes", Objects.requireNonNullElse(finalDBOrder.getUseMinutes().toString(), ""));//租借时长
                parameters.put("OrderAmount", Objects.requireNonNullElse(finalDBOrder.getUfOrderAmount().toString(), ""));//使用费金额
                parameters.put("OrderNo", Objects.requireNonNullElse(finalOrder.getOrderNo(), ""));//订单编号
                sendRequest.Parameters = parameters;
                sendRequest.MallId = finalOrder.getMallid();
                var userAuth = new UserAuth();
                userAuth.UserId = finalOrder.getUserID();
                userAuth.Mobile = finalOrder.getMobile();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion
    }
    //endregion

    //region public method
    private void logAndSave(HJLeaseOrder orderInfo, String operatorName, String logMessage) {
        var log = new ConciseOperateLog(
                orderInfo.getUserID() == null ? 0 : orderInfo.getUserID(),
                operatorName,
                LocalDateTime.now(),
                logMessage
        );
        operateLogRepository.save(orderInfo.getMallid(), orderInfo.getOrderNo(), HJLeaseOrder.class.getName(), log);
    }
    private void handleFailedQuery(HJLeaseOrder orderInfo) {

        //订单创建失败 1：有押金，退押金 2：无押金 退权益，退使用费
        HJLeaseOrder dbOrder = orderInfo.CreateEntity();
        dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode()); // 订单关闭

        if (orderInfo.getPayAmount() != null && orderInfo.getPayAmount().compareTo(BigDecimal.ZERO) > 0) {
            logAndSave(orderInfo, "定时任务", "订单关闭，退还押金");
            orderCloseRefundAmount(dbOrder, orderInfo, "创建订单失败，退还押金");
        } else {
            autoRefundBonus(dbOrder, true);
            if (orderInfo.getUfPayAmount() != null && orderInfo.getUfPayAmount().compareTo(BigDecimal.ZERO) > 0) {
                logAndSave(orderInfo, "定时任务", "订单关闭，退还已支付使用费");
                orderCloseRefundUFAmount(dbOrder, orderInfo, "创建订单失败，退还使用费");
            }
        }
    }
    //endregion
}
