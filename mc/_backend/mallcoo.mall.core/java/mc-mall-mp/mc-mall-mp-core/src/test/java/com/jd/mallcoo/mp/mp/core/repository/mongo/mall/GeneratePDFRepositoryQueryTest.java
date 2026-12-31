package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import org.bson.Document;
import org.junit.Test;
import org.springframework.data.mongodb.core.query.Query;

import java.lang.reflect.Method;
import java.time.LocalDateTime;
import java.util.List;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

public class GeneratePDFRepositoryQueryTest {

    @Test
    public void 未选择状态时不筛选状态() throws Exception {
        List<Document> filters = filters(buildQuery(10008L, 42L, ExportExcelStatus.NONE, null, null, null));

        assertTrue(filters.contains(new Document("MallID", 10008L)));
        assertTrue(filters.contains(new Document("UID", 42L)));
        assertFalse(filters.stream().anyMatch(filter -> filter.containsKey("Status")));
    }

    @Test
    public void 各导出状态仅匹配所选状态() throws Exception {
        for (ExportExcelStatus status : ExportExcelStatus.values()) {
            if (status == ExportExcelStatus.NONE) {
                continue;
            }
            List<Document> filters = filters(buildQuery(10008L, 42L, status, null, null, null));

            assertTrue(status.getDesc(), filters.contains(new Document("Status", status.getCode())));
            assertFalse(status.getDesc(), filters.stream().anyMatch(filter -> {
                Object condition = filter.get("Status");
                return condition instanceof Document && ((Document) condition).containsKey("$gte");
            }));
        }
    }

    @Test
    public void 未下载筛选包括排队中的任务() throws Exception {
        List<Document> filters = filters(buildQuery(10008L, 42L, ExportExcelStatus.NONE, null, null, false));

        assertTrue(filters.contains(new Document("IsDownLoad", false)));
    }

    @Test
    public void 日期筛选使用下载时间且包含结束日() throws Exception {
        LocalDateTime start = LocalDateTime.of(2026, 10, 1, 0, 0);
        LocalDateTime end = LocalDateTime.of(2026, 10, 8, 0, 0);
        List<Document> filters = filters(buildQuery(10008L, 42L, ExportExcelStatus.NONE, start, end, null));

        assertTrue(filters.contains(new Document("DownLoadTime", new Document("$gte", start))));
        assertTrue(filters.contains(new Document("DownLoadTime", new Document("$lt", end.plusDays(1)))));
        assertEquals(4, filters.size());
    }

    private Query buildQuery(Long mallId, Long uid, ExportExcelStatus status,
                             LocalDateTime startTime, LocalDateTime endTime, Boolean isSuccess) throws Exception {
        Method method = GeneratePDFRepository.class.getDeclaredMethod("buildQuery", Long.class, Long.class,
                ExportExcelStatus.class, LocalDateTime.class, LocalDateTime.class, Boolean.class);
        method.setAccessible(true);
        return (Query) method.invoke(new GeneratePDFRepository(), mallId, uid, status, startTime, endTime, isSuccess);
    }

    @SuppressWarnings("unchecked")
    private List<Document> filters(Query query) {
        return (List<Document>) query.getQueryObject().get("$and");
    }
}
