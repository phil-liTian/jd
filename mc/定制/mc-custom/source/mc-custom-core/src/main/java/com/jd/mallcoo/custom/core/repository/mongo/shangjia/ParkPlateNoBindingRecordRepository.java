package com.jd.mallcoo.custom.core.repository.mongo.shangjia;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.PlateNoBindingRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;


@Repository
public class ParkPlateNoBindingRecordRepository extends BaseIDRepository<PlateNoBindingRecord> {


    /**
     * 获取普通会员车牌当月提交数据
     * @return
     */
    public List<PlateNoBindingRecord> GetPlateNoRecordByNowDate(long userId, long mallId){
        //解绑方式 不等于 管理员解绑(2)、系统自动解绑(3)
        var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("Type").is(1);
        criteria.and("UnbindingType").nin(new ArrayList<>() {{
            add(2);
            add(3);
        }});
        var now= LocalDateTime.now();
        var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),1,0,0,0);
//        var endTime=startTime.plusDays(1);
        Criteria cri=Criteria.where(DBConsts.CREATE_TIME).gte(startTime).lt(now);
        criteria.andOperator(cri);
        return  mongoTemplate.find(new Query(criteria),PlateNoBindingRecord.class);
    }

    /**
     * 获取普通会员车牌当日提交数据
     * @return
     */
    public List<PlateNoBindingRecord> GetDailyPlateNoRecordByNowDate(String plateNo, long mallId){
        //解绑方式 不等于 管理员解绑(2)、系统自动解绑(3)
        var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("PlateNo").is(plateNo).and("Type").is(1);
        criteria.and("UnbindingType").nin(new ArrayList<>() {{
            add(2);
            add(3);
        }});
        var now= LocalDateTime.now();
        var startTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
//        var endTime=startTime.plusDays(1);
        Criteria cri=Criteria.where(DBConsts.CREATE_TIME).gte(startTime).lt(now);
        criteria.andOperator(cri);
        return  mongoTemplate.find(new Query(criteria),PlateNoBindingRecord.class);
    }

}
