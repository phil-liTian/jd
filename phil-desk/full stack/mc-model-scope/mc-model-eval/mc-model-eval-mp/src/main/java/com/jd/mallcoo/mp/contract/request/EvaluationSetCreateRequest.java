package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

/**
 * 创建评测集请求。
 */
@Schema(description = "创建评测集请求")
public class EvaluationSetCreateRequest {

    /** 评测集名称。 */
    @NotBlank(message = "评测集名称不能为空")
    @Size(max = 100, message = "评测集名称不能超过 100 个字符")
    private String name;

    /** 评测集说明。 */
    @Size(max = 2000, message = "评测集说明不能超过 2000 个字符")
    private String description;

    /** 评估类型。 */
    @NotNull(message = "评估类型不能为空")
    private EvaluationTypeEnum evaluationType;

    /** 基线模型版本 ID；离线导入时选填。 */
    private Long baselineModelId;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public EvaluationTypeEnum getEvaluationType() { return evaluationType; }
    public void setEvaluationType(EvaluationTypeEnum evaluationType) { this.evaluationType = evaluationType; }
    public Long getBaselineModelId() { return baselineModelId; }
    public void setBaselineModelId(Long baselineModelId) { this.baselineModelId = baselineModelId; }

}
