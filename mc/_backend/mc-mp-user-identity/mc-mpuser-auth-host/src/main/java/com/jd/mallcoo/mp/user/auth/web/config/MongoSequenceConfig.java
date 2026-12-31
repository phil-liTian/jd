package com.jd.mallcoo.mp.user.auth.web.config;

import com.jd.mallcoo.mongo.utility.SaveEventListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.core.MongoTemplate;

import java.util.Map;

@Configuration
public class MongoSequenceConfig {
    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mallMongoTemplate;

    @Bean
    public SaveEventListener saveEventListener() {
        Map<String, MongoTemplate> map = Map.of(mongoTemplate.getDb().getName(), mongoTemplate, mallMongoTemplate.getDb().getName(), mallMongoTemplate);
        SaveEventListener listener = new SaveEventListener(map);
        return listener;
    }

}
