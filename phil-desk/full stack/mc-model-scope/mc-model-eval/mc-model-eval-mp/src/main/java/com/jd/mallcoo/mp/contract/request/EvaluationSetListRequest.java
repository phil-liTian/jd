package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.EvaluationSetSourceTypeEnum;
import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.Size;

/**
 * 评测集分页查询请求。
 */
@Schema(description = "评测集分页查询请求")
public class EvaluationSetListRequest extends BasePageRequest {

    /** 名称模糊查询关键字。 */
    @Size(max = 100, message = "名称关键字不能超过 100 个字符")
    private String name;

    /** 数据来源类型。 */
    private EvaluationSetSourceTypeEnum sourceType;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public EvaluationSetSourceTypeEnum getSourceType() {
        return sourceType;
    }

    public void setSourceType(EvaluationSetSourceTypeEnum sourceType) {
        this.sourceType = sourceType;
    }

}
