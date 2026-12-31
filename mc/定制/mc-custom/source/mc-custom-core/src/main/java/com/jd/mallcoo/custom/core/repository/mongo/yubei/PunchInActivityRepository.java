package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInActivity;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Repository
public class PunchInActivityRepository extends BaseRepository<PunchInActivity> {
    /**
     * 根据ID活动
     * @return
     */
    public PunchInActivity getActivityById(long id,long mallId) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), PunchInActivity.class);
    }
    /**
     * 获取活动用于计算
     * @return
     */
    public long updateActivityByJob(Integer status){
        var now= LocalDateTime.now();
        Update update = new Update();
        var where=Criteria.where("Status").ne(-2);
        if(status==0){
            where=where.and("StartTime").gt(now);
        }
        if(status==1){
            where=where.and("StartTime").lte(now).and("EndTime").gt(now);
        }
        if(status==-1){
            where=where.and("EndTime").lte(now);
        }
        update.set("Status",status);
        update.set(DBConsts.UPDATE_TIME,now);
        var updateResult =mongoTemplate.updateMulti(new  Query(where),update,PunchInActivity.class);
        return updateResult.getModifiedCount();
    }

    /**
     * 获取自动审核的活动
     * @return
     */
    public List<PunchInActivity> autoAuditActivity()
    {
        var endNow= LocalDateTime.now();
        var startNow=endNow.plusHours(-1);
        var where=Criteria.where("ExpireAutomaticAudit").is(true);
        Criteria cri=null;
        cri=Criteria.where("AuditCutOffTime").lte(endNow).gte(startNow);
        where.andOperator(cri);
        return mongoTemplate.find(new Query(where),PunchInActivity.class);
    }

    /**
     * 变更数量
     * @return
     */
    public PunchInActivity changeCount(long id,Integer estimatePunchInCount,Integer punchInCount,Integer validCount,Integer count ){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(punchInCount!=null){
            update.inc("PunchInCount",punchInCount);
        }
        if(validCount!=null){
            update.inc("ValidCount",validCount);
        }
        if(count!=null){
            update.inc("Count",count);
        }
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInActivity.class);
    }

    /**
     * 需要
     * @param mallId
     * @return
     */
    public List<PunchInActivity> GetPunchInActivityForReminderStockJob(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("IsRewardCoupon").is(true).and("Status").ne(-2);
        return mongoTemplate.find(new Query(where), PunchInActivity.class);
    }
}
