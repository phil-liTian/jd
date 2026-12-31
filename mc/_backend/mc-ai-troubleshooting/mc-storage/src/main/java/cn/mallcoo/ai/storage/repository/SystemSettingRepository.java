package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.SystemSetting;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface SystemSettingRepository extends MongoRepository<SystemSetting, String> {
}
