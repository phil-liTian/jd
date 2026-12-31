package com.jd.mallcoo.mp.contract.request;

import jakarta.validation.Valid;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;

import java.util.List;

/** 批量回流中的单个样本结果。 */
public class GroundTruthCallbackItemRequest {
    @NotNull(message = "评测集样本 ID 不能为空")
    @Positive(message = "评测集样本 ID 必须大于 0")
    private Long setItemId;

    @NotBlank(message = "回调标识不能为空")
    private String callbackId;

    @Valid
    private List<FieldValueRequest> groundTruthValues;

    private Integer labelCode;

    private String labelName;

    public Long getSetItemId() { return setItemId; }
    public void setSetItemId(Long setItemId) { this.setItemId = setItemId; }
    public String getCallbackId() { return callbackId; }
    public void setCallbackId(String callbackId) { this.callbackId = callbackId; }
    public List<FieldValueRequest> getGroundTruthValues() { return groundTruthValues; }
    public void setGroundTruthValues(List<FieldValueRequest> groundTruthValues) {
        this.groundTruthValues = groundTruthValues;
    }
    public Integer getLabelCode() { return labelCode; }
    public void setLabelCode(Integer labelCode) { this.labelCode = labelCode; }
    public String getLabelName() { return labelName; }
    public void setLabelName(String labelName) { this.labelName = labelName; }
}
