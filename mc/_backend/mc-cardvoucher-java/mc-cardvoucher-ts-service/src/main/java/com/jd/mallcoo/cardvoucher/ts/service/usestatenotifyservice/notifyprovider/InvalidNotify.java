//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.notifyprovider;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.InvalidNotifyInfo;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.coupon.api.contractmodel.APIResponse;
//import com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.IUseStateNotify;
//import org.springframework.stereotype.Component;
//
///**
// * 作废通知
// */
//@Component
//public class InvalidNotify implements IUseStateNotify {
//
//    @Override
//    public CouponChangeType getChangeType() {
//        return CouponChangeType.ReturnCoupon;
//    }
//
//    @Override
//    public APIResponse<String> notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel) {
//        // 拼接消息实体
//        InvalidNotifyInfo invalidInfo = convertToInvalidNotifyInfo(coupon);
//        invalidInfo.setChannelEnumValue(changeChannel != null ? changeChannel.getCode() : null);
//        invalidInfo.setInvalidTime(task.getCreateTime());
//
//        try {
//            // 发送 MQ 消息
//            // TODO: 集成实际的 MQ 客户端
//            // MQClient.getClient().publish(invalidInfo, ServiceConfig.RabbitMq_Invalid_RouteKey, ServiceConfig.RabbitMq_Use_Exchange);
//            return APIResponse.success("任务执行成功");
//        } catch (Exception ex) {
//            return APIResponse.error(-1, String.format("任务执行失败，msg：%s", ex.toString()));
//        }
//    }
//
//    /**
//     * 将 CardVoucherInfo 转换为 InvalidNotifyInfo
//     */
//    private InvalidNotifyInfo convertToInvalidNotifyInfo(CardVoucherInfo coupon) {
//        InvalidNotifyInfo info = new InvalidNotifyInfo();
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
