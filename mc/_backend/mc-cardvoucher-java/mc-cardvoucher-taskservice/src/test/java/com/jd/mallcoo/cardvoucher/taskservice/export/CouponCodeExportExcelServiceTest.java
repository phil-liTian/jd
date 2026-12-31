package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportDetailRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportTaskRepository;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.MockitoJUnitRunner;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.List;
import java.util.Map;

import static org.junit.Assert.assertEquals;
import static org.mockito.ArgumentMatchers.anyLong;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.times;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@RunWith(MockitoJUnitRunner.class)
public class CouponCodeExportExcelServiceTest {

    @Mock
    private CouponCodeExportTaskRepository taskRepository;
    @Mock
    private CouponCodeExportDetailRepository detailRepository;
    @Mock
    private ExportCore exportCore;

    @InjectMocks
    private CouponCodeExportExcelService service;

    private CouponCodeExportTask task() {
        CouponCodeExportTask t = new CouponCodeExportTask();
        t.setId(1001L);
        t.setRuleNo("RN888");
        t.setNodeID(2002L);
        t.setUserExportTaskID(9L);
        return t;
    }

    private CouponCodeExportDetail detail(long id, String businessId, String traceId, String vCode,
                                          int sendState, LocalDateTime createTime) {
        CouponCodeExportDetail d = new CouponCodeExportDetail();
        d.setId(id);
        d.setBusinessID(businessId);
        d.setTraceID(traceId);
        d.setVCode(vCode);
        d.setSendState(sendState);
        d.setCreateTime(createTime);
        return d;
    }

    @Test
    public void createDataTable_mapsNineColumnsInOrderWithValues() {
        CouponCodeExportTask task = task();
        LocalDateTime ct = LocalDateTime.of(2026, 8, 14, 10, 20, 30);
        CouponCodeExportDetail d1 = detail(5001L, "BIZ1", "TRACE1", "VC001",
                CouponCodeExportDetailState.SendSuccess.getCode(), ct);
        CouponCodeExportDetail d2 = detail(5002L, "BIZ2", "TRACE2", "VC002",
                999, null);

        List<Map<String, Object>> table = service.createDataTable(task, Arrays.asList(d1, d2));

        assertEquals(2, table.size());

        List<String> expectedHeaders = Arrays.asList(
                "券模板编号", "节点ID", "一级渠道ID", "二级渠道ID",
                "三级渠道ID", "四级渠道ID", "券码", "导出时间", "发券状态");

        Map<String, Object> row1 = table.get(0);
        assertEquals(expectedHeaders, List.copyOf(row1.keySet()));
        assertEquals("RN888", row1.get("券模板编号"));
        assertEquals(2002L, row1.get("节点ID"));
        assertEquals(1001L, row1.get("一级渠道ID"));
        assertEquals(5001L, row1.get("二级渠道ID"));
        assertEquals("BIZ1", row1.get("三级渠道ID"));
        assertEquals("TRACE1", row1.get("四级渠道ID"));
        assertEquals("VC001", row1.get("券码"));
        assertEquals("2026-08-14 10:20:30", row1.get("导出时间"));
        assertEquals("发送成功", row1.get("发券状态"));

        // 第二行：CreateTime 为 null -> 空字符串；未映射状态码 -> 空字符串
        Map<String, Object> row2 = table.get(1);
        assertEquals(expectedHeaders, List.copyOf(row2.keySet()));
        assertEquals("", row2.get("导出时间"));
        assertEquals("", row2.get("发券状态"));
    }

    @Test
    public void export_emptyDetails_marksFailureWithDesc() {
        UserExportTask uet = new UserExportTask();
        uet.setId(9L);
        uet.setExportTaskType(ExportTaskType.CouponCodeExport.getCode());
        uet.setStatus(0);

        when(exportCore.checkExportIn(9L)).thenReturn(false);
        when(taskRepository.getByUserExportTaskID(9L)).thenReturn(task());
        when(detailRepository.countByTaskId(1001L)).thenReturn(0L);

        service.export(uet);

        verify(exportCore).exportIn(uet);
        verify(exportCore, times(1)).failure(uet);
        verify(exportCore, never()).uploadFile(
                org.mockito.ArgumentMatchers.anyString(),
                org.mockito.ArgumentMatchers.anyString(),
                org.mockito.ArgumentMatchers.anyString(),
                org.mockito.ArgumentMatchers.anyString(),
                org.mockito.ArgumentMatchers.any());
        assertEquals("当前任务无券码明细", uet.getDesc());
        verify(detailRepository, never()).getPageByTaskId(anyLong(), org.mockito.ArgumentMatchers.anyInt(), org.mockito.ArgumentMatchers.anyInt());
    }

    @Test
    public void export_wrongType_returnsImmediately() {
        UserExportTask uet = new UserExportTask();
        uet.setId(9L);
        uet.setExportTaskType(ExportTaskType.ThirdPartyVCode.getCode());

        service.export(uet);

        verify(exportCore, never()).exportIn(uet);
        verify(exportCore, never()).failure(uet);
    }
}
