//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.notifyprovider;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.UseCancelNotifyInfo;
//import com.jd.mallcoo.cardvoucher.coupon.api.contractmodel.APIResponse;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CouponLifeCycleRepository;
//import com.jd.mallcoo.cardvoucher.ts.service.core.MQClient;
//import com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice.IUseStateNotify;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Component;
//
//import java.time.LocalDateTime;
//
///**
// * 撤销核销通知
// * 对应 C#: UseCancelNotify
// */
//@Slf4j
//@Component
//public class UseCancelNotify implements IUseStateNotify {
//
//    @Autowired
//    private CouponLifeCycleRepository couponLifeCycleRepository;
//
//    @Value("${rabbitmq.usecancel.routekey:}")
//    private String rabbitMqUseCancelRouteKey;
//
//    @Value("${rabbitmq.use.exchange:}")
//    private String rabbitMqUseExchange;
//
//    @Override
//    public CouponChangeType getChangeType() {
//        return CouponChangeType.CancelVerification;
//    }
//
//    @Override
//    public APIResponse<String> notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel) {
//        // 拼接撤销核销通知实体
//        UseCancelNotifyInfo useCancelInfo = packageUCNotifyInfo(coupon, changeChannel, task.getCreateTime());
//
//        try {
//            MQClient.getClient().publish(useCancelInfo, rabbitMqUseCancelRouteKey, rabbitMqUseExchange);
//            return APIResponse.success("任务执行成功");
//        } catch (Exception ex) {
//            log.error("UseCancelNotify failed", ex);
//            return APIResponse.error(-1, String.format("任务执行失败，msg：%s", ex.toString()));
//        }
//    }
//
//    /**
//     * 拼接撤销核销通知实体
//     *
//     * @param coupon      券实体
//     * @param changeChannel 券投放渠道
//     * @param operateTime   操作时间
//     * @return 撤销核销通知信息
//     */
//    private UseCancelNotifyInfo packageUCNotifyInfo(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, LocalDateTime operateTime) {
//        // 获取其对应的撤销核销的生命周期
//        CouponLifeCycle couponLife = couponLifeCycleRepository.getLatestByCouponChange(
//                coupon.getMallID(),
//                coupon.getShopID(),
//                coupon.getCardVoucherRuleID(),
//                coupon.getId(),
//                CouponChangeType.CancelVerification
//        );
//
//        UseCancelNotifyInfo useCancelInfo = convertToUseCancelNotifyInfo(coupon);
//        useCancelInfo.setCouponID(coupon.getId());
//        useCancelInfo.setCvrid(coupon.getCouponCenterRuleID());
//        useCancelInfo.setChannelEnumValue(changeChannel != null ? changeChannel.getCode() : null);
//        useCancelInfo.setUseCancelTime(operateTime);
//
//        if (couponLife != null) {
//            useCancelInfo.setCancelDesc(couponLife.getCancelDesc());
//            useCancelInfo.setCancelTypeList(couponLife.getCancelTypeList());
//            useCancelInfo.setOperatorName(couponLife.getChangePeople());
//        }
//
//        return useCancelInfo;
//    }
//
//    /**
//     * 将 CardVoucherInfo 转换为 UseCancelNotifyInfo
//     */
//    private UseCancelNotifyInfo convertToUseCancelNotifyInfo(CardVoucherInfo coupon) {
//        UseCancelNotifyInfo info = new UseCancelNotifyInfo();
//        info.setMallID(coupon.getMallID());
//        info.setUserID(coupon.getUserID());
//        info.setVCode(coupon.getVCode());
//        info.setPlatformType(coupon.getPlatformType());
//        info.setCancelCount(coupon.getCancelCount());
//        info.setUseState(coupon.getUseState());
//        return info;
//    }
//}
