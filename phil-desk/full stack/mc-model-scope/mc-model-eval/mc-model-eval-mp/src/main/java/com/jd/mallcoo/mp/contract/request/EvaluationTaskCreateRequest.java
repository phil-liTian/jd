package com.jd.mallcoo.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

import java.util.List;

/** 创建评估任务请求。 */
@Schema(description = "创建评估任务请求")
public class EvaluationTaskCreateRequest {
    @NotNull(message = "评测集 ID 不能为空")
    @Positive(message = "评测集 ID 必须大于 0")
    private Long setId;
    @NotBlank(message = "评估任务名称不能为空")
    @Size(max = 100, message = "评估任务名称不能超过 100 个字符")
    private String name;
    @NotEmpty(message = "评测字段不能为空")
    @Size(max = 50, message = "评测字段不能超过 50 个")
    private List<Integer> fieldCodeList;
    @NotBlank(message = "请求幂等键不能为空")
    @Size(max = 100, message = "请求幂等键不能超过 100 个字符")
    private String requestId;
    @NotNull(message = "候选模型 ID 不能为空")
    @Positive(message = "候选模型 ID 必须大于 0")
    private Long candidateModelId;

    public Long getSetId() { return setId; }
    public void setSetId(Long setId) { this.setId = setId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public List<Integer> getFieldCodeList() { return fieldCodeList; }
    public void setFieldCodeList(List<Integer> fieldCodeList) { this.fieldCodeList = fieldCodeList; }
    public String getRequestId() { return requestId; }
    public void setRequestId(String requestId) { this.requestId = requestId; }
    public Long getCandidateModelId() { return candidateModelId; }
    public void setCandidateModelId(Long candidateModelId) { this.candidateModelId = candidateModelId; }
}
