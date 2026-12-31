package com.jd.mallcoo.custom.core.repository.mongo.tgl;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponCategory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里 积分兑券分类配置
 */
@Repository
public class PointExchangeCouponCategoryRepository extends BaseRepository<PointExchangeCouponCategory> {

    public List<PointExchangeCouponCategory> getCategoryListByMallId(Long mallID) {
        Criteria criteria = Criteria.where(DBConsts.BIZSTATUS).is(1)
                .and(DBConsts.MAll_ID).is(mallID).and(DBConsts.IS_DEL).is(false);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "weight"));
        return query(query);
    }

    public PointExchangeCouponCategory getCategoryByIdAndMallId(Long mallID, Long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallID);
        return queryOne(criteria);
    }
}
