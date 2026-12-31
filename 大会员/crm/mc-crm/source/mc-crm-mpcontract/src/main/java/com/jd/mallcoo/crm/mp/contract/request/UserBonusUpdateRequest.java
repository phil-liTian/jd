package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 更新用户积分参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-19
 */
@ApiModel("更新用户积分参数")
public class UserBonusUpdateRequest {
    /**
     * 用户id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 会员id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员id", required = true)
    private Long memberId;
    /**
     * 积分时间
     */
    @NotNull
    @ApiModelProperty(value = "积分时间", required = true)
    private LocalDateTime bonusTime;
    /**
     * 积分值
     */
    @NotNull
    @Range(min = -999999999, max = 999999999)
    @ApiModelProperty(value = "积分值", required = true)
    private BigDecimal bonus;
    /**
     * 备注
     */
    @Length(max = 150)
    @ApiModelProperty(value = "备注，不超过150个字符")
    private String remark;

    /**
     * 项目id
     */
    @NotNull
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
