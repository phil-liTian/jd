package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.BusinessConfig;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.data.mongodb.repository.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Optional;

@Repository
public interface BusinessConfigRepository extends MongoRepository<BusinessConfig, String> {

    Optional<BusinessConfig> findByBusinessCode(String businessCode);

    @Query("{'isEnabled': true}")
    List<BusinessConfig> findAllEnabled();

    @Query("{'keywords': ?0, 'isEnabled': true}")
    List<BusinessConfig> findByKeyword(String keyword);

    @Query("{'configVersion': {$gt: ?0}}")
    List<BusinessConfig> findNewerThan(int version);
}
