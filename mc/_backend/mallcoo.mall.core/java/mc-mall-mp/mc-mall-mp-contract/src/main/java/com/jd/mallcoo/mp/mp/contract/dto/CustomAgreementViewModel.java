package com.jd.mallcoo.mp.mp.contract.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 自定义协议视图模型
 */
@Data
@Schema(description = "自定义协议视图模型")
public class CustomAgreementViewModel {

    @Schema(description = "ID")
    private Long id;

    /**
     * 提示文案
     */
    @Schema(description = "提示文案")
    private String tipsCopywriting;

    /**
     * 是否强制确认
     */
    @Schema(description = "是否强制确认")
    private boolean isForcedConfirmation;

    /**
     * 是否确认
     */
    @Schema(description = "是否确认")
    private boolean isConfirmation;

    // Manual setters for boolean fields to match naming convention
    public void setForcedConfirmation(boolean isForcedConfirmation) {
        this.isForcedConfirmation = isForcedConfirmation;
    }

    public void setConfirmation(boolean isConfirmation) {
        this.isConfirmation = isConfirmation;
    }
}
