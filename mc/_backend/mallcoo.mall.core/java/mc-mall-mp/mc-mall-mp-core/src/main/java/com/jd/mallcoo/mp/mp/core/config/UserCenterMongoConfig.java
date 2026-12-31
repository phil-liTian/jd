package com.jd.mallcoo.mp.mp.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import com.mongodb.ReadPreference;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.DefaultMongoTypeMapper;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.core.convert.MongoConverter;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

/**
 * Mall MongoDB 配置
 * 专门用于mall模块的MongoDB操作
 *
 * @author mallcoo
 */
@Configuration
public class UserCenterMongoConfig {

    @Bean("userCenterMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.user")
    public MongoProperties userCenterMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "userCenterMongoSequence")
    public MongoSequence userCenterMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }
}