package com.jd.paas.custom.service.core.service;

import cn.hutool.core.convert.Convert;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.paas.custom.common.enums.CompensateStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.pojo.mongo.pos.PayInfoEntity;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrder;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrderLog;
import com.jd.paas.custom.service.contract.request.PayNotifyRequest;
import com.jd.paas.custom.service.contract.request.RefundByTradeNoRequest;
import com.jd.paas.custom.service.contract.request.RefundCheckByTradeNoRequest;
import com.jd.paas.custom.service.contract.request.point.GetPointDeductionRequest;
import com.jd.paas.custom.service.contract.response.PayNotifyResponse;
import com.jd.paas.custom.service.contract.response.dto.RefundResultDto;
import com.jd.paas.custom.service.contract.response.point.GetPointDeductionResponse;
import com.jd.paas.custom.service.core.client.coupon.ClientCoupon;
import com.jd.paas.custom.service.core.client.coupon.dto.ByBusinessIDRequest;
import com.jd.paas.custom.service.core.client.coupon.dto.CouponBaseResponse;
import com.jd.paas.custom.service.core.client.imssend.ImsSendClient;
import com.jd.paas.custom.service.core.client.imssend.dto.GetConsumeRecordRequest;
import com.jd.paas.custom.service.core.client.imssend.dto.ResourceRecordUnitDto;
import com.jd.paas.custom.service.core.client.imssend.dto.ResponseListModel;
import com.jd.paas.custom.service.core.client.mall.ClientMall;
import com.jd.paas.custom.service.core.client.mall.dto.GetShopInfoRequest;
import com.jd.paas.custom.service.core.client.mall.dto.ShopInfoModel;
import com.jd.paas.custom.service.core.client.paycenter.ClientPay;
import com.jd.paas.custom.service.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.paas.custom.service.core.client.paycenter.dto.PayOrderStatus;
import com.jd.paas.custom.service.core.client.paycenter.dto.PaymentBaseResponse;
import com.jd.paas.custom.service.core.client.user.ClientUser;
import com.jd.paas.custom.service.core.client.yueyun.ClientYueYunCrm;
import com.jd.paas.custom.service.core.client.yueyun.dto.CheckRefundRequest;
import com.jd.paas.custom.service.core.client.yueyun.dto.CheckrefundDto;
import com.jd.paas.custom.service.core.client.yueyun.dto.RefundOnlyRequest;
import com.jd.paas.custom.service.core.client.yueyun.dto.YueYunBaseResponse;
import com.jd.paas.custom.service.core.repository.mongo.RefundCompensateOrderLogRepository;
import com.jd.paas.custom.service.core.repository.mongo.RefundCompensateOrderRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.service.core.client.coupon.dto.ByBusinessIDResponse;
import com.jd.paas.custom.service.core.client.user.dto.*;
import lombok.extern.slf4j.Slf4j;
import net.sf.cglib.core.Local;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 15:16
 * @Desc pos 逻辑处理
 */
@Service
public class PosService {

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ImsSendClient imsSendClient;

    @Autowired
    private ExecutorService coreThreadPool;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private ClientPay clientPay;

    @Autowired
    private RefundCompensateOrderRepository refundCompensateOrderRepository;

    @Autowired
    private RefundCompensateOrderLogRepository refundCompensateOrderLogRepository;

    @Autowired
    private ClientMall clientMall;

    @Autowired
    private ClientYueYunCrm clientYueYunCrm;

    @Autowired
    private PointService pointService;

