package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇预约配置Repository
 */
@Repository
public class VicReservationConfigRepository extends BaseRepository<VicReservationConfig> {

    /**
     * 根据商场ID获取预约配置
     * @param mallId 商场ID
     * @return 预约配置
     */
    public VicReservationConfig findByMallId(long mallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        return queryOne(criteria);
    }
}