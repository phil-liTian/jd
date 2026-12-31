package com.jd.mallcoo.custom.core.repository.mongo.xtd;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDBrilliantMemberRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class XTDBrilliantMemberRecordRepository extends BaseIDRepository<XTDBrilliantMemberRecord> {

    /**
     * 获取会员同步记录
     */
    public XTDBrilliantMemberRecord getMemberRecord(long mallId, String activityId, String mobile){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ActivityId").is(activityId)
                .and("MemberMobile").is(mobile)
                .and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), XTDBrilliantMemberRecord.class);
    }

    public XTDBrilliantMemberRecord updateSuccess(long mallId, String recordNo){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("RecordNo").is(recordNo);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IsUpdateCardLevel", true);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options, XTDBrilliantMemberRecord.class);
    }
}
