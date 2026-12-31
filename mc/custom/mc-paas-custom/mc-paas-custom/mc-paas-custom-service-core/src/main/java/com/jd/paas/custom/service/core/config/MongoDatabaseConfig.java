package com.jd.paas.custom.service.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;

/**
 * Mongo数据源配置
 *
 * @author mallcoo
 */
@Configuration
public class MongoDatabaseConfig {
    @Bean(name = "paasCustomMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.paas.custom")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "paasCustomMongoSequece")
    public MongoSequence paasCustomMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }
    @Bean(name="garndjoyMongoTemplate")
    @Primary
    public MongoTemplate mongoTemplate(@Qualifier("paasCustomMongoProperties")MongoProperties mongoProperties) {
        MongoTemplate  mongoTemplate = new MongoTemplate(new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri()));
        return mongoTemplate;
    }

    @Bean(name = "v2PaasCustomMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.paas.custom.v2")
    public MongoProperties v2MongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }


    @Bean(name="customV2MongoTemplate")
    public MongoTemplate customV2MongoTemplate(@Qualifier("v2PaasCustomMongoProperties")MongoProperties mongoProperties) {
        MongoTemplate  mongoTemplate = new MongoTemplate(new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri()));
        return mongoTemplate;
    }
}
