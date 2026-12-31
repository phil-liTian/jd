package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalCategoryBannerRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalExchangeRecord;
import jodd.util.StringUtil;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/9/2
 */
@Repository
public class NationalCategoryBannerRecordRepository extends BaseStringRepository<BaseStringEntity> {

    /**
     * 获取明细
     * @return 返回明细集合
     */
    public List<NationalCategoryBannerRecord> getRecordList(long mallId,long userId,String openId,long categoryId) {
        Criteria criteria = Criteria.where("CategoryId").is(categoryId)
                .and(DBConsts.MAll_ID).is(mallId);
        if (userId != 0 && !StringUtil.isEmpty(openId)) {
            criteria.orOperator(Criteria.where("UserId").is(userId), Criteria.where("MiniOpenId").is(openId));
        } else {
            if (userId != 0) {
                criteria = criteria.and("UserId").is(userId);
            }
            if (!StringUtil.isEmpty(openId)) {
                criteria = criteria.and("MiniOpenId").is(openId);
            }
        }
        return mongoTemplate.find(new Query(criteria), NationalCategoryBannerRecord.class);
    }

    /**
     *
     * @param upserts 需要处理的数据
     */
    public  void execute(List<Pair<Query, Update>>  upserts){
        BulkOperations ops = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED , NationalCategoryBannerRecord.class);
        ops.upsert(upserts);               // 关键：upsert
        ops.execute();
    }
}
