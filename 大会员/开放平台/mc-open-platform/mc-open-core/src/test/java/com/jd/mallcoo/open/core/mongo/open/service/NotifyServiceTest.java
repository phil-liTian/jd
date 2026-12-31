package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.openapi.AddNotifyRequest;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.test.util.ReflectionTestUtils;

import java.time.LocalDateTime;

import static org.assertj.core.api.Assertions.assertThat;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

class NotifyServiceTest {

    private ApiReactionRepository apiReactionRepository;
    private NotifyService notifyService;

    @BeforeEach
    void setUp() {
        apiReactionRepository = mock(ApiReactionRepository.class);
        notifyService = new NotifyService() {
            @Override
            protected String generateUniqueId() {
                return "unique-id";
            }

            @Override
            protected String getTraceId() {
                return "trace-id";
            }
        };
        ReflectionTestUtils.setField(notifyService, "apiReactionRepository", apiReactionRepository);
    }

    @Test
    void doAddQueueInsertsQueueReadyRecordInOneWrite() {
        var app = new App();
        app.setId("app-id");
        app.setSource(1);

        var request = new AddNotifyRequest();
        request.setUrl("http://third-party/notify");
        request.setBizData("{\"name\":\"test\"}");
        request.setSourceSystem("mall");
        request.setPriority(1);
        request.setNotifyCode("order.created");

        when(apiReactionRepository.addApiReaction(any())).thenAnswer(invocation -> invocation.getArgument(0));
        ReflectionTestUtils.invokeMethod(notifyService, "doAddQueue", app, "http://configured/notify", request);

        var captor = ArgumentCaptor.forClass(ApiReaction.class);
        verify(apiReactionRepository).addApiReaction(captor.capture());
        var inserted = captor.getValue();
        assertThat(inserted.getStatus()).isZero();
        assertThat(inserted.getNextRunTime()).isBeforeOrEqualTo(LocalDateTime.now().plusSeconds(1));
        assertThat(inserted.getRetryCount()).isZero();
        assertThat(inserted.getLastProcessTime()).isNull();
        verify(apiReactionRepository, never()).updateBizInfo(any());
    }
}
