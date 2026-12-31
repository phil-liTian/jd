package com.jd.mallcoo.service.core.config;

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

/**
 * Incentive库仓储配置
 *
 * @author gelian
 * @date 2025/1/9
 */
@Configuration
public class CouponMongoConfig {
    @Bean(name = "couponMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.coupon")
    public MongoProperties couponMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "couponMongoSequence")
    public MongoSequence couponMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "couponMongoDbFactory")
    @Primary
    public MongoDatabaseFactory couponMongoDbFactory(@Qualifier("couponMongoProperties") MongoProperties mongoProperties) {
        SimpleMongoClientDatabaseFactory dbFactory = new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri());
        return dbFactory;
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.service.core.repository"
            },
            mongoTemplateRef = "couponMongoTemplate"
    )
    public class CouponMongoTemplateConfig {

        @Bean(name = "couponMongoTemplate")
        @Primary
        public MongoTemplate mongoTemplate(MappingMongoConverter converter, @Qualifier("couponMongoDbFactory") MongoDatabaseFactory factory) {
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);

            //默认读从库
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());

            return mongoTemplate;
        }
    }

    @Bean
    public MongoMappingContext mongoMappingContext() {
        return new MongoMappingContext();
    }

    @Bean
    public MappingMongoConverter mappingMongoConverter(MongoDatabaseFactory factory,MongoMappingContext context, BeanFactory beanFactory) {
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
