//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.notifyprovider;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.SendNotifyInfo;
//import com.jd.mallcoo.cardvoucher.coupon.api.contractmodel.APIResponse;
//import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponShowType;
//import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
//import com.jd.mallcoo.cardvoucher.ts.repository.couponcenter.CouponAffiliateRepository;
//import com.jd.mallcoo.cardvoucher.ts.service.core.MQClient;
//import com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.IUseStateNotify;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Component;
//
///**
// * 发券通知
// */
//@Slf4j
//@Component
//public class SendNotify implements IUseStateNotify {
//
//    @Autowired
//    private CouponAffiliateRepository couponAffiliateRepository;
//
//    @Value("${rabbitmq.send.routekey:}")
//    private String rabbitMqSendRouteKey;
//
//    @Value("${rabbitmq.send.exchange:}")
//    private String rabbitMqSendExchange;
//
//    @Override
//    public CouponChangeType getChangeType() {
//        return CouponChangeType.Receive;
//    }
//
//    @Override
//    public APIResponse<String> notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel) {
//        CouponAffiliate affiliate = couponAffiliateRepository.findByCouponIdForUseStateNotify(coupon.getId());
//
//        SendNotifyInfo sendInfo = convertToSendNotifyInfo(coupon);
//        sendInfo.setSendTime(coupon.getCreateTime());
//
//        // 券码处理
//        if (coupon.getIsThirdVCode() != null && coupon.getIsThirdVCode()) {
//            // 根据showType获取券码
//            CouponShowType showType = affiliate != null && affiliate.getShowType() != null
//                    ? CouponShowType.values()[affiliate.getShowType()]
//                    : null;
//            sendInfo.setVCode(CouponBusiness.getVCodeByShowType(coupon.getVCode(), showType));
//        }
//
//        // 券模板数据
//        sendInfo.setCardVoucherRuleID(coupon.getCardVoucherRuleID()); // 对外统一用券中心的券模板ID
//        if (affiliate != null) {
//            sendInfo.setSingleCosts(affiliate.getSingleCosts());
//            sendInfo.setSubsidy(affiliate.getSubsidy());
//        }
//
//        sendInfo.setChannelEnumValue(changeChannel != null ? changeChannel.getCode() : null);
//
//        try {
//            // 发布消息
//            MQClient.getClient().publish(sendInfo, rabbitMqSendRouteKey, rabbitMqSendExchange);
//            return APIResponse.success("任务执行成功");
//        } catch (Exception ex) {
//            log.error("SendNotify failed", ex);
//            return APIResponse.error(-1, String.format("任务执行失败，msg：%s", ex.toString()));
//        }
//    }
//
//    /**
//     * 将 CardVoucherInfo 转换为 SendNotifyInfo
//     */
//    private SendNotifyInfo convertToSendNotifyInfo(CardVoucherInfo coupon) {
//        SendNotifyInfo info = new SendNotifyInfo();
//        info.setMallID(coupon.getMallID());
//        info.setUserID(coupon.getUserID());
//        info.setCouponID(coupon.getId());
//        info.setVCode(coupon.getVCode());
//        info.setPlatformType(coupon.getPlatformType());
//        info.setThirdPartyID(coupon.getThirdPartyID());
//        info.setThirdPartyItemID(coupon.getThirdPartyItemID());
//        info.setBussinessID(coupon.getBussinessID());
//        info.setTraceID(coupon.getTraceID());
//        return info;
//    }
//}
