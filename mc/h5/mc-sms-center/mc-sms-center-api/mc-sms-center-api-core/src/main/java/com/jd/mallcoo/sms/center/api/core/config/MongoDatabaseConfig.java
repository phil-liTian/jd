package com.jd.mallcoo.sms.center.api.core.config;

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
    @Bean(name = "userMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.demo")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "userMongoSequece")
    public MongoSequence userMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }
}
