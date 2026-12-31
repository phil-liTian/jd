package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRLocationLog;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 二维码位置日志 Repository
 * 对应 .NET: PQRLocationLogRepo
 */
@Repository
public class PQRLocationLogRepo extends SPMallBaseRepository<PQRLocationLog, Long> {

    /**
     * 分页获取位置变更日志
     */
    public List<PQRLocationLog> getList(Long mallId, String sceneId, String keyword, Integer pageIndex, Integer pageSize) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("SceneID").is(sceneId);
        if (keyword != null && !keyword.isEmpty()) {
            criteria.and("Location").regex(keyword, "i");
        }
        Query query = new Query(criteria);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getList(query);
    }

    /**
     * 获取日志总数
     */
    public long getCount(Long mallId, String sceneId, String keyword) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("SceneID").is(sceneId);
        if (keyword != null && !keyword.isEmpty()) {
            criteria.and("Location").regex(keyword, "i");
        }
        return count(new Query(criteria));
    }
}
