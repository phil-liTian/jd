package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.mapper.CouponCodeExportDetailMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券码导出任务明细仓储（TS 长任务侧，MySQL / MyBatis-Plus）
 * 数据库: Coupon_Ext.CouponCodeExportDetail
 */
@Repository
public class CouponCodeExportDetailRepository extends ExtCardVoucherBaseRepository<CouponCodeExportDetail, Long> {

    /** 失败原因入库长度上限（FailReason 列 varchar(512)） */
    private static final int FAIL_REASON_MAX_LEN = 512;

    /** 多值 INSERT 单批条数（百万级补差时逐批多值插入，禁止逐条 INSERT） */
    private static final int INSERT_BATCH_SIZE = 2000;

    @Autowired
    private CouponCodeExportDetailMapper couponCodeExportDetailMapper;

    /**
     * 统计某任务已生成的明细条数（用于按 ExportCount 补差）。
     *
     * @param taskId 任务ID
     */
    public long countByTaskId(long taskId) {
        QueryWrapper<CouponCodeExportDetail> qw = new QueryWrapper<>();
        qw.eq("TaskID", taskId);
        return count(qw);
    }

    /**
     * 批量多值 INSERT 明细。按 {@value #INSERT_BATCH_SIZE} 条一批，每批一条 multi-value INSERT。
     * 空列表直接返回。
     *
     * @param list 待插入明细
     */
    public void batchInsert(List<CouponCodeExportDetail> list) {
        batchInsert(list, null);
    }

    /**
     * 批量多值 INSERT 明细，每插完一子批回调一次 {@code afterBatch}（百万级补差时用来刷心跳，
     * 防止长时间无心跳被 acquireTask 误判超时抢占）。
     *
     * @param list       待插入明细
     * @param afterBatch 每子批插入后的回调（可空）
     */
    public void batchInsert(List<CouponCodeExportDetail> list, Runnable afterBatch) {
        if (list == null || list.isEmpty()) {
            return;
        }
        for (int i = 0; i < list.size(); i += INSERT_BATCH_SIZE) {
            int end = Math.min(i + INSERT_BATCH_SIZE, list.size());
            couponCodeExportDetailMapper.batchInsert(list.subList(i, end));
            if (afterBatch != null) {
                afterBatch.run();
            }
        }
    }

    /** 失败明细重试冷却分钟数：markFail 后需间隔满该分钟数才允许再次被取来重发。 */
    private static final int RETRY_COOLDOWN_MINUTES = 1;

    /**
     * 按 ID 升序取一批「本次可立即发送」的明细：未发送，或发送失败且重试未达上限且距上次失败已满
     * {@value #RETRY_COOLDOWN_MINUTES} 分钟（失败行 markFail 会刷新 UpdateTime，据此实现间隔重试，
     * 不立即重发）。
     *
     * @param taskId   任务ID
     * @param limit    取件条数
     * @param maxRetry 最大重试次数（RetryCount < maxRetry 才可再发）
     */
    public List<CouponCodeExportDetail> getSendableBatch(long taskId, int limit, int maxRetry) {
        QueryWrapper<CouponCodeExportDetail> qw = buildSendableWhere(taskId, maxRetry, LocalDateTime.now());
        qw.orderByAsc("id").last("LIMIT " + limit);
        return getList(qw);
    }

