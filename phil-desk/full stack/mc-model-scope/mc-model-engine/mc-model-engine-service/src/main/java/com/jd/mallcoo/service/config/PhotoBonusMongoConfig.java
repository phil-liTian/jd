package com.jd.mallcoo.service.config;

import com.jd.mallcoo.mongo.MongoSequence;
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
 * @author wangchongfei
 * @date 2024/01/19 15:56
 */
@Configuration
public class PhotoBonusMongoConfig {
    @Bean
    @ConfigurationProperties("spring.data.mongodb.photobonus")
    public MongoProperties photobonusMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name="photobonusMongoSequence")
    public MongoSequence photobonusMongoSequece(){
        MongoSequence sequence=new MongoSequence();
        return  sequence;
    }

    @Bean
    public MongoDatabaseFactory photobonusMongoDbFactory(MongoProperties statementProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(statementProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.mp.repository"
            },
            mongoTemplateRef = "photobonusMongoTemplate"
    )
    public class PhotoBonusMongoTemplateConfig {

        @Bean(name="photobonusMongoTemplate")
        public MongoTemplate mongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(photobonusMongoDbFactory(photobonusMongoProperties()));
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

