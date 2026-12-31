package com.jd.mallcoo.cardvoucher.ts.service.taskr;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponUseStateNotifyTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponExpiredNoticeTaskRepository;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 任务service
 */
@Service
public class TaskService {



    @Autowired
    private CouponUseStateNotifyTaskRepository couponUseStateNotifyTaskRepository;

    @Autowired
    private CouponExpiredNoticeTaskRepository couponExpiredNoticeTaskRepository;

    private TaskService() {
    }



    /**
     * 将状态变更需要通知的券保存到 券状态变更通知任务表 中
     *
     * @param couponList  需要通知的券基本信息集合
     * @param changeType  变更类型
     */
    public void saveCouponUseStateNotifyTask(List<CardVoucherInfo> couponList, CouponChangeType changeType) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponUseStateNotifyTask> couponUseStateNotifyList = new ArrayList<>();
        for (CardVoucherInfo cvi : couponList) {
            CouponUseStateNotifyTask task = new CouponUseStateNotifyTask();
            task.setMallID(cvi.getMallID());
            task.setCviID(cvi.getId());
            task.setChangeType(changeType.getCode());
            couponUseStateNotifyList.add(task);
        }
        couponUseStateNotifyTaskRepository.insertBatch(couponUseStateNotifyList);
    }

    /**
     * 将状态变更需要通知的券保存到 券状态变更通知任务表 中（V2）
     * <p>
     * V2 无 MallID，通知任务的 NodeID 依据变更类型取自券上核销方节点 {@code UseNodeID}（核销/撤销核销），
     * 其余取发放方节点 {@code SendNodeID}。
     *
     * @param couponList 需要通知的券V2基本信息集合
     * @param changeType 变更类型
     */
    public void saveCouponUseStateNotifyTaskV2(List<CardVoucherInfoV2> couponList, CouponChangeType changeType) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponUseStateNotifyTask> couponUseStateNotifyList = new ArrayList<>();
        for (CardVoucherInfoV2 cvi : couponList) {
            CouponUseStateNotifyTask task = new CouponUseStateNotifyTask();
            task.setNodeID(resolveNotifyNodeID(cvi, changeType));
            task.setCviID(cvi.getId());
            task.setChangeType(changeType.getCode());
            couponUseStateNotifyList.add(task);
        }
        couponUseStateNotifyTaskRepository.insertBatch(couponUseStateNotifyList);
    }

    /**
     * 依据变更类型解析通知任务的操作方 NodeID：核销/撤销核销取核销方节点（UseNodeID），其余取发放方节点（SendNodeID）。
     */
    private long resolveNotifyNodeID(CardVoucherInfoV2 cvi, CouponChangeType changeType) {
        switch (changeType) {
            case Use:
            case CancelVerification:
                return cvi.getUseNodeId();
            default:
                return cvi.getSendNodeId();
        }
    }

    /**
     * 将已过期的券保存到推送通知任务表中
     *
     * @param couponList 已过期的卡券列表
     */
    public void saveExpiredCouponTask(List<CardVoucherInfo> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponExpiredNoticeTask> cenTaskList = new ArrayList<>();
        try {
            for (CardVoucherInfo cvi : couponList) {
                CouponExpiredNoticeTask task = new CouponExpiredNoticeTask();
                task.setMallID(cvi.getMallID());
                task.setBussinessID(cvi.getBussinessID());
                task.setCviiD(cvi.getId());
                task.setPutInChannelID(cvi.getPutInChannelID());
                task.setTraceID(cvi.getTraceID());
                task.setOverdueTime(cvi.getOverdueTime());
                cenTaskList.add(task);
            }
            couponExpiredNoticeTaskRepository.addBatch(cenTaskList);
        } catch (Exception e) {
            // 捕获异常但不抛出，避免影响主流程
        }
    }
}
