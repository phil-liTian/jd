package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

import java.time.LocalDateTime;
import java.util.List;

/** 在线来源评测集创建请求。 */
@Schema(description = "在线来源评测集创建请求")
public class OnlineEvaluationSetCreateRequest {
    @NotBlank(message = "评测集名称不能为空")
    @Size(max = 100, message = "评测集名称不能超过100个字符")
    private String name;
    @Size(max = 2000, message = "评测集说明不能超过2000个字符")
    private String description;
    @NotNull(message = "评估类型不能为空")
    private EvaluationTypeEnum evaluationType;
    @NotNull(message = "基线模型不能为空")
    @Positive(message = "基线模型 ID 必须大于0")
    private Long baselineModelId;
    @NotEmpty(message = "导入字段不能为空")
    @Size(max = 100, message = "导入字段不能超过100个")
    private List<Integer> fieldCodeList;
    @NotNull(message = "单据创建开始时间不能为空")
    private LocalDateTime createTimeStart;
    @NotNull(message = "单据创建结束时间不能为空")
    private LocalDateTime createTimeEnd;
    @NotNull(message = "抽样数量不能为空")
    @Positive(message = "抽样数量必须大于0")
    @Max(value = 200000, message = "抽样数量不能超过200000")
    private Integer sampleCount;
    @Size(max = 1000, message = "项目不能超过1000个")
    private List<Long> mallIdList;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public EvaluationTypeEnum getEvaluationType() { return evaluationType; }
    public void setEvaluationType(EvaluationTypeEnum evaluationType) { this.evaluationType = evaluationType; }
    public Long getBaselineModelId() { return baselineModelId; }
    public void setBaselineModelId(Long baselineModelId) { this.baselineModelId = baselineModelId; }
    public List<Integer> getFieldCodeList() { return fieldCodeList; }
    public void setFieldCodeList(List<Integer> fieldCodeList) { this.fieldCodeList = fieldCodeList; }
    public LocalDateTime getCreateTimeStart() { return createTimeStart; }
    public void setCreateTimeStart(LocalDateTime createTimeStart) { this.createTimeStart = createTimeStart; }
    public LocalDateTime getCreateTimeEnd() { return createTimeEnd; }
    public void setCreateTimeEnd(LocalDateTime createTimeEnd) { this.createTimeEnd = createTimeEnd; }
    public Integer getSampleCount() { return sampleCount; }
    public void setSampleCount(Integer sampleCount) { this.sampleCount = sampleCount; }
    public List<Long> getMallIdList() { return mallIdList; }
    public void setMallIdList(List<Long> mallIdList) { this.mallIdList = mallIdList; }
}
