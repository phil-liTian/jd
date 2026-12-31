package com.jd.mallcoo.mp.contract.response;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import com.jd.mallcoo.pojo.mongo.eval.AnnotationInfo;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationReport;
import com.jd.mallcoo.pojo.mongo.eval.InferenceSummary;
import com.jd.mallcoo.pojo.mongo.eval.TaskConfig;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/** 评估任务资源。 */
@Schema(description = "评估任务资源")
public class EvaluationTaskDto extends BaseDTO {
    private Long id;
    private Long setId;
    private String evaluationSetName;
    private String name;
    private List<Integer> fieldCodeList;
    private String requestId;
    private Integer status;
    private TaskConfig taskConfig;
    private InferenceSummary inferenceSummary;
    private AnnotationInfo annotation;
    private Boolean reportGenerating;
    private EvaluationReport report;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Long getSetId() { return setId; }
    public void setSetId(Long setId) { this.setId = setId; }
    public String getEvaluationSetName() { return evaluationSetName; }
    public void setEvaluationSetName(String evaluationSetName) { this.evaluationSetName = evaluationSetName; }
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
    public EvaluationReport getReport() { return report; }
    public void setReport(EvaluationReport report) { this.report = report; }
}
