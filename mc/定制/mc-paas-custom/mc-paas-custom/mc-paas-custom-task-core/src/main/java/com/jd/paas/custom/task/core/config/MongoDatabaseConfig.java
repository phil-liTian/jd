package com.jd.paas.custom.task.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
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
 * Mongo数据源配置
 *
 * @author mallcoo
 */
@Configuration
public class MongoDatabaseConfig {
    @Bean(name = "paasCustomMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.paas.custom")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "paasCustomMongoSequece")
    public MongoSequence paasCustomMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }
    @Bean(name="garndjoyMongoTemplate")
    @Primary
    public MongoTemplate mongoTemplate(@Qualifier("paasCustomMongoProperties")MongoProperties mongoProperties) {
        MongoTemplate  mongoTemplate = new MongoTemplate(new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri()));
        return mongoTemplate;
    }
}
