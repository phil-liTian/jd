package com.jd.paas.custom.api.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * Mongo数据源配置
 *
 * @author mallcoo
 */
@Configuration
public class MongoDatabaseConfig {
    @Bean(name = "paasCustomMongoProperties")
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
}
