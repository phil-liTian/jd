package com.jd.mallcoo.custom.core.repository.mongo.henglong;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLRewardInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLShopThemeImageTag;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class RewardInfoRepository extends BaseRepository<HLRewardInfo> {

    public HLRewardInfo getRewardInfo(long mallId, String ruleNo){
        var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("CouponInfo.RuleNo").is(ruleNo);
        return queryOne(criteria);

    }
}
