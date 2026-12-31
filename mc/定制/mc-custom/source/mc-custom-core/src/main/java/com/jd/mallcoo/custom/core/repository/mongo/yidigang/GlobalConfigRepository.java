package com.jd.mallcoo.custom.core.repository.mongo.yidigang;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.GlobalConfig;

import org.springframework.stereotype.Repository;

@Repository
public class GlobalConfigRepository extends BaseRepository<GlobalConfig> {
    public GlobalConfig getConfig(long mallid) {
        GlobalConfig entity = GlobalConfig.CreateEntity(GlobalConfig.class);
        entity.setMallid(mallid);
        return queryByMallId(entity);
    }
}