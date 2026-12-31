package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.FaultHistory;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.data.mongodb.repository.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Optional;

@Repository
public interface FaultHistoryRepository extends MongoRepository<FaultHistory, String> {

    Optional<FaultHistory> findByOperationRecordId(String operationRecordId);

    @Query("{'businessTags': ?0, 'isDeprecated': false, 'confidenceScore': {$gte: ?1}}")
    List<FaultHistory> findActiveByBusinessTag(String businessTag, int minConfidence);

    @Query("{'businessTags': {$in: ?0}, 'isDeprecated': false}")
    List<FaultHistory> findActiveByBusinessTags(List<String> businessTags);

    @Query("{'isDeprecated': false, 'confidenceScore': {$gte: ?0}}")
    List<FaultHistory> findActiveByMinConfidence(int minConfidence);
}
