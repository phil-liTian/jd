package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.ReplayRun;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface ReplayRunRepository extends MongoRepository<ReplayRun, String> {
}
