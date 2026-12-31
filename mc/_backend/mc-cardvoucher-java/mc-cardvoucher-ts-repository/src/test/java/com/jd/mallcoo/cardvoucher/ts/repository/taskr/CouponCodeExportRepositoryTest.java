package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import org.junit.Test;

import java.time.LocalDateTime;
import java.util.Collection;

import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

/**
 * 无 Spring / 无数据库的仓储 SQL 片段断言，验证抢占候选条件与可发送明细选取条件。
 */
public class CouponCodeExportRepositoryTest {

    private final CouponCodeExportTaskRepository taskRepository = new CouponCodeExportTaskRepository();
    private final CouponCodeExportDetailRepository detailRepository = new CouponCodeExportDetailRepository();

    @Test
    public void buildAcquireCandidateWhereReferencesTaskStatusAndLastProcessTime() {
        QueryWrapper<CouponCodeExportTask> where =
                taskRepository.buildAcquireCandidateWhere(LocalDateTime.now().minusMinutes(60));
        String sql = where.getCustomSqlSegment();

        assertTrue(sql.contains("TaskStatus"));
        assertTrue(sql.contains("LastProcessTime"));

        Collection<Object> params = where.getParamNameValuePairs().values();
        // 候选条件同时覆盖 Wait(1) 与 Handling(2)
        assertTrue(params.contains(TaskStatusEnum.Wait.getCode()));
        assertTrue(params.contains(TaskStatusEnum.Handling.getCode()));
    }

    @Test
    public void buildSendableWhereReferencesTaskIdSendStateAndRetryBound() {
        int maxRetry = 3;
        QueryWrapper<CouponCodeExportDetail> where =
                detailRepository.buildSendableWhere(456L, maxRetry, LocalDateTime.now());
        String sql = where.getCustomSqlSegment();

        assertTrue(sql.contains("TaskID"));
        assertTrue(sql.contains("SendState"));
        assertTrue(sql.contains("RetryCount"));
        // 失败行须过 1 分钟重试冷却：条件含 UpdateTime 下界
        assertTrue(sql.contains("UpdateTime"));

        Collection<Object> params = where.getParamNameValuePairs().values();
        // 状态覆盖未发送(0)与发送失败(2)，且重试上限=3 参与条件
        assertTrue(params.contains(CouponCodeExportDetailState.NotSent.getCode()));
        assertTrue(params.contains(CouponCodeExportDetailState.SendFail.getCode()));
        // 不得把发送成功(1)纳入可发送批次
        assertFalse(params.contains(CouponCodeExportDetailState.SendSuccess.getCode()));
        assertTrue(params.contains(maxRetry));
        assertTrue(params.contains(456L));
    }
}
