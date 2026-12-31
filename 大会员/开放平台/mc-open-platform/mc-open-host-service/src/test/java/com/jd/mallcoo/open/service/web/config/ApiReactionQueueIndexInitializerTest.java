package com.jd.mallcoo.open.service.web.config;

import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.index.IndexDefinition;
import org.springframework.data.mongodb.core.index.IndexOperations;

import static org.assertj.core.api.Assertions.assertThat;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

class ApiReactionQueueIndexInitializerTest {

    private MongoTemplate mongoTemplate;
    private IndexOperations indexOperations;

    @BeforeEach
    void setUp() {
        mongoTemplate = mock(MongoTemplate.class);
        indexOperations = mock(IndexOperations.class);
        when(mongoTemplate.indexOps(ApiReaction.class)).thenReturn(indexOperations);
    }

    @Test
    void ensureQueueIndexCreatesCompoundIndexForDueQueueClaims() {
        new ApiReactionQueueIndexInitializer(mongoTemplate, mock(ApiReactionRepository.class)).ensureQueueIndex();

        var indexCaptor = ArgumentCaptor.forClass(IndexDefinition.class);
        verify(indexOperations).ensureIndex(indexCaptor.capture());
        assertThat(indexCaptor.getValue().getIndexKeys())
                .containsEntry("Status", 1)
                .containsEntry("Priority", -1)
                .containsEntry("NextRunTime", 1)
                .containsEntry("_id", 1);
        assertThat(indexCaptor.getValue().getIndexOptions())
                .containsEntry("name", "ApiReaction_Queue");
        assertThat(indexCaptor.getValue().getIndexOptions())
                .containsEntry("background", true);
    }

    @Test
    void initBackfillsLegacyWaitingRecords() {
        var apiReactionRepository = mock(ApiReactionRepository.class);

        new ApiReactionQueueIndexInitializer(mongoTemplate, apiReactionRepository).init();

        verify(indexOperations).ensureIndex(any(IndexDefinition.class));
        verify(apiReactionRepository).backfillLegacyWaitingRecords();
    }
}
