//package com.jd.mallcoo.cardvoucher.mp.service.basic;
//
//import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
//import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
//import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportListResponse;
//import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.ExportTaskRequest;
//import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
//import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
//import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
//import com.jd.mallcoo.cardvoucher.mp.repository.task.UserExportTaskRepository;
//import com.jd.mallcoo.rpc.rest.entity.BizResult;
//import org.junit.Test;
//import org.junit.runner.RunWith;
//import org.mockito.InjectMocks;
//import org.mockito.Mock;
//import org.mockito.junit.MockitoJUnitRunner;
//
//import java.time.LocalDateTime;
//import java.util.List;
//
//import static org.junit.Assert.*;
//import static org.mockito.ArgumentMatchers.*;
//import static org.mockito.Mockito.verify;
//import static org.mockito.Mockito.when;
//
//@RunWith(MockitoJUnitRunner.class)
//public class UserExportTaskServiceTest {
//
//    @Mock
//    private UserExportTaskRepository userExportTaskRepository;
//
//    @InjectMocks
//    private UserExportTaskService service;
//
//    @Test
//    public void getList_rejectsNullRequest() {
//        BizResult<ExportListResponse> result = service.getList(null, 1L);
//        assertFalse(BizResultUtil.isSuccess(result));
//        assertTrue(result.getMsg() != null && result.getMsg().contains("查询参数不能为空"));
//    }
//
//    @Test
//    public void getList_successReturnsListAndTotal_byUid() {
//        ExportTaskRequest req = new ExportTaskRequest();
//        req.setPageIndex(1);
//        req.setPageSize(10);
//
//        UserExportTask row = new UserExportTask();
//        row.setId(9L);
//        row.setUid(42L);
//        row.setExportTaskType(ExportTaskType.CardVoucherInfoList.getCode());
//        row.setStatus(ExportTaskStatus.ExportSuccess.getCode());
//
//        when(userExportTaskRepository.getPageList(
//                eq(42L), isNull(), isNull(), isNull(), isNull(), eq(10), eq(1)))
//                .thenReturn(new Tuple<>(List.of(row), 1L));
//
//        BizResult<ExportListResponse> result = service.getList(req, 42L);
//
//        assertTrue(BizResultUtil.isSuccess(result));
//        assertNotNull(result.getData());
//        assertEquals(1L, result.getData().getTotal());
//        assertEquals(1, result.getData().getList().size());
//        assertEquals(9L, result.getData().getList().get(0).getId());
//        assertFalse(result.getData().getList().get(0).getExportTaskTypeDesc().isEmpty());
//        assertFalse(result.getData().getList().get(0).getStatusDesc().isEmpty());
//        verify(userExportTaskRepository).getPageList(
//                eq(42L), isNull(), isNull(), isNull(), isNull(), eq(10), eq(1));
//    }
//
//    @Test
//    public void getList_forwardsZeroTypeAndStatus_asFilters() {
//        ExportTaskRequest req = new ExportTaskRequest();
//        req.setExportTaskType(0);
//        req.setStatus(0);
//        req.setPageIndex(1);
//        req.setPageSize(10);
//
//        when(userExportTaskRepository.getPageList(
//                eq(7L), eq(0), eq(0), isNull(), isNull(), eq(10), eq(1)))
//                .thenReturn(new Tuple<>(List.of(), 0L));
//
//        BizResult<ExportListResponse> result = service.getList(req, 7L);
//
//        assertTrue(BizResultUtil.isSuccess(result));
//        verify(userExportTaskRepository).getPageList(
//                eq(7L), eq(0), eq(0), isNull(), isNull(), eq(10), eq(1));
//    }
//
//    @Test
//    public void getList_forwardsExportTimeRange() {
//        LocalDateTime begin = LocalDateTime.of(2026, 8, 1, 0, 0);
//        LocalDateTime end = LocalDateTime.of(2026, 8, 11, 23, 59, 59);
//        ExportTaskRequest req = new ExportTaskRequest();
//        req.setExportTimeBegin(begin);
//        req.setExportTimeEnd(end);
//        req.setPageIndex(2);
//        req.setPageSize(5);
//
//        when(userExportTaskRepository.getPageList(
//                eq(3L), isNull(), isNull(), eq(begin), eq(end), eq(5), eq(2)))
//                .thenReturn(new Tuple<>(List.of(), 0L));
//
//        BizResult<ExportListResponse> result = service.getList(req, 3L);
//
//        assertTrue(BizResultUtil.isSuccess(result));
//        verify(userExportTaskRepository).getPageList(
//                eq(3L), isNull(), isNull(), eq(begin), eq(end), eq(5), eq(2));
//    }
//}
