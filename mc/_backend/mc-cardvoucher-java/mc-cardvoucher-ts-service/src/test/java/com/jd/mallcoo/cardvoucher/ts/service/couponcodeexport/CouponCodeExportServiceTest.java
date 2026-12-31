package com.jd.mallcoo.cardvoucher.ts.service.couponcodeexport;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportSendResult;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponCodeExportDetailRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponCodeExportTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.UserExportTaskRepository;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.MockitoJUnitRunner;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertNotNull;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyInt;
import static org.mockito.ArgumentMatchers.anyLong;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.atLeastOnce;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.times;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@RunWith(MockitoJUnitRunner.class)
public class CouponCodeExportServiceTest {

    @Mock
    private CouponClient couponClient;
    @Mock
    private CouponCodeExportTaskRepository taskRepository;
    @Mock
    private CouponCodeExportDetailRepository detailRepository;
    @Mock
    private UserExportTaskRepository userExportTaskRepository;

    @InjectMocks
    private CouponCodeExportService service;

    private CouponCodeExportTask task(long id, int exportCount, String ruleNo, long nodeId, long userExportTaskId) {
        CouponCodeExportTask t = new CouponCodeExportTask();
        t.setId(id);
        t.setExportCount(exportCount);
        t.setRuleNo(ruleNo);
        t.setNodeID(nodeId);
        t.setUserExportTaskID(userExportTaskId);
        return t;
    }

    private CouponCodeExportDetail detail(long id, String traceId) {
        CouponCodeExportDetail d = new CouponCodeExportDetail();
        d.setId(id);
        d.setBusinessID("B" + id);
        d.setTraceID(traceId);
        return d;
    }

    private SendCouponModel model(String traceId, int code, String vCode) {
        SendCouponModel m = new SendCouponModel();
        m.setTraceID(traceId);
        m.setCode(code);
        m.setVCode(vCode);
        m.setCodeMsg("msg-" + code);
        return m;
    }

    private CouponResult<List<SendCouponModel>> result(List<SendCouponModel> data) {
        CouponResult<List<SendCouponModel>> r = new CouponResult<>();
        r.setCode(1); // 外层成功码，才会逐张按券结果处理
        r.setData(data);
        return r;
    }

    @Test
    public void handle_noTask_returnsOkAndDoesNotSend() {
        when(taskRepository.acquireTask(anyInt())).thenReturn(null);

        JobResponse<String> resp = service.handle();

        assertNotNull(resp);
        assertEquals(Integer.valueOf(1), resp.Code);
        assertEquals("0", resp.Data);
        verify(couponClient, never()).sendCoupon(any());
        verify(taskRepository, never()).finish(anyLong(), anyInt(), anyInt(), anyInt());
        verify(userExportTaskRepository, never()).resetToQueue(anyLong(), anyLong(), any());
    }

