package com.jd.mallcoo.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.Valid;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

import java.util.List;

/** 从 Excel 文件解析得到的评测集样本。 */
@Schema(description = "从 Excel 文件解析得到的评测集样本")
public class EvaluationSetItemImportRequest {
    /** 图片地址。 */
    @NotBlank(message = "样本图片地址不能为空")
    @Size(max = 2000, message = "样本图片地址不能超过 2000 个字符")
    private String imageUrl;
    /** 唯一基线字段数组。 */
    @Valid
    @NotNull(message = "基线结果必须是数组")
    private List<FieldValueRequest> baselineValues;

    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public List<FieldValueRequest> getBaselineValues() { return baselineValues; }
    public void setBaselineValues(List<FieldValueRequest> baselineValues) { this.baselineValues = baselineValues; }
}
