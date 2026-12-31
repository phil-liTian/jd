package com.jd.mallcoo.cardvoucher.mp.service.config;

import com.jd.mallcoo.mongo.MongoSequence;
import com.mongodb.ConnectionString;
import com.mongodb.MongoClientSettings;
import com.mongodb.ReadPreference;
import com.mongodb.client.MongoClient;
import com.mongodb.client.MongoClients;
import org.springframework.beans.factory.BeanFactory;
import org.springframework.beans.factory.NoSuchBeanDefinitionException;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.MongoDatabaseFactory;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
import org.springframework.data.mongodb.core.convert.*;
import org.springframework.data.mongodb.core.mapping.MongoMappingContext;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

import java.io.IOException;
import java.security.KeyManagementException;
import java.security.KeyStoreException;
import java.security.NoSuchAlgorithmException;
import java.security.NoSuchProviderException;
import java.security.cert.CertificateException;

/**
 * Coupon_Ext mongo数据源设置
 *
 * @author gelian
 * @date 2022/5/6
 */
@Configuration
public class SpMallMongoConfig {
//    @Bean(name = "spMallMongoClient")
//    public MongoClient mongoClient(@Qualifier("spMallMongoProperties") MongoProperties mongoProperties) throws KeyStoreException, CertificateException, IOException, NoSuchAlgorithmException, KeyManagementException, NoSuchProviderException {
//        ConnectionString connectionString = new ConnectionString(mongoProperties.getUri());
//        MongoClientSettings.Builder settingsBuilder = MongoClientSettings.builder()
//                .applyConnectionString(connectionString);
//        MongoClientSettings settings = settingsBuilder.build();
//        return MongoClients.create(settings);
//    }

    @Bean(name = "spMallMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.spmall")
    public MongoProperties spmallMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        return mongoProperties;
    }

    @Bean(name = "spMallMongoSequence")
    public MongoSequence spmallMongoSequece() {
        MongoSequence sequence = new MongoSequence();
        return sequence;
    }

    @Bean(name = "spMallMongoDbFactory")
//    public MongoDatabaseFactory spmallMongoDbFactory(@Qualifier("spMallMongoProperties") MongoProperties mongoProperties, @Qualifier("spMallMongoClient") MongoClient mongoClient) {
    public MongoDatabaseFactory spmallMongoDbFactory(@Qualifier("spMallMongoProperties") MongoProperties mongoProperties) {

        return new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri());
    }

    @Configuration
    @EnableMongoRepositories(
            basePackages = {
                    "com.jd.mallcoo.cardvoucher.mp.repository",
                    "com.jd.mallcoo.cardvoucher.repository"
            },
            mongoTemplateRef = "spMallMongoTemplate"
    )
    public class SpMallMongoTemplateConfig {

        @Bean(name = "spMallMongoMappingContext")
        public MongoMappingContext mongoMappingContext() {
            MongoMappingContext context = new MongoMappingContext();
            return context;
        }

        @Bean(name = "spMallMappingMongoConverter")
        public MappingMongoConverter mappingMongoConverter(@Qualifier("spMallMongoDbFactory") MongoDatabaseFactory factory
                , @Qualifier("spMallMongoMappingContext") MongoMappingContext context, BeanFactory beanFactory) {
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

        @Bean(name = "spMallMongoTemplate")
        public MongoTemplate mongoTemplate(@Qualifier("spMallMappingMongoConverter") MappingMongoConverter converter, @Qualifier("spMallMongoDbFactory") MongoDatabaseFactory factory) {
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);

            //默认读从库
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());

            return mongoTemplate;
        }
    }
}
