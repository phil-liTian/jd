package com.jd.mallcoo.task.repository;

import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.task.repository.base.BaseRepository;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/** 推理侧只读评测集样本数据访问。 */
@Repository
public class EvaluationSetItemRepository extends BaseRepository<EvaluationSetItem, Long> {

    public EvaluationSetItem getActiveById(Long setId, Long itemId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(itemId));
        query.addCriteria(Criteria.where("set_id").is(setId));
        return super.get(query, ReadPreference.primaryPreferred());
    }
}
