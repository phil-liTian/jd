package com.jd.mallcoo.custom.mpcore.repository.mongo.huaxi;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.huaxi.HuaXiOwner;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-05-28
 */
@Repository
public class HuaXiOwnerRepository  extends BaseRepository<HuaXiOwner> {

    /**
     * 判断手机号是否存在
     * @param mallId
     * @param mobile
     * @return
     */
   public  HuaXiOwner getOwnerByMobile(long mallId,String mobile){
       try {
           Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Mobile").is(mobile);
           mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
           return mongoTemplate.findOne(new Query(criteria), HuaXiOwner.class);
       }catch (Exception ex)
       {
           throw new BizException(0, "判断是否存在失败");
       }finally {
           mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
       }
   }

    /**
     * 获取业主
     * @param mallId
     * @param id
     * @return
     */

   public HuaXiOwner getOwner(long mallId,long id){
       Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id);
       return mongoTemplate.findOne(new Query(criteria), HuaXiOwner.class);
   }

    /**
     * 变更状态
     * @param mallId
     * @param id
     * @param status
     * @return
     */
   public HuaXiOwner updateStatus(long mallId, long id, int status, OperateLog log)
   {
       Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
       Update update = new Update();
       update.set("Status",status);
       update.set(DBConsts.UPDATOR_ID,log.getOperatorID());
       update.set(DBConsts.UPDATOR,log.getOperatorName());
       update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
       update.push("Logs",log);
       FindAndModifyOptions options=new FindAndModifyOptions();
       options.returnNew(true);
       return  mongoTemplate.findAndModify(new Query(criteria), update, options, HuaXiOwner.class);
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
    public HuaXiOwner updateCardBefore(long id,long userId, String mobile,String cardNo,Integer cardTypeId ,String cardType, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("UserId", userId);
        update.set("BeforeCardTypeId",cardTypeId);
        update.set("BeforeCardTitle",cardType);
        update.set("CardNo",cardNo);
        update.set("CardMobile",mobile);
        update.push("Logs", log);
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
