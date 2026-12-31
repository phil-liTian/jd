package com.jd.mallcoo.custom.core.repository.mongo.hj.liteappcomment;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-07-26
 */
@Repository
public class AppCommentRecordRepository extends BaseIDRepository<AppCommentRecord>
{
    /**
     *判断今日是否提交数据
     * @return
     */
     public boolean  hasCommentRecordByNowDate(long userId,long mallId){
         var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId);
         var now=LocalDateTime.now();
         var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
         var endTime=startTime.plusDays(1);
         Criteria cri=Criteria.where(DBConsts.CREATE_TIME).gte(startTime).lt(endTime);
         criteria.andOperator(cri);
         return  mongoTemplate.exists(new Query(criteria),AppCommentRecord.class);
     }

    /**
     * 获取今日提交数据
     * @return
     */
     public  AppCommentRecord  GetCommentRecordByNowDate(long userId,long mallId){
         var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId);
         var now=LocalDateTime.now();
         var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
         var endTime=startTime.plusDays(1);
         Criteria cri=Criteria.where(DBConsts.CREATE_TIME).gte(startTime).lt(endTime);
         criteria.andOperator(cri);
         return  mongoTemplate.findOne(new Query(criteria),AppCommentRecord.class);
     }
}
