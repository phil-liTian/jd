package com.jd.mallcoo.custom.core.repository.mongo.gh;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.OwnerInvite;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-08-09
 */
@Repository
public class OwnerInviteRepository extends BaseIDRepository<OwnerInvite> {

    /**
     * 是否被邀请过
     * @param mallId
     * @param userId
     * @return
     */
    public boolean existsBeInvite(long mallId,long userId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("BeInviteUserId").is(userId).and("Status").is(1);
        return mongoTemplate.exists(new Query(criteria), OwnerInvite.class);
    }

    /**
     * 邀请次数
     * @param mallId
     * @param userId
     * @return
     */
    public long inviteCount(long mallId,long userId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("InviteUserId").is(userId).and("Status").is(1);
        return mongoTemplate.count(new Query(criteria), OwnerInvite.class);
    }

    /**
     *
     * @return
     */
    public OwnerInvite addLog(long id,String log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs", new OperateLog(0,"", LocalDateTime.now(),log));
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update, options, OwnerInvite.class);
    }

    /**
     *
     * @return
     */
    public OwnerInvite updateStatus(long id,Integer status){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status", status);
        update.push("Logs", new OperateLog(0,"", LocalDateTime.now(),"变更邀请状态"));
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update, options, OwnerInvite.class);
    }
}
