package com.jd.mallcoo.task.core.service;

import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.taskz.CouponExpiredNoticeTask;
import com.jd.mallcoo.pojo.taskz.CouponUseStateNotifyTask;
import com.jd.mallcoo.task.core.repository.coupon.CouponExpiredNoticeTaskRepository;
import com.jd.mallcoo.task.core.repository.taskz.CouponUseStateNotifyTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 任务service
 */
@Service
public class TaskService {

    @Autowired
    private CouponExpiredNoticeTaskRepository expiredNoticeTaskRep;

    @Autowired
    private CouponUseStateNotifyTaskRepository couponUseStateNotifyTaskRep;

    /**
     * 将已过期的券保存到推送通知任务表中
     *
     * @param coupon 已过期的券
     * @return
     */
    public void saveExpiredCouponTask(CardVoucherInfo coupon) {
        if (coupon == null) {
            return;
        }

        saveExpiredCouponTask(List.of(coupon));
    }

    /**
     * 将已过期的券保存到推送通知任务表中
     *
     * @param couponList 已过期的卡券列表
     * @return
     */
    public void saveExpiredCouponTask(List<CardVoucherInfo> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponExpiredNoticeTask> cenTaskList = new ArrayList<>();
        for (CardVoucherInfo cvi : couponList) {
            CouponExpiredNoticeTask task = new CouponExpiredNoticeTask();
            task.setMallID(cvi.getMallID());
            task.setBussinessID(cvi.getBussinessID());
            task.setCVIID(cvi.getId());
            task.setPutInChannelID(cvi.getPutInChannelID());
            task.setTraceID(cvi.getTraceID());
            task.setOverdueTime(cvi.getOverdueTime());
            cenTaskList.add(task);
        }
        expiredNoticeTaskRep.addBatch(cenTaskList);
    }

    /**
     * 将状态变更需要通知的券保存到 券状态变更通知任务表 中
     *
     * @param coupon
     * @param changeType
     * @return
     */
    public void saveCouponUseStateNotityTask(CardVoucherInfo coupon, CouponChangeType changeType) {
        if (coupon == null) {
            return;
        }

        saveCouponUseStateNotityTask(List.of(coupon), changeType);
    }

    /**
     * 将状态变更需要通知的券保存到 券状态变更通知任务表 中
     *
     * @param couponList 需要通知的券基本信息集合
     * @param changeType 变更类型
     * @return
     */
    public void saveCouponUseStateNotityTask(List<CardVoucherInfo> couponList, CouponChangeType changeType) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponUseStateNotifyTask> couponUseStateNotifyList = new ArrayList<>();
        for (CardVoucherInfo cvi : couponList) {
            CouponUseStateNotifyTask task = new CouponUseStateNotifyTask();
            task.setMallID(cvi.getMallID());
            task.setCVIID(cvi.getId());
            task.setChangeType(changeType.getCode());
            couponUseStateNotifyList.add(task);
        }
        couponUseStateNotifyTaskRep.addBatch(couponUseStateNotifyList);
    }
}