package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
@ApiModel
public class BonusHistoryUserAuditRequest {
    /**
     * 异常积分记录id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "异常积分记录id", required = true)
    private Long id;
    /**
     * 审核状态，1-通过，2-关闭。
     */
    @NotNull
    @InList(value = {1, 2})
    @ApiModelProperty(value = "审核状态，1-通过，2-关闭", required = true)
    private Integer auditStatus;
    /**
     * 备注
     */
    @Length(max = 150)
    @ApiModelProperty(value = "备注，不超过150个字符")
    private String remark;
    /**
     * 是否手动调整审核积分值
     */
    @NotNull
    @ApiModelProperty(value = "是否手动调整审核积分值，是：true，否：false", required = true)
    private boolean isHandle;
    /**
     * 手动调整的审核积分值
     */
    @NotNull
    @Range(min = 0, max = 999999999L)
    @ApiModelProperty(value = "手动调整的审核积分值")
    private BigDecimal bonus;

    /**
     * 用户处理 0：不处理，1：移入黑名单，2：移入白名单
     */
    @InList(value = {0, 1, 2})
    @ApiModelProperty(value = "用户处理 0：不处理，1：移入黑名单，2：移入白名单")
    private Integer userProcessType;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public boolean isHandle() {
        return isHandle;
    }

    public void setHandle(boolean handle) {
        isHandle = handle;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Integer getUserProcessType() {
        return userProcessType;
    }

    public void setUserProcessType(Integer userProcessType) {
        this.userProcessType = userProcessType;
    }
}
