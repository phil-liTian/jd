package com.jd.mallcoo.synccore.config;


import com.mongodb.ReadPreference;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.MongoDatabaseFactory;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.*;
import org.springframework.data.mongodb.core.mapping.MongoMappingContext;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

/**
 * @author gelian
 * @date 2021/5/28 10:49
 */
@Configuration
public class UserCenterMongoConfig {
    @Bean
    @ConfigurationProperties("spring.data.mongodb.usercenter")
    public MongoProperties userCenterMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public MongoDatabaseFactory userCenterMongoDbFactory(MongoProperties userCenterMongoProperties) {
        System.out.printf(userCenterMongoProperties.determineUri());
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(userCenterMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.synccore.repository"
            },
            mongoTemplateRef = "userCenterMongoTemplate"
    )
    public class UserCenterMongoTemplateConfig {

        @Bean(name="userCenterMongoTemplate")
        public MongoTemplate mongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(userCenterMongoDbFactory(userCenterMongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            //默认读主库
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate;
        }
    }
}
