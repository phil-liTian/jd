package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.hj.LeaseDeviceTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.LeaseOrderStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.annotations.Desensitized;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.hjlease.*;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseItemDetailResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseItemResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseOrderResponse;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomV3Client;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.customv3.service.HJLeaseSuccessNotify;
import com.jd.mallcoo.custom.mpcore.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.mpcore.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.lease.HJLeaseDeductionRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.lease.HJLeaseItemRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.lease.HJLeaseOrderRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseItem;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.Duration;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Random;

@Service
public class HuiJuLeaseService extends ServiceBase {
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private CustomV3Client customV3ServiceClient;
    @Autowired
    private HJLeaseItemRepository leaseItemRepository;
    @Autowired
    private HJLeaseOrderRepository leaseOrderRepository;
    @Autowired
    private HJLeaseDeductionRecordRepository leaseDeductionRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;


    public Pager<GetLeaseItemResponse> getLeaseItemList(GetLeaseItemListRequest request){
        Pager<GetLeaseItemResponse> pageInfo = leaseItemRepository.qryLeaseItemListPage(request);
        return pageInfo;
    }

    public GetLeaseItemDetailResponse getLeaseItemDetail(IdRequest request){
        GetLeaseItemDetailResponse result = new GetLeaseItemDetailResponse();

        //region 获取商场卡信息
        var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //endregion
        List<GetLeaseItemDetailResponse.MemberCardModel> cardModelList = ModelConverterUtil.toVos(cardData.getData(), GetLeaseItemDetailResponse.MemberCardModel.class);
        if(request.getId() > 0){
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            var info = leaseItemRepository.queryOne(criteria);
            if(info == null){
                throw new BizException(0, "物品详情不存在！");
            }
            result = ModelConverterUtil.toVo(info, GetLeaseItemDetailResponse.class);
            result.setMemberCardList(cardModelList);
            return result;
        }
        result.setId(0L);
        result.setMemberCardList(cardModelList);
        return result;
    }

    public Boolean changeLeaseItemStatus(UpdateLeaseItemStatusRequest request){
        HJLeaseItem entity = HJLeaseItem.CreateEntity(HJLeaseItem.class);
        if (request.getStatus() != null && request.getId() != null) {
            if (request.getStatus() == 1) {
                //上架
                entity.setStatus(1);
            } else if (request.getStatus() == 2) {
                //下架
                entity.setStatus(2);
            } else if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            HJLeaseItem queryById = leaseItemRepository.queryOne(criteria);

            if (queryById == null) {
                throw new BizException(0, "此物品信息不存在！");
            }

            if(request.getStatus() == 1){
                // 验证 物品类型
                if(queryById.getDeviceType() == null){
                    throw new BizException(0, "请先完善必填字段");
                }
                var binCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId()).and("DeviceType").is(queryById.getDeviceType());//and("Status").is(1)
                var binCardValue = leaseItemRepository.query(binCriteria);
                if(!binCardValue.isEmpty()){
                    //当前物品类型 已存在
                    throw new BizException(0, "当前物品类型已存在");
                }
            }

            defaualVal(entity);

            if (leaseItemRepository.updateById(entity)) {
                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }

    public Boolean updateLeaseItem(UpdateLeaseItemRequest request){

        // 验证 物品类型 不能相同
        var binCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId()).and("DeviceType").is(request.getDeviceType());//and("Status").is(1)
        var binCardValue = leaseItemRepository.query(binCriteria);
        if(!binCardValue.isEmpty()){
            throw new BizException(0, "当前物品类型已存在");
        }

        //实体构建
        HJLeaseItem entity = ModelConverterUtil.toVo(request, HJLeaseItem.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //修改或新增
        HJLeaseItem globalConfigSaveOrUpdate = leaseItemRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }


    //region 订单 管理
    @Desensitized(sourceType = 3)
    public Pager<GetLeaseOrderResponse> getLeaseOrderList(GetLeaseOrderListRequest request){
        Pager<GetLeaseOrderResponse> pageInfo = leaseOrderRepository.qryLeaseOrderListPage(request);
        for (GetLeaseOrderResponse orderInfo : pageInfo.getData()) {
            if(orderInfo.getUfOrderAmount() != null && orderInfo.getOrderStatus().equals(LeaseOrderStatusEnum.SUCCESS.getCode())){
                if(orderInfo.getUfPayAmount() != null){
                    orderInfo.setTotalDeductionAmount(orderInfo.getUfOrderAmount().subtract(orderInfo.getUfPayAmount()));
                }else{
                    orderInfo.setTotalDeductionAmount(orderInfo.getUfOrderAmount());
                }
            }
            //未实际支付使用费  、  实缴金额
            if(orderInfo.getUfPayTime() == null){
                orderInfo.setUfPayAmount(null);
            }
        }
        return pageInfo;
    }

    public Boolean lossByAdmin(IdRequest request){

        //region 查询订单状态
        Criteria whereOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var orderModel = leaseOrderRepository.queryOne(whereOrder);
        if (orderModel == null) {
            throw new BizException(0, "未找到订单");
        }
        //endregion
        //判断状态
        if (orderModel.getOrderStatus() != LeaseOrderStatusEnum.WAIT_REMAND.getCode())
        {
            throw new BizException(0, "该订单不支持做遗失操作");
        }

        HJLeaseOrder dbOrder = orderModel.CreateEntity();
//        dbOrder.setLogs(orderModel.getLogs());
        dbOrder.setOrderStatus(LeaseOrderStatusEnum.LOSS.getCode());
        var log = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("管理员操作：订单遗失"));
//        dbOrder.getLogs().add(log);
        operateLogRepository.save(orderModel.getMallid(), orderModel.getOrderNo(), HJLeaseOrder.class.getName(), log);
        leaseOrderRepository.saveEntity(dbOrder);

        return true;
    }


