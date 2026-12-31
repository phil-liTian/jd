package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.openapi.AddCallbackRequest;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.test.util.ReflectionTestUtils;

import java.time.LocalDateTime;

import static org.assertj.core.api.Assertions.assertThat;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

class CallbackServiceTest {

    private ApiReactionRepository apiReactionRepository;
    private CallbackService callbackService;

    @BeforeEach
    void setUp() {
        apiReactionRepository = mock(ApiReactionRepository.class);
        callbackService = new CallbackService();
        ReflectionTestUtils.setField(callbackService, "apiReactionRepository", apiReactionRepository);
    }

    @Test
    void addQueueMakesMongoRecordReadyForDirectPolling() {
        var apiReaction = new ApiReaction();
        apiReaction.setId(100L);
        apiReaction.setUniqueId("unique");
        apiReaction.setCallbackUrl("http://third-party/callback");
        apiReaction.setStatus(0);
        when(apiReactionRepository.getByUniqueId("unique")).thenReturn(apiReaction);

        var request = new AddCallbackRequest();
        request.setUniqueId("unique");
        request.setBizData("{\"name\":\"test\"}");
        request.setUrl("http://third-party/biz-callback");

        var response = callbackService.addQueue(request);

        assertThat(response.getCode()).isEqualTo(1);
        var captor = ArgumentCaptor.forClass(ApiReaction.class);
        verify(apiReactionRepository).updateBizInfo(captor.capture());
        var updated = captor.getValue();
        assertThat(updated.getNextRunTime()).isBeforeOrEqualTo(LocalDateTime.now().plusSeconds(1));
        assertThat(updated.getRetryCount()).isZero();
        assertThat(updated.getLastProcessTime()).isNull();
    }
}
