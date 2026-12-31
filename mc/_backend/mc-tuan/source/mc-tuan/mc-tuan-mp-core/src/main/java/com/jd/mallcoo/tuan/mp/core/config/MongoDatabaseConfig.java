package com.jd.mallcoo.tuan.mp.core.config;

import com.jd.mallcoo.mongo.MongoSequence;
import com.mongodb.ReadPreference;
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

import java.util.ArrayList;
import java.util.List;

/**
 * Mongo数据源配置
 *
 * @author mallcoo
 */
@Configuration
public class MongoDatabaseConfig {
    @Bean(name = "tuanMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.tuan")
    public MongoProperties tuanMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "tuanMongoSequece")
    public MongoSequence tuanMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "spMallMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.spmall")
    public MongoProperties spMallMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "spMallMongoSequece")
    public MongoSequence spMallMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "mongoDbFactory")
    @Primary
    public MongoDatabaseFactory tuanMongoDbFactory(@Qualifier("tuanMongoProperties") MongoProperties tuanMongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(tuanMongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.tuan.mp.core.repository.mongo"
            },
            mongoTemplateRef = "mongoTemplate"
    )
    public class mongoTemplateConfig {

        @Bean(name = "mongoTemplate")
        public MongoTemplate mongoTemplate(MappingMongoConverter converter, @Qualifier("mongoDbFactory") MongoDatabaseFactory factory) {
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);

            //默认读从库
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());

            return mongoTemplate;
        }

        @Bean(name = "mongoTemplatePrimary")
        public MongoTemplate mongoTemplatePrimary(MappingMongoConverter converter, @Qualifier("mongoDbFactory") MongoDatabaseFactory factory) {
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);
            mongoTemplate.setReadPreference(ReadPreference.primary());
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
                // 添加自定义转换器
                List<Object> converters = new ArrayList<>();
                mappingConverter.setCustomConversions(new MongoCustomConversions(converters));
            } catch (NoSuchBeanDefinitionException ignore) {
            }
            // Don't save _class to mongo
            mappingConverter.setTypeMapper(new DefaultMongoTypeMapper(null));

            context.setSimpleTypeHolder(mappingConverter.getCustomConversions().getSimpleTypeHolder());
            context.afterPropertiesSet();
            mappingConverter.afterPropertiesSet();
            return mappingConverter;
        }
    }
}
