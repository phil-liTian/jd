package com.jd.mallcoo.custom.core.repository.mongo.message;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.message.NotifyRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 16:03
 * @desc : 文件描述
 */
@Repository
public class NotifyRecordRepository  extends BaseIDRepository<NotifyRecord> {

    /**
     * 待发送记录
     * @return
     */
    public List<NotifyRecord> getNeedSendMsgs() {
        Criteria criteria = Criteria.where("sendResult").is(0);
        Query query = new Query(criteria);
        query = query.skip(0).limit(10);
        return query(query);
    }
}