package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-19
 */
@Repository
public class NationalActivityRepository extends BaseRepository<NationalActivity> {

    /**
     * 扣减库存
     * @param mallId 商场id
     * @param Id 主键id
     * @param usableCount 数量
     * @return 返回值
     */
    public NationalActivity updateUsableCount(long mallId,long Id,long usableCount){
        Criteria criteria=Criteria.where(DBConsts.ID).is(Id).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false);
        if(usableCount<0){
            criteria=criteria.and("UsableCount").gte(-usableCount);
        }
        Update update = new Update();
        update.inc("UsableCount",usableCount);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria),update,options, NationalActivity.class);
    }

    /**
     * 扣减库存
     * @param mallId 商场id
     * @param Id 主键id
     * @param count 数量
     * @return 返回值
     */
    public NationalActivity updateStockCount(long mallId,long Id,long count){
        Criteria criteria=Criteria.where(DBConsts.ID).is(Id).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false);
        if(count<0){
            criteria=criteria.and("UsableCount").gte(-count);
        }
        Update update = new Update();
        update.inc("UsableCount",count);
        update.inc("StockCount",count);
        return mongoTemplate.findAndModify(new Query(criteria),update, NationalActivity.class);
    }
}
