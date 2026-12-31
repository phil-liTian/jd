package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 识别元数据字段表 Repository（mp 模块只读查询）
 *
 * @author mallcoo
 */
@Repository
public class MetadataFieldRepository extends BaseRepository<MRecognitionMetadataField, Long> {

    /**
     * 按主表 ID 查询字段明细列表
     */
    public List<MRecognitionMetadataField> getByMetadataId(Long metadataId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("metadata_id").is(metadataId));
        return super.getList(query);
    }

    /**
     * 按路由 ID 查询去重后的 metadata_id 集合（用于 routeId 两步查询）
     */
    public List<Long> getMetadataIdsByRouteId(Long routeId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("route_id").is(routeId));
        List<MRecognitionMetadataField> fields = super.getList(query);
        return fields.stream()
                .map(MRecognitionMetadataField::getMetadataId)
                .distinct()
                .collect(Collectors.toList());
    }
}