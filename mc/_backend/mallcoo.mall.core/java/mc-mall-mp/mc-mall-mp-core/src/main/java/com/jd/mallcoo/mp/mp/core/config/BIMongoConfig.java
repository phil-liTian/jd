package com.jd.mallcoo.mp.mp.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * BI MongoDB 配置
 * 专门用于 MallcooStatistics 数据库的操作
 *
 * @author mallcoo
 */
@Configuration
public class BIMongoConfig {

    @Bean("biMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.bi")
    public MongoProperties biMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "biMongoSequence")
    public MongoSequence biMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }
}
