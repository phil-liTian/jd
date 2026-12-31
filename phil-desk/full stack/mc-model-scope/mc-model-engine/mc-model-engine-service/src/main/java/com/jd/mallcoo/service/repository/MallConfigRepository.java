package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.pojo.mongo.biz.MallConfig;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author wangchongfei
 * @date 2024-01-22
 */
@Repository
public class MallConfigRepository extends BaseRepository<MallConfig, Long> {


    public MallConfig getByMallId(long mallId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        return super.get(query);
    }

    public List<MallConfig> getByMallIds(List<Long> mallIds) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mall_id").in(mallIds));
        query.addCriteria(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        return super.getList(query);
    }

}