    /**
     * 本次可立即发送明细查询条件：{@code TaskID = taskId AND (SendState = NotSent OR
     * (SendState = SendFail AND RetryCount < maxRetry AND UpdateTime < now - 1min))}。
     * 未发送行不受冷却限制；失败行须过冷却期才可重发。提取为包可见方法以便无数据库单测断言 SQL。
     *
     * @param taskId   任务ID
     * @param maxRetry 最大重试次数
     * @param now      当前时间（用于计算重试冷却下界）
     */
    QueryWrapper<CouponCodeExportDetail> buildSendableWhere(long taskId, int maxRetry, LocalDateTime now) {
        LocalDateTime retryThreshold = now.minusMinutes(RETRY_COOLDOWN_MINUTES);
        QueryWrapper<CouponCodeExportDetail> qw = new QueryWrapper<>();
        qw.eq("TaskID", taskId)
                .and(w -> w.eq("SendState", CouponCodeExportDetailState.NotSent.getCode())
                        .or(x -> x.eq("SendState", CouponCodeExportDetailState.SendFail.getCode())
                                .lt("RetryCount", maxRetry)
                                .lt("UpdateTime", retryThreshold)));
        return qw;
    }

    /**
     * 统计某任务仍有「待处理」的明细数（<b>忽略重试冷却</b>）：{@code TaskID = taskId AND
     * (SendState = NotSent OR (SendState = SendFail AND RetryCount < maxRetry))}。
     * <p>
     * 与 {@link #getSendableBatch} 的区别：本方法不加 UpdateTime 冷却过滤，用于 handle 收尾时判断
     * 「是否还有未来仍需重试/发送的明细」——冷却中的失败行也算待处理，任务因此保持执行中而非置成功。
     *
     * @param taskId   任务ID
     * @param maxRetry 最大重试次数
     */
    public int countPendingDetail(long taskId, int maxRetry) {
        QueryWrapper<CouponCodeExportDetail> qw = new QueryWrapper<>();
        qw.eq("TaskID", taskId)
                .and(w -> w.eq("SendState", CouponCodeExportDetailState.NotSent.getCode())
                        .or(x -> x.eq("SendState", CouponCodeExportDetailState.SendFail.getCode())
                                .lt("RetryCount", maxRetry)));
        return (int) count(qw);
    }

    /**
     * 发券成功：回写券码，状态置发送成功。
     *
     * @param detailId 明细ID
     * @param vCode    券码
     */
    public void markSuccess(long detailId, String vCode) {
        UpdateWrapper<CouponCodeExportDetail> uw = new UpdateWrapper<>();
        uw.eq("id", detailId)
                .set("VCode", vCode)
                .set("SendState", CouponCodeExportDetailState.SendSuccess.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 发券失败：重试次数 +1，记失败原因（截断至 {@value #FAIL_REASON_MAX_LEN} 字符），状态置发送失败。
     *
     * @param detailId   明细ID
     * @param failReason 失败原因
     */
    public void markFail(long detailId, String failReason) {
        String reason = failReason;
        if (reason != null && reason.length() > FAIL_REASON_MAX_LEN) {
            reason = reason.substring(0, FAIL_REASON_MAX_LEN);
        }
        UpdateWrapper<CouponCodeExportDetail> uw = new UpdateWrapper<>();
        uw.eq("id", detailId)
                .setSql("RetryCount = RetryCount + 1")
                .set("FailReason", reason)
                .set("SendState", CouponCodeExportDetailState.SendFail.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 统计某任务指定发送状态的明细数（如成功数取 SendSuccess）。
     *
     * @param taskId    任务ID
     * @param sendState {@link CouponCodeExportDetailState} 的 code
     */
    public int countBySendState(long taskId, int sendState) {
        QueryWrapper<CouponCodeExportDetail> qw = new QueryWrapper<>();
        qw.eq("TaskID", taskId).eq("SendState", sendState);
        return (int) count(qw);
    }

    /**
     * 统计某任务最终失败明细数：{@code SendState = SendFail AND RetryCount >= maxRetry}。
     *
     * @param taskId   任务ID
     * @param maxRetry 最大重试次数
     */
    public int countFinalFail(long taskId, int maxRetry) {
        QueryWrapper<CouponCodeExportDetail> qw = new QueryWrapper<>();
        qw.eq("TaskID", taskId)
                .eq("SendState", CouponCodeExportDetailState.SendFail.getCode())
                .ge("RetryCount", maxRetry);
        return (int) count(qw);
    }
}
