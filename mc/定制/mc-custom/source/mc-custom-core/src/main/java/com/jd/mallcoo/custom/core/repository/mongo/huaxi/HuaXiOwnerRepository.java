package com.jd.mallcoo.custom.core.repository.mongo.huaxi;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.huaxi.HuaXiOwner;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-05-30
 */
@Repository
public class HuaXiOwnerRepository  extends BaseRepository<HuaXiOwner> {

    /**
     * 根据手机号查询业主
     * @return
     */
    public HuaXiOwner getOwnerByMobile(long mallId,String mobile){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Mobile").is(mobile).and("Status").ne(2);
        return mongoTemplate.findOne(new Query(criteria), HuaXiOwner.class);
    }
    /**
     * 更新当前卡级
     * @return
     */
    public HuaXiOwner bindUserId(long id,long userId, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("UserId").is(null);
        Update update = new Update();
        update.set("UserId", userId);
        update.push("Logs", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update,options, HuaXiOwner.class);
    }

    /**
     * 更新当前卡级
     * @return
     */
    public HuaXiOwner updateCardBefore(long id,long userId, String cardNo,Integer cardTypeId ,String cardType, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("UserId", userId);
        update.set("BeforeCardTypeId",cardTypeId);
        update.set("BeforeCardTitle",cardType);
        update.set("CardNo",cardNo);
        update.push("Logs", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update,options, HuaXiOwner.class);
    }

    /**
     * 更新当前卡级
     * @return
     */
    public HuaXiOwner updateCardBefore(long id,long userId,String mobile, String cardNo,Integer cardTypeId ,String cardType, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("UserId", userId);
        update.set("BeforeCardTypeId",cardTypeId);
        update.set("BeforeCardTitle",cardType);
        update.set("CardNo",cardNo);
        update.push("Logs", log);
        update.set("CardMobile",mobile);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update,options, HuaXiOwner.class);
    }
    /**
     *
     * @return
     */
    public HuaXiOwner updateCard(long id,Integer cardTypeId ,String cardType, OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("CardTypeId",cardTypeId);
        update.set("CardTitle",cardType);
        update.push("Logs", log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update, options, HuaXiOwner.class);
    }

    /**
     *
     * @return
     */
    public HuaXiOwner addLog(long id,OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs", log);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update, options, HuaXiOwner.class);
    }
    /**
     *
     * @return
     */
    public HuaXiOwner addLog(long id,String log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs", new OperateLog(0,"系统功能",LocalDateTime.now(),log));
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update, options, HuaXiOwner.class);
    }
}
