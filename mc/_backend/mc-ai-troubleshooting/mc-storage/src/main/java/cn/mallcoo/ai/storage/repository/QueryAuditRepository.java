package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.QueryAudit;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.data.mongodb.repository.Query;
import org.springframework.stereotype.Repository;

import java.time.Instant;
import java.util.List;

@Repository
public interface QueryAuditRepository extends MongoRepository<QueryAudit, String> {

    List<QueryAudit> findBySessionIdOrderByCreatedAtDesc(String sessionId);

    @Query("{'channelId': ?0, 'toolType': ?1, 'createdAt': {$gte: ?2}}")
    List<QueryAudit> findByChannelAndToolSince(String channelId, String toolType, Instant since);

    @Query("{'businessTag': ?0, 'statusCode': ?1, 'createdAt': {$gte: ?2}}")
    List<QueryAudit> findByBizAndStatusSince(String businessTag, String statusCode, Instant since);

    long countByBusinessTagAndStatusCodeAndCreatedAtAfter(String businessTag, String statusCode, Instant since);
}
