package com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 消费积分规则明细信息DTO
 *
 * @author gelian
 * @date 2020/9/4 10:07
 */
@ApiModel(value = "消费积分规则明细信息DTO")
public class BonusConfigDTO {

    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 消费兑换积分有效期
     */
    @ApiModelProperty(value = "消费兑换积分有效期")
    private Integer bonusExDeadline;

    /**
     * 超上限积分处理方式 0:未配置|1:消费积0分，其他驳回|2:进超上限审核列表|
     */
    @ApiModelProperty(value = "超上限积分处理方式 0:未配置|1:消费积0分，其他驳回|2:进超上限审核列表|")
    private Integer bonusLimitSetting;

    /**
     * 积分下限开关，false:关，true:开。
     */
    private boolean bonusLowerLimitSwitch;

    /**
     * 积分下限值（小于等于0）
     */
    private Long bonusLowerLimit;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getBonusExDeadline() {
        return bonusExDeadline;
    }

    public void setBonusExDeadline(Integer bonusExDeadline) {
        this.bonusExDeadline = bonusExDeadline;
    }

    public Integer getBonusLimitSetting() {
        return bonusLimitSetting;
    }

    public void setBonusLimitSetting(Integer bonusLimitSetting) {
        this.bonusLimitSetting = bonusLimitSetting;
    }

    public boolean isBonusLowerLimitSwitch() {
        return bonusLowerLimitSwitch;
    }

    public void setBonusLowerLimitSwitch(boolean bonusLowerLimitSwitch) {
        this.bonusLowerLimitSwitch = bonusLowerLimitSwitch;
    }

    public Long getBonusLowerLimit() {
        return bonusLowerLimit;
    }

    public void setBonusLowerLimit(Long bonusLowerLimit) {
        this.bonusLowerLimit = bonusLowerLimit;
    }
}
