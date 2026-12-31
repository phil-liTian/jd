package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.AutoIncrementedString;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.emeixianxia.LocalMemberRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeStatistics;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author liuxiaoqing45
 * @date 2025/8/29
 */
@Repository
public class NationalExchangeStatisticsRepository extends BaseStringRepository<NationalExchangeStatistics> {

    /**
     * @return 返回值
     * @param mallId 商场id
     * @param activityId 活动id
     * @param createTime 时间
     * @param maxCount 最大值
     */
    public  NationalExchangeStatistics  exchangeStatistics(long mallId, long activityId,LocalDateTime createTime,long count,long maxCount) {
        var time=createTime.format(DateTimeFormatter.ofPattern("yyyyMMdd"));
        Criteria criteria = Criteria.where(DBConsts.ID).is(mallId+"_"+activityId+"_"+time);
        if(mongoTemplate.findOne(new Query(criteria), NationalExchangeStatistics.class)!=null){
            //更新
            if(maxCount>0){
                criteria=criteria.and("Count").lte(maxCount-count);
            }
            Update update = new Update();
            update.inc("Count", count);
            return mongoTemplate.findAndModify(new Query(criteria), update, NationalExchangeStatistics.class);
        }else {
            //新增
            Update update = new Update();
            update.set("MallID", mallId);
            update.set("ActivityId", activityId);
            update.set("Time", time);
            update.inc("Count", count);
            FindAndModifyOptions options = new FindAndModifyOptions();
            options.upsert(true);
            options.returnNew(true);
            return mongoTemplate.findAndModify(new Query(criteria), update, options, NationalExchangeStatistics.class);
        }
    }

    /**
     * @param record 订单记录
     */
    public  void  rollbackStatistics(NationalExchangeRecord record) {
        var time=record.getCreateTime().format(DateTimeFormatter.ofPattern("yyyyMMdd"));
        Criteria criteria = Criteria.where(DBConsts.ID).is(record.getMallid()+"_"+record.getActivityId()+"_"+time);
        //新增
        Update update = new Update();
        update.inc("Count", -record.getCount());
        mongoTemplate.findAndModify(new Query(criteria), update, NationalExchangeStatistics.class);
    }

}
