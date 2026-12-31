package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.Size;

/** 查询模型引擎版本请求。 */
@Schema(description = "查询模型引擎版本请求")
public class ModelEngineVersionListRequest {
    @Size(max = 200, message = "模型名称不能超过 200 个字符")
    private String modelName;

    /** 评估类型；为空时查询全部模型版本，供列表回显使用。 */
    private EvaluationTypeEnum evaluationType;

    public String getModelName() { return modelName; }
    public void setModelName(String modelName) { this.modelName = modelName; }
    public EvaluationTypeEnum getEvaluationType() { return evaluationType; }
    public void setEvaluationType(EvaluationTypeEnum evaluationType) {
        this.evaluationType = evaluationType;
    }
}
