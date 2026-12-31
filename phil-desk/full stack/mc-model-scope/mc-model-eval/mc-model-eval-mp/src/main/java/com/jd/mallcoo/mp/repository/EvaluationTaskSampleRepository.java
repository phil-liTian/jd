package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.mp.repository.base.BaseRepository;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.AnnotationSampleStatusEnum;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.InferenceStatusEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskSampleListRequest;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import com.jd.mallcoo.pojo.mongo.eval.InferenceSummary;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.ConditionalOperators;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** 管理端任务样本数据访问。 */
@Repository
public class EvaluationTaskSampleRepository extends BaseRepository<EvaluationTaskSample, Long> {

    /** 查询一批已经初始化的评测集样本 ID，用于队列初始化幂等。 */
    public Set<Long> getExistingSetItemIds(Long taskId, List<Long> setItemIds) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("set_item_id").in(setItemIds));
        query.fields().include("set_item_id");
        Set<Long> result = new HashSet<>();
        for (EvaluationTaskSample sample : super.getList(query, ReadPreference.primaryPreferred())) {
            result.add(sample.getSetItemId());
        }
        return result;
    }

    public long countByTask(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    /** 队列初始化完整后，将本次新增样本统一开放给推理执行器。 */
    public long activateInitialized(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("inference_status")
                .is(InferenceStatusEnum.INITIALIZING.getCode()));
        var update = AuthRepUtil.buildUpdate();
        update.set("inference_status", InferenceStatusEnum.PENDING.getCode());
        return super.updateMany(query, update).getModifiedCount();
    }

    /** 扫描任务样本并生成当前推理进度快照。 */
    public InferenceSummary summarizeInference(Long taskId) {
        var succeeded = Criteria.where("inference_status").is(InferenceStatusEnum.SUCCEEDED.getCode());
        var degraded = new Criteria().andOperator(
                Criteria.where("inference_status").is(InferenceStatusEnum.SUCCEEDED.getCode()),
                Criteria.where("candidate_values").is(null));
        var aggregation = Aggregation.newAggregation(
                Aggregation.match(new Criteria().andOperator(
                        Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()),
                        Criteria.where("task_id").is(taskId))),
                Aggregation.group()
                        .count().as("total_count")
                        .sum(ConditionalOperators.when(succeeded).then(1L).otherwise(0L))
                        .as("terminal_count")
                        .sum(ConditionalOperators.when(degraded).then(1L).otherwise(0L))
                        .as("degraded_count"));
        var summary = mongoTemplate.aggregate(aggregation, EvaluationTaskSample.class,
                InferenceSummary.class).getUniqueMappedResult();
        if (summary == null) {
            summary = new InferenceSummary();
            summary.setTotalCount(0L);
            summary.setTerminalCount(0L);
            summary.setDegradedCount(0L);
        }
        summary.setNormalSuccessCount(summary.getTerminalCount() - summary.getDegradedCount());
        return summary;
    }

    /** 统计无法为候选基线提供结果的样本。 */
    public long countMissingCandidate(Long taskId, boolean groundTruthCanOverride) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("annotation_status")
                .ne(AnnotationSampleStatusEnum.INVALID.getCode()));
        query.addCriteria(Criteria.where("candidate_values").is(null));
        if (groundTruthCanOverride) {
            query.addCriteria(Criteria.where("ground_truth_values").is(null));
        }
        return super.count(query, ReadPreference.primaryPreferred());
    }

    public long countBySetItemIds(Long taskId, List<Long> setItemIds) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("set_item_id").in(setItemIds));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    public List<EvaluationTaskSample> getBySetItemIds(Long taskId, List<Long> setItemIds) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("set_item_id").in(setItemIds));
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        return super.getList(query, ReadPreference.primaryPreferred());
    }

    /** 查询已经冻结为本次标注范围的样本，创建失败或进程重启后直接复用。 */
    public List<EvaluationTaskSample> getDispatchedForAnnotation(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("annotation_status")
                .is(AnnotationSampleStatusEnum.DISPATCHED.getCode()));
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        return super.getList(query, ReadPreference.primaryPreferred());
    }

    /** 统计模型结果不一致且尚未派发标注的样本。 */
    public long countAvailableForAnnotation(Long taskId) {
        return super.count(annotationCandidateQuery(taskId), ReadPreference.primaryPreferred());
    }

    /** 从可标注的不一致样本中随机抽取指定数量。 */
    public List<EvaluationTaskSample> getRandomForAnnotation(Long taskId, int sampleCount) {
        var candidateCriteria = new Criteria().andOperator(
                Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()),
                Criteria.where("task_id").is(taskId),
                Criteria.where("annotation_status").is(AnnotationSampleStatusEnum.NOT_REQUIRED.getCode()),
                Criteria.where("model_diff.has_diff").is(true));
        var aggregation = Aggregation.newAggregation(
                Aggregation.match(candidateCriteria),
                Aggregation.sample(sampleCount));
        return mongoTemplate.aggregate(aggregation, EvaluationTaskSample.class,
                EvaluationTaskSample.class).getMappedResults();
    }

    public List<EvaluationTaskSample> getBatch(Long taskId, Long lastId, int limit,
                                               boolean labeledOnly, boolean excludeInvalid) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        if (lastId != null && lastId > 0L) {
            query.addCriteria(Criteria.where("_id").gt(lastId));
        }
        if (labeledOnly) {
            query.addCriteria(Criteria.where("annotation_status")
                    .is(AnnotationSampleStatusEnum.VALID.getCode()));
        } else if (excludeInvalid) {
            query.addCriteria(Criteria.where("annotation_status")
                    .ne(AnnotationSampleStatusEnum.INVALID.getCode()));
        }
        query.with(Sort.by(Sort.Direction.ASC, "_id")).limit(limit);
        return super.getList(query, ReadPreference.primaryPreferred());
    }

    public Pager<EvaluationTaskSample> getList(EvaluationTaskSampleListRequest request) {
        var result = new Pager<>(request.getPageIndex(), request.getPageSize(), 0L,
                new ArrayList<EvaluationTaskSample>());
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(request.getTaskId()));
        if (request.getInferenceStatus() != null) {
            query.addCriteria(Criteria.where("inference_status").is(request.getInferenceStatus().getCode()));
        }
        if (request.getAnnotationStatus() != null) {
            query.addCriteria(Criteria.where("annotation_status").is(request.getAnnotationStatus().getCode()));
        }
        if (request.getHasModelDiff() != null) {
            query.addCriteria(Criteria.where("model_diff.has_diff").is(request.getHasModelDiff()));
        }
        if (request.getCandidateBadcaseFieldCode() != null) {
            query.addCriteria(Criteria.where("annotation_status")
                    .is(AnnotationSampleStatusEnum.VALID.getCode()));
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where("label_diff.candidate_changed_codes")
                            .is(request.getCandidateBadcaseFieldCode()),
                    Criteria.where("candidate_values").is(null)));
        }
        var totalCount = super.count(query);
        if (totalCount == 0L) {
            return result;
        }
        query.with(Sort.by(Sort.Direction.ASC, "_id"))
                .skip((long) (request.getPageIndex() - 1) * request.getPageSize())
                .limit(request.getPageSize());
        result.setData(super.getList(query));
        result.setTotalCount(totalCount);
        return result;
    }

    /** 将随机抽取的样本标记为已派发标注，返回实际更新数量。 */
    public long markDispatched(Long taskId, List<Long> setItemIds) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("set_item_id").in(setItemIds));
        query.addCriteria(Criteria.where("annotation_status")
                .is(AnnotationSampleStatusEnum.NOT_REQUIRED.getCode()));
        var update = AuthRepUtil.buildUpdate();
        update.set("annotation_status", AnnotationSampleStatusEnum.DISPATCHED.getCode());
        return super.updateMany(query, update).getModifiedCount();
    }

    /** 使用单次 unordered bulkWrite 直接冻结一批人工标注结果。 */
    public long freezeBatch(Long taskId, List<EvaluationTaskSample> samples) {
        if (samples.isEmpty()) {
            return 0L;
        }
        var bulk = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED,
                EvaluationTaskSample.class);
        var now = LocalDateTime.now();
        for (var sample : samples) {
            var query = generateNormalQuery();
            query.addCriteria(Criteria.where("task_id").is(taskId));
            query.addCriteria(Criteria.where("set_item_id").is(sample.getSetItemId()));
            query.addCriteria(Criteria.where("annotation_status")
                    .is(AnnotationSampleStatusEnum.DISPATCHED.getCode()));
            var update = new Update();
            update.set("update_time", now);
            update.set("annotation_callback_id", sample.getAnnotationCallbackId());
            if (sample.getAnnotationLabel() == null) {
                update.set("ground_truth_values", sample.getGroundTruthValues());
                update.set("annotation_label", null);
                update.set("annotation_status", AnnotationSampleStatusEnum.VALID.getCode());
                update.set("label_diff", sample.getLabelDiff());
            } else {
                update.set("ground_truth_values", null);
                update.set("annotation_label", sample.getAnnotationLabel());
                update.set("annotation_status", AnnotationSampleStatusEnum.INVALID.getCode());
                update.set("label_diff", null);
            }
            bulk.updateOne(query, update);
        }
        return bulk.execute().getMatchedCount();
    }

    public long countValid(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("annotation_status").is(AnnotationSampleStatusEnum.VALID.getCode()));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    public long countInvalid(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("annotation_status")
                .is(AnnotationSampleStatusEnum.INVALID.getCode()));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    public long countEligibleForDerivation(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("annotation_status")
                .ne(AnnotationSampleStatusEnum.INVALID.getCode()));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    public long countDegraded(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("candidate_values").is(null));
        query.addCriteria(Criteria.where("inference_status").is(InferenceStatusEnum.SUCCEEDED.getCode()));
        return super.count(query, ReadPreference.primaryPreferred());
    }

    private org.springframework.data.mongodb.core.query.Query annotationCandidateQuery(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("task_id").is(taskId));
        query.addCriteria(Criteria.where("annotation_status")
                .is(AnnotationSampleStatusEnum.NOT_REQUIRED.getCode()));
        query.addCriteria(Criteria.where("model_diff.has_diff").is(true));
        return query;
    }
}
