package com.jd.mallcoo.custom.core.repository.mongo.ifs;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.FixedCar;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-02-17
 */
@Repository
public class FixedCarRepository extends BaseIDRepository<FixedCar> {

    /**
     * 获取车卡
     * @param userId
     * @param plateNo
     * @return
     */
     public FixedCar getFixedCar(long mallId, long userId, String plateNo){
         Criteria where=Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and(DBConsts.IS_DEL).ne(true)
                 .and("PlateNo").is(plateNo).and("Status").in(0,1);
         return mongoTemplate.findOne(new Query(where), FixedCar.class);
     }

    /**
     * 根据用户id获取所有车卡
     * @param userId
     * @return
     */
    public List<FixedCar> getFixedCarList(long mallId, long userId){
        Criteria where=Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and(DBConsts.IS_DEL).ne(true)
                .and("Status").in(0,1);
        return mongoTemplate.find(new Query(where), FixedCar.class);
    }


    /**
     * 添加日志
     * @param id
     * @param log
     * @return
     */
     public void addLogs(long id, ConciseOperateLog log){
         Criteria criteria = Criteria.where(DBConsts.ID).is(id);
         Update update = new Update();
         update.push("Logs",log);
         update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
         Query query = new Query(criteria);
         mongoTemplate.updateFirst(query, update, FixedCar.class);
     }

    /**
     *更新状态
     * @param id
     * @param status
     * @param log
     */
     public void updateStatus(long id,Integer status,String thirdCardId,String newCarType,ConciseOperateLog log){
         Criteria criteria = Criteria.where(DBConsts.ID).is(id);
         Update update = new Update();
         update.push("Logs",log);
         if(status!=null){
             update.set("Status",status);
         }
         if (!StringUtils.isEmpty(thirdCardId)){
             update.set("ThirdCardId",thirdCardId);
         }
         if (!StringUtils.isEmpty(newCarType)){
             update.set("CarType",newCarType);
         }
         update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
         Query query = new Query(criteria);
         mongoTemplate.updateFirst(query, update, FixedCar.class);
     }

    /**
     *更新状态
     * @param id
     * @param payStatus
     * @param log
     */
    public void updatePayStatus(long id,int payStatus,ConciseOperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs",log);
        update.set("PayStatus",payStatus);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        mongoTemplate.updateFirst(query, update, FixedCar.class);
    }

    /**
     *更新状态
     * @param ids
     * @param status
     * @param log
     */
    public void batchUpdateStatus(List<Long> ids,int status,ConciseOperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids);
        Update update = new Update();
        update.push("Logs",log);
        update.set("Status",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        mongoTemplate.updateMulti(query, update, FixedCar.class);
    }


    /**
     * 获取需要执行的数据
     * @return
     */
    public FixedCar getExecuteFirst(){
        Criteria where=Criteria.where(DBConsts.IS_DEL).ne(true).and("Status").in(0,1,2);
        var query=new Query(where);
        Sort sort = Sort.by(Sort.Direction.ASC, DBConsts.UPDATE_TIME);
        ISortFunction sortFunction = x -> x.with(sort);
        query=sortFunction.result(query);
        return mongoTemplate.findOne(query, FixedCar.class);
    }

    /**
     * 更新用户信息
     * @return
     */
    public void updateMallCard(FixedCar fixedCar){
        Criteria criteria = Criteria.where(DBConsts.ID).is(fixedCar.getId());
        Update update = new Update();
        update.set("UserId",fixedCar.getUserId());
        update.set("CardNo",fixedCar.getCardNo());
        update.set("UserName",fixedCar.getUserName());
        update.set("Mobile",fixedCar.getMobile());
        update.set("CardTypeId",fixedCar.getCardTypeId());
        mongoTemplate.updateFirst(new Query(criteria), update, FixedCar.class);
    }
}
