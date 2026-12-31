package com.jd.mallcoo.custom.core.repository.mongo.metazx;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.metazx.MetaZXOldMember;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-07
 */
@Repository
public class MetaZXOldMemberRepository extends BaseRepository<MetaZXOldMember> {
    /**
     * 判断是否存在
     * @param mallId
     * @param openId
     * @return
     */
    public MetaZXOldMember getMember(long mallId,String openId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("MiniOpenId").is(openId);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where), MetaZXOldMember.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取用户异常");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 绑定会员信息
     * @param id
     * @param mobile
     * @param userId
     * @return
     */
    public MetaZXOldMember bindUpdateMember(long id,String mobile,long userId){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("IsBind").is(false);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IsBind",true);
        update.set("Mobile",mobile);
        update.set("UserId",userId);
        update.set("UpdateTime", LocalDateTime.now());
        update.push("Logs", new OperateLog(0,"开绑卡事件",LocalDateTime.now(),"绑定会员"));
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options, MetaZXOldMember.class);
    }


    /**
     * 处理卡等级
     * @param id
     * @param userId
     * @param currentCardTypeId
     * @param currentCardTitle
     * @param currentCardLevel
     * @param oldCardLevel
     * @return
     */
    public MetaZXOldMember bindCardLevel(long id,long userId,long currentCardTypeId,String currentCardTitle,Integer currentCardLevel,Integer oldCardLevel){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("UserId").is(userId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("OldCardLevel", oldCardLevel);
        update.set("CurrentCardTypeId",currentCardTypeId);
        update.set("CurrentCardTitle", currentCardTitle);
        update.set("CurrentCardLevel", currentCardLevel);
        update.push("Logs", new OperateLog(0,"",LocalDateTime.now(),"处理卡等级"));
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options, MetaZXOldMember.class);
    }
    /**
     *
     * @return
     */
    public MetaZXOldMember addLog(long id, OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs", log);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update, options, MetaZXOldMember.class);
    }
}
