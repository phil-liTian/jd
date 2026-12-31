package com.jd.mallcoo.mp.mp.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.DefaultMongoTypeMapper;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.core.convert.MongoConverter;

/**
 * SP Content MongoDB 配置
 * 专门用于 SP_Content 数据库的操作
 *
 * @author mallcoo
 */
@Configuration
public class ContentMongoConfig {

    /**
     * Content MongoDB 配置属性
     * 对应 .NET: MallSPContentRepository_Mongo 中的 SP_Content 数据库
     */
    @Bean(name = "contentMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.content")
    public MongoProperties contentMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "contentMongoDbFactory")
    public SimpleMongoClientDatabaseFactory contentMongoDbFactory(MongoProperties contentMongoProperties) {
        return new SimpleMongoClientDatabaseFactory(contentMongoProperties.determineUri());
    }

    @Bean(name = "contentMongoSequence")
    public MongoSequence contentMongoSequence() {
        return new MongoSequence();
    }

    @Bean(name = "contentMongoTemplate")
    public MongoTemplate contentMongoTemplate(SimpleMongoClientDatabaseFactory contentMongoDbFactory) {
        MongoTemplate mongoTemplate = new MongoTemplate(contentMongoDbFactory);
        MongoConverter converter = mongoTemplate.getConverter();
        if (converter.getTypeMapper().isTypeKey("_class")) {
            ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
        }
        return mongoTemplate;
    }
}