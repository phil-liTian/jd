package com.jd.mallcoo.open.service.web.config;

import com.jd.mallcoo.mongo.utility.SaveEventListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.mongodb.core.MongoTemplate;

import java.util.Map;

/**
 * @author fanweihua3
 */
@Configuration
public class MongoSequenceConfig {

    @Autowired
    private MongoTemplate openMongoTemplate;

    @Autowired
    @Qualifier("openextMongoTemplate")
    private MongoTemplate openextMongoTemplate;


    @Value("${Open.DB.alias:OpenPlatform}")
    private String openDBAlias;

    @Value("${OpenExt.DB.alias:OpenPlatform_Ext}")
    private String openextDBAlias;


    @Bean
    public SaveEventListener userSaveEventListener() {
        Map<String, MongoTemplate> map = Map.of(openMongoTemplate.getDb().getName(), openMongoTemplate,
                openextMongoTemplate.getDb().getName(), openextMongoTemplate);

        Map<String, String> dbAliasMap = Map.of("OpenPlatform", openDBAlias,"OpenPlatform_Ext", openextDBAlias);
        SaveEventListener listener = new SaveEventListener(map, dbAliasMap);
        return listener;
    }
}