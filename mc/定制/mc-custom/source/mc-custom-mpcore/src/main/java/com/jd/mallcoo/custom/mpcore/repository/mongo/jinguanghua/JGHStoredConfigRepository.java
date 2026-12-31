package com.jd.mallcoo.custom.mpcore.repository.mongo.jinguanghua;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Repository;

@Repository
public class JGHStoredConfigRepository extends BaseRepository<JGHStoredConfig> {
    @Autowired
    private MongoTemplate mongoTemplate;
    
}
