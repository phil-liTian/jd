package com.jd.mallcoo.mp.user.pmsn.custom.config;

import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.MongoDatabaseFactory;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.DefaultMongoTypeMapper;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.core.convert.MongoConverter;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;


/**
 * @author zzc
 */
@Configuration
public class CustomV2MongoConfig {

    @Bean
    @ConfigurationProperties("spring.data.mongodb.customv2")
    public MongoProperties customV2MongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public MongoDatabaseFactory customV2MongoDbFactory(MongoProperties customV2MongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(customV2MongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.mp.user.pmsn.custom.dao"
            },
            mongoTemplateRef = "customV2MongoTemplate"
    )
    public class CustomV2MongoTemplateConfig {
        @Bean(name = "customV2MongoTemplate")
        public MongoTemplate mongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(customV2MongoDbFactory(customV2MongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

    }
}