    /**
     * 退单预校验
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> refundPreCheck(RefundCheckByTradeNoRequest request) {
        // 流水号码
        if (StringUtils.isBlank(request.getTradeNo())||StringUtils.isBlank(request.getShopCode())) {
            return BizResultUtil.fail("交易订单号、商户编码均不能为空");
        }
        // 1、补充 校验trade
        YueYunBaseResponse<CheckrefundDto> trade_res = clientYueYunCrm.checkRefund(new CheckRefundRequest(request.getMallId(), request.getTradeNo()));
        if(trade_res.getResult_code()!=0)
        {
            return BizResultUtil.fail(trade_res.getResult_code(),trade_res.getResult_msg());
        }
        if(trade_res.getData() == null || trade_res.getData().getUnAudit() == null)
        {
            trade_res.setData(new CheckrefundDto(false));
        }
        // 1、是否参与消费积分->否 可退
        ConsumeBonusListModel.ConsBonusDetailModel consBonusDetail = getUserConsumeByTradeNo(request);
        if(consBonusDetail == null)
            return BizResultUtil.success(trade_res.getData().getUnAudit());//trade存在、消费积分不存在 直接可退
        // 已退货的不能再次退货
        if(consBonusDetail.getConsRefundType() == null || consBonusDetail.getConsRefundType() != 1){
            return BizResultUtil.fail("该订单已退货，不能再次退货");
        }
        // 查询会员信息
        UserBaseResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), 0, consBonusDetail.getCardNo(), "", true));
        if (mallCard_res.getCode() != 1 || mallCard_res.getData() == null || mallCard_res.getData().getID() == 0) {
            return BizResultUtil.fail(0, "用户信息有误:" + mallCard_res.getMessage());
        }
        // 2、存在成功的退货补偿单 ->是 可退
        boolean exist_compensate = refundCompensateOrderRepository.existDealedCompensateOrder(request.getMallId(), request.getTradeNo());
        // 满赠积分(存在退货补偿单、不校验券是否核销，只校验积分是否满足)
        double bonus = checkImsCoupon(mallCard_res.getData().getUID(), consBonusDetail, exist_compensate);
        // 2.1、积分抵现退还
        double pointDeduction_bonus = getPointDeductionBonus(request);

        // 3、正账积分(账户积分+积分抵现退还)>=待扣积分(退货待退积分+满赠退还积分)
        if ((mallCard_res.getData().getBonus() + pointDeduction_bonus) < bonus + consBonusDetail.getBonus()) {
            return BizResultUtil.fail("积分不足,无法退单");
        }
        return BizResultUtil.success(trade_res.getData().getUnAudit());
    }

    private double getPointDeductionBonus(RefundCheckByTradeNoRequest request) {
        GetPointDeductionRequest getPointDeductionRequest = new GetPointDeductionRequest();
        getPointDeductionRequest.setTradeSerialNo(request.getTradeNo());
        getPointDeductionRequest.setMallID(request.getMallId());
        BizResult<GetPointDeductionResponse> pointDeduction = pointService.getPointDeduction(getPointDeductionRequest);
        double pointDeduction_bonus = 0;
        if (pointDeduction.getBizCode() == 1 && pointDeduction.getData() != null) {
            pointDeduction_bonus = pointDeduction.getData().getUseBonus();
        }
        return pointDeduction_bonus;
    }

    private ConsumeBonusListModel.ConsBonusDetailModel getUserConsumeByTradeNo(RefundCheckByTradeNoRequest request) {
        // 查询对应的商户
        /*UserBaseResponse<ShopInfoModel> shopInfo_res = clientMall.GetShopInfo(new GetShopInfoRequest(request.getMallId(), request.getShopCode()));
        if(shopInfo_res.getCode()!=1 || shopInfo_res.getData() == null)
        {
            throw new BizException("传入的商户不存在");
        }*/

        GetConsumeBonusListRequest getConsumeBonusListRequest = new GetConsumeBonusListRequest();
        getConsumeBonusListRequest.setMallId(request.getMallId());
        getConsumeBonusListRequest.setPageSize(1);
        getConsumeBonusListRequest.setPagingId(0);
        // getConsumeBonusListRequest.setShopID(shopInfo_res.getData().ShopID);
        getConsumeBonusListRequest.setTradeNo(request.getTradeNo());

