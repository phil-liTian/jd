package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.ReplayRunItem;
import org.springframework.data.mongodb.repository.MongoRepository;

import java.util.List;

public interface ReplayRunItemRepository extends MongoRepository<ReplayRunItem, String> {

    List<ReplayRunItem> findByRunId(String runId);
}
