package com.jd.mallcoo.mp.contract.response;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;
import java.util.Map;

/**
 * 评测集样本详情。
 */
@Schema(description = "评测集样本详情")
public class EvaluationSetItemDto extends BaseDTO {

    /** 样本 ID。 */
    private Long id;

    /** 评测集 ID。 */
    private Long setId;

    /** 图片地址。 */
    private String imageUrl;

    /** 基线结果。 */
    private List<FieldValueDto> baselineValues;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getSetId() {
        return setId;
    }

    public void setSetId(Long setId) {
        this.setId = setId;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public List<FieldValueDto> getBaselineValues() {
        return baselineValues;
    }

    public void setBaselineValues(List<FieldValueDto> baselineValues) {
        this.baselineValues = baselineValues;
    }

}
