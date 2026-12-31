//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.notifyprovider;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.UseNotifyInfo;
//import com.jd.mallcoo.cardvoucher.coupon.api.contractmodel.APIResponse;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
//import com.jd.mallcoo.cardvoucher.ts.service.core.MQClient;
//import com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.IUseStateNotify;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Component;
//
///**
// * 核销通知
// */
//@Slf4j
//@Component
//public class UseNotify implements IUseStateNotify {
//
//    @Value("${rabbitmq.use.routekey:}")
//    private String rabbitMqUseRouteKey;
//
//    @Value("${rabbitmq.use.exchange:}")
//    private String rabbitMqUseExchange;
//
//    @Override
//    public CouponChangeType getChangeType() {
//        return CouponChangeType.Use;
//    }
//
//    @Override
//    public APIResponse<String> notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel) {
//        // 拼接消息实体
//        UseNotifyInfo unInfo = convertToUseNotifyInfo(coupon);
//        unInfo.setCouponID(coupon.getId());
//        unInfo.setCvrid(coupon.getCardVoucherRuleID());   // 对外统一用券中心的券模板ID
//        unInfo.setChannelEnumValue(changeChannel != null ? changeChannel.getCode() : null);
//        unInfo.setPicmid(coupon.getPutInCouponManageID());
//        unInfo.setPicmidEncrypt(CouponBusiness.picmIdEncrypt(coupon.getPutInCouponManageID()));
//        unInfo.setSendTime(coupon.getCreateTime());
//
//        try {
//            // 发布消息
//            MQClient.getClient().publish(unInfo, rabbitMqUseRouteKey, rabbitMqUseExchange);
//            return APIResponse.success("任务执行成功");
//        } catch (Exception ex) {
//            log.error("UseNotify failed", ex);
//            return APIResponse.error(-1, String.format("任务执行失败，msg：%s", ex.toString()));
//        }
//    }
//
//    /**
//     * 将 CardVoucherInfo 转换为 UseNotifyInfo
//     */
//    private UseNotifyInfo convertToUseNotifyInfo(CardVoucherInfo coupon) {
//        UseNotifyInfo info = new UseNotifyInfo();
//        info.setMallID(coupon.getMallID());
//        info.setUserID(coupon.getUserID());
//        info.setVCode(coupon.getVCode());
//        info.setPlatformType(coupon.getPlatformType());
//        info.setThirdPartyID(coupon.getThirdPartyID());
//        info.setThirdPartyItemID(coupon.getThirdPartyItemID());
//        info.setBussinessID(coupon.getBussinessID());
//        info.setTraceID(coupon.getTraceID());
//        return info;
//    }
//}
