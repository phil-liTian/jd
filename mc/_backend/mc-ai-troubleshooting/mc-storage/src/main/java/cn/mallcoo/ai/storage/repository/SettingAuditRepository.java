package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.SettingAudit;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface SettingAuditRepository extends MongoRepository<SettingAudit, String> {
}
