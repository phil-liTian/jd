package com.jd.mallcoo.mp.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.regex.Pattern;

/** 共享 MongoDB 中的模型引擎版本只读查询。 */
@Repository
public class ModelEngineVersionRepository extends BaseRepository<ModelEngineVersion, Long> {

    public List<ModelEngineVersion> getAll(String modelName, List<Long> capabilityIds) {
        var query = generateNormalQuery();
        if (StrUtil.isNotBlank(modelName)) {
            query.addCriteria(Criteria.where("model_name")
                    .regex(Pattern.compile(Pattern.quote(modelName.trim()), Pattern.CASE_INSENSITIVE)));
        }
        if (capabilityIds != null && !capabilityIds.isEmpty()) {
            query.addCriteria(Criteria.where("capability_ids").in(capabilityIds));
        }
        query.with(Sort.by(Sort.Order.asc("model_name"), Sort.Order.desc("_id")));
        return super.getList(query);
    }

    /** 按 ID 查询可用的模型版本。 */
    public ModelEngineVersion getById(Long modelVersionId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(modelVersionId));
        return super.get(query);
    }
}
