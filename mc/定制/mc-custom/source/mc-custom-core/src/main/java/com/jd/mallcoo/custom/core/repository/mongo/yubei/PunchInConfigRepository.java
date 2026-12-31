package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-05
 */
@Repository
public class PunchInConfigRepository extends BaseRepository<PunchInConfig> {
    /**
     * 获取开启库存提醒的配置
     * @return
     */
    public List<PunchInConfig> GetOpenStockReminderConfig()
    {
        var where = Criteria.where("OpenStockReminder").is(true).and("IsDel").ne(true);
        return mongoTemplate.find(new Query(where), PunchInConfig.class);
    }

    /**
     * 获取打卡成功提示
     * @param mallId
     * @return
     */
    public  String GetPunchInSuccessTip(long mallId)
    {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        var config= mongoTemplate.findOne(new Query(where), PunchInConfig.class);
        if(config==null){
           return  "";
        }else{
           return  config.getPunchInSuccessTip();
        }
    }
}
