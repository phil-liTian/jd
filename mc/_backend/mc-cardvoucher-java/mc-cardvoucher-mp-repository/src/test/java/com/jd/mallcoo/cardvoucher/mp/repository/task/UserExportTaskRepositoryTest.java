package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import org.junit.Test;

import java.time.LocalDateTime;

import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

public class UserExportTaskRepositoryTest {

    private final UserExportTaskRepository repository = new UserExportTaskRepository();

    @Test
    public void buildSelectWhereTreatsNullAsAbsentAndZeroAsAFilter() {
        QueryWrapper<UserExportTask> nullFilters =
                repository.buildSelectWhere(7L, null, null, null, null);
        assertFalse(nullFilters.getCustomSqlSegment().contains("ExportTaskType"));
        assertFalse(nullFilters.getCustomSqlSegment().contains("Status"));

        QueryWrapper<UserExportTask> zeroFilters =
                repository.buildSelectWhere(7L, 0, 0, null, null);
        assertTrue(zeroFilters.getCustomSqlSegment().contains("ExportTaskType"));
        assertTrue(zeroFilters.getCustomSqlSegment().contains("Status"));
    }

    @Test
    public void buildSelectWhereIgnoresInvertedTimeRange() {
        LocalDateTime begin = LocalDateTime.of(2026, 8, 11, 12, 0);
        LocalDateTime end = begin.minusMinutes(1);

        QueryWrapper<UserExportTask> where =
                repository.buildSelectWhere(7L, null, null, begin, end);

        assertFalse(where.getCustomSqlSegment().contains("ExportInTime"));
    }
}
