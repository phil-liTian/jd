package com.jd.mallcoo.custom.core.repository.mongo.xhj;

import com.jd.mallcoo.custom.common.enums.xhj.UnbindMemberSource;
import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.BindThePointMember;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-19
 */
@Repository
public class BindThePointMemberRepository extends BaseStringRepository<BindThePointMember> {

    /**
     * 绑定会员
     * @param
     * @return
     */
    public BindThePointMember bindMember(long mallId, long userId,String mobile){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("Mobile").is(mobile)
                .and("IsBind").is(true);
        Update update = new Update();
        update.set("BindTime", LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(true);
        return mongoTemplate.findAndModify(new Query(criteria),update, options, BindThePointMember.class);
    }

    /**
     * 解绑
     * @param mallId
     * @param userId
     * @param mobile
     * @return
     */
    public BindThePointMember unBindMember(long mallId, long userId, String mobile, UnbindMemberSource unbindMemberSource){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("Mobile").is(mobile)
                .and("IsBind").is(true);
        Update update = new Update();
        update.set("IsBind", false);
        update.set("UnBindTime",LocalDateTime.now());
        update.set("UnbindSource",unbindMemberSource.getCode());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(false);
        return mongoTemplate.findAndModify(new Query(criteria),update, options, BindThePointMember.class);
    }

    /**
     * 解绑
     * @param mallId
     * @param mobile
     * @return
     */
    public BindThePointMember unBindMember(long mallId, String mobile, UnbindMemberSource unbindMemberSource){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and("Mobile").is(mobile)
                .and("IsBind").is(true);
        Update update = new Update();
        update.set("IsBind", false);
        update.set("UnBindTime",LocalDateTime.now());
        update.set("UnbindSource",unbindMemberSource.getCode());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(false);
        return mongoTemplate.findAndModify(new Query(criteria),update, options, BindThePointMember.class);
    }

    /**
     * 查询绑定数据
     * @param mallId
     * @return
     */
    public BindThePointMember getBindThePointMember(long mallId,String  mobile){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and("Mobile").is(mobile).and("IsBind").is(true);
        return mongoTemplate.findOne(new Query(criteria), BindThePointMember.class);
    }
    /**
     * 根据手机号判断是否绑定
     * @param mallId
     * @return
     */
    public boolean existsByMobile(long mallId,long  userId){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("IsBind").is(true);
        return mongoTemplate.exists(new Query(criteria), BindThePointMember.class);
    }
    /**
     * 查询绑定数据
     * @param mallId
     * @return
     */
    public BindThePointMember getBindThePointMember(long mallId,long  userId){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("IsBind").is(true);
        return mongoTemplate.findOne(new Query(criteria), BindThePointMember.class);
    }

    /**
     * 统计数据
     * @param id
     * @param thePoint
     * @param bonus
     * @return
     */
    public  BindThePointMember updateThePoint(String id,long thePoint,long bonus){
        Criteria criteria=Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("ThePoint", thePoint);
        update.inc("Bonus",bonus);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(false);
        return mongoTemplate.findAndModify(new Query(criteria),update, options, BindThePointMember.class);
    }
}
