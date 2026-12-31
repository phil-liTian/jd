package com.jd.mallcoo.mp.user.pmsn.web.config;

import com.jd.mallcoo.mongo.utility.SaveEventListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.core.MongoTemplate;

import java.util.List;
import java.util.Map;

@Configuration
public class MongoSequenceConfig {
    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    @Qualifier("mallMongoTemplate")
    private MongoTemplate mallMongoTemplate;

    @Autowired
    @Qualifier("menuMongoTemplate")
    private MongoTemplate menuMongoTemplate;

    @Autowired
    @Qualifier("innerAuthMongoTemplate")
    private MongoTemplate innerAuthMongoTemplate;

    @Value("${Mallcoo.DB.alias:Mallcoo}")
    private String mallcooDBAlias;

    @Value("${Mall.DB.alias:SP_Mall}")
    private String mallDBAlias;

    @Bean
    public SaveEventListener userSaveEventListener() {
        Map<String, MongoTemplate> map = Map.of(mongoTemplate.getDb().getName(), mongoTemplate,
                mallMongoTemplate.getDb().getName(), mallMongoTemplate,
                menuMongoTemplate.getDb().getName(),menuMongoTemplate);
        Map<String, String> dbAliasMap = Map.of("Mallcoo", mallcooDBAlias, "SP_Mall", mallDBAlias);
        SaveEventListener listener = new SaveEventListener(map, dbAliasMap);
        return listener;
    }

}
