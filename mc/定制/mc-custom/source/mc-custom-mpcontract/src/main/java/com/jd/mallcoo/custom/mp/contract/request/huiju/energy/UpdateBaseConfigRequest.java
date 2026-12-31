package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateBaseConfigRequest extends BaseMallIDRequest {

    /**
     * 树苗 所需能量
     */
    @ApiModelProperty(value = "树苗 所需能量")
    private Integer saplingEnergy;

    /**
     * 大树 所需能量
     */
    @ApiModelProperty(value = "大树 所需能量")
    private Integer treeEnergy;

    /**
     * 能量有效期(天)
     */
    @ApiModelProperty(value = "能量有效期(天)")
    private Integer energyLife;

    /**
     * 过期提醒时效(小时)
     */
    @ApiModelProperty(value = "过期提醒时效(小时)")
    private Integer expirationReminder;

    /**
     * 任务活跃提醒
     */
    @ApiModelProperty(value = "任务活跃提醒")
    private Integer taskActiveReminder;

    /**
     * 单位积分
     */
    @ApiModelProperty(value = "单位积分")
    private Integer unitBonus;

    /**
     * 单位能量
     */
    @ApiModelProperty(value = "单位能量")
    private Integer unitEnergy;

    /**
     * 树苗兑换
     */
    @ApiModelProperty(value = "树苗兑换所需能量")
    private Integer saplingRedemption;


    @ApiModelProperty(value = "公益金 单位能量")
    private Integer unitFundEnergy;

    @ApiModelProperty(value = "公益金 单位金额")
    private Integer unitFund;

    @ApiModelProperty(value = "公益金 说明")
    private String fundDes;

    @ApiModelProperty(value = "排行榜 说明")
    private String rankDes;

    public String getRankDes() {
        return rankDes;
    }

    public void setRankDes(String rankDes) {
        this.rankDes = rankDes;
    }

    public String getFundDes() {
        return fundDes;
    }

    public void setFundDes(String fundDes) {
        this.fundDes = fundDes;
    }

    public Integer getUnitFundEnergy() {
        return unitFundEnergy;
    }

    public void setUnitFundEnergy(Integer unitFundEnergy) {
        this.unitFundEnergy = unitFundEnergy;
    }

    public Integer getUnitFund() {
        return unitFund;
    }

    public void setUnitFund(Integer unitFund) {
        this.unitFund = unitFund;
    }


    public Integer getSaplingEnergy() {
        return saplingEnergy;
    }

    public void setSaplingEnergy(Integer saplingEnergy) {
        this.saplingEnergy = saplingEnergy;
    }

    public Integer getTreeEnergy() {
        return treeEnergy;
    }

    public void setTreeEnergy(Integer treeEnergy) {
        this.treeEnergy = treeEnergy;
    }

    public Integer getEnergyLife() {
        return energyLife;
    }

    public void setEnergyLife(Integer energyLife) {
        this.energyLife = energyLife;
    }

    public Integer getExpirationReminder() {
        return expirationReminder;
    }

    public void setExpirationReminder(Integer expirationReminder) {
        this.expirationReminder = expirationReminder;
    }

    public Integer getTaskActiveReminder() {
        return taskActiveReminder;
    }

    public void setTaskActiveReminder(Integer taskActiveReminder) {
        this.taskActiveReminder = taskActiveReminder;
    }

    public Integer getUnitBonus() {
        return unitBonus;
    }

    public void setUnitBonus(Integer unitBonus) {
        this.unitBonus = unitBonus;
    }

    public Integer getUnitEnergy() {
        return unitEnergy;
    }

    public void setUnitEnergy(Integer unitEnergy) {
        this.unitEnergy = unitEnergy;
    }

    public Integer getSaplingRedemption() {
        return saplingRedemption;
    }

    public void setSaplingRedemption(Integer saplingRedemption) {
        this.saplingRedemption = saplingRedemption;
    }
}
