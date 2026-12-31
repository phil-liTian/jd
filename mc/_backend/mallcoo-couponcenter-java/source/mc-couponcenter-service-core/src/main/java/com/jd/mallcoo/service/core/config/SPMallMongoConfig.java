package com.jd.mallcoo.service.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import com.mongodb.ReadPreference;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.MongoDatabaseFactory;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

/**
 * @author gelian
 * @date 2025/1/10
 */
@Configuration
public class SPMallMongoConfig {
    @Bean(name = "spMallMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.spmall")
    public MongoProperties spMallMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "spMallMongoSequence")
    public MongoSequence spMallMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "spMallMongoDbFactory")
    public MongoDatabaseFactory spMallMongoDbFactory(@Qualifier("spMallMongoProperties") MongoProperties mongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.service.core.repository"
            },
            mongoTemplateRef = "spMallMongoTemplate"
    )
    public class SpMallMongoTemplateConfig {

        @Bean(name = "spMallMongoTemplate")
        public MongoTemplate mongoTemplate(MappingMongoConverter converter, @Qualifier("spMallMongoDbFactory") MongoDatabaseFactory factory) {
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);

            //默认读从库
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());

            return mongoTemplate;
        }
    }
}
