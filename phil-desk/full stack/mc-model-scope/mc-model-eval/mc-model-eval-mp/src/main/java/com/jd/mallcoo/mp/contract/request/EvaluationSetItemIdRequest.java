package com.jd.mallcoo.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;

/**
 * 评测集样本 ID 请求。
 */
@Schema(description = "评测集样本 ID 请求")
public class EvaluationSetItemIdRequest extends EvaluationSetIdRequest {

    /** 评测集样本 ID。 */
    @NotNull(message = "评测集样本 ID 不能为空")
    @Positive(message = "评测集样本 ID 必须大于 0")
    private Long itemId;

    public Long getItemId() {
        return itemId;
    }

    public void setItemId(Long itemId) {
        this.itemId = itemId;
    }
}
