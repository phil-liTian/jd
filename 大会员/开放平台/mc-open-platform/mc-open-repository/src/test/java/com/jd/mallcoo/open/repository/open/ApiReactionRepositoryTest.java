package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;

import java.time.Duration;
import java.time.LocalDateTime;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

class ApiReactionRepositoryTest {

    private MongoTemplate mongoTemplate;
    private TestableApiReactionRepository repository;
    private LocalDateTime now;

    @BeforeEach
    void setUp() {
        mongoTemplate = mock(MongoTemplate.class);
        repository = new TestableApiReactionRepository(mongoTemplate);
        now = LocalDateTime.of(2026, 12, 25, 12, 0);
    }

    @Test
    void claimDueUsesAtomicFindAndModify() {
        var expected = new ApiReaction();
        expected.setId(100L);
        expected.setStatus(5);
        when(mongoTemplate.findAndModify(any(Query.class), any(Update.class), any(FindAndModifyOptions.class), eq(ApiReaction.class)))
                .thenReturn(expected);

        var actual = repository.claimDue(now);

        assertThat(actual).isSameAs(expected);
        var queryCaptor = ArgumentCaptor.forClass(Query.class);
        var updateCaptor = ArgumentCaptor.forClass(Update.class);
        var optionsCaptor = ArgumentCaptor.forClass(FindAndModifyOptions.class);
        verify(mongoTemplate).findAndModify(queryCaptor.capture(), updateCaptor.capture(), optionsCaptor.capture(), eq(ApiReaction.class));

        assertThat(queryCaptor.getValue().toString())
                .contains("\"Status\" : 0")
                .contains("\"NextRunTime\" : { \"$lte\"")
                .contains("\"Priority\" : -1")
                .contains("\"NextRunTime\" : 1")
                .contains("\"_id\" : 1");
        assertThat(updateCaptor.getValue().toString())
                .contains("\"Status\" : 5")
                .contains("\"LastProcessTime\"")
                .contains("\"UpdateTime\"");
        assertThat(optionsCaptor.getValue().isReturnNew()).isTrue();
    }

    @Test
    void claimDueListClaimsUntilNoRecordIsReturned() {
        var first = new ApiReaction();
        first.setId(1L);
        var second = new ApiReaction();
        second.setId(2L);
        when(mongoTemplate.findAndModify(any(Query.class), any(Update.class), any(FindAndModifyOptions.class), eq(ApiReaction.class)))
                .thenReturn(first, second, null);

        var actual = repository.claimDueList(now, 3);

        assertThat(actual).containsExactly(first, second);
        verify(mongoTemplate, org.mockito.Mockito.times(3))
                .findAndModify(any(Query.class), any(Update.class), any(FindAndModifyOptions.class), eq(ApiReaction.class));
    }

    @Test
    void resetStaleProcessingReturnsTimeoutRecordsToWaiting() {
        repository.resetStaleProcessing(Duration.ofMinutes(5));

        var queryCaptor = ArgumentCaptor.forClass(Query.class);
        var updateCaptor = ArgumentCaptor.forClass(Update.class);
        verify(mongoTemplate).updateMulti(queryCaptor.capture(), updateCaptor.capture(), eq(ApiReaction.class));

        assertThat(queryCaptor.getValue().toString())
                .contains("\"Status\" : 5")
                .contains("\"LastProcessTime\" : { \"$lt\"");
        assertThat(updateCaptor.getValue().toString())
                .contains("\"Status\" : 0")
                .contains("\"NextRunTime\"")
                .contains("\"UpdateTime\"");
    }

    @Test
    void backfillLegacyWaitingRecordsMarksReadyRecordsWithoutNextRunTime() {
        repository.backfillLegacyWaitingRecords();

        var queryCaptor = ArgumentCaptor.forClass(Query.class);
        var updateCaptor = ArgumentCaptor.forClass(Update.class);
        verify(mongoTemplate).updateMulti(queryCaptor.capture(), updateCaptor.capture(), eq(ApiReaction.class));

        assertThat(queryCaptor.getValue().toString())
                .contains("\"Status\" : 0")
                .contains("\"NextRunTime\" : null")
                .contains("\"RequestJson\" : { \"$gt\" : \"\"");
        assertThat(updateCaptor.getValue().toString())
                .contains("\"NextRunTime\"")
                .contains("\"RetryCount\" : 0")
                .contains("\"UpdateTime\"")
                .contains("$unset", "LastProcessTime");
    }

