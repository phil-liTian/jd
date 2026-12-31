package com.jd.mallcoo.mp.user.passport.core.dao.config;

import com.jd.mallcoo.mongo.utility.SaveEventListener;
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
                    "com.jd.mallcoo.mp.user.passport.core.dao"
            },
            mongoTemplateRef = "userMongoTemplate"
    )
    public class UserMongoTemplateConfig {

        private static final String SEQUENCE_TABLE_NAME = "Sequence";

        @Bean
        @Primary
        public MongoTemplate mongoTemplate(MappingMongoConverter converter,MongoDatabaseFactory factory) {
            //return new MongoTemplate(userMongoDbFactory(userMongoProperties()));
            MongoTemplate mongoTemplate = new MongoTemplate(factory, converter);

            return mongoTemplate;
        }

//        @Bean
//        public SaveEventListener userSaveEventListener(MongoTemplate mongoTemplate) {
//            SaveEventListener listener = new SaveEventListener(mongoTemplate, SEQUENCE_TABLE_NAME);
//            return listener;
//        }

        @Bean
        public MongoMappingContext mongoMappingContext(){
                    return new MongoMappingContext();
        }

        @Bean
        public MappingMongoConverter mappingMongoConverter(MongoDatabaseFactory factory, MongoMappingContext context, BeanFactory beanFactory) {
            DbRefResolver dbRefResolver = new DefaultDbRefResolver(factory);
            MappingMongoConverter mappingConverter = new MappingMongoConverter(dbRefResolver, context);
            try {   mappingConverter.setCustomConversions(beanFactory.getBean(MongoCustomConversions.class));
            } catch (NoSuchBeanDefinitionException ignore) {
            }
            // Don't save _class to mongo
            mappingConverter.setTypeMapper(new DefaultMongoTypeMapper(null));

            return mappingConverter;
        }

    }
}
