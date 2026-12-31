package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityTagRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
@Repository
public class CommunityTagRecordRepository  extends BaseIDRepository<CommunityTagRecord> {
    /**
     * 获取当前订阅的兴趣标签
     * @return
     */
    public List<Long>  getInterestTagByUserId(long mallId,long userId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and(DBConsts.IS_DEL).ne(true).and("Type").is(1);
        var query=new Query(where);
        query.fields().include("TagId");
        return mongoTemplate.find(query,CommunityTagRecord.class).stream().map(CommunityTagRecord::getTagId).collect(Collectors.toList());
    }

    /**
     * 选择标签
     * @return
     */
    public boolean selectTag(long mallId,long userId,long tagId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and("Type").is(1).and("TagId").is(tagId).and(DBConsts.IS_DEL).ne(true);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            if(!mongoTemplate.exists(new Query(where),CommunityTagRecord.class)){
                CommunityTagRecord tagRecord=CommunityTagRecord.CreateEntity(CommunityTagRecord.class);
                tagRecord.setType(1);
                tagRecord.setMallid(mallId);
                tagRecord.setTagId(tagId);
                tagRecord.setUserId(userId);
                saveEntity(tagRecord);
            }
        }catch (Exception ex)
        {

        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
        return true;
    }
}
