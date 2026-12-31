package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 订阅Vo
 *
 * @author mallcoo
 */
public class SubscriptionVo extends BaseDTO {

    /** ID */
    @Schema(description = "ID")
    private Long id;

    /** 商场ID */
    @Schema(description = "商场ID")
    private Long mallId;

    /** 商场名称 */
    @Schema(description = "商场名称")
    private String mallName;

    /** 方案ID */
    @Schema(description = "方案ID")
    private Long planId;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    /** 生效时间 */
    @Schema(description = "生效时间")
    private LocalDateTime effectiveTime;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public LocalDateTime getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
