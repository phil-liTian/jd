package com.jd.mallcoo.custom.core.repository.mongo.tgl;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TglMemberLevelConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里会员等级配置
 */
@Repository
public class TglMemberLevelConfigRepository extends BaseRepository<TglMemberLevelConfig> {

    public List<TglMemberLevelConfig> getMemberLevelConfigByMallId(Long mallID) {
        Criteria criteria = Criteria.where(DBConsts.BIZSTATUS).is(1)
                .and(DBConsts.MAll_ID).is(mallID);
        return query(criteria);
    }

    public TglMemberLevelConfig getMemberLevelConfigByMallIdAndShopId(Long mallID, long shopId) {
        Criteria criteria = Criteria.where(DBConsts.BIZSTATUS).is(1)
                .and(DBConsts.MAll_ID).is(mallID).and("shopId").is(shopId);
        return queryOne(criteria);
    }

    public TglMemberLevelConfig getLevelConfigByCardLevelId(Long mallID, String cardLevelId) {
        Criteria criteria = Criteria.where(DBConsts.BIZSTATUS).is(1)
                .and(DBConsts.MAll_ID).is(mallID).and("memberLevels.cardLevelId").is(cardLevelId);
        return queryOne(criteria);
    }

    public TglMemberLevelConfig getMemberLevelConfigByMallCode(long mallID, String mallCode) {
        Criteria criteria = Criteria.where(DBConsts.BIZSTATUS).is(1)
                .and(DBConsts.MAll_ID).is(mallID)
                .and("relatedMallCode").is(mallCode);
        return queryOne(criteria);
    }
}
