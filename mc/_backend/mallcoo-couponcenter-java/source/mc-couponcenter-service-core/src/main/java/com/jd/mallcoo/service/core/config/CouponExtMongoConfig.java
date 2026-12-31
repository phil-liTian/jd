package com.jd.mallcoo.service.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import com.mongodb.ReadPreference;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.MongoDatabaseFactory;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.MappingMongoConverter;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

/**
 * Incentive_Ext库仓储配置
 *
 * @author gelian
 * @date 2025/1/9
 */
@Configuration
public class CouponExtMongoConfig {
    @Bean(name = "couponExtMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.couponext")
    public MongoProperties couponExtMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "couponExtMongoSequence")
    public MongoSequence couponExtMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "couponExtMongoDbFactory")
    public MongoDatabaseFactory couponExtMongoDbFactory(@Qualifier("couponExtMongoProperties") MongoProperties mongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.service.core.repository"
            },
            mongoTemplateRef = "couponExtMongoTemplate"
    )
    public class CouponExtMongoTemplateConfig {

        @Bean(name = "couponExtMongoTemplate")
        public MongoTemplate mongoTemplate(MappingMongoConverter converter, @Qualifier("couponExtMongoDbFactory") MongoDatabaseFactory factory) {
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);

            //默认读从库
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());

            return mongoTemplate;
        }
    }
}
