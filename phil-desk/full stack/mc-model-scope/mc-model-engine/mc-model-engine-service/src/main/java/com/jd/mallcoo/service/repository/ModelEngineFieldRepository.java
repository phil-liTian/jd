package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.ModelEngineField;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.Collections;
import java.util.List;

/**
 * 字段仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineFieldRepository extends BaseRepository<ModelEngineField, Long> {

    /** 按 code 列表批量查询字段 */
    public List<ModelEngineField> getByCodes(List<Integer> codes) {
        if (codes == null || codes.isEmpty()) {
            return Collections.emptyList();
        }
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").in(codes));
        return super.getList(query);
    }
}
