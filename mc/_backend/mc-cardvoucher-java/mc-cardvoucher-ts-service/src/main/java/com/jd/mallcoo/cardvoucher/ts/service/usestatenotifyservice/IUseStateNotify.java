//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.ExpireNotifyInfo;
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.InvalidNotifyInfo;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.coupon.api.contractmodel.APIResponse;
//
///**
// * 券状态变更通知业务接口
// */
//public interface IUseStateNotify {
//
//    /**
//     * 获取当前对象应该处理的类别
//     */
//    CouponChangeType getChangeType();
//
//    /**
//     * 发送通知
//     *
//     * @param task          任务
//     * @param coupon        券信息
//     * @param changeChannel 变更渠道
//     * @return 响应结果
//     */
//    APIResponse<String> notify(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel);
//}
