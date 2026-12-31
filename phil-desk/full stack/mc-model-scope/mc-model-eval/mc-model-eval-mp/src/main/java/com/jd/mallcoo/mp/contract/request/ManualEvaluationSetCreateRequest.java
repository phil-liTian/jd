package com.jd.mallcoo.mp.contract.request;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

import java.time.LocalDateTime;
import java.util.List;

/** Doris 最终人工识别结果评测集创建请求。 */
@Schema(description = "线上人工识别评测集创建请求")
public class ManualEvaluationSetCreateRequest {
    @NotBlank(message = "评测集名称不能为空")
    @Size(max = 100, message = "评测集名称不能超过100个字符")
    private String name;
    @Size(max = 2000, message = "评测集说明不能超过2000个字符")
    private String description;
    @NotNull(message = "评估类型不能为空")
    private EvaluationTypeEnum evaluationType;
    @NotEmpty(message = "评测字段不能为空")
    @Size(max = 100, message = "评测字段不能超过100个")
    private List<Integer> fieldCodeList;
    @NotNull(message = "单据创建开始时间不能为空")
    private LocalDateTime createTimeStart;
    @NotNull(message = "单据创建结束时间不能为空")
    private LocalDateTime createTimeEnd;
    @Min(value = 0, message = "主流程状态不能小于0")
    @Max(value = 8, message = "主流程状态不能大于8")
    private Integer mainProcessStatus;
    @NotEmpty(message = "最终识别角色不能为空")
    @Size(max = 2, message = "最终识别角色不能超过2个")
    private List<@NotNull(message = "最终识别角色不能为空")
            @Min(value = 2, message = "最终识别角色仅支持平台或商场")
            @Max(value = 3, message = "最终识别角色仅支持平台或商场") Integer> manualIdentifyOwner;
    private Integer aiIdentifyStatus;
    @Min(value = 2, message = "消费积分状态仅支持积分成功或积分失败")
    @Max(value = 3, message = "消费积分状态仅支持积分成功或积分失败")
    private Integer consumeStatus;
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
    public List<Integer> getFieldCodeList() { return fieldCodeList; }
    public void setFieldCodeList(List<Integer> fieldCodeList) { this.fieldCodeList = fieldCodeList; }
    public LocalDateTime getCreateTimeStart() { return createTimeStart; }
    public void setCreateTimeStart(LocalDateTime createTimeStart) { this.createTimeStart = createTimeStart; }
    public LocalDateTime getCreateTimeEnd() { return createTimeEnd; }
    public void setCreateTimeEnd(LocalDateTime createTimeEnd) { this.createTimeEnd = createTimeEnd; }
    public Integer getMainProcessStatus() { return mainProcessStatus; }
    public void setMainProcessStatus(Integer mainProcessStatus) { this.mainProcessStatus = mainProcessStatus; }
    public List<Integer> getManualIdentifyOwner() { return manualIdentifyOwner; }
    public void setManualIdentifyOwner(List<Integer> manualIdentifyOwner) {
        this.manualIdentifyOwner = manualIdentifyOwner;
    }
    public Integer getAiIdentifyStatus() { return aiIdentifyStatus; }
    public void setAiIdentifyStatus(Integer aiIdentifyStatus) { this.aiIdentifyStatus = aiIdentifyStatus; }
    public Integer getConsumeStatus() { return consumeStatus; }
    public void setConsumeStatus(Integer consumeStatus) { this.consumeStatus = consumeStatus; }
    public Integer getSampleCount() { return sampleCount; }
    public void setSampleCount(Integer sampleCount) { this.sampleCount = sampleCount; }
    public List<Long> getMallIdList() { return mallIdList; }
    public void setMallIdList(List<Long> mallIdList) { this.mallIdList = mallIdList; }
}
