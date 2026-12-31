package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import org.junit.Test;

import java.util.Collection;

import static org.junit.Assert.assertTrue;

/**
 * 券码导出 Excel 生成相关查询仓储单测（无数据库，仅断言 QueryWrapper 生成的 SQL 片段与参数）。
 */
public class CouponCodeExportExcelRepositoryTest {

    private final CouponCodeExportDetailRepository detailRepository = new CouponCodeExportDetailRepository();
    private final CouponCodeExportTaskRepository taskRepository = new CouponCodeExportTaskRepository();

    @Test
    public void buildPageWhereFiltersTaskIdOrdersByIdAscAndLimits() {
        QueryWrapper<CouponCodeExportDetail> where = detailRepository.buildPageWhere(999L, 100, 50);
        String sql = where.getCustomSqlSegment();

        assertTrue("应按 TaskID 过滤: " + sql, sql.contains("TaskID"));
        assertTrue("应按 id 升序: " + sql, sql.contains("ORDER BY id ASC"));
        assertTrue("应带分页 LIMIT offset,limit: " + sql, sql.contains("LIMIT 100, 50"));

        Collection<Object> params = where.getParamNameValuePairs().values();
        assertTrue("TaskID 取值应为 999: " + params, params.contains(999L));
    }

    @Test
    public void buildByUserExportTaskIdWhereFiltersColumnAndLimitsOne() {
        QueryWrapper<CouponCodeExportTask> where = taskRepository.buildByUserExportTaskIdWhere(777L);
        String sql = where.getCustomSqlSegment();

        assertTrue("应按 UserExportTaskID 过滤: " + sql, sql.contains("UserExportTaskID"));
        assertTrue("应限制一条 LIMIT 1: " + sql, sql.contains("LIMIT 1"));

        Collection<Object> params = where.getParamNameValuePairs().values();
        assertTrue("UserExportTaskID 取值应为 777: " + params, params.contains(777L));
    }
}
