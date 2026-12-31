package com.jd.mallcoo.mall.dao.config;

import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.MongoDatabaseFactory;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

/**
 * @author zzc
 */
@Configuration
public class MallMongoConfig {

    @Bean
    @ConfigurationProperties("spring.data.mongodb.mall")
    public MongoProperties mallMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public MongoDatabaseFactory mallMongoDbFactory(MongoProperties mallMongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(mallMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.mall.dao"
            },
            mongoTemplateRef = "mallMongoTemplate"
    )
    public class MallMongoTemplateConfig {

        @Bean(name = "mallMongoTemplate")
        public MongoTemplate mallMongoTemplate() {
            return new MongoTemplate(mallMongoDbFactory(mallMongoProperties()));
        }
    }

}


