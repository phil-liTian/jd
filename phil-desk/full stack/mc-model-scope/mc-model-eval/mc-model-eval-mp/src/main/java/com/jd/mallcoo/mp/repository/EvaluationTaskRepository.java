package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.mp.repository.base.BaseRepository;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.AnnotationStatusEnum;
import com.jd.mallcoo.common.enums.CommonEnum;
import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.common.enums.ReportTypeEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskListRequest;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationInfo;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationReport;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.InferenceSummary;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/** 评估任务数据访问；状态迁移均使用一次条件 findAndModify。 */
@Repository
public class EvaluationTaskRepository extends BaseRepository<EvaluationTask, Long> {

    public EvaluationTask getActiveById(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        return super.get(query, ReadPreference.primaryPreferred());
    }

    public EvaluationTask getByRequestId(String requestId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("request_id").is(requestId));
        return super.get(query, ReadPreference.primaryPreferred());
    }

    /** 判断评测集是否已经被未删除评估任务引用。 */
    public boolean existsBySetId(Long setId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("set_id").is(setId));
        return super.count(query) > 0L;
    }

    public Pager<EvaluationTask> getList(EvaluationTaskListRequest request) {
        return getList(request, null);
    }

    public Pager<EvaluationTask> getList(EvaluationTaskListRequest request, List<Long> setIds) {
        var result = new Pager<>(request.getPageIndex(), request.getPageSize(), 0L,
                new ArrayList<EvaluationTask>());
        var query = generateNormalQuery();
        if (setIds != null) {
            if (setIds.isEmpty()) {
                return result;
            }
            query.addCriteria(Criteria.where("set_id").in(setIds));
        }
        if (request.getName() != null && !request.getName().isBlank()) {
            query.addCriteria(Criteria.where("name")
                    .regex(Pattern.quote(request.getName().trim())));
        }
        if (request.getCandidateModelId() != null) {
            query.addCriteria(Criteria.where("task_config.candidate_model_id")
                    .is(request.getCandidateModelId()));
        }
        if (request.getStatus() != null) {
            query.addCriteria(Criteria.where("status").is(request.getStatus().getCode()));
        }
        var totalCount = super.count(query);
        if (totalCount == 0L) {
            return result;
        }
        query.with(Sort.by(Sort.Order.desc("create_time"), Sort.Order.desc("_id")))
                .skip((long) (request.getPageIndex() - 1) * request.getPageSize())
                .limit(request.getPageSize());
        result.setData(super.getList(query));
        result.setTotalCount(totalCount);
        return result;
    }

    /** 原子占用异步队列初始化；任务保持 DRAFT，避免未完整队列被提前消费。 */
    public boolean beginInferenceInitialization(Long taskId, long totalCount) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.DRAFT);
        query.addCriteria(Criteria.where("inference_queue_initializing").ne(true));
        var summary = new InferenceSummary();
        summary.setTotalCount(totalCount);
        summary.setTerminalCount(0L);
        summary.setNormalSuccessCount(0L);
        summary.setDegradedCount(0L);
        var update = updateNow();
        update.set("inference_summary", summary);
        update.set("inference_queue_initializing", true);
        return super.findOneAndUpdate(query, update) != null;
    }

    /** 队列完整且已经激活后，才允许任务进入推理状态。 */
    public boolean completeInferenceInitialization(Long taskId) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.DRAFT);
        query.addCriteria(Criteria.where("inference_queue_initializing").is(true));
        var update = updateNow();
        update.set("status", EvaluationTaskStatusEnum.INFERENCING.getCode());
        update.set("inference_queue_initializing", false);
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    /** 初始化失败时释放占位，保留已经写入的样本供下一次幂等补齐。 */
    public void failInferenceInitialization(Long taskId) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.DRAFT);
        query.addCriteria(Criteria.where("inference_queue_initializing").is(true));
        var update = updateNow();
        update.set("inference_queue_initializing", false);
        super.updateOne(query, update);
    }

    /** 用户主动刷新时保存当前推理进度；只允许覆盖推理中的任务。 */
    public boolean refreshInferenceSummary(Long taskId, InferenceSummary summary) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.INFERENCING);
        var update = updateNow();
        update.set("inference_summary", summary);
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    public EvaluationTask startReport(Long taskId, ReportTypeEnum reportType) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        query.addCriteria(Criteria.where("report").is(null));
        query.addCriteria(Criteria.where("report_generating").ne(true));
        if (reportType == ReportTypeEnum.MODEL_ONLY) {
            query.addCriteria(Criteria.where("status").is(EvaluationTaskStatusEnum.DIFF_CALCULATED.getCode()));
            query.addCriteria(Criteria.where("annotation.status").is(AnnotationStatusEnum.NOT_CREATED.getCode()));
        } else {
            query.addCriteria(Criteria.where("status").is(EvaluationTaskStatusEnum.LABEL_FINISHED.getCode()));
        }
        var update = updateNow();
        update.set("report_generating", true);
        return super.findOneAndUpdate(query, update);
    }

    public boolean completeReport(Long taskId, EvaluationReport report) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        query.addCriteria(Criteria.where("report").is(null));
        query.addCriteria(Criteria.where("report_generating").is(true));
        var reportType = CommonEnum.getEnum(report.getReportType(), ReportTypeEnum.class);
        var sourceStatus = reportType == ReportTypeEnum.MODEL_ONLY
                ? EvaluationTaskStatusEnum.DIFF_CALCULATED
                : EvaluationTaskStatusEnum.LABEL_FINISHED;
        query.addCriteria(Criteria.where("status").is(sourceStatus.getCode()));
        var update = updateNow();
        update.set("report", report);
        update.set("report_generating", false);
        update.set("status", EvaluationTaskStatusEnum.REPORT_GENERATED.getCode());
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    public void failReport(Long taskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        query.addCriteria(Criteria.where("report").is(null));
        query.addCriteria(Criteria.where("report_generating").is(true));
        var update = updateNow();
        update.set("report_generating", false);
        super.updateOne(query, update);
    }

    /** 原子冻结任务唯一一次标注元数据。 */
    public boolean beginAnnotation(Long taskId, long sampleCount) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.DIFF_CALCULATED);
        query.addCriteria(Criteria.where("annotation.status").is(AnnotationStatusEnum.NOT_CREATED.getCode()));
        query.addCriteria(Criteria.where("report").is(null));
        query.addCriteria(Criteria.where("report_generating").ne(true));
        var annotation = new AnnotationInfo();
        annotation.setStatus(AnnotationStatusEnum.CREATING.getCode());
        annotation.setSampleCount(sampleCount);
        annotation.setValidCount(0L);
        annotation.setInvalidCount(0L);
        annotation.setCreatedAt(LocalDateTime.now());
        var update = updateNow();
        update.set("annotation", annotation);
        update.set("status", EvaluationTaskStatusEnum.LABELING.getCode());
        return super.findOneAndUpdate(query, update) != null;
    }

    /** 失败后由用户手动重试，抽样数量和首次请求保持一致。 */
    public boolean retryAnnotation(Long taskId, long sampleCount) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.LABELING);
        query.addCriteria(Criteria.where("annotation.status").is(AnnotationStatusEnum.FAILED.getCode()));
        query.addCriteria(Criteria.where("annotation.sample_count").is(sampleCount));
        var update = updateNow();
        update.set("annotation.status", AnnotationStatusEnum.CREATING.getCode());
        update.unset("annotation.last_error");
        return super.findOneAndUpdate(query, update) != null;
    }

    public boolean completeAnnotation(Long taskId, Long externalTaskId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        query.addCriteria(Criteria.where("annotation.status").is(AnnotationStatusEnum.CREATING.getCode()));
        var update = updateNow();
        update.set("annotation.status", AnnotationStatusEnum.DISPATCHED.getCode());
        update.set("annotation.external_task_id", externalTaskId);
        update.unset("annotation.last_error");
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    public void failAnnotation(Long taskId, String error) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        query.addCriteria(Criteria.where("annotation.status").is(AnnotationStatusEnum.CREATING.getCode()));
        var update = updateNow();
        update.set("annotation.status", AnnotationStatusEnum.FAILED.getCode());
        update.set("annotation.last_error", error);
        super.updateOne(query, update);
    }

    /** 首批回流到达后冻结回调幂等标识，并进入分块接收状态。 */
    public boolean beginAnnotationCallback(Long taskId, String callbackRequestId,
                                           long expectedCount) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.LABELING);
        query.addCriteria(Criteria.where("annotation.status")
                .is(AnnotationStatusEnum.DISPATCHED.getCode()));
        query.addCriteria(Criteria.where("annotation.sample_count").is(expectedCount));
        var update = updateNow();
        update.set("annotation.status", AnnotationStatusEnum.CALLBACK_RECEIVING.getCode());
        update.set("annotation.callback_request_id", callbackRequestId);
        return super.findOneAndUpdate(query, update) != null;
    }

    /** 全部回流结果同步冻结后完成标注阶段。 */
    public boolean finishAnnotationCallback(Long taskId, String callbackRequestId,
                                            long validCount, long invalidCount) {
        var query = statusQuery(taskId, EvaluationTaskStatusEnum.LABELING);
        query.addCriteria(Criteria.where("annotation.status")
                .is(AnnotationStatusEnum.CALLBACK_RECEIVING.getCode()));
        query.addCriteria(Criteria.where("annotation.callback_request_id").is(callbackRequestId));
        query.addCriteria(Criteria.where("annotation.sample_count").is(validCount + invalidCount));
        var update = updateNow();
        update.set("annotation.valid_count", validCount);
        update.set("annotation.invalid_count", invalidCount);
        update.set("annotation.status", AnnotationStatusEnum.FINISHED.getCode());
        update.set("annotation.finished_at", LocalDateTime.now());
        update.set("status", EvaluationTaskStatusEnum.LABEL_FINISHED.getCode());
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    private org.springframework.data.mongodb.core.query.Query statusQuery(
            Long taskId, EvaluationTaskStatusEnum status) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(taskId));
        query.addCriteria(Criteria.where("status").is(status.getCode()));
        return query;
    }

    private Update updateNow() {
        var update = new Update();
        update.set("update_time", LocalDateTime.now());
        return update;
    }
}
