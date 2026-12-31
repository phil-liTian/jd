package com.jd.mallcoo.mp.user.pmsn.core.dao.config;

import org.springframework.beans.factory.BeanFactory;
import org.springframework.beans.factory.NoSuchBeanDefinitionException;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.data.mongodb.MongoDatabaseFactory;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.*;
import org.springframework.data.mongodb.core.mapping.MongoMappingContext;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;



/**
 * @author zzc
 */
@Configuration
public class UserMongoConfig {

    @Bean
    @Primary
    @ConfigurationProperties("spring.data.mongodb.mpuser")
    public MongoProperties userMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    @Primary
    public MongoDatabaseFactory userMongoDbFactory(MongoProperties userMongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(userMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.mp.user.pmsn.core.dao"
            },
            mongoTemplateRef = "userMongoTemplate"
    )
    public class UserMongoTemplateConfig {
        @Bean
        @Primary
        public MongoTemplate mongoTemplate() {
            MongoTemplate mongoTemplate = new MongoTemplate(userMongoDbFactory(userMongoProperties()));
            MongoConverter converter = mongoTemplate.getConverter();
            if (converter.getTypeMapper().isTypeKey("_class")) {
                ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
            }
            return mongoTemplate;
        }

    }
}
