package com.jd.mallcoo.custom.mpcore.repository.mongo.zhaoshang;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.OpenDoorRecord;
import org.springframework.stereotype.Repository;

import org.springframework.data.mongodb.core.query.Query;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 */
@Repository
public class OpenDoorRecordRepository extends BaseIDRepository<OpenDoorRecord> {

    public List<OpenDoorRecord> query(Query query){
        return mongoTemplate.find(query,OpenDoorRecord.class);
    }
}
