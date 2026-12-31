package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 用户可用积分
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
@ApiModel("用户可用积分")
public class BonusWrapperDTO extends DTOBase {
    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;
    /**
     * 积分池ID
     */
    @ApiModelProperty(value = "积分池ID")
    private Long bonusPoolId;
    /**
     * 用户ID from user id
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;
    /**
     * 可用积分
     */
    @ApiModelProperty(value = "可用积分")
    private String bonus;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 积分池名称
     */
    @ApiModelProperty(value = "积分池名称")
    private String bonusPoolName;
    /**
     * 即将清零的积分
     */
    @ApiModelProperty(value = "即将清零的积分")
    private BigDecimal clearBonus;
    /**
     * 清零时间
     */
    @ApiModelProperty(value = "清零时间")
    private LocalDateTime clearTime;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getBonus() {
        return bonus;
    }

    public void setBonus(String bonus) {
        this.bonus = bonus;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public BigDecimal getClearBonus() {
        return clearBonus;
    }

    public void setClearBonus(BigDecimal clearBonus) {
        this.clearBonus = clearBonus;
    }

    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }
}
