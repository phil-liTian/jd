package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.List;

/**
 * 券状态变更通知任务 - 仓储
 * 对应 C#: CouponUseStateNotifyTaskRepositoryAsync
 */
@Repository
public class CouponUseStateNotifyTaskRepository extends ExtCardVoucherBaseRepository<CouponUseStateNotifyTask, Long> {

    private final List<Integer> changeTypeLarges = Arrays.asList(
            CouponChangeType.Receive.getCode(), CouponChangeType.Expire.getCode());
    private final List<Integer> changeTypeQuick = Arrays.asList(
            CouponChangeType.Use.getCode(), CouponChangeType.CancelVerification.getCode(), CouponChangeType.ReturnCoupon.getCode());

    /**
     * 获取一批待处理的任务（大量处理）
     *
     * @param limit 限制数量
     * @return 任务列表
     */
    public List<CouponUseStateNotifyTask> getPendingLarge(int limit) {
        QueryWrapper<CouponUseStateNotifyTask> qw = getPendingFilter(changeTypeLarges);
        return getList(qw, limit);
    }

    /**
     * 获取一批待处理的任务（快速处理）
     *
     * @param limit 限制数量
     * @return 任务列表
     */
    public List<CouponUseStateNotifyTask> getPendingQuick(int limit) {
        QueryWrapper<CouponUseStateNotifyTask> qw = getPendingFilter(changeTypeQuick);
        return getList(qw, limit);
    }

    /**
     * 获取待处理任务的查询条件
     *
     * @param changeTypes 券变更类别集合
     * @return 查询条件
     */
    private QueryWrapper<CouponUseStateNotifyTask> getPendingFilter(List<Integer> changeTypes) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.ge("CVIID", 0)
                .in("ChangeType", changeTypes)
                .le("CreateTime", LocalDateTime.now().minusSeconds(5));
        return qw;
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

        List<CouponUseStateNotifyTask> notifyTaskList = couponList.stream()
                .map(cvi -> {
                    CouponUseStateNotifyTask task = new CouponUseStateNotifyTask();
                    task.setMallID(cvi.getMallID());
                    task.setCviID(cvi.getId());
                    task.setChangeType(changeType.getCode());
                    return task;
                })
                .toList();

        insertBatch(notifyTaskList);
    }

    /**
     * 批量新增数据
     *
     * @param entityList 实体集合
     */
    public void addBatch(List<CouponUseStateNotifyTask> entityList) {
        insertBatch(entityList);
    }

    // ========== Hangfire限流版本专用方法 ==========

    /**
     * 获取一批待处理的任务（Hangfire版本）
     *
     * @param limit 限制数量
     * @return 任务列表
     */
    public List<CouponUseStateNotifyTask> getBatchWait(int limit) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.eq("IsPressIn", false);
        return getList(qw, limit);
    }

    /**
     * 标记已压入队列任务
     *
     * @param ids 任务主键ID集合
     */
    public void pressIn(List<Long> ids) {
        UpdateWrapper<CouponUseStateNotifyTask> uw = new UpdateWrapper<>();
        uw.in("id", ids).set("IsPressIn", true);
        updateMany(uw);
    }

    /**
     * 获取指定待处理的任务（带锁）
     *
     * @param id 任务ID
     * @return 任务实体
     */
    public CouponUseStateNotifyTask getByLock(Long id) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.eq("id", id);

        UpdateWrapper<CouponUseStateNotifyTask> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .and(w -> w.eq("IsLock", false)
                        .or().le("LockTime", LocalDateTime.now().minusSeconds(30)))
                .set("IsLock", true)
                .set("LockTime", LocalDateTime.now());

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 根据ID验证对应任务是否还存在
     *
     * @param id 主键ID
     * @return 是否存在
     */
    public boolean existsById(Long id) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return count(qw) > 0;
    }

    /**
     * 完成任务（单条）
     *
     * @param id 任务主键ID
     */
    public void finish(Long id) {
        QueryWrapper<CouponUseStateNotifyTask> qw = new QueryWrapper<>();
        qw.eq("id", id);
        delete(qw);
    }
}