    @Test
    public void handle_batchesUntilEmpty() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L); // no top-up

        CouponCodeExportDetail d1 = detail(1, "t1");
        CouponCodeExportDetail d2 = detail(2, "t2");
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Arrays.asList(d1, d2))
                .thenReturn(Collections.emptyList());
        when(couponClient.sendCoupon(any()))
                .thenReturn(result(Arrays.asList(model("t1", 1, "V1"), model("t2", 638, "V2"))));

        when(detailRepository.countBySendState(10, CouponCodeExportDetailState.SendSuccess.getCode())).thenReturn(2);
        when(detailRepository.countFinalFail(eq(10L), anyInt())).thenReturn(0);

        JobResponse<String> resp = service.handle();

        assertEquals(Integer.valueOf(1), resp.Code);
        verify(detailRepository).markSuccess(1L, "V1");
        verify(detailRepository).markSuccess(2L, "V2");
        verify(taskRepository, atLeastOnce()).heartbeat(10);
        verify(taskRepository).finish(eq(10L), eq(2), eq(0), eq(CouponCodeExportSendResult.AllSuccess.getCode()));
        verify(userExportTaskRepository).resetToQueue(eq(99L), eq(2L), any());
    }

    @Test
    public void handle_mapsResultsByTraceId() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L);

        CouponCodeExportDetail d1 = detail(1, "traceA");
        CouponCodeExportDetail d2 = detail(2, "traceB");
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Arrays.asList(d1, d2))
                .thenReturn(Collections.emptyList());
        // models in REVERSE order — mapping must be by TraceID, not position
        when(couponClient.sendCoupon(any()))
                .thenReturn(result(Arrays.asList(model("traceB", 1, "vB"), model("traceA", 1, "vA"))));
        when(detailRepository.countBySendState(anyLong(), anyInt())).thenReturn(2);
        when(detailRepository.countFinalFail(anyLong(), anyInt())).thenReturn(0);

        service.handle();

        verify(detailRepository).markSuccess(1L, "vA");
        verify(detailRepository).markSuccess(2L, "vB");
    }

    @Test
    public void handle_nullResponse_marksBatchFail() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L);

        CouponCodeExportDetail d1 = detail(1, "t1");
        CouponCodeExportDetail d2 = detail(2, "t2");
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Arrays.asList(d1, d2))
                .thenReturn(Collections.emptyList());
        when(couponClient.sendCoupon(any())).thenReturn(null);
        when(detailRepository.countBySendState(anyLong(), anyInt())).thenReturn(0);
        when(detailRepository.countFinalFail(anyLong(), anyInt())).thenReturn(2);

        service.handle();

        verify(detailRepository).markFail(eq(1L), any());
        verify(detailRepository).markFail(eq(2L), any());
        verify(detailRepository, never()).markSuccess(anyLong(), any());
    }

    @Test
    public void handle_missingTraceInResponse_marksFail() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L);

        CouponCodeExportDetail d1 = detail(1, "t1");
        CouponCodeExportDetail d2 = detail(2, "t2");
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Arrays.asList(d1, d2))
                .thenReturn(Collections.emptyList());
        // response only contains t1
        when(couponClient.sendCoupon(any()))
                .thenReturn(result(Collections.singletonList(model("t1", 1, "V1"))));
        when(detailRepository.countBySendState(anyLong(), anyInt())).thenReturn(1);
        when(detailRepository.countFinalFail(anyLong(), anyInt())).thenReturn(0);

        service.handle();

        verify(detailRepository).markSuccess(1L, "V1");
        verify(detailRepository).markFail(eq(2L), any());
    }

    @Test
    public void handle_partialSuccess_summary() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L);
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Collections.emptyList());
        when(detailRepository.countBySendState(10, CouponCodeExportDetailState.SendSuccess.getCode())).thenReturn(1);
        when(detailRepository.countFinalFail(eq(10L), anyInt())).thenReturn(1);

        service.handle();

        verify(taskRepository).finish(eq(10L), eq(1), eq(1), eq(CouponCodeExportSendResult.PartialSuccess.getCode()));
    }

    @Test
    public void handle_topUp_insertsMissingDetails() {
        CouponCodeExportTask t = task(10, 3, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(0L); // need = 3
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Collections.emptyList());
        when(detailRepository.countBySendState(anyLong(), anyInt())).thenReturn(0);
        when(detailRepository.countFinalFail(anyLong(), anyInt())).thenReturn(3);
        // batchInsert 每子批回调刷心跳：让 mock 真正执行回调，以验证心跳被触发
        org.mockito.Mockito.doAnswer(inv -> {
            Runnable afterBatch = inv.getArgument(1);
            if (afterBatch != null) {
                afterBatch.run();
            }
            return null;
        }).when(detailRepository).batchInsert(org.mockito.ArgumentMatchers.anyList(), any());

        service.handle();

        @SuppressWarnings("unchecked")
        ArgumentCaptor<List<CouponCodeExportDetail>> captor = ArgumentCaptor.forClass(List.class);
        verify(detailRepository).batchInsert(captor.capture(), any());
        List<CouponCodeExportDetail> inserted = captor.getValue();
        assertEquals(3, inserted.size());
        for (CouponCodeExportDetail d : inserted) {
            assertNotNull(d.getTraceID());
            assertNotNull(d.getBusinessID());
            assertEquals(CouponCodeExportDetailState.NotSent.getCode(), d.getSendState());
            assertEquals(10L, d.getTaskID());
        }
        verify(taskRepository, atLeastOnce()).heartbeat(10);
    }

    @Test
    public void handle_exception_keepsHandlingAndDoesNotFinish() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        // 在 try 块早期（topUpDetails 内）抛出，触发 catch
        when(detailRepository.countByTaskId(anyLong())).thenThrow(new RuntimeException("boom"));

        JobResponse<String> resp = service.handle();

        // catch 吞掉异常，返回 bad（Code == -1），不向外抛
        assertNotNull(resp);
        assertEquals(Integer.valueOf(-1), resp.Code);
        // 不置 Success 也不 requeue，保留 Handling，靠无心跳恢复重试
        verify(taskRepository, never()).finish(anyLong(), anyInt(), anyInt(), anyInt());
        verify(taskRepository, never()).requeue(anyLong());
        verify(userExportTaskRepository, never()).resetToQueue(anyLong(), anyLong(), any());
    }

    @Test
    public void handle_outerCodeNotSuccess_marksBatchFail() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L);

        CouponCodeExportDetail d1 = detail(1, "t1");
        CouponCodeExportDetail d2 = detail(2, "t2");
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Arrays.asList(d1, d2))
                .thenReturn(Collections.emptyList());
        // 外层 Code=3（参数错误、券模板不支持当前节点发放），Data=null → 整批失败，非「结果缺失」
        CouponResult<List<SendCouponModel>> r = new CouponResult<>();
        r.setCode(3);
        r.setMessage("参数错误【券模板不支持当前节点发放】");
        r.setData(null);
        when(couponClient.sendCoupon(any())).thenReturn(r);
        when(detailRepository.countBySendState(anyLong(), anyInt())).thenReturn(0);
        when(detailRepository.countFinalFail(anyLong(), anyInt())).thenReturn(2);

        service.handle();

        verify(detailRepository).markFail(eq(1L), any());
        verify(detailRepository).markFail(eq(2L), any());
        verify(detailRepository, never()).markSuccess(anyLong(), any());
    }

    @Test
    public void handle_pendingRemains_requeuesInsteadOfFinish() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L);
        // 本次没有可立即发送的（失败行都在重试冷却中）
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Collections.emptyList());
        // 但仍有待发/待重试明细 → 应转回 Wait 等下次继续，而非置成功
        when(detailRepository.countPendingDetail(eq(10L), anyInt())).thenReturn(2);

        JobResponse<String> resp = service.handle();

        assertEquals(Integer.valueOf(1), resp.Code);
        verify(taskRepository).requeue(10L);
        verify(taskRepository, never()).finish(anyLong(), anyInt(), anyInt(), anyInt());
        verify(userExportTaskRepository, never()).resetToQueue(anyLong(), anyLong(), any());
    }

    @Test
    public void handle_noPending_finishesAndDoesNotRequeue() {
        CouponCodeExportTask t = task(10, 2, "R1", 5, 99);
        when(taskRepository.acquireTask(anyInt())).thenReturn(t);
        when(detailRepository.countByTaskId(10)).thenReturn(2L);
        when(detailRepository.getSendableBatch(eq(10L), anyInt(), anyInt()))
                .thenReturn(Collections.emptyList());
        when(detailRepository.countPendingDetail(eq(10L), anyInt())).thenReturn(0);
        when(detailRepository.countBySendState(10, CouponCodeExportDetailState.SendSuccess.getCode())).thenReturn(2);
        when(detailRepository.countFinalFail(eq(10L), anyInt())).thenReturn(0);

        service.handle();

        verify(taskRepository, never()).requeue(anyLong());
        verify(taskRepository).finish(eq(10L), eq(2), eq(0), eq(CouponCodeExportSendResult.AllSuccess.getCode()));
        verify(userExportTaskRepository).resetToQueue(eq(99L), eq(2L), any());
    }
}
