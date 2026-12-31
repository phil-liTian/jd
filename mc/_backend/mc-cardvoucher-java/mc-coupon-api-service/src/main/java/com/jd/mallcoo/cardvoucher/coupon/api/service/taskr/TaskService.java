package com.jd.mallcoo.cardvoucher.coupon.api.service.taskr;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.CouponExpiredNoticeTaskRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.CouponUseStateNotifyTaskRepository;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.util.ArrayList;
import java.util.List;

/**
 * 任务服务
 * 
 * <p>迁移自 C#: source/Mc.Coupon.API/Mc.Coupon.API.Service/TaskR/TaskService.cs</p>
 * 
 * <p>处理券过期通知任务和券状态变更通知任务</p>
 *
 * @author Migration Tool
 * @since 1.0.0
 */
@Service
public class TaskService {

    private static final Logger logger = LoggerFactory.getLogger(TaskService.class);

    @Autowired
    private CouponExpiredNoticeTaskRepository expiredNoticeTaskRepAsync;

    @Autowired
    private CouponUseStateNotifyTaskRepository couponUseStateNotifyTaskRepAsync;

    /**
     * 将已过期的券保存到推送通知任务表中
     * <p>
     * V2 无 MallID，过期通知的操作方以 NodeID（券上发放方节点 SendNodeID）落库。
     *
     * @param couponList 已过期的卡券V2列表
     */
    public void saveExpiredCouponTask(List<CardVoucherInfoV2> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponExpiredNoticeTask> cenTaskList = new ArrayList<>();
        try {
            for (CardVoucherInfoV2 cvi : couponList) {
                CouponExpiredNoticeTask task = new CouponExpiredNoticeTask();
                task.setNodeID(cvi.getSendNodeId());
                task.setBussinessID(cvi.getBussinessID());
                task.setCviiD(cvi.getId());
                task.setPutInChannelID(cvi.getPutInChannelID());
                task.setTraceID(cvi.getTraceID());
                task.setOverdueTime(cvi.getOverdueTime());
                cenTaskList.add(task);
            }
            expiredNoticeTaskRepAsync.insertBatch(cenTaskList);
        } catch (Exception e) {
            logger.error("保存过期券通知任务失败", e);
        }
    }

    /**
     * 将状态变更需要通知的券保存到券状态变更通知任务表中
     * <p>
     * V2 无 MallID，通知任务的 NodeID 依据变更类型取自券上不同节点：
     * <ul>
     *   <li>券作废（ReturnCoupon）/ 券过期（Expire）→ 取券上发放方节点 {@code SendNodeID}；</li>
     *   <li>券核销（Use）/ 撤销核销（CancelVerification）→ 取券上核销方节点 {@code UseNodeID}。</li>
     * </ul>
     *
     * @param couponList 需要通知的券V2基本信息集合
     * @param changeType 变更类型
     */
    public void saveCouponUseStateNotifyTask(List<CardVoucherInfoV2> couponList, CouponChangeType changeType) {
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
        try {
            couponUseStateNotifyTaskRepAsync.addBatch(couponUseStateNotifyList);
        } catch (Exception e) {
            logger.error("保存券状态变更通知任务失败", e);
        }
    }

    /**
     * 依据变更类型解析通知任务的操作方 NodeID。
     * 作废/过期取发放方节点（SendNodeID），核销/撤销核销取核销方节点（UseNodeID）。
     */
    private long resolveNotifyNodeID(CardVoucherInfoV2 cvi, CouponChangeType changeType) {
        switch (changeType) {
            case ReturnCoupon:
            case Expire:
                return cvi.getSendNodeId();
            case Use:
            case CancelVerification:
                return cvi.getUseNodeId();
            default:
                return cvi.getSendNodeId();
        }
    }
}