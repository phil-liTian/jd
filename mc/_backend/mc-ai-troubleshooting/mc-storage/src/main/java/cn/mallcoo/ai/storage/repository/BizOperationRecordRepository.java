package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.BizOperationRecord;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.data.mongodb.repository.Query;
import org.springframework.stereotype.Repository;

import java.time.Instant;
import java.util.List;
import java.util.Optional;

@Repository
public interface BizOperationRecordRepository extends MongoRepository<BizOperationRecord, String> {

    Optional<BizOperationRecord> findByRequestId(String requestId);

    List<BizOperationRecord> findBySessionIdOrderByCreatedAtDesc(String sessionId);

    @Query("{'operatorId': ?0, 'createdAt': {$gte: ?1, $lte: ?2}}")
    List<BizOperationRecord> findByOperatorAndTimeRange(String operatorId, Instant from, Instant to);

    @Query("{'businessTags': ?0, 'createdAt': {$gte: ?1}}")
    List<BizOperationRecord> findByBusinessTagSince(String businessTag, Instant since);

    @Query("{'resolveStatus': ?0, 'confidenceScore': {$gte: ?1}}")
    List<BizOperationRecord> findByStatusAndMinConfidence(String resolveStatus, int minScore);
}
