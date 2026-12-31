//package com.jd.mallcoo.cardvoucher.taskservice.couponusestate;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.InvalidNotifyInfo;
//import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.UseNotifyInfo;
//import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInChannelRepository;
//import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoRepository;
//import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CouponLifeCycleRepository;
//import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.CouponUseStateNotifyTaskRepository;
//import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.enums.*;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
//import com.jd.mallcoo.util.ModelConverter;
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.time.LocalDateTime;
//import java.util.*;
//import java.util.stream.Collectors;
//
///**
// * 券状态变更通知
// * 注：ts-couponmc.service中也有写接入hangfire的逻辑，但是对数据库并发读取操作太频繁，不想影响性能，所以改为此种方式
// */
//@Component
//public class UseStateNotifyQuickTask {
//
//    private static final Logger logger = LoggerFactory.getLogger(UseStateNotifyQuickTask.class);
//
//    private static UseStateNotifyQuickTask instance;
//    private static final Object lock = new Object();
//
//    public static UseStateNotifyQuickTask getInstance() {
//        if (instance == null) {
//            synchronized (lock) {
//                if (instance == null) {
//                    instance = new UseStateNotifyQuickTask();
//                }
//            }
//        }
//        return instance;
//    }
//
//    private UseStateNotifyQuickTask() {
//    }
//
//    @Autowired
//    private PutInChannelRepository putInChannelRepAsync;
//
//    @Autowired
//    private CardVoucherInfoRepository cviRepAsync;
//
//    @Autowired
//    private CouponUseStateNotifyTaskRepository couponUseStateNotifyRepAsync;
//
//    @Autowired
//    private CouponLifeCycleRepository couponLifeRepAsync;
//
//    private static final int LIMIT = 1000;
//
//    /**
//     * 发消息通知
//     */
//    public void notify() {
//        List<CouponUseStateNotifyTask> taskList = couponUseStateNotifyRepAsync.getPendingQuick(LIMIT);
//        if (taskList == null || taskList.isEmpty()) {
//            return;
//        }
//
//        // 获取对应券信息
//        var cviIdList = taskList.stream().map(CouponUseStateNotifyTask::getCviID).collect(Collectors.toList());
//        List<CardVoucherInfo> couponList =  cviRepAsync.findByIdIn(cviIdList);
//        if (couponList == null || couponList.isEmpty()) {
//            return;
//        }
//        Map<Long, CardVoucherInfo> couponDic = couponList.stream().collect(Collectors.toMap(CardVoucherInfo::getId, x -> x));
//
//        // 获取对应发放渠道信息
//        var picIds = couponList.stream().map(CardVoucherInfo::getPutInChannelId).distinct().collect(Collectors.toList());
//        List<PutInChannel> picList =  putInChannelRepAsync.findByIdIn(picIds);
//
//        for (var task : taskList) {
//            if (!couponDic.containsKey(task.getCviId())) {
//                continue;
//            }
//
//            // 获取当前任务对应的数据实体
//            CardVoucherInfo coupon = couponDic.get(task.getCviId());
//            CouponChangeChannelV2 changeChannel = getChangeChannel(picList, coupon.getPutInChannelID());
//
//            // 执行任务
//             handle(task, coupon, changeChannel);
//        }
//
//        // 任务执行完成后删除
//        var taskIds = taskList.stream().map(CouponUseStateNotifyTask::getId).collect(Collectors.toList());
//         couponUseStateNotifyRepAsync.finish(taskIds);
//    }
//
//    /**
//     * 获取渠道
//     *
//     * @param picList 渠道集合
//     * @param picId   券上面的渠道ID
//     * @return 渠道枚举
//     */
//    private CouponChangeChannelV2 getChangeChannel(List<PutInChannel> picList, long picId) {
//        PutInChannel putInChannel = picList.stream().filter(x -> x.getId() == picId).findFirst().orElse(null);
//        return putInChannel == null ? CouponChangeChannelV2.None : CommonEnum.getEnum(putInChannel.getChannelEnumValue(), CouponChangeChannelV2.class);
//    }
//
//    /**
//     * 通知处理
//     *
//     * @param task          任务实体
//     * @param coupon        券实体
//     * @param changeChannel 渠道
//     */
//    private void handle(CouponUseStateNotifyTask task, CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel) {
//        CouponChangeType anEnum = CommonEnum.getEnum(task.getChangeType(), CouponChangeType.class);
//        switch (anEnum) {
//            case Use:
//                useNotify(coupon, changeChannel);
//                break;
//            case ReturnCoupon:
//                invalidNotify(coupon, changeChannel, task.getCreateTime());
//                break;
//            case CancelVerification:
//                 useCancelNotify(coupon, changeChannel, task.getCreateTime());
//                break;
//        }
//    }
//
//    /**
//     * 核销通知
//     *
//     * @param coupon        被核销的券信息
//     * @param changeChannel 渠道
//     */
//    private void useNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel) {
//        // 拼接消息实体
//        UseNotifyInfo unInfo = ModelConverter.convertObject(coupon, UseNotifyInfo.class);
//        unInfo.setCouponID(coupon.getId());
//        unInfo.setCvrid(coupon.getCardVoucherRuleID());
//        unInfo.setChannelEnumValue(changeChannel.getCode());
//        unInfo.setPicmid(coupon.getPutInCouponManageID());
//        unInfo.setPicmidEncrypt(CouponBusiness.picmIdEncrypt(coupon.getPutInCouponManageID()));
//        unInfo.setSendTime(coupon.getCreateTime());
//
//        try {
//            // 发布消息
//            MQClient.getClient().publish(unInfo, ConfigHelper.rabbitMqUseRouteKey, ConfigHelper.rabbitMqUseExchange);
//        } catch (Exception ex) {
//            logger.info("UseNotify error【" + ex.toString() + "】");
//        }
//    }
//
//    /**
//     * 券作废通知
//     *
//     * @param coupon      券信息
//     * @param changeChannel 渠道
//     * @param operateTime 操作时间
//     */
//    private void invalidNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, LocalDateTime operateTime) {
//        // 拼接消息实体
//        InvalidNotifyInfo invalidInfo = ModelConverter.convertObject(coupon, InvalidNotifyInfo.class);
//        invalidInfo.setChannelEnumValue(changeChannel.getCode());
//        invalidInfo.setInvalidTime(operateTime);
//
//        try {
//            MQClient.getClient().publish(invalidInfo, ConfigHelper.rabbitMqInvalidRouteKey, ConfigHelper.rabbitMqUseExchange);
//        } catch (Exception ex) {
//            logger.info("InvalidNotify error【" + ex.toString() + "】");
//        }
//    }
//
//    /**
//     * 撤销核销通知（核销回滚）
//     *
//     * @param coupon      券信息
//     * @param changeChannel 渠道
//     * @param operateTime 操作时间
//     */
//    private void useCancelNotify(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, LocalDateTime operateTime) {
//        // 拼接撤销核销通知实体
//        UseCancelNotifyInfo useCancelInfo =  packageUCNotifyInfo(coupon, changeChannel, operateTime);
//        try {
//            MQClient.getClient().publish(useCancelInfo, ConfigHelper.rabbitMqUseCancelRouteKey, ConfigHelper.rabbitMqUseExchange);
//        } catch (Exception ex) {
//            logger.info("UseCancelNotify error【" + ex.toString() + "】");
//        }
//    }
//
//    /**
//     * 拼接撤销核销通知实体
//     *
//     * @param coupon        券实体
//     * @param changeChannel 券投放渠道
//     * @param operateTime   操作时间
//     * @return 撤销核销通知实体
//     */
//    private void<UseCancelNotifyInfo> packageUCNotifyInfo(CardVoucherInfo coupon, CouponChangeChannelV2 changeChannel, LocalDateTime operateTime) {
//        // 获取其对应的撤销核销的生命周期
//        CouponLifeCycle couponLife =  couponLifeRepAsync.getLatestByCouponChange(
//            coupon.getMallId(), coupon.getShopId(), coupon.getCardVoucherRuleId(),
//            coupon.getId(), CouponChangeType.CANCEL_VERIFICATION);
//
//        UseCancelNotifyInfo useCancelInfo = ModelConverter.convertObject(coupon, UseCancelNotifyInfo.class);
//        useCancelInfo.setCouponId(coupon.getId());
//        useCancelInfo.setCvrId(coupon.getCouponCenterRuleId());
//        useCancelInfo.setChannelEnumValue(changeChannel);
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
//}
