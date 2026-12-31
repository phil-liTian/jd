package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportSendResult;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券码导出任务仓储（TS 长任务侧，MySQL / MyBatis-Plus）
 * 数据库: Coupon_Ext.CouponCodeExportTask
 */
@Repository
public class CouponCodeExportTaskRepository extends ExtCardVoucherBaseRepository<CouponCodeExportTask, Long> {

    /**
     * 原子抢占一条待处理任务。
     * <p>
     * 候选条件：{@code TaskStatus == Wait} 或（{@code TaskStatus == Handling} 且
     * {@code LastProcessTime < now - timeoutMinutes}，即 Handling 超时无心跳）。
     * <p>
     * <b>并发正确性（本方法最关键处）：</b>
     * <ol>
     *   <li>先 SELECT 一条候选任务的 id（{@link #buildAcquireCandidateWhere} + LIMIT 1）；无候选返回 null。</li>
     *   <li>再对该 id 做条件 UPDATE：{@code uw = eq("id", id) + 候选条件 + set(Handling, now)}。
     *       候选条件仍写进 UPDATE 的 WHERE，因此两个并发调用即使 SELECT 到同一条候选，
     *       也只有第一个的 UPDATE 能匹配（此时行仍是 Wait/超时 Handling）；第二个的 UPDATE
     *       因行已被改成 Handling+新心跳时间而匹配 0 行。</li>
     *   <li>UPDATE 成功后用 {@code qw2 = eq("id", id).eq("TaskStatus", Handling)} 回读——按稳定主键
     *       重新定位本次刚转成 Handling 的这一行。{@link #findOneAndUpdate} 在 affectedRows==0 时
     *       直接返回 null，故抢输的调用得到 null。</li>
     * </ol>
     * 两个调用不可能同时成功：条件 UPDATE 的 WHERE 互斥，行只会被转成 Handling 一次。
     *
     * @param timeoutMinutes Handling 任务判定超时（无心跳）的分钟数
     * @return 抢到的任务；无任务或被并发抢走返回 null
     */
    public CouponCodeExportTask acquireTask(int timeoutMinutes) {
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime threshold = now.minusMinutes(timeoutMinutes);

        List<CouponCodeExportTask> candidates = getList(buildAcquireCandidateWhere(threshold), 1);
        if (candidates == null || candidates.isEmpty()) {
            return null;
        }
        long id = candidates.get(0).getId();

        // 回读条件：本次刚转成 Handling 的这一行
        QueryWrapper<CouponCodeExportTask> qw2 = new QueryWrapper<>();
        qw2.eq("id", id).eq("TaskStatus", TaskStatusEnum.Handling.getCode());

        // 更新条件：id + 候选条件（互斥关键），置 Handling + 刷新心跳
        UpdateWrapper<CouponCodeExportTask> uw2 = new UpdateWrapper<>();
        uw2.eq("id", id)
                .and(w -> w.eq("TaskStatus", TaskStatusEnum.Wait.getCode())
                        .or(x -> x.eq("TaskStatus", TaskStatusEnum.Handling.getCode())
                                .lt("LastProcessTime", threshold)))
                .set("TaskStatus", TaskStatusEnum.Handling.getCode())
                .set("LastProcessTime", now)
                .set("UpdateTime", now);

        return findOneAndUpdate(qw2, uw2);
    }

    /**
     * 抢占候选查询条件：{@code TaskStatus == Wait} 或（{@code TaskStatus == Handling} 且
     * {@code LastProcessTime < threshold}）。提取为包可见方法以便无数据库单测断言 SQL 片段。
     *
     * @param threshold Handling 超时判定的时间下界（{@code now - timeoutMinutes}）
     */
    QueryWrapper<CouponCodeExportTask> buildAcquireCandidateWhere(LocalDateTime threshold) {
        QueryWrapper<CouponCodeExportTask> qw = new QueryWrapper<>();
        qw.and(w -> w.eq("TaskStatus", TaskStatusEnum.Wait.getCode())
                .or(x -> x.eq("TaskStatus", TaskStatusEnum.Handling.getCode())
                        .lt("LastProcessTime", threshold)))
                .orderByAsc("id");
        return qw;
    }

    /**
     * 心跳：刷新任务的 LastProcessTime，防止被误判超时重新领取。
     *
     * @param taskId 任务ID
     */
    public void heartbeat(long taskId) {
        LocalDateTime now = LocalDateTime.now();
        UpdateWrapper<CouponCodeExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", taskId)
                .set("LastProcessTime", now)
                .set("UpdateTime", now);
        updateOne(uw);
    }

    /**
     * 把任务由「执行中」置回「待执行」，供下一次触发继续处理未发/待重试明细。
     * <p>
     * 用于本次 handle 已发完所有「本次可立即发送」的明细、但仍有未来需重试/发送的明细（含处于重试冷却期
     * 的失败行）时——任务不置 Success，转回 Wait 以便下一次 {@link #acquireTask} 重新捡起继续。
     * 心跳会持续刷新 LastProcessTime，故不能靠「Handling 超时」等待恢复，必须显式回置 Wait。
     *
     * @param taskId 任务ID
     */
    public void requeue(long taskId) {
        LocalDateTime now = LocalDateTime.now();
        UpdateWrapper<CouponCodeExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", taskId)
                .set("TaskStatus", TaskStatusEnum.Wait.getCode())
                .set("LastProcessTime", now)
                .set("UpdateTime", now);
        updateOne(uw);
    }

    /**
     * 完成任务：写成功数/失败数/发送结果，任务状态置 Success。
     *
     * @param taskId       任务ID
     * @param successCount 发券成功数
     * @param failCount    最终失败数
     * @param sendResult   {@link CouponCodeExportSendResult} 的 code
     */
    public void finish(long taskId, int successCount, int failCount, int sendResult) {
        LocalDateTime now = LocalDateTime.now();
        UpdateWrapper<CouponCodeExportTask> uw = new UpdateWrapper<>();
        uw.eq("id", taskId)
                .set("SuccessCount", successCount)
                .set("FailCount", failCount)
                .set("SendResult", sendResult)
                .set("TaskStatus", TaskStatusEnum.Success.getCode())
                .set("LastProcessTime", now)
                .set("UpdateTime", now);
        updateOne(uw);
    }
}
