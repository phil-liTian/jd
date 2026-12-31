package com.jd.mallcoo.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;

/** 重试失败的在线评测集导入。筛选条件沿用首次创建请求。 */
@Schema(description = "在线评测集导入重试请求")
public class OnlineEvaluationSetRetryRequest extends OnlineEvaluationSetCreateRequest {
    @NotNull(message = "评测集 ID 不能为空")
    @Positive(message = "评测集 ID 必须大于0")
    private Long setId;

    public Long getSetId() { return setId; }
    public void setSetId(Long setId) { this.setId = setId; }
}
