package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.RecordStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeStatistics;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalUser;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/9/3
 */
@Repository
public class NationalUserRepository extends BaseStringRepository<NationalUser> {
    /**
     * 获取当天这个用户的兑换数量
     * @return 返回值
     */
    public NationalUser getUser(long mallId, long userId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId);
        return mongoTemplate.findOne(new Query(criteria), NationalUser.class);
    }

    /**
     * 保存
     * @param mallId
     * @param userId
     * @return
     */
    public NationalUser saveUser(long mallId,long userId,String openId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId);
        Update update = new Update();
        update.set("MallID", mallId);
        update.set("UserId", userId);
        update.set("OpenId", openId);
        update.setOnInsert(DBConsts.CREATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, NationalUser.class);
    }
}
