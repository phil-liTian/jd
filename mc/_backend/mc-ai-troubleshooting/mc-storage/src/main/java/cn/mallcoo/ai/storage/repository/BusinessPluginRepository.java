package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.BusinessPlugin;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Optional;

@Repository
public interface BusinessPluginRepository extends MongoRepository<BusinessPlugin, String> {

    List<BusinessPlugin> findByBusinessTagAndEnabledTrue(String businessTag);

    Optional<BusinessPlugin> findByPluginCodeAndEnabledTrue(String pluginCode);

    Optional<BusinessPlugin> findByPluginCode(String pluginCode);
}
