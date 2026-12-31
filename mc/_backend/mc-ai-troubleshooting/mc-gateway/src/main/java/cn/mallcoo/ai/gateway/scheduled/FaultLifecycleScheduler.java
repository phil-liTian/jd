package cn.mallcoo.ai.gateway.scheduled;

import cn.mallcoo.ai.storage.document.BizOperationRecord;
import cn.mallcoo.ai.storage.document.FaultCategory;
import cn.mallcoo.ai.storage.document.FaultHistory;
import cn.mallcoo.ai.storage.repository.BizOperationRecordRepository;
import cn.mallcoo.ai.storage.repository.FaultHistoryRepository;
import lombok.RequiredArgsConstructor;
import lombok.extern.slf4j.Slf4j;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.scheduling.annotation.Scheduled;
import org.springframework.stereotype.Component;

import java.time.Instant;
import java.time.temporal.ChronoUnit;
import java.util.List;

/**
 * Task 19: Fault case lifecycle management.
 * Daily at 00:30: auto-deprecate cases that have ≥3 negative feedbacks
 * from the same businessTag + faultCategory in the last 30 days.
 */
@Slf4j
@Component
@RequiredArgsConstructor
public class FaultLifecycleScheduler {

    private static final int NEGATIVE_FEEDBACK_THRESHOLD = 3;
    private static final int LOOKBACK_DAYS = 30;

    private final FaultHistoryRepository faultHistoryRepository;
    private final BizOperationRecordRepository operationRecordRepository;
    private final MongoTemplate mongoTemplate;

    @Scheduled(cron = "0 30 0 * * *")
    public void autoDeprecateStaleCase() {
        log.info("[FaultLifecycle] Starting auto-deprecation scan...");
        Instant since = Instant.now().minus(LOOKBACK_DAYS, ChronoUnit.DAYS);

        // Find active fault cases
        List<FaultHistory> activeCases = faultHistoryRepository
                .findActiveByMinConfidence(0)
                .stream()
                .filter(fh -> fh.getIsDeprecated() == null || !fh.getIsDeprecated())
                .toList();

        int deprecatedCount = 0;
        for (FaultHistory fault : activeCases) {
            long negativeCount = countNegativeFeedbacks(fault.getBusinessTags(),
                    fault.getFaultCategory(), since);
            if (negativeCount >= NEGATIVE_FEEDBACK_THRESHOLD) {
                mongoTemplate.updateFirst(
                        Query.query(Criteria.where("_id").is(fault.getId())),
                        Update.update("isDeprecated", true)
                              .set("deprecatedAt", Instant.now()),
                        FaultHistory.class);
                log.info("[FaultLifecycle] Auto-deprecated faultId={} title='{}' negativeCount={}",
                        fault.getId(), fault.getFaultTitle(), negativeCount);
                deprecatedCount++;
            }
        }
        log.info("[FaultLifecycle] Auto-deprecation done. Deprecated {} cases.", deprecatedCount);
    }

    private long countNegativeFeedbacks(List<String> businessTags, FaultCategory faultCategory, Instant since) {
        if (businessTags == null || businessTags.isEmpty()) return 0;
        Query q = new Query();
        q.addCriteria(Criteria.where("businessTags").in(businessTags));
        // Mongo 持久化的是中文 label，按 label 查询
        if (faultCategory != null) {
            q.addCriteria(Criteria.where("faultCategory").is(faultCategory.getLabel()));
        }
        q.addCriteria(Criteria.where("agentFeedback").is("bad"));
        q.addCriteria(Criteria.where("createdAt").gte(since));
        return mongoTemplate.count(q, BizOperationRecord.class);
    }
}
