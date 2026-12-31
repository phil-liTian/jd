package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.enums.RecognitionStatusEnum;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

/** Engine 识别字段记录只读仓储。 */
@Repository
public class RecognitionMetadataFieldRepository
        extends BaseRepository<MRecognitionMetadataField, Long> {

    /** 查询一批主记录中由指定模型成功产出的选中字段。 */
    public List<MRecognitionMetadataField> getByMetadataIds(List<Long> metadataIds,
                                                             Long modelVersionId,
                                                             List<Integer> fieldCodes) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("metadata_id").in(metadataIds));
        query.addCriteria(Criteria.where("model_version_id").is(modelVersionId));
        query.addCriteria(Criteria.where("field_code").in(fieldCodes));
        query.addCriteria(Criteria.where("status").is(RecognitionStatusEnum.SUCCESS.getCode()));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        return super.getList(query, ReadPreference.primaryPreferred());
    }
}
