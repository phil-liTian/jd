package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.ReplayFixture;
import org.springframework.data.mongodb.repository.MongoRepository;

import java.util.List;
import java.util.Optional;

public interface ReplayFixtureRepository extends MongoRepository<ReplayFixture, String> {

    List<ReplayFixture> findBySourceSessionId(String sourceSessionId);

    Optional<ReplayFixture> findFirstBySourceSessionId(String sourceSessionId);
}
