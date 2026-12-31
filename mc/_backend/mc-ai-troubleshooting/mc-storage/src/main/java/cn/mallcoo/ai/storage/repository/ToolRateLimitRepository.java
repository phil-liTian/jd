package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.ToolRateLimit;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.data.mongodb.repository.Query;
import org.springframework.stereotype.Repository;

import java.time.Instant;
import java.util.List;
import java.util.Optional;

@Repository
public interface ToolRateLimitRepository extends MongoRepository<ToolRateLimit, String> {

    Optional<ToolRateLimit> findByKey(String key);

    @Query("{'circuitState': 'OPEN', 'circuitOpenAt': {$lte: ?0}}")
    List<ToolRateLimit> findExpiredCircuits(Instant cutoff);
}
