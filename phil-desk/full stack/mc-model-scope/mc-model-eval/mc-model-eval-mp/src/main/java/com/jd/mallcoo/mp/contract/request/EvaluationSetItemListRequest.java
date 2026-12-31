package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;

/**
 * 评测集样本分页查询请求。
 */
@Schema(description = "评测集样本分页查询请求")
public class EvaluationSetItemListRequest extends BasePageRequest {

    /** 评测集 ID。 */
    @NotNull(message = "评测集 ID 不能为空")
    @Positive(message = "评测集 ID 必须大于 0")
    private Long setId;

    public Long getSetId() {
        return setId;
    }

    public void setSetId(Long setId) {
        this.setId = setId;
    }

}
