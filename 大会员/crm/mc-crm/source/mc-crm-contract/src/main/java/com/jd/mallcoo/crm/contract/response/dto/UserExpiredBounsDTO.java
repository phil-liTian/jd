package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.Date;
import java.util.List;


/**
 * 用户过期积分Response'
 */
@ApiModel(value = "用户过期积分Response")
public class UserExpiredBounsDTO {
    /**
     * 积分清零积分
     */
    @ApiModelProperty(value = "积分清零积分")
    private BigDecimal bonus;
    /**
     * 积分到期时间（清零时间）
     */
    @ApiModelProperty(value = "积分到期时间（清零时间）")
    private Date clearTime;

    /**
     * 清零详情
     */
    @ApiModelProperty(value = "清零详情")
    private List<UserExpiredBounsDetilDTO> expiredBounsDetails;

    /**
     * 积分清零积分
     */
    public BigDecimal getBonus() {
        return this.bonus;
    }

    /**
     * 积分清零积分
     */
    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    /**
     * 积分到期时间（清零时间）
     */
    public Date getClearTime() {
        return this.clearTime;
    }

    /**
     * 积分到期时间（清零时间）
     */
    public void setClearTime(Date clearTime) {
        this.clearTime = clearTime;
    }

    public List<UserExpiredBounsDetilDTO> getExpiredBounsDetails() {
        return expiredBounsDetails;
    }

    public void setExpiredBounsDetails(List<UserExpiredBounsDetilDTO> expiredBounsDetails) {
        this.expiredBounsDetails = expiredBounsDetails;
    }
}
