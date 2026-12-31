package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 券状态变更通知任务 - 仓储
 * 对应 C#: CouponUseStateNotifyTaskRepositoryAsync (Mc.CardVoucher.MP.Repository.Task)
 */
@Repository
public class CouponUseStateNotifyTaskRepository extends ExtCardVoucherBaseRepository<CouponUseStateNotifyTask, Long> {

    private final List<Integer> changeTypeLarges = new ArrayList<>() {{
        add(CouponChangeType.Receive.getCode());
        add(CouponChangeType.Expire.getCode());
    }};

    private final List<Integer> changeTypeQuick = new ArrayList<>() {{
        add(CouponChangeType.Use.getCode());
        add(CouponChangeType.CancelVerification.getCode());
        add(CouponChangeType.ReturnCoupon.getCode());
    }};

    /**
     * 获取一批待处理的任务（大量处理）
     *
     * @param limit 限制条数
     * @return 任务列表
     */
    public List<CouponUseStateNotifyTask> getPendingLarge(int limit) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.ge("CVIID", 0L).in("ChangeType", changeTypeLarges);
        return getList(qw, limit);
    }

    /**
     * 获取一批待处理的任务（快速处理）
     *
     * @param limit 限制条数
     * @return 任务列表
     */
    public List<CouponUseStateNotifyTask> getPendingQuick(int limit) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.ge("CVIID", 0L).in("ChangeType", changeTypeQuick);
        return getList(qw, limit);
    }

    /**
     * 完成任务
     *
     * @param ids 任务主键集合
     */
    public void finish(List<Long> ids) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.in("id", ids);
        delete(qw);
    }

    /**
     * 将状态变更需要通知的券保存到 券状态变更通知任务表 中
     *
     * @param couponList 需要通知的券基本信息集合
     * @param changeType 变更类型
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
        insertBatch(couponUseStateNotifyList);
    }
}
