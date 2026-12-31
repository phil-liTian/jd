package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;

/**
 * 切换订阅请求
 *
 * @author mallcoo
 */
public class SubscriptionSwitchRequest {

    /** 商场ID */
    @NotNull(message = "商场ID不能为空")
    @Schema(description = "商场ID", required = true)
    private Long mallId;

    /** 商场名称 */
    @NotBlank(message = "商场名称不能为空")
    @Schema(description = "商场名称", required = true)
    private String mallName;

    /** 方案ID */
    @NotNull(message = "方案ID不能为空")
    @Schema(description = "方案ID", required = true)
    private Long planId;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}