package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.UserPreference;
import org.springframework.data.mongodb.repository.MongoRepository;

public interface UserPreferenceRepository extends MongoRepository<UserPreference, String> {

    UserPreference findByOperatorId(String operatorId);
}
