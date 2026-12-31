package com.jd.mallcoo.task.repository;

import com.jd.mallcoo.task.repository.base.BaseRepository;

import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.InferenceSummary;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/** 推理执行侧评估任务数据访问。 */
@Repository
public class EvaluationTaskRepository extends BaseRepository<EvaluationTask, Long> {
    public EvaluationTask getActiveById(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        return super.get(query, ReadPreference.primaryPreferred());
    }

    public void completeInferenceAndDiff(Long taskId, long totalCount, long degradedCount) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        query.addCriteria(Criteria.where("status").is(EvaluationTaskStatusEnum.INFERENCING.getCode()));
        var summary = new InferenceSummary();
        summary.setTotalCount(totalCount);
        summary.setTerminalCount(totalCount);
        summary.setNormalSuccessCount(totalCount - degradedCount);
        summary.setDegradedCount(degradedCount);
        var update = new Update();
        update.set("inference_summary", summary);
        update.set("status", EvaluationTaskStatusEnum.DIFF_CALCULATED.getCode());
        update.set("update_time", LocalDateTime.now());
        super.updateOne(query, update);
    }
}
