package com.jd.mallcoo.sms.center.task.core.config;

import org.springframework.beans.factory.BeanFactory;
import org.springframework.beans.factory.NoSuchBeanDefinitionException;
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
    @Bean
    @Primary
    @ConfigurationProperties("spring.data.mongodb.demo")
    public MongoProperties mongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean
    @Primary
    public MongoDatabaseFactory mongoDbFactory(MongoProperties mongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.sms.center.taskcore.repository.mongo.dao"
            },
            mongoTemplateRef = "mongoTemplate"
    )
    public class MongoTemplateConfig {

        private static final String SEQUENCE_TABLE_NAME = "Sequence";

        @Bean
        @Primary
        public MongoTemplate mongoTemplate(MappingMongoConverter converter, MongoDatabaseFactory factory) {
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);

            return mongoTemplate;
        }

        @Bean
        public MongoMappingContext mongoMappingContext() {
            return new MongoMappingContext();
        }

        @Bean
        public MappingMongoConverter mappingMongoConverter(MongoDatabaseFactory factory, MongoMappingContext context, BeanFactory beanFactory) {
            DbRefResolver dbRefResolver = new DefaultDbRefResolver(factory);
            MappingMongoConverter mappingConverter = new MappingMongoConverter(dbRefResolver, context);
            try {
                mappingConverter.setCustomConversions(beanFactory.getBean(MongoCustomConversions.class));
            } catch (NoSuchBeanDefinitionException ignore) {
            }
            // Don't save _class to mongo
            mappingConverter.setTypeMapper(new DefaultMongoTypeMapper(null));

            return mappingConverter;
        }
    }
}
