package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.CouponConsume;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-06-11
 */
@Repository
public class CouponConsumeRepository extends BaseIDRepository<CouponConsume> {

    /**
     * 根据商场ID,券码，操作时间获取券积分记录
     * @return
     */
    public CouponConsume getCouponConsume(long mallId, String vCode, LocalDateTime operatorTime){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("VCode").is(vCode)
                .and(DBConsts.IS_DEL).is(false).and("OperatorTime").is(operatorTime);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where), CouponConsume.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取记录失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }


    /**
     * 按顺序获取可执行的
     * @return
     */
    public CouponConsume getExecuteConsume(){
        var where = Criteria.where("Status").is(5)
                .and(DBConsts.IS_DEL).is(false);
        Query query=new Query(where);
        query.with(Sort.by(Sort.Direction.ASC,DBConsts.UPDATE_TIME).and(Sort.by(Sort.Direction.ASC, DBConsts.ID)));
        Update update = new Update();
        update.set("Status",6);
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(query,update, options,CouponConsume.class);
    }

    /**
     * 查询十秒内，有没有
     * mallId，userId,shopId,amount,operatorTime查询10s内有没有刚执行的数据
     * @return
     */
    public boolean existsConsume(CouponConsume couponConsume) {
        var now= LocalDateTime.now();
        var where = Criteria.where(DBConsts.MAll_ID).is(couponConsume.getMallid())
                .and("Status").in(6, 3)//成功或者正在执行
                .and(DBConsts.IS_DEL).is(false)
                .and("Amount").is(couponConsume.getAmount())
                .and("OperatorShopID").is(couponConsume.getOperatorShopId())
                .and("UserId").is(couponConsume.getUserId())
                .and("ExecuteTime").gte(couponConsume.getUpdateTime().plusSeconds(-9)).lt(couponConsume.getUpdateTime()).and(DBConsts.ID).nin(couponConsume.getId());

        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.exists(new Query(where), CouponConsume.class);
        } catch (Exception ex) {
            throw new BizException(0, "获取记录失败");
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }
    /**
     *获取最新的一条记录
     * @return
     */
    public CouponConsume getLatestConsumeByCode(long mallId,String vCode) {
        try {
            var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("VCode").is(vCode)
                    .and(DBConsts.IS_DEL).is(false);
            Query query = new Query(where);
            query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
            return mongoTemplate.findOne(query, CouponConsume.class);
        } catch (Exception ex) {
            throw new BizException(0, "获取记录失败");
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 变更状态
     * @param id
     * @param amount
     * @param remarks
     * @param status
     * @return
     */
    public CouponConsume UpdateStatus(long id,Double amount,String remarks,Integer status){
       return UpdateStatus(id,amount,remarks,status,"");
    }
    /**
     * 变更状态
     * @return
     */
    public CouponConsume UpdateStatus(long id,Double amount,String remarks,Integer status,String tradeId){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(amount!=null){
            update.set("Amount", amount);
        }
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        if(status!=null){
            update.set("Status", status);
            if(status.equals(3)){
                update.set("ExecuteTime", LocalDateTime.now());
            }
        }
        if(!StringUtils.isEmpty(tradeId)){
            update.set("TradeID", tradeId);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CouponConsume.class);
    }

    public CouponConsume UpdateReturnStatus(long id, LocalDateTime useCancelTime, Integer returnStatus,String returnRemarks)
    {
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(useCancelTime!=null){
            update.set("UseCancelTime", useCancelTime);
        }
        if(!StringUtils.isEmpty(returnRemarks)){
            update.set("ReturnRemarks", returnRemarks);
        }
        if(returnStatus!=null){
            update.set("ReturnStatus", returnStatus);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CouponConsume.class);
    }
}
