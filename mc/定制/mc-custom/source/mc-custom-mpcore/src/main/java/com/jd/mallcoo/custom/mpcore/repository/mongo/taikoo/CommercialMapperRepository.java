package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.CommercialMapper;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 业态映射中间表
 */
@Repository
public class CommercialMapperRepository extends BaseIDRepository<CommercialMapper> {


    public CommercialMapper getParentCommercial(Long mallId, Long relatedMallId) {
        return queryOne(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("sourceMallId").is(relatedMallId)
                .and("parentCommercialId").is(0));
    }

    public CommercialMapper getSubCommercial(Long mallId, Long relatedMallId, int sourceId, int sourceParentID) {
        return queryOne(Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("sourceMallId").is(relatedMallId)
                .and("sourceCommercialId").is(sourceId)
                .and("sourceParentCommercialId").is(sourceParentID));
    }

    public List<CommercialMapper> getSubCommercialList(Long mallId, Long relatedMallId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("sourceMallId").is(relatedMallId)
                .and("parentCommercialId").gt(0);
        return query(criteria);
    }
}
