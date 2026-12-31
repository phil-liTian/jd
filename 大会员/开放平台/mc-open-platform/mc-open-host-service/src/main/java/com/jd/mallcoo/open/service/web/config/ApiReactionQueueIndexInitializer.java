package com.jd.mallcoo.open.service.web.config;

import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.index.Index;
import org.springframework.stereotype.Component;

import javax.annotation.PostConstruct;

/**
 * ApiReaction Mongo队列初始化：创建调度索引，并补齐旧链路待处理记录的调度字段。
 */
@Component
public class ApiReactionQueueIndexInitializer {

    private final MongoTemplate openMongoTemplate;
    private final ApiReactionRepository apiReactionRepository;

    public ApiReactionQueueIndexInitializer(@Qualifier("openMongoTemplate") MongoTemplate openMongoTemplate,
                                            ApiReactionRepository apiReactionRepository) {
        this.openMongoTemplate = openMongoTemplate;
        this.apiReactionRepository = apiReactionRepository;
    }

    @PostConstruct
    public void init() {
        ensureQueueIndex();
        apiReactionRepository.backfillLegacyWaitingRecords();
    }

    public void ensureQueueIndex() {
        openMongoTemplate.indexOps(ApiReaction.class).ensureIndex(new Index()
                .on("Status", Sort.Direction.ASC)
                .on("Priority", Sort.Direction.DESC)
                .on("NextRunTime", Sort.Direction.ASC)
                .on("_id", Sort.Direction.ASC)
                .named("ApiReaction_Queue")
                .background());
    }
}
