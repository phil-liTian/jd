package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.EvaluationTaskStatusEnum;
import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.Size;

/** 评估任务分页请求。 */
@Schema(description = "评估任务分页请求")
public class EvaluationTaskListRequest extends BasePageRequest {
    @Size(max = 100, message = "评估任务名称不能超过 100 个字符")
    private String name;
    private Long evaluationSetId;
    @Size(max = 100, message = "评测集名称不能超过 100 个字符")
    private String evaluationSetName;
    private Long candidateModelId;
    private EvaluationTaskStatusEnum status;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Long getEvaluationSetId() { return evaluationSetId; }
    public void setEvaluationSetId(Long evaluationSetId) { this.evaluationSetId = evaluationSetId; }

    public String getEvaluationSetName() { return evaluationSetName; }
    public void setEvaluationSetName(String evaluationSetName) { this.evaluationSetName = evaluationSetName; }
    public Long getCandidateModelId() { return candidateModelId; }
    public void setCandidateModelId(Long candidateModelId) { this.candidateModelId = candidateModelId; }
    public EvaluationTaskStatusEnum getStatus() { return status; }
    public void setStatus(EvaluationTaskStatusEnum status) { this.status = status; }
}
