package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityLabelRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing
 * @date 2022-12-25
 * @description
 */
@Repository
public class CommunityLabelRecordRepository extends BaseIDRepository<CommunityLabelRecord> {

    /**
     * 更新时间
     * @return
     */
    public  CommunityLabelRecord updateTime(long id,LocalDate labelTime,LocalDate expirationTime,Boolean hasHitBILabel) {
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("LabelTime", labelTime);
        update.set("ExpirationTime", expirationTime);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if(hasHitBILabel!=null){
            update.set("HasHitBILabel",hasHitBILabel);
        }
        return mongoTemplate.findAndModify(new Query(where), update, CommunityLabelRecord.class);
    }

    /**
     * 获取标签记录
     * @return
     */
    public CommunityLabelRecord getLabelRecord(long mallId,long labelId,int type,long userId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("LabelId").is(labelId).and("Type").is(type);
        return mongoTemplate.findOne(new Query(where),  CommunityLabelRecord.class);
    }

    /**
     * 根据用户id获取标签ids
     * @param mallId
     * @param type
     * @param userId
     * @return
    */
    public List<Long> getLabelRecords(long mallId, int type, long userId,LocalDate startTime,LocalDate endTime){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId)
                .and("Type").is(type).and(DBConsts.CREATE_TIME).gte(startTime).lte(endTime);
        var query=new Query(where);
        query.fields().include("LabelId");
        return mongoTemplate.find(new Query(where),  CommunityLabelRecord.class).stream().map(x->x.getLabelId()).collect(Collectors.toList());
    }

    /**
     * 根据用户id获取标签ids
     * @param mallId
     * @param labelType
     * @param userId
     * @return
     */
    public List<Long> getLabelRecords(long mallId, int labelType, long userId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId)
                .and("LabelType").is(labelType);
        var query=new Query(where);
        query.fields().include("LabelId");
        return mongoTemplate.find(new Query(where),  CommunityLabelRecord.class).stream().map(x->x.getLabelId()).collect(Collectors.toList());
    }
}
