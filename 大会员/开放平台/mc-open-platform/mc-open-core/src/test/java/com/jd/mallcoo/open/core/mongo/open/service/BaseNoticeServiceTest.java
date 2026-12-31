package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.proxy.request.ReactionRequest;
import com.jd.mallcoo.open.contract.proxy.response.ReactionResponse;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.repository.open.ApiReactionErrorRepository;
import com.jd.mallcoo.open.repository.open.ApiReactionLogRepository;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.test.util.ReflectionTestUtils;

import java.time.Duration;
import java.time.LocalDateTime;

import static org.assertj.core.api.Assertions.assertThat;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.verify;

class BaseNoticeServiceTest {

    private static final LocalDateTime FIXED_NOW = LocalDateTime.of(2026, 12, 25, 12, 0);

    private ApiReactionRepository apiReactionRepository;
    private ApiReactionLogRepository apiReactionLogRepository;
    private ApiReactionErrorRepository apiReactionErrorRepository;
    private TestNoticeService service;

    @BeforeEach
    void setUp() {
        apiReactionRepository = mock(ApiReactionRepository.class);
        apiReactionLogRepository = mock(ApiReactionLogRepository.class);
        apiReactionErrorRepository = mock(ApiReactionErrorRepository.class);
        service = new TestNoticeService();
        ReflectionTestUtils.setField(service, "apiReactionRepository", apiReactionRepository);
        ReflectionTestUtils.setField(service, "apiReactionLogRepository", apiReactionLogRepository);
        ReflectionTestUtils.setField(service, "apiReactionErrorRepository", apiReactionErrorRepository);
    }

    @Test
    void processMarksSuccess() {
        var request = new ReactionRequest();
        request.setId("unique");
        request.setRequestTime("2026-12-25 12:00:00.00");
        service.prepareResult = BizResultBuilder.Success(request);
        service.submitResponse = new ReactionResponse(1, "SUCCESS");

        var apiReaction = processingRecord(0);
        var result = service.process(apiReaction, 3, Duration.ofMinutes(5));

        assertThat(result.bizCode).isEqualTo(1);
        assertThat(apiReaction.getStatus()).isEqualTo(1);
        verify(apiReactionRepository).markSuccess(apiReaction);
        verify(apiReactionLogRepository).addApiReactionLog(any());
    }

    @Test
    void processSchedulesRetryForThirdPartyFailure() {
        var request = new ReactionRequest();
        request.setId("unique");
        request.setRequestTime("2026-12-25 12:00:00.00");
        service.prepareResult = BizResultBuilder.Success(request);
        service.submitResponse = new ReactionResponse(-1, "FAIL");

        var apiReaction = processingRecord(0);
        var result = service.process(apiReaction, 3, Duration.ofMinutes(5));

        assertThat(result.bizCode).isNotEqualTo(1);
        var nextRunTimeCaptor = ArgumentCaptor.forClass(LocalDateTime.class);
        verify(apiReactionRepository).markRetry(
                eq(apiReaction), eq(3), nextRunTimeCaptor.capture(), eq(3));
        assertThat(nextRunTimeCaptor.getValue()).isAfter(LocalDateTime.now());
        verify(apiReactionLogRepository).addApiReactionLog(any());
        verify(apiReactionErrorRepository).addApiReactionError(any());
    }

    @Test
    void processMarksTerminalFailureAfterRetryExhaustion() {
        var request = new ReactionRequest();
        request.setId("unique");
        request.setRequestTime("2026-12-25 12:00:00.00");
        service.prepareResult = BizResultBuilder.Success(request);
        service.submitResponse = new ReactionResponse(-1, "FAIL");

        var apiReaction = processingRecord(3);
        var result = service.process(apiReaction, 3, Duration.ofMinutes(5));

        assertThat(result.bizCode).isNotEqualTo(1);
        verify(apiReactionRepository).markRetry(apiReaction, 3, null, 3);
        verify(apiReactionLogRepository).addApiReactionLog(any());
        verify(apiReactionErrorRepository).addApiReactionError(any());
    }

    @Test
    void calculateNextRunTimeAddsRetryDelay() {
        var actual = service.calculateNextRunTime(FIXED_NOW, Duration.ofMinutes(5));
        assertThat(actual).isEqualTo(FIXED_NOW.plusMinutes(5));
    }

    private ApiReaction processingRecord(int retryCount) {
        var apiReaction = new ApiReaction();
        apiReaction.setId(100L);
        apiReaction.setUniqueId("unique");
        apiReaction.setAppId("app");
        apiReaction.setStatus(5);
        apiReaction.setRetryCount(retryCount);
        apiReaction.setRequestJson("{}");
        return apiReaction;
    }

    private static class TestNoticeService extends BaseNoticeService {
        private BizResult<ReactionRequest> prepareResult;
        private ReactionResponse submitResponse;

        @Override
        protected BizResult<ReactionRequest> prepare(ApiReaction apiReaction) {
            return prepareResult;
        }

        @Override
        protected ReactionResponse doSubmit(ApiReaction apiReaction, ReactionRequest reactionRequest) {
            return submitResponse;
        }
    }
}
