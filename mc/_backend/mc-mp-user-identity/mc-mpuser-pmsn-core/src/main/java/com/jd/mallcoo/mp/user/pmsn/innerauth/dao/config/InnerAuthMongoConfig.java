package com.jd.mallcoo.mp.user.pmsn.innerauth.dao.config;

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
public class InnerAuthMongoConfig {

    @Bean
    @ConfigurationProperties("spring.data.mongodb.innerauth")
    public MongoProperties innerAuthMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public MongoDatabaseFactory innerAuthMongoDbFactory(MongoProperties innerAuthMongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(innerAuthMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.mp.user.pmsn.innerauth.dao"
            },
            mongoTemplateRef = "innerAuthMongoTemplate"
    )
    public class InnerAuthMongoTemplateConfig {
        @Bean(name = "innerAuthMongoTemplate")
        public MongoTemplate mongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(innerAuthMongoDbFactory(innerAuthMongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

    }
}