    public Boolean remandByAdmin(RemandByAdminRequest request){

        //region 查询订单状态
        Criteria whereOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var orderModel = leaseOrderRepository.queryOne(whereOrder);
        if (orderModel == null) {
            throw new BizException(0, "未找到订单");
        }
        //endregion
        //判断状态
        if (orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_REMAND.getCode()
                || orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_LEND.getCode()
                || orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_UF_PAY.getCode())
        {
            if(orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_REMAND.getCode()
                    || orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_LEND.getCode()){

                HJLeaseOrder orderEntity = orderModel.CreateEntity();
                orderEntity.setRemarks("手动结束");
                leaseOrderRepository.saveEntity(orderEntity);

            }

            if(orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_LEND.getCode()){
                //订单完结 ，已支付押金 退押金； 已支付使用费，退使用费
                var log = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("管理员操作：订单完结"));
                operateLogRepository.save(orderModel.getMallid(), orderModel.getOrderNo(), HJLeaseOrder.class.getName(), log);

                if(orderModel.getReturnType() == 0){  //无需归还 退使用费

                    //todo 退还权益
                    autoRefundBonus(orderModel);
                    //todo 退还使用费
                    orderCloseRefundUFAmount(orderModel, getCurrUser().getId(), getCurrUser().getName());

                }else if(orderModel.getReturnType() == 1){   //需归还 退还押金
                    //todo 退还押金
                    autoRefundPayAmount(orderModel, getCurrUser().getId(), getCurrUser().getName());
                }


            }else if(orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_REMAND.getCode() || orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_UF_PAY.getCode()){
                if(request.getEndTime() == null){
                    throw new BizException(0, "归还操作，需选择归还时间");
                }
                //校验 结束时间；大于开始时间；小于当前时间
                if(request.getEndTime().isAfter(LocalDateTime.now()) || orderModel.getStartTime().isAfter(request.getEndTime())){
                    throw new BizException(0, "归还操作，需选择正确的归还时间");
                }

                ConciseOperateLog log;
                if(orderModel.getOrderStatus() == LeaseOrderStatusEnum.WAIT_UF_PAY.getCode()){
                    log = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("管理员操作：修改订单归还时间"));

                }else {
                    log = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("管理员操作：订单归还"));
                }
                operateLogRepository.save(orderModel.getMallid(), orderModel.getOrderNo(), HJLeaseOrder.class.getName(), log);

                HJLeaseOrder dbOrder = orderModel.CreateEntity();
                //订单完结， 待支付使用费
                dbOrder.setOrderStatus(LeaseOrderStatusEnum.WAIT_UF_PAY.getCode());
                dbOrder.setEndTime(request.getEndTime());
                //计算使用时间
                Duration duration = Duration.between(orderModel.getStartTime(), dbOrder.getEndTime());
                dbOrder.setUseMinutes(duration.toMinutes());

