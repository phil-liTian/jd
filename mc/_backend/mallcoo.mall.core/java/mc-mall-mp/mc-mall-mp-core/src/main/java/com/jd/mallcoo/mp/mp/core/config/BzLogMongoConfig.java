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
 * BzLog MongoDB 配置
 * 对应 .NET: Mallcoo.BzLog.BaseRepository.Mongo.BzLogBaseRepository_Mongo 中的 BzLog 数据库
 * <p>
 * 专门用于 BzLog 业务日志库的操作，复制 ContentMongoConfig 多数据源配置模式。
 *
 * @author mallcoo
 */
@Configuration
public class BzLogMongoConfig {

    /**
     * BzLog MongoDB 配置属性
     * 对应配置项: spring.data.mongodb.bzlog
     */
    @Bean(name = "bzlogMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.bzlog")
    public MongoProperties bzlogMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    /**
     * BzLog MongoDB 数据库工厂
     */
    @Bean(name = "bzlogMongoDbFactory")
    public SimpleMongoClientDatabaseFactory bzlogMongoDbFactory(MongoProperties bzlogMongoProperties) {
        return new SimpleMongoClientDatabaseFactory(bzlogMongoProperties.determineUri());
    }

    /**
     * BzLog MongoDB 自增序列
     */
    @Bean(name = "bzlogMongoSequence")
    public MongoSequence bzlogMongoSequence() {
        return new MongoSequence();
    }

    /**
     * BzLog MongoDB 模板
     * 去除 _class 类型键，与项目其他 MongoTemplate 保持一致
     */
    @Bean(name = "bzlogMongoTemplate")
    public MongoTemplate bzlogMongoTemplate(SimpleMongoClientDatabaseFactory bzlogMongoDbFactory) {
        MongoTemplate mongoTemplate = new MongoTemplate(bzlogMongoDbFactory);
        MongoConverter converter = mongoTemplate.getConverter();
        if (converter.getTypeMapper().isTypeKey("_class")) {
            ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
        }
        return mongoTemplate;
    }
}
