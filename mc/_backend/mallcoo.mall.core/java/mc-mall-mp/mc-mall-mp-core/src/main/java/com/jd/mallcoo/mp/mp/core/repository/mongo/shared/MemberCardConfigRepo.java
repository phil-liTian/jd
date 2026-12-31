package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.activity.MemberCardConfig;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 会员卡配置 Repository
 * 原 C#: MemberCardConfigRepo
 */
@Repository
public class MemberCardConfigRepo extends SPMallBaseRepository<MemberCardConfig, Long> {

    /**
     * 判断是否标准版商场 (mallID >= 10000)
     */
    private boolean isSPMall(Long mallID) {
        return mallID != null && mallID >= 10000;
    }

    /**
     * 获取列表
     */
    public List<MemberCardConfig> getList(Long mallId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallId));
        query.addCriteria(Criteria.where("status").is(Status.Normal.getCode()));

        if (isSPMall(mallId)) {
            return getList(query);
        } else {
            return getList(query);
        }
    }

    /**
     * 根据ID列表获取列表
     */
    public List<MemberCardConfig> getListByIds(Iterable<Long> ids, Long mallId) {
        Query query = new Query(Criteria.where("_id").in(ids));

        if (isSPMall(mallId)) {
            return getList(query);
        } else {
            return getList(query);
        }
    }

    public List<MemberCardConfig> findByMallId(Long mallId) {
        return  getList(Query.query(Criteria.where("MallID").is(mallId)));
    }
}
