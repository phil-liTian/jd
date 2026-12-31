package com.jd.mallcoo.custom.mpcore.config;

import com.jd.mallcoo.mongo.utility.SaveEventListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.core.MongoTemplate;

import java.util.Map;

/**
 * mongodb主键自增配置
 *
 * @author mallcoo
 */
@Configuration
public class MongoSequenceConfig {
    @Autowired
    private MongoTemplate mongoTemplate;

    @Bean
    public SaveEventListener userSaveEventListener() {
        Map<String, MongoTemplate> map = Map.of(mongoTemplate.getDb().getName(), mongoTemplate);
        SaveEventListener listener = new SaveEventListener(map);
        return listener;
    }
}