                if(!CollectionUtils.isEmpty(orderModel.getServiceChargeList())){
                    if(orderModel.getServiceType() == 0){
                        //单次费用
                        var amountConfig = orderModel.getServiceChargeList().get(0);
                        dbOrder.setUfOrderAmount(amountConfig.getAmount());

                    }else if(orderModel.getServiceType() == 1){
                        //计时费用
                        var amountConfig = orderModel.getServiceChargeList().get(0);
                        if(orderModel.getDeviceType() != null && orderModel.getDeviceType() == LeaseDeviceTypeEnum.CABINET.getCode() && orderModel.getSubDeviceType() != null){
                            amountConfig = orderModel.getServiceChargeList().stream().filter(x -> x.getLockerType() != null && x.getLockerType() == orderModel.getSubDeviceType()).findFirst().orElse(null);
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
                }

                if(dbOrder.getUfOrderAmount() == null || dbOrder.getUfOrderAmount().compareTo(BigDecimal.ZERO) == 0){
                    //无需支付，直接完结订单
                    var log1 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("订单未产生使用费用，系统自动结束订单"));
                    operateLogRepository.save(orderModel.getMallid(), orderModel.getOrderNo(), HJLeaseOrder.class.getName(), log1);
//                    dbOrder.setUfPayTime(LocalDateTime.now());
                    dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode()); // 使用费 支付成功；待退回押金

                    //todo 荟聚 - 物品租借归还成功事件
                    HJLeaseSuccessNotify notifyRequest = new HJLeaseSuccessNotify();
                    notifyRequest.setMallID(orderModel.getMallid());
                    notifyRequest.setUserId(orderModel.getUserID());
                    notifyRequest.setLeaseType(2);
                    notifyRequest.setDeviceNo(orderModel.getDeviceNo());
                    notifyRequest.setOrderNo(orderModel.getOrderNo());
                    notifyRequest.setStatus(1);
                    notifyRequest.setItemTitle(orderModel.getItemTitle());
//                    var leaseNotify = customV3ServiceClient.LeaseSuccessNotify(notifyRequest);

                    if(orderModel.getPayAmount() == null || orderModel.getPayAmount().doubleValue() <= 0){
                        dbOrder.setOrderStatus(LeaseOrderStatusEnum.SUCCESS.getCode());
                        var log4 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "订单未支付押金，无需退款；订单状态变更为：交易完成");
                        operateLogRepository.save(orderModel.getMallid(), orderModel.getOrderNo(), HJLeaseOrder.class.getName(), log4);
                        leaseOrderRepository.saveEntity(dbOrder);

                        return true;
                    }

                    var log5 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "订单状态变更内容变更为:退押金");
                    operateLogRepository.save(orderModel.getMallid(), orderModel.getOrderNo(), HJLeaseOrder.class.getName(), log5);

                    boolean refundRes = autoRefund(dbOrder, orderModel, "订单完成，退还押金");

                    return true;
                }

                leaseOrderRepository.saveEntity(dbOrder);

            }

            return true;
        }

        throw new BizException(0, "该订单不支持归还操作");

    }

    public List<OperateLogDto> getLeaseOrderLogs(IdRequest request) {
        var orderByID = leaseOrderRepository.getStoredCardOrderByID(request.getId());
        if (orderByID == null) {
            throw new BizException(0, "订单不存在");
        }
        Criteria logWhere = Criteria.where(DBConsts.MAll_ID).is(orderByID.getMallid()).and("SourceTable").is(HJLeaseOrder.class.getName()).and("SourceNo").is(orderByID.getOrderNo());
        var logList = operateLogRepository.query(new Query(logWhere), q->q.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)));
        return ModelConverterUtil.toVos(logList, OperateLogDto.class);
    }

    private boolean autoRefundBonus(HJLeaseOrder order){

        HJLeaseOrder orderEntity = order.CreateEntity();
        orderEntity.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());

        //todo 归还 会员权益、
        if(order.isHasMemberDiscount()){
            Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and("OrderNo").is(order.getOrderNo()).and("Type").is(2).and("Status").is(1);
            var deductionRecord = leaseDeductionRepository.queryOne(wherePoint);
            if(deductionRecord != null){
                ConciseOperateLog log = new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "返还会员权益");
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

                if(deductionRecord != null){
                    leaseDeductionRepository.changeRecordStatus(deductionRecord.getId(), 2, log);
                }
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

//                        orderEntity.getLogs().add(log);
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
        return false;
    }

    /**
     * 【无需归还订单】 #退还使用费
     */
    private boolean orderCloseRefundUFAmount(HJLeaseOrder order, long currUserID, String currUserName){

        if(order.getUfPayAmount().compareTo(BigDecimal.ZERO) > 0){
            //region 退款单创建 / 退押金
            String refundOrderNo = String.format("%s_Refund",order.getUfOrderNo());
            if(order.getOrderStatus().equals(LeaseOrderStatusEnum.REFUND_FAILED.getCode())){
                refundOrderNo = String.format("%s_Refund_%d",order.getUfOrderNo(), create4Code());
            }
            var log1 = new ConciseOperateLog(currUserID, currUserName, LocalDateTime.now(), "管理员操作 ---> 创建使用费退款单");
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);

            var refResult = clientPay.createRefund(
                    new RefundRequest(order.getUfPayAmount().doubleValue(), order.getUserID() == null ? 0 : order.getUserID(), order.getUfPayOrderID(),
                            "管理员操作结单，退还使用费", refundOrderNo));
            if (refResult.getCode() == 1) {
                //创建退款单 成功； 退款中
                var log2 = new ConciseOperateLog(currUserID, currUserName, LocalDateTime.now(), "支付中心 ---> 已受理退款，钱款将在1-7个工作日内返还您的账户");
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

                HJLeaseOrder dbOrder = order.CreateEntity();
                dbOrder.setUfRefundOrderID(refResult.getData().RefundId);
                leaseOrderRepository.saveEntity(dbOrder);
                return true;
            }
            var log3 = new ConciseOperateLog(currUserID, currUserName, LocalDateTime.now(),
                    String.format("支付中心 ---> 创建退款订单失败:%s", refResult.getMessage()));
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log3);
        }


        //endregion
        return false;
    }

    /**
     * 管理员操作完结 退还押金
     */
    private boolean autoRefundPayAmount(HJLeaseOrder order, long currUserID, String currUserName){
        HJLeaseOrder dbOrder = order.CreateEntity();
        dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE.getCode());

        if(order.getPayAmount().compareTo(BigDecimal.ZERO) > 0){
            //region 退款单创建 / 退押金
            String refundOrderNo = String.format("%s_Refund",order.getOrderNo());
            if(order.getOrderStatus().equals(LeaseOrderStatusEnum.CLOSE_REFUND_FAILED.getCode())){
                refundOrderNo = String.format("%s_Refund_%d",order.getOrderNo(), create4Code());
            }
            var log = new ConciseOperateLog(currUserID, currUserName, LocalDateTime.now(), "管理员操作 ---> 创建押金退款单");
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log);

            var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(),order.getUserID() == null ? 0 : order.getUserID(), order.getPayOrderID(),
                    "管理员操作结单，退还押金", refundOrderNo));
            if (refResult.getCode() == 1) {
                //创建退款单 成功； 押金退款中
//                dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUNDING.getCode());
                dbOrder.setRefundOrderID(refResult.getData().RefundId);
                var log1 = new ConciseOperateLog(currUserID, currUserName, LocalDateTime.now(), "支付中心 ---> 已受理退款，钱款将在1-7个工作日内返还您的账户");
                operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log1);

                leaseOrderRepository.saveEntity(dbOrder);
                return true;
            }
            dbOrder.setOrderStatus(LeaseOrderStatusEnum.CLOSE_REFUND_FAILED.getCode());
            var log2 = new ConciseOperateLog(currUserID, currUserName, LocalDateTime.now(),
                    String.format("支付中心 ---> 创建退款订单失败:%s", refResult.getMessage()));
            operateLogRepository.save(order.getMallid(), order.getOrderNo(), HJLeaseOrder.class.getName(), log2);

            leaseOrderRepository.saveEntity(dbOrder);

            return true;
            //endregion
        }
        leaseOrderRepository.saveEntity(dbOrder);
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
            var log1 = new ConciseOperateLog(0, "管理员操作", LocalDateTime.now(), "支付中心 ---> 已受理退款，钱款将在1-7个工作日内返还您的账户");
            operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log1);

            leaseOrderRepository.saveEntity(dbOrder);
            return true;
        }
        dbOrder.setOrderStatus(LeaseOrderStatusEnum.REFUND_FAILED.getCode());
        var log2 = new ConciseOperateLog(0, "管理员操作", LocalDateTime.now(),
                String.format("支付中心 ---> 创建退款订单失败:%s", refResult.getMessage()));
        operateLogRepository.save(oldOrder.getMallid(), oldOrder.getOrderNo(), HJLeaseOrder.class.getName(), log2);

        leaseOrderRepository.saveEntity(dbOrder);

        //endregion
        return false;
    }


    private int create4Code() {
        Random random = new Random();
        int randomNumber = random.nextInt(9000) + 1000; // 生成1000到9999之间的随机数
        return randomNumber;
    }



    //endregion


    //region test
    public Boolean updateLeaseOrderInfo(UpdateLeaseOrderRequest request) {
        var orderByID = leaseOrderRepository.getStoredCardOrderByID(request.getId());
        if (orderByID == null) {
            return false;
        }
        if(request.getUserID() == null || request.getUserID() == 0 ){
            return false;
        }

        var mallCardData = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserID(), null, null));
        if (mallCardData.getCode() != 1) {
            return false;
        }
        var mallCardInfo = mallCardData.getData();

        HJLeaseOrder dbOrder = orderByID.CreateEntity();
        dbOrder.setUserID(request.getUserID());
        dbOrder.setUuid(request.getUuid());
        dbOrder.setMobile(mallCardInfo.getMobile());
        dbOrder.setCardNo(mallCardInfo.getCardNo());
        dbOrder.setCardTypeID(mallCardInfo.getCardTypeID());
        dbOrder.setCardTitle(mallCardInfo.getCardTitle());
        dbOrder.setCardLevel(mallCardInfo.getCardLevel());
        leaseOrderRepository.updateOrderInfo(dbOrder);
        return true;
    }

    //endregion
}
