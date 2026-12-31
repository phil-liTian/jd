package com.jd.mallcoo.open.core.mp.mongo.openext.config;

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
public class OpenExtMongoConfig {

    @Bean
    @ConfigurationProperties("spring.data.mongodb.openext")
    public MongoProperties openextMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public MongoDatabaseFactory openextMongoDbFactory(MongoProperties openextMongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(openextMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.open.repository.open.ext"
            },
            mongoTemplateRef = "openextMongoTemplate"
    )


    public class OpenExtMongoTemplateConfig {

        @Bean
        public MongoTemplate openextMongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(openextMongoDbFactory(openextMongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

        @Bean
        public MongoTemplate openextMongoTemplatePrimary() {
            MongoTemplate mongoTemplate = new MongoTemplate(openextMongoDbFactory(openextMongoProperties()));
            mongoTemplate.setReadPreference(ReadPreference.primary());

            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

    }

}

