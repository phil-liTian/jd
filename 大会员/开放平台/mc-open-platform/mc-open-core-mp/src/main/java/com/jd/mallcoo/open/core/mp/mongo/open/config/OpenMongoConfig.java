package com.jd.mallcoo.open.core.mp.mongo.open.config;

import com.mongodb.ReadPreference;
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
 * @author fanweihua3
 */
@Configuration
public class OpenMongoConfig {

    @Bean
    @ConfigurationProperties("spring.data.mongodb.open")
    public MongoProperties openMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public MongoDatabaseFactory openMongoDbFactory(MongoProperties openMongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(openMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.open.repository.open"
            },
            mongoTemplateRef = "openMongoTemplate"
    )


    public class OpenMongoTemplateConfig {

        @Bean
        public MongoTemplate openMongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(openMongoDbFactory(openMongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

        @Bean
        public MongoTemplate openMongoTemplatePrimary() {
            MongoTemplate mongoTemplate = new MongoTemplate(openMongoDbFactory(openMongoProperties()));
            mongoTemplate.setReadPreference(ReadPreference.primary());

            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

    }

}

