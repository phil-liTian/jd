package com.jd.mallcoo.task.repository;

import com.jd.mallcoo.task.repository.base.BaseRepository;

import com.jd.mallcoo.common.enums.InferenceStatusEnum;
import com.jd.mallcoo.pojo.mongo.eval.CandidateMeta;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import com.jd.mallcoo.pojo.mongo.eval.ModelDiff;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/** task 侧评测样本数据访问。 */
@Repository
public class EvaluationTaskSampleRepository extends BaseRepository<EvaluationTaskSample, Long> {
    /** 原子出队一条待推理样本；taskId 为空时按全局顺序领取。 */
    public EvaluationTaskSample dequeue(Long taskId, int maxRetryCount) {
        var query = generateNormalQuery();
        if (taskId != null) {
            query.addCriteria(Criteria.where("task_id").is(taskId));
        }
        query.addCriteria(Criteria.where("inference_status").is(InferenceStatusEnum.PENDING.getCode()));
        query.addCriteria(Criteria.where("inference_retry_count").lt(maxRetryCount));
        query.with(Sort.by(Sort.Direction.ASC, "_id")).limit(1);
        var update = updateNow();
        update.set("inference_status", InferenceStatusEnum.PROCESSING.getCode());
        update.set("inference_started_at", LocalDateTime.now());
        return super.findOneAndUpdate(query, update);
    }

    public boolean hasUnfinished(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("inference_status").ne(InferenceStatusEnum.SUCCEEDED.getCode()));
        query.limit(1);
        query.withReadPreference(ReadPreference.primaryPreferred());
        return mongoTemplate.exists(query, EvaluationTaskSample.class);
    }

    /** 当前尝试失败时重新入队；达到上限后将样本降级终结。 */
    public void retryInference(Long sampleId, int retryCount, int maxRetryCount, String error,
                               ModelDiff degradedDiff) {
        var query = processingQuery(sampleId);
        var update = updateNow();
        update.inc("inference_retry_count", 1);
        update.set("inference_last_error", error);
        update.set("inference_status", InferenceStatusEnum.PENDING.getCode());
        if (retryCount + 1 >= maxRetryCount) {
            update.set("candidate_values", null);
            update.set("model_diff", degradedDiff);
            update.set("inference_status", InferenceStatusEnum.SUCCEEDED.getCode());
            update.set("inference_finished_at", LocalDateTime.now());
        }
        super.updateOne(query, update);
    }

    public void completeInference(Long sampleId, List<FieldValue> values, CandidateMeta meta,
                                  ModelDiff modelDiff, int retryCount) {
        var query = processingQuery(sampleId);
        var update = updateNow();
        update.set("candidate_values", values);
        update.set("candidate_meta", meta);
        update.set("model_diff", modelDiff);
        update.set("inference_request_id", meta == null ? null : meta.getRequestId());
        update.set("inference_retry_count", retryCount);
        update.set("inference_status", InferenceStatusEnum.SUCCEEDED.getCode());
        update.set("inference_finished_at", LocalDateTime.now());
        update.unset("inference_last_error");
        super.updateOne(query, update);
    }


    public long countByTask(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    public long countDegraded(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("candidate_values").is(null));
        query.addCriteria(Criteria.where("inference_status").is(InferenceStatusEnum.SUCCEEDED.getCode()));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    public long countMissingModelDiff(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("model_diff").is(null));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    /** 任务尚未进入推理状态时释放误领样本，不消耗重试次数。 */
    public void releaseInference(Long sampleId) {
        var query = processingQuery(sampleId);
        var update = updateNow();
        update.set("inference_status", InferenceStatusEnum.PENDING.getCode());
        update.unset("inference_started_at");
        super.updateOne(query, update);
    }

    private org.springframework.data.mongodb.core.query.Query processingQuery(Long sampleId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(sampleId));
        query.addCriteria(Criteria.where("inference_status").is(InferenceStatusEnum.PROCESSING.getCode()));
        return query;
    }

    private Update updateNow() {
        var update = new Update();
        update.set("update_time", LocalDateTime.now());
        return update;
    }
}
