package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponCategory;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponSetting;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里 积分兑券配置
 */
@Repository
public class PointExchangeCouponSettingRepository extends BaseRepository<PointExchangeCouponSetting> {

    /**
     * 是否存在该卡级
     * @param mallID
     * @param cardLevelId
     * @return
     */
    public boolean existByCardLevelId(Long mallID, String cardLevelId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("exchangeLimit.cardLevelId").is(cardLevelId);
        return this.exist(criteria);
    }

    public boolean existByCategoryId(Long mallID,long categoryId, int level,Integer status) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID);
        if(level == 2)
            criteria = criteria.and("subCategoryId").is(categoryId);
        else
            criteria = criteria.and("categoryId").is(categoryId);
        if(status!=null)
        {
            criteria = criteria.and("BizStatus").is(status);
        }
        return this.exist(criteria);
    }
}
