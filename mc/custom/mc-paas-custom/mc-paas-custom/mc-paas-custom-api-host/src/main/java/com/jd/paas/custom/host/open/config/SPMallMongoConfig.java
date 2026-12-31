package com.jd.paas.custom.host.open.config;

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
public class SPMallMongoConfig {

    @Bean
    @ConfigurationProperties("spring.data.mongodb.spmall")
    public MongoProperties spmallMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    public MongoDatabaseFactory spmallMongoDbFactory(MongoProperties spmallMongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(spmallMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.paas.custom.api.core.repository.mongo.spmall"
            },
            mongoTemplateRef = "spmallMongoTemplate"
    )


    public class SPMallMongoTemplateConfig {

        @Bean
        public MongoTemplate spmallMongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(spmallMongoDbFactory(spmallMongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }
    }

}

