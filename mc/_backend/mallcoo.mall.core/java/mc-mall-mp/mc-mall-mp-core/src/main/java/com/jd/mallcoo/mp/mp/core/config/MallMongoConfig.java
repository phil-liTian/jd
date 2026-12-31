package com.jd.mallcoo.mp.mp.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import com.mongodb.ReadPreference;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.data.mongodb.MongoDatabaseFactory;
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
public class MallMongoConfig {

    @Bean()
    @ConfigurationProperties("spring.data.mongodb.mall")
    public MongoProperties mallMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public SimpleMongoClientDatabaseFactory mallMongoDbFactory(MongoProperties mallMongoProperties) {
        return new SimpleMongoClientDatabaseFactory(mallMongoProperties.determineUri());
    }

    @Bean(name = "mallMongoSequence")
    public MongoSequence mallMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "spmallMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.spmall")
    public MongoProperties spmallMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "spmallMongoSequece")
    public MongoSequence spmallMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "spmallMongoDbFactory")
    @Primary
    public SimpleMongoClientDatabaseFactory spmallMongoDbFactory(MongoProperties spmallMongoProperties) {
        return new SimpleMongoClientDatabaseFactory(spmallMongoProperties.determineUri());
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.mall.dao"
            },
            mongoTemplateRef = "mallMongoTemplate"
    )
    public static class MallMongoTemplateConfig {

        @Bean(name = "mallMongoTemplate")
        public MongoTemplate mallMongoTemplate(SimpleMongoClientDatabaseFactory mallMongoDbFactory) {
            MongoTemplate mongoTemplate = new MongoTemplate(mallMongoDbFactory);
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.mp.core.repository.spmall"
            },
            mongoTemplateRef = "spMallMongoTemplate"
    )
    public static class SPMallMongoTemplateConfig {

        @Bean(name = "spMallMongoTemplate")
        public MongoTemplate spMallMongoTemplate(SimpleMongoClientDatabaseFactory spmallMongoDbFactory) {
            MongoTemplate mongoTemplate = new MongoTemplate(spmallMongoDbFactory);
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

        @Bean(name = "spMallMongoTemplatePrimary")
        public MongoTemplate spMallMongoTemplatePrimary(SimpleMongoClientDatabaseFactory spmallMongoDbFactory) {
            MongoTemplate mongoTemplate = new MongoTemplate(spmallMongoDbFactory);
            mongoTemplate.setReadPreference(ReadPreference.primary());

            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }
    }
}