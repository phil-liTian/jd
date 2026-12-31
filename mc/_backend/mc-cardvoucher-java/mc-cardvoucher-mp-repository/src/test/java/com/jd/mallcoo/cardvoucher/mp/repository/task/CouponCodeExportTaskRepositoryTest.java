package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import org.junit.Test;

import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

public class CouponCodeExportTaskRepositoryTest {

    private final CouponCodeExportTaskRepository repository = new CouponCodeExportTaskRepository();

    @Test
    public void buildInFlightWhereFiltersRuleIdAndTaskStatus() {
        QueryWrapper<CouponCodeExportTask> where = repository.buildInFlightWhere(123L);
        String sql = where.getCustomSqlSegment();

        assertTrue(sql.contains("RuleID"));
        assertTrue(sql.contains("TaskStatus"));
    }

    @Test
    public void buildInFlightWhereIncludesWaitAndHandlingButNotSuccess() {
        QueryWrapper<CouponCodeExportTask> where = repository.buildInFlightWhere(0L);
        // 触发 SQL 生成后，IN 的取值会写入 paramNameValuePairs（ruleID=0 避免与状态码 1/2/3 混淆）
        where.getCustomSqlSegment();
        java.util.Collection<Object> params = where.getParamNameValuePairs().values();

        assertTrue(params.contains(TaskStatusEnum.Wait.getCode()));
        assertTrue(params.contains(TaskStatusEnum.Handling.getCode()));
        assertFalse(params.contains(TaskStatusEnum.Success.getCode()));
    }
}
