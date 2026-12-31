package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.Collections;
import java.util.List;

/**
 * 模型版本仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineVersionRepository extends BaseRepository<ModelEngineVersion, Long> {

    /** 按 id 查询版本（投影：路由组装 + 调用快照实际用到的字段） */
    public ModelEngineVersion getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        query.fields().include(
                "field_codes", "value_extract_type", "version",
                "api_url", "api_key", "invoke_config",
                "status", "api_client_type", "model_key", "user_message", "system_message");
        return super.get(query);
    }

    /** 按 id 列表批量查询版本（投影：路由组装 + 调用快照实际用到的字段） */
    public List<ModelEngineVersion> getByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        query.fields().include(
                "field_codes", "value_extract_type", "version",
                "api_url", "api_key", "invoke_config",
                "status", "api_client_type", "model_key", "user_message", "system_message");
        return super.getList(query);
    }
}
