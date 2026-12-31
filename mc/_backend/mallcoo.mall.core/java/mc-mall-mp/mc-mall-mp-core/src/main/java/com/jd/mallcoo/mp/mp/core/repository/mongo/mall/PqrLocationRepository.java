package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * PQR位置 Repository
 */
@Repository
public class PqrLocationRepository extends SPMallBaseRepository<PQRLocation, Long> {

    /**
     * 根据商场ID和场景ID获取位置列表
     * 对齐老版 @Field 注解字段名（MallID/SceneID）
     */
    public List<PQRLocation> getList(Long mallId, String sceneId) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("SceneID").is(sceneId);
        return getList(new Query(criteria));
    }

    /**
     * 根据商场ID和场景ID获取位置列表
     * 对齐老版 @Field 注解字段名（MallID/SceneID）
     */
    public List<PQRLocation> getListByMallIdAndSceneId(Long mallId, String sceneId) {
        return getList(mallId, sceneId);
    }
}
