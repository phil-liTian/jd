package com.jd.mallcoo.crm.mp.config;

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
 * @author yuanchengman
 * @date 2021-04-08
 */
@Configuration("mpCoreMongoConfig")
public class MongoConfig {
    @Bean
    @Primary
    @ConfigurationProperties("spring.data.mongodb.oplog")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    @Primary
    public MongoDatabaseFactory mongoDbFactory(MongoProperties mongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.crm.mp.repository.mongo.dao"
            },
            mongoTemplateRef = "mongoTemplate"
    )
    public class MongoTemplateConfig {

        @Bean
        @Primary
        public MongoTemplate mongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(mongoDbFactory(mongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

    }
}