        UserBaseResponse<ConsumeBonusListModel> consumeBonusListRes = clientUser.GetConsumeBonusList(getConsumeBonusListRequest);
        if (consumeBonusListRes.getCode() != 1 || consumeBonusListRes.getData() == null || consumeBonusListRes.getData().getCount() == 0) {
            return null;
        }
        // 消费积分信息
        return consumeBonusListRes.getData().getConsBonusDetailList().get(0);
    }


    private double checkImsCoupon(long userId, ConsumeBonusListModel.ConsBonusDetailModel consBonusDetail, boolean exist_compensate) {
        ResponseListModel<ResourceRecordUnitDto> imsSend_res = imsSendClient.GetConsumeRecords(new GetConsumeRecordRequest(consBonusDetail.getMallID(),
                userId,
                consBonusDetail.getTradeID(),
                consBonusDetail.getTradeTime()));
        double bonus = 0;
        List<String> sendCouponBatchIds = new ArrayList<>();
        if (imsSend_res.getCode() == 1 && CollectionUtils.isNotEmpty(imsSend_res.getData())) {
            // 券是否存在已核销
            for (ResourceRecordUnitDto resource : imsSend_res.getData()) {
                bonus += resource.getBonus();
                if (resource.getCoupons() != null && resource.getCoupons().size() > 0) {
                    List<String> batchIds = resource.getCoupons().stream().map(e -> e.getBatchID()).collect(Collectors.toList());
                    sendCouponBatchIds.addAll(batchIds);
                }
            }
        }
        // 判断券是否存在已核销
        if (sendCouponBatchIds.size() > 0 && !exist_compensate) {
            ByBusinessIDRequest byBusinessIDRequest = new ByBusinessIDRequest();
            byBusinessIDRequest.setMallid(consBonusDetail.getMallID());
            byBusinessIDRequest.setBusinessIDList(sendCouponBatchIds);
            CouponBaseResponse<ByBusinessIDResponse> couponList_res = clientCoupon.ByBusinessIDs(byBusinessIDRequest);
            if (couponList_res.getCode() == 1 && couponList_res.getData() != null && couponList_res.getData().getGetCouponListByBusinessIDsDic() != null) {
                for (var entry : couponList_res.getData().getGetCouponListByBusinessIDsDic()
                        .entrySet()) {
                    if (entry.getValue().stream().anyMatch(e -> e.getUseState().intValue() == 1)) {
                        throw new BizException("存在赠送的券已被核销使用,无法退单");
                    }
                }
            }
        }
        return bonus;
    }

    /**
     * 执行退单
     *
     * @param request
     * @return
     */
    public BizResult<RefundResultDto> refundDeal(RefundByTradeNoRequest request) {
        if (StringUtils.isBlank(request.getRefundOrderNo())) {
            return BizResultUtil.fail("退单号不能为空");
        }

        BizResult<Boolean> checkRet = refundPreCheck(request);
        if (checkRet.getBizCode() != 1) {
            return BizResultUtil.fail(checkRet.getBizCode(),checkRet.getMsg());
        }

        // 可以执行退单操作
        ConsumeBonusListModel.ConsBonusDetailModel consBonusDetail = getUserConsumeByTradeNo(request);
        // trade 退款
        String trade_No = tradeRefund(request,consBonusDetail!=null ? false: checkRet.getData());
        if(consBonusDetail == null)
        {
            RefundResultDto refundResultDto = new RefundResultDto();
            refundResultDto.setReturnId(trade_No);
            refundResultDto.setRealBonus(0);
            return BizResultUtil.success(refundResultDto);
        }
        // 1、积分抵现返还
        // 2、核销券撤销核销
        // 3、退货退积分 用户中心
        ReturnConsumeForOpenRequest returnConsumeForOpenRequest = new ReturnConsumeForOpenRequest();
        returnConsumeForOpenRequest.Channel =1;
        returnConsumeForOpenRequest.ReturnAmount = consBonusDetail.getAmount();
        returnConsumeForOpenRequest.ReturnDateTime = LocalDateTime.now();
        returnConsumeForOpenRequest.ReturnSerialNo = request.getRefundOrderNo();
        SerialNumberStrong serialNumberStrong = new SerialNumberStrong();
        serialNumberStrong.MallID = consBonusDetail.getMallID();
        serialNumberStrong.ShopCode = request.getShopCode();
        serialNumberStrong.ShopID = consBonusDetail.getShopID();
        serialNumberStrong.TradeNo = request.getTradeNo();
        returnConsumeForOpenRequest.SerialNumberStrong = serialNumberStrong;
        UserBaseResponse<ReturnConsume> returnConsumeUser_res = clientUser.ReturnConsumeForOpen(returnConsumeForOpenRequest);
        if(returnConsumeUser_res.getCode() == 1 && returnConsumeUser_res.getData()!=null)
        {
            RefundResultDto refundResultDto = new RefundResultDto();
            refundResultDto.setReturnId(Convert.toStr(returnConsumeUser_res.getData().CurrentReturnID));
            refundResultDto.setRealBonus(returnConsumeUser_res.getData().RealBonus);
            //记录日志
            RefundCompensateOrder compensateOrder = refundCompensateOrderRepository
                    .findByCompensateOrderByTradeNo(request.getMallId(),
                            request.getTradeNo());
            if(compensateOrder!=null){
                RefundCompensateOrderLog log = createLog(compensateOrder.getOrderNo(), "Pos执行退货,退货单号："+request.getRefundOrderNo(),"", "Pos退货");
                refundCompensateOrderLogRepository.insert(log);
            }
            return BizResultUtil.success(refundResultDto);
        }
        return BizResultUtil.fail(returnConsumeUser_res.getCode(),"退货退积分失败:"+returnConsumeUser_res.getMessage());
    }

    private String tradeRefund(RefundByTradeNoRequest request,Boolean forceRefund) {
        // 退trade
        RefundOnlyRequest refundOnlyRequest = new RefundOnlyRequest();
        refundOnlyRequest.setMallId(request.getMallId());
        refundOnlyRequest.setTradeNo(request.getTradeNo());
        refundOnlyRequest.setReturnSerialNo(request.getRefundOrderNo());
        refundOnlyRequest.setForceRefund(forceRefund);
        refundOnlyRequest.setRefundTime(LocalDateTimeUtil.formatNormal(LocalDateTime.now()));
        YueYunBaseResponse<String> tradeRefund_res = clientYueYunCrm.refundOnly(refundOnlyRequest);
        if(tradeRefund_res.getResult_code() != 0)
        {
            throw new BizException(tradeRefund_res.getResult_code(),"trade退款失败,"+tradeRefund_res.getResult_msg());
        }
        return tradeRefund_res.getData();
    }

    /**
     * 支付中心回调通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse payNotify(PayNotifyRequest request) {
        // 查询原单
        RefundCompensateOrder compensateOrder = refundCompensateOrderRepository.findByCompensateOrderNoAndPayOrderId(request.getOrderNo(), request.getPayOrderId());
        if (compensateOrder == null) {
            return new PayNotifyResponse(0, "订单未找到");
        }
        if (Math.round(compensateOrder.getRealAmount() * 100) != Math.round(request.getAmount().doubleValue() * 100)) {
                return new PayNotifyResponse(0, "支付金额异常");
        }
        if(compensateOrder.getPayStatus() == 3)
            return new PayNotifyResponse(0, "已支付完成，重复推送");
        // 查询订单状态
        PaymentBaseResponse<PayOrderStatus> payOrderStatus_res = clientPay.orderStateQuery(new OrderQueryRequest(compensateOrder.getMallId(), request.getOrderNo()));
        if (payOrderStatus_res.getCode() != 1) {
            return new PayNotifyResponse(0, payOrderStatus_res.getMessage());
        }
        PayOrderStatus payStatus = payOrderStatus_res.getData();
        if (payStatus.PayOrderState == 2)
            return new PayNotifyResponse(0, "支付中");
        compensateOrder.setPayStatus(payStatus.PayOrderState);
        RefundCompensateOrderLog log = createLog(compensateOrder.getOrderNo(), "", request.getPayOrderId(), "支付回调");
        if (payStatus.PayOrderState == 3) {
            log.setMessage("支付中心->支付成功，订单已完成");
            compensateOrder.setCompensateStatus(CompensateStatusEnum.SUCCESS.getCode());
            PayInfoEntity payInfo = compensateOrder.getPayInfo();
            payInfo.setRealPayTime(DateTimeUtil.parseManyTypeDateTime(payStatus.PaymentTime));
        } else {
            log.setMessage("支付中心->支付失败，交易关闭");
            compensateOrder.setCompensateStatus(CompensateStatusEnum.WAIT_CONFIRM.getCode());
        }
        refundCompensateOrderLogRepository.insert(log);
        refundCompensateOrderRepository.updatePayStatus(compensateOrder);
        // 补偿积分
        compensateBonus(request.getPayOrderId(), compensateOrder);

        return new PayNotifyResponse(1);
    }

    /**
     * 补偿积分
     *
     * @param payOrderId
     * @param compensateOrder
     */
    private void compensateBonus(String payOrderId, RefundCompensateOrder compensateOrder) {
        if (compensateOrder.getCompensateBonus().getSurplusBonus() < 0) {
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-compensateOrder.getCompensateBonus().getSurplusBonus());
            bonusPost.setBonusAction(105);// 积分补偿
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(compensateOrder.getUserId());
            bonusPost.setCreator("");
            bonusPost.setMallID(compensateOrder.getMallId());
            bonusPost.setReason("积分补偿");
            bonusPost.setUserID(compensateOrder.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(compensateOrder.getOrderNo());
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            RefundCompensateOrderLog bonus_log = createLog(compensateOrder.getOrderNo(), "补偿积分成功，补偿积分" + bonusPost.getBonus(), payOrderId, "积分补偿");
            if (bonusResult.getCode() != 1) {
                bonus_log.setMessage("积分补偿失败：" + bonusResult.getMessage());
            }
            refundCompensateOrderLogRepository.insert(bonus_log);
        }
    }

    private RefundCompensateOrderLog createLog(String orderNo, String msg, String refNo, String opName) {
        RefundCompensateOrderLog refundCompensateOrderLog = new RefundCompensateOrderLog();
        refundCompensateOrderLog.setOrderNo(orderNo);
        refundCompensateOrderLog.setRefNo(refNo);
        refundCompensateOrderLog.setMessage(msg);
        refundCompensateOrderLog.setOperatorID(0);
        refundCompensateOrderLog.setOperatorName(opName);
        refundCompensateOrderLog.setOperatorTime(LocalDateTime.now());
        return refundCompensateOrderLog;
    }
}
