package com.jd.mallcoo.pojo.mongo.eval;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/** 评估任务、进度和有界阶段元数据。 */
@Document(collection = "model_eval_task")
public class EvaluationTask extends BaseEntity {
    /** 不可变评测集 ID。 */
    @Field("set_id")
    private Long setId;
    /** 评估任务名称。 */
    @Field("name")
    private String name;
    /** 本任务实际评测的字段编码。 */
    @Field("field_code_list")
    private List<Integer> fieldCodeList;
    /** 创建请求幂等键。 */
    @Field("request_id")
    private String requestId;
    /** 任务状态编码。 */
    @Field("status")
    private Integer status;
    /** 创建后冻结的任务配置。 */
    @Field("task_config")
    private TaskConfig taskConfig;
    /** 推理进度汇总。 */
    @Field("inference_summary")
    private InferenceSummary inferenceSummary;
    /** 唯一一次标注元数据。 */
    @Field("annotation")
    private AnnotationInfo annotation;
    /** 报告生成中的简单占位标记。 */
    @Field("report_generating")
    private Boolean reportGenerating;
    /** mp 应用是否正在异步初始化推理队列；用于一次条件更新防止重复初始化。 */
    @Field("inference_queue_initializing")
    private Boolean inferenceQueueInitializing;
    /** 唯一报告，生成前为 null。 */
    @Field("report")
    private EvaluationReport report;

    public Long getSetId() { return setId; }
    public void setSetId(Long setId) { this.setId = setId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public List<Integer> getFieldCodeList() { return fieldCodeList; }
    public void setFieldCodeList(List<Integer> fieldCodeList) { this.fieldCodeList = fieldCodeList; }
    public String getRequestId() { return requestId; }
    public void setRequestId(String requestId) { this.requestId = requestId; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public TaskConfig getTaskConfig() { return taskConfig; }
    public void setTaskConfig(TaskConfig taskConfig) { this.taskConfig = taskConfig; }
    public InferenceSummary getInferenceSummary() { return inferenceSummary; }
    public void setInferenceSummary(InferenceSummary inferenceSummary) { this.inferenceSummary = inferenceSummary; }
    public AnnotationInfo getAnnotation() { return annotation; }
    public void setAnnotation(AnnotationInfo annotation) { this.annotation = annotation; }
    public Boolean getReportGenerating() { return reportGenerating; }
    public void setReportGenerating(Boolean reportGenerating) { this.reportGenerating = reportGenerating; }
    public Boolean getInferenceQueueInitializing() { return inferenceQueueInitializing; }
    public void setInferenceQueueInitializing(Boolean inferenceQueueInitializing) {
        this.inferenceQueueInitializing = inferenceQueueInitializing;
    }
    public EvaluationReport getReport() { return report; }
    public void setReport(EvaluationReport report) { this.report = report; }
}
