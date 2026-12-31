package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.BaselineDerivationTypeEnum;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

/** 从已生成报告的评估任务迭代新评测集。 */
@Schema(description = "迭代评测集请求")
public class EvaluationSetDeriveRequest {
    @NotNull(message = "评估任务 ID 不能为空")
    @Positive(message = "评估任务 ID 必须大于 0")
    private Long taskId;

    @NotBlank(message = "评测集名称不能为空")
    @Size(max = 100, message = "评测集名称不能超过 100 个字符")
    private String name;

    @Size(max = 2000, message = "评测集说明不能超过 2000 个字符")
    private String description;

    @NotNull(message = "baseline生成方式不能为空")
    private BaselineDerivationTypeEnum baselineDerivationType;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public BaselineDerivationTypeEnum getBaselineDerivationType() { return baselineDerivationType; }
    public void setBaselineDerivationType(BaselineDerivationTypeEnum baselineDerivationType) {
        this.baselineDerivationType = baselineDerivationType;
    }
}
