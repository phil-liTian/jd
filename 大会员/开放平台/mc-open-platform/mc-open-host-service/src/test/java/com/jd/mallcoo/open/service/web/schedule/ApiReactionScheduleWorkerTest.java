package com.jd.mallcoo.open.service.web.schedule;

import com.jd.mallcoo.open.core.mongo.open.service.CallbackService;
import com.jd.mallcoo.open.core.mongo.open.service.NotifyService;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.InOrder;

import java.time.Duration;
import java.time.LocalDateTime;
import java.util.List;

import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.doThrow;
import static org.mockito.Mockito.inOrder;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

class ApiReactionScheduleWorkerTest {

    private static final Duration RETRY_DELAY = Duration.ofSeconds(60);
    private static final Duration PROCESSING_TIMEOUT = Duration.ofSeconds(300);

    private ApiReactionRepository apiReactionRepository;
    private CallbackService callbackService;
    private NotifyService notifyService;
    private ApiReactionScheduleWorker worker;

    @BeforeEach
    void setUp() {
        apiReactionRepository = mock(ApiReactionRepository.class);
        callbackService = mock(CallbackService.class);
        notifyService = mock(NotifyService.class);
        worker = new ApiReactionScheduleWorker(
                apiReactionRepository,
                callbackService,
                notifyService);
    }

    @Test
    void pollAndProcessClaimsAndProcessesDueRecordsByType() {
        var callback = new ApiReaction();
        callback.setId(1L);
        callback.setType(0);
        var notify = new ApiReaction();
        notify.setId(2L);
        notify.setType(1);
        when(apiReactionRepository.claimDueList(any(LocalDateTime.class), eq(20)))
                .thenReturn(List.of(callback, notify));

        worker.pollAndProcess();

        InOrder order = inOrder(apiReactionRepository, callbackService, notifyService);
        order.verify(apiReactionRepository).resetStaleProcessing(PROCESSING_TIMEOUT);
        order.verify(apiReactionRepository).claimDueList(any(LocalDateTime.class), eq(20));
        order.verify(callbackService).process(callback, 3, RETRY_DELAY);
        order.verify(notifyService).process(notify, 3, RETRY_DELAY);
        verify(callbackService, never()).process(notify, 3, RETRY_DELAY);
        verify(notifyService, never()).process(callback, 3, RETRY_DELAY);
    }

    @Test
    void pollAndProcessRecoversStaleProcessingRecordsBeforeClaiming() {
        when(apiReactionRepository.claimDueList(any(LocalDateTime.class), eq(20)))
                .thenReturn(List.of());

        worker.pollAndProcess();

        InOrder order = inOrder(apiReactionRepository);
        order.verify(apiReactionRepository).resetStaleProcessing(PROCESSING_TIMEOUT);
        order.verify(apiReactionRepository).claimDueList(any(LocalDateTime.class), eq(20));
    }

    @Test
    void pollAndProcessContinuesAfterSingleRecordFailure() {
        var callback = new ApiReaction();
        callback.setId(1L);
        callback.setType(0);
        var notify = new ApiReaction();
        notify.setId(2L);
        notify.setType(1);
        when(apiReactionRepository.claimDueList(any(LocalDateTime.class), eq(20)))
                .thenReturn(List.of(callback, notify));
        doThrow(new IllegalStateException("worker failed")).when(callbackService)
                .process(callback, 3, RETRY_DELAY);

        worker.pollAndProcess();

        verify(notifyService).process(notify, 3, RETRY_DELAY);
    }
}
