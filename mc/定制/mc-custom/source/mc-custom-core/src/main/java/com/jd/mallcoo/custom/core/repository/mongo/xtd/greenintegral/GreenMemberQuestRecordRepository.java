package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenMemberQuestRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-09-06
 */
@Repository
public class GreenMemberQuestRecordRepository extends BaseIDRepository<GreenMemberQuestRecord> {

    /**
     * 更新奖励积分的状态
     * @return
     */
    public GreenMemberQuestRecord UpdateRewardBonusStatus(long id, int status, String remarks,OperateLog log){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardBonusStatus",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("RewardBonusStatusRemarks",remarks);
        update.push("Logs",log);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, GreenMemberQuestRecord.class);
    }

    /**
     * 更新奖励绿心的状态
     * @return
     */
    public GreenMemberQuestRecord UpdateRewardGreenBonusStatus(long id, int status, String remarks,OperateLog log){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("RewardGreenBonusStatus",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("RewardGreenBonusStatusRemarks",remarks);
        update.push("Logs",log);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, GreenMemberQuestRecord.class);
    }

    public GreenMemberQuestRecord UpdateCertificateStatus(long id,int status,String remarks,OperateLog log){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("CertificateStatus",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("CertificateRemarks",remarks);
        update.push("Logs",log);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, GreenMemberQuestRecord.class);
    }

    /**
     * 获取数量
     * @return
     */
    public long getCountByUserId(long questId,long userId,long mallId){
        var where = Criteria.where("QuestId").is(questId).and(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId);
        return mongoTemplate.count(new Query(where),GreenMemberQuestRecord.class);
    }
}
