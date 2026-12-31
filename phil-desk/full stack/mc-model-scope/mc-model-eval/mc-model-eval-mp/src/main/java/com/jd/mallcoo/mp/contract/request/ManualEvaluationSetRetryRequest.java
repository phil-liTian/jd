package com.jd.mallcoo.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;

/** 重试失败的线上人工识别评测集导入。 */
@Schema(description = "线上人工识别评测集导入重试请求")
public class ManualEvaluationSetRetryRequest extends ManualEvaluationSetCreateRequest {
    @NotNull(message = "评测集 ID 不能为空")
    @Positive(message = "评测集 ID 必须大于0")
    private Long setId;

    public Long getSetId() { return setId; }
    public void setSetId(Long setId) { this.setId = setId; }
}
