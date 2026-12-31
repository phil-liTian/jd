package cn.mallcoo.ai.storage.repository;

import cn.mallcoo.ai.storage.document.PromptTemplate;
import org.springframework.data.mongodb.repository.MongoRepository;
import org.springframework.stereotype.Repository;

import java.util.Optional;

@Repository
public interface PromptTemplateRepository extends MongoRepository<PromptTemplate, String> {

    Optional<PromptTemplate> findByTemplateKey(String templateKey);
}
