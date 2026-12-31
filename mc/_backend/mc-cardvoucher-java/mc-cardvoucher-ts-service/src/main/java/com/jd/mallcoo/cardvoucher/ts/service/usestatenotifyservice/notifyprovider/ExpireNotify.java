//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.notifyprovider;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.ExpireNotifyInfo;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.coupon.api.contractmodel.APIResponse;
//import com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.IUseStateNotify;
//import org.springframework.stereotype.Component;
//
///**
// * 过期通知
// */
//@Component
//public class ExpireNotify implements IUseStateNotify {
//
//    @Override
//    public CouponChangeType getChangeType() {
//        return CouponChangeType.Expire;
//    }
//
//    @Override
//    public APIResponse<String> notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel) {
//        // 拼接消息实体
//        ExpireNotifyInfo expireInfo = convertToExpireNotifyInfo(coupon);
//        expireInfo.setCouponID(coupon.getId());
//        expireInfo.setChannelEnumValue(changeChannel != null ? changeChannel.getCode() : null);
//
//        try {
//            // 发送 MQ 消息
//            // TODO: 集成实际的 MQ 客户端
//            // MQClient.getClient().publish(expireInfo, ServiceConfig.RabbitMq_Expire_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
//            return APIResponse.success("任务执行成功");
//        } catch (Exception ex) {
//            return APIResponse.error(-1, String.format("任务执行失败，msg：%s", ex.toString()));
//        }
//    }
//
//    /**
//     * 将 CardVoucherInfo 转换为 ExpireNotifyInfo
//     */
//    private ExpireNotifyInfo convertToExpireNotifyInfo(CardVoucherInfo coupon) {
//        ExpireNotifyInfo info = new ExpireNotifyInfo();
//        info.setMallID(coupon.getMallID());
//        info.setUserID(coupon.getUserID());
//        info.setVCode(coupon.getVCode());
//        info.setPlatformType(coupon.getPlatformType());
//        info.setOverdueTime(coupon.getOverdueTime());
//        info.setRuleNo(coupon.getCardVoucherRuleID() != null ? String.valueOf(coupon.getCardVoucherRuleID()) : null);
//        info.setName(coupon.getName());
//        info.setType(coupon.getType());
//        info.setThirdPartyID(coupon.getThirdPartyID());
//        info.setThirdPartyItemID(coupon.getThirdPartyItemID());
//        info.setBussinessID(coupon.getBussinessID());
//        info.setTraceID(coupon.getTraceID());
//        return info;
//    }
//}
