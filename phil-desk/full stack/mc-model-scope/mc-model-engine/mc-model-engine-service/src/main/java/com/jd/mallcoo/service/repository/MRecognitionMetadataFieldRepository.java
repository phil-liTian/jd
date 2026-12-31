package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 识别记录字段表仓储
 *
 * @author mallcoo
 */
@Repository
public class MRecognitionMetadataFieldRepository extends BaseRepository<MRecognitionMetadataField, Long> {

    /**
     * 按主表 ID 查询全部字段明细（重算整笔状态用，写后读须读主节点）。
     */
    public List<MRecognitionMetadataField> getByMetadataId(Long metadataId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("metadata_id").is(metadataId));
        return super.getList(query, ReadPreference.primaryPreferred());
    }

    /**
     * 删除指定主表 + 路由下的字段记录（重试先清本能力域旧字段，非 upsert 语义）。
     */
    public void deleteByMetadataIdAndRouteId(Long metadataId, Long routeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("metadata_id").is(metadataId));
        query.addCriteria(Criteria.where("route_id").is(routeId));
        super.delete(query);
    }
}