    @Test
    void markSuccessWritesSuccessStatus() {
        var apiReaction = new ApiReaction();
        apiReaction.setId(1L);

        repository.markSuccess(apiReaction);

        var queryCaptor = ArgumentCaptor.forClass(Query.class);
        var updateCaptor = ArgumentCaptor.forClass(Update.class);
        verify(mongoTemplate).updateFirst(queryCaptor.capture(), updateCaptor.capture(), eq(ApiReaction.class));
        assertThat(queryCaptor.getValue().toString()).contains("\"_id\" : 1", "\"Status\" : 5");
        assertThat(updateCaptor.getValue().toString())
                .contains("\"Status\" : 1")
                .contains("\"UpdateTime\"")
                .contains("\"LastProcessTime\"");
    }

    @Test
    void updateBizInfoPersistsQueueSchedulingFieldsWithoutStatusReset() {
        var apiReaction = new ApiReaction();
        apiReaction.setId(1L);
        apiReaction.setRequestJson("{\"name\":\"test\"}");
        apiReaction.setBizCallbackUrl("http://third-party/callback");
        apiReaction.setStatus(0);
        apiReaction.setNextRunTime(now);
        apiReaction.setRetryCount(0);
        apiReaction.setLastProcessTime(null);

        repository.updateBizInfo(apiReaction);

        var updateCaptor = ArgumentCaptor.forClass(Update.class);
        verify(mongoTemplate).updateFirst(any(Query.class), updateCaptor.capture(), eq(ApiReaction.class));
        assertThat(updateCaptor.getValue().toString())
                .doesNotContain("\"Status\"")
                .contains("\"RequestJson\"")
                .contains("\"BizCallbackUrl\"")
                .contains("\"NextRunTime\"")
                .contains("\"RetryCount\" : 0")
                .contains("\"UpdateTime\"")
                .contains("\"LastProcessTime\"")
                .contains("$unset");
    }

    @Test
    void markRetrySchedulesRecordWhenRetryCountIsNotExhausted() {
        var apiReaction = new ApiReaction();
        apiReaction.setId(1L);
        apiReaction.setStatus(5);
        apiReaction.setRetryCount(1);
        var nextRunTime = now.plusMinutes(5);

        repository.markRetry(apiReaction, 3, nextRunTime, 3);

        var updateCaptor = ArgumentCaptor.forClass(Update.class);
        verify(mongoTemplate).updateFirst(any(Query.class), updateCaptor.capture(), eq(ApiReaction.class));
        assertThat(updateCaptor.getValue().toString())
                .contains("\"Status\" : 0")
                .contains("\"RetryCount\" : 2")
                .contains("\"LastProcessTime\"")
                .contains("\"UpdateTime\"");
    }

    @Test
    void markRetryWritesTerminalFailureWhenRetryCountIsExhausted() {
        var apiReaction = new ApiReaction();
        apiReaction.setId(1L);
        apiReaction.setStatus(5);
        apiReaction.setRetryCount(3);

        repository.markRetry(apiReaction, 3, now.plusMinutes(5), 3);

        var updateCaptor = ArgumentCaptor.forClass(Update.class);
        verify(mongoTemplate).updateFirst(any(Query.class), updateCaptor.capture(), eq(ApiReaction.class));
        assertThat(updateCaptor.getValue().toString())
                .contains("\"Status\" : 3")
                .contains("\"RetryCount\" : 3")
                .contains("\"LastProcessTime\"")
                .contains("\"UpdateTime\"");
    }

    private static class TestableApiReactionRepository extends ApiReactionRepository {
        private final MongoTemplate mongoTemplate;

        private TestableApiReactionRepository(MongoTemplate mongoTemplate) {
            this.mongoTemplate = mongoTemplate;
        }

        @Override
        public MongoTemplate getMongoTemplate() {
            return mongoTemplate;
        }
    }
}
