package com.jd.mallcoo.sms.center.service.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;

/**
 * Mongo数据源配置
 *
 * @author mallcoo
 */
@Configuration
public class MongoDatabaseConfig {
    @Bean(name = "mallCooHttpMongodbProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.sms.center")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "mallCooHttpMongodbSequence")
    public MongoSequence mallCooHttpMongodbSequence() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }
}
