package com.jdd.mallcoo.risk.control.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * @author yuanchengman
 * @date 2020-12-08
 */
@ApiModel
public class BonusLimitUpdateRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    @ApiModelProperty(value = "全部-项目每天积分上限")
    private BigDecimal bonusSum;

    @ApiModelProperty(value = "全部-项目每天次数上限")
    private Integer bonusSumLimit;

    @ApiModelProperty(value = "消费积分（全部商户）-项目每天积分上限")
    private BigDecimal cost;

    @ApiModelProperty(value = "消费积分（全部商户）-每人每天积分上限")
    private BigDecimal costPer;

    @ApiModelProperty(value = "消费积分（全部商户）-每天次数上限")
    private Integer costLimit;

    @ApiModelProperty(value = "消费积分（全部商户）-每人每天次数上限")
    private Integer costPerLimit;

    @ApiModelProperty(value = "消费积分（全部商户）-每人每月次数上限")
    private Integer costPerLimitMonth;

    @ApiModelProperty(value = "消费积分（全部商户）-每人每月积分上限")
    private BigDecimal costPerLimitMonthBonus;

    @ApiModelProperty(value = "手动调整-项目每天积分上限")
    private BigDecimal manual;

    @ApiModelProperty(value = "手动调整-每人每天积分上限")
    private BigDecimal manualPer;

    @ApiModelProperty(value = "手动调整-每天次数上限")
    private Integer manualLimit;

    @ApiModelProperty(value = "手动调整-每人每天次数上限")
    private Integer manualPerLimit;

    @ApiModelProperty(value = "手动调整-每人每月次数上限")
    private Integer manualPerLimitMonth;

    @ApiModelProperty(value = "手动调整-每人每月积分上限")
    private BigDecimal manualPerLimitMonthBonus;

    @ApiModelProperty(value = "新用户奖励积分-项目每天积分上限")
    private BigDecimal newUser;

    @ApiModelProperty(value = "新用户奖励积分-每人每天积分上限")
    private BigDecimal newUserPer;

    @ApiModelProperty(value = "新用户奖励积分-每天次数上限")
    private Integer newUserLimit;

    @ApiModelProperty(value = "新用户奖励积分-每人每天次数上限")
    private Integer newUserPerLimit;

    @ApiModelProperty(value = "新用户奖励积分-每人每月次数上限")
    private Integer newUserPerLimitMonth;

    @ApiModelProperty(value = "新用户奖励积分-每人每月积分上限")
    private BigDecimal newUserPerLimitMonthBonus;

    @ApiModelProperty(value = "签到发放积分-项目每天积分上限")
    private BigDecimal signIn;

    @ApiModelProperty(value = "签到发放积分-每人每天积分上限")
    private BigDecimal signInPer;

    @ApiModelProperty(value = "签到发放积分-每天次数上限")
    private Integer signInLimit;

    @ApiModelProperty(value = "签到发放积分-每人每天次数上限")
    private Integer signInPerLimit;

    @ApiModelProperty(value = "签到发放积分-每人每月次数上限")
    private Integer signInPerLimitMonth;

    @ApiModelProperty(value = "签到发放积分-每人每月积分上限")
    private BigDecimal signInPerLimitMonthBonus;

    @ApiModelProperty(value = "完善个人资料-项目每天积分上限")
    private BigDecimal personInfo;

    @ApiModelProperty(value = "完善个人资料-每人每天积分上限")
    private BigDecimal personInfoPer;

    @ApiModelProperty(value = "完善个人资料-每天次数上限")
    private Integer personInfoLimit;

    @ApiModelProperty(value = "完善个人资料-每人每天次数上限")
    private Integer personInfoPerLimit;

    @ApiModelProperty(value = "完善个人资料-每人每月次数上限")
    private Integer personInfoPerLimitMonth;

    @ApiModelProperty(value = "完善个人资料-每人每月积分上限")
    private BigDecimal personInfoPerLimitMonthBonus;

    @ApiModelProperty(value = "抽奖发放积分-项目每天积分上限")
    private BigDecimal lottery;

    @ApiModelProperty(value = "抽奖发放积分-每人每天积分上限")
    private BigDecimal lotteryPer;

    @ApiModelProperty(value = "抽奖发放积分-每天次数上限")
    private Integer lotteryLimit;

    @ApiModelProperty(value = "抽奖发放积分-每人每天次数上限")
    private Integer lotteryPerLimit;

    @ApiModelProperty(value = "抽奖发放积分-每人每月次数上限")
    private Integer lotteryPerLimitMonth;

    @ApiModelProperty(value = "抽奖发放积分-每人每月积分上限")
    private BigDecimal lotteryPerLimitMonthBonus;

    @ApiModelProperty(value = "消费积分（单个商户）-项目每天积分上限")
    private BigDecimal shopCost;

    @ApiModelProperty(value = "消费积分（单个商户）-每人每天积分上限")
    private BigDecimal shopCostPer;

    @ApiModelProperty(value = "消费积分（单个商户）-每天次数上限")
    private Integer shopCostLimit;

    @ApiModelProperty(value = "消费积分（单个商户）-每人每天次数上限")
    private Integer shopCostPerLimit;

    @ApiModelProperty(value = "消费积分（单个商户）-每人每月次数上限")
    private Integer shopCostPerLimitMonth;

    @ApiModelProperty(value = "消费积分（单个商户）-每人每月积分上限")
    private BigDecimal shopCostPerLimitMonthBonus;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public BigDecimal getBonusSum() {
        return bonusSum;
    }

    public void setBonusSum(BigDecimal bonusSum) {
        this.bonusSum = bonusSum;
    }

    public Integer getBonusSumLimit() {
        return bonusSumLimit;
    }

    public void setBonusSumLimit(Integer bonusSumLimit) {
        this.bonusSumLimit = bonusSumLimit;
    }

    public BigDecimal getCost() {
        return cost;
    }

    public void setCost(BigDecimal cost) {
        this.cost = cost;
    }

    public BigDecimal getCostPer() {
        return costPer;
    }

    public void setCostPer(BigDecimal costPer) {
        this.costPer = costPer;
    }

    public Integer getCostLimit() {
        return costLimit;
    }

    public void setCostLimit(Integer costLimit) {
        this.costLimit = costLimit;
    }

    public Integer getCostPerLimit() {
        return costPerLimit;
    }

    public void setCostPerLimit(Integer costPerLimit) {
        this.costPerLimit = costPerLimit;
    }

    public Integer getCostPerLimitMonth() {
        return costPerLimitMonth;
    }

    public void setCostPerLimitMonth(Integer costPerLimitMonth) {
        this.costPerLimitMonth = costPerLimitMonth;
    }

    public BigDecimal getCostPerLimitMonthBonus() {
        return costPerLimitMonthBonus;
    }

    public void setCostPerLimitMonthBonus(BigDecimal costPerLimitMonthBonus) {
        this.costPerLimitMonthBonus = costPerLimitMonthBonus;
    }

    public BigDecimal getManual() {
        return manual;
    }

    public void setManual(BigDecimal manual) {
        this.manual = manual;
    }

    public BigDecimal getManualPer() {
        return manualPer;
    }

    public void setManualPer(BigDecimal manualPer) {
        this.manualPer = manualPer;
    }

    public Integer getManualLimit() {
        return manualLimit;
    }

    public void setManualLimit(Integer manualLimit) {
        this.manualLimit = manualLimit;
    }

    public Integer getManualPerLimit() {
        return manualPerLimit;
    }

    public void setManualPerLimit(Integer manualPerLimit) {
        this.manualPerLimit = manualPerLimit;
    }

    public Integer getManualPerLimitMonth() {
        return manualPerLimitMonth;
    }

    public void setManualPerLimitMonth(Integer manualPerLimitMonth) {
        this.manualPerLimitMonth = manualPerLimitMonth;
    }

    public BigDecimal getManualPerLimitMonthBonus() {
        return manualPerLimitMonthBonus;
    }

    public void setManualPerLimitMonthBonus(BigDecimal manualPerLimitMonthBonus) {
        this.manualPerLimitMonthBonus = manualPerLimitMonthBonus;
    }

    public BigDecimal getNewUser() {
        return newUser;
    }

    public void setNewUser(BigDecimal newUser) {
        this.newUser = newUser;
    }

    public BigDecimal getNewUserPer() {
        return newUserPer;
    }

    public void setNewUserPer(BigDecimal newUserPer) {
        this.newUserPer = newUserPer;
    }

    public Integer getNewUserLimit() {
        return newUserLimit;
    }

    public void setNewUserLimit(Integer newUserLimit) {
        this.newUserLimit = newUserLimit;
    }

    public Integer getNewUserPerLimit() {
        return newUserPerLimit;
    }

    public void setNewUserPerLimit(Integer newUserPerLimit) {
        this.newUserPerLimit = newUserPerLimit;
    }

    public Integer getNewUserPerLimitMonth() {
        return newUserPerLimitMonth;
    }

    public void setNewUserPerLimitMonth(Integer newUserPerLimitMonth) {
        this.newUserPerLimitMonth = newUserPerLimitMonth;
    }

    public BigDecimal getNewUserPerLimitMonthBonus() {
        return newUserPerLimitMonthBonus;
    }

    public void setNewUserPerLimitMonthBonus(BigDecimal newUserPerLimitMonthBonus) {
        this.newUserPerLimitMonthBonus = newUserPerLimitMonthBonus;
    }

    public BigDecimal getSignIn() {
        return signIn;
    }

    public void setSignIn(BigDecimal signIn) {
        this.signIn = signIn;
    }

    public BigDecimal getSignInPer() {
        return signInPer;
    }

    public void setSignInPer(BigDecimal signInPer) {
        this.signInPer = signInPer;
    }

    public Integer getSignInLimit() {
        return signInLimit;
    }

    public void setSignInLimit(Integer signInLimit) {
        this.signInLimit = signInLimit;
    }

    public Integer getSignInPerLimit() {
        return signInPerLimit;
    }

    public void setSignInPerLimit(Integer signInPerLimit) {
        this.signInPerLimit = signInPerLimit;
    }

    public Integer getSignInPerLimitMonth() {
        return signInPerLimitMonth;
    }

    public void setSignInPerLimitMonth(Integer signInPerLimitMonth) {
        this.signInPerLimitMonth = signInPerLimitMonth;
    }

    public BigDecimal getSignInPerLimitMonthBonus() {
        return signInPerLimitMonthBonus;
    }

    public void setSignInPerLimitMonthBonus(BigDecimal signInPerLimitMonthBonus) {
        this.signInPerLimitMonthBonus = signInPerLimitMonthBonus;
    }

    public BigDecimal getPersonInfo() {
        return personInfo;
    }

    public void setPersonInfo(BigDecimal personInfo) {
        this.personInfo = personInfo;
    }

    public BigDecimal getPersonInfoPer() {
        return personInfoPer;
    }

    public void setPersonInfoPer(BigDecimal personInfoPer) {
        this.personInfoPer = personInfoPer;
    }

    public Integer getPersonInfoLimit() {
        return personInfoLimit;
    }

    public void setPersonInfoLimit(Integer personInfoLimit) {
        this.personInfoLimit = personInfoLimit;
    }

    public Integer getPersonInfoPerLimit() {
        return personInfoPerLimit;
    }

    public void setPersonInfoPerLimit(Integer personInfoPerLimit) {
        this.personInfoPerLimit = personInfoPerLimit;
    }

    public Integer getPersonInfoPerLimitMonth() {
        return personInfoPerLimitMonth;
    }

    public void setPersonInfoPerLimitMonth(Integer personInfoPerLimitMonth) {
        this.personInfoPerLimitMonth = personInfoPerLimitMonth;
    }

    public BigDecimal getPersonInfoPerLimitMonthBonus() {
        return personInfoPerLimitMonthBonus;
    }

    public void setPersonInfoPerLimitMonthBonus(BigDecimal personInfoPerLimitMonthBonus) {
        this.personInfoPerLimitMonthBonus = personInfoPerLimitMonthBonus;
    }

    public BigDecimal getLottery() {
        return lottery;
    }

    public void setLottery(BigDecimal lottery) {
        this.lottery = lottery;
    }

    public BigDecimal getLotteryPer() {
        return lotteryPer;
    }

    public void setLotteryPer(BigDecimal lotteryPer) {
        this.lotteryPer = lotteryPer;
    }

    public Integer getLotteryLimit() {
        return lotteryLimit;
    }

    public void setLotteryLimit(Integer lotteryLimit) {
        this.lotteryLimit = lotteryLimit;
    }

    public Integer getLotteryPerLimit() {
        return lotteryPerLimit;
    }

    public void setLotteryPerLimit(Integer lotteryPerLimit) {
        this.lotteryPerLimit = lotteryPerLimit;
    }

    public Integer getLotteryPerLimitMonth() {
        return lotteryPerLimitMonth;
    }

    public void setLotteryPerLimitMonth(Integer lotteryPerLimitMonth) {
        this.lotteryPerLimitMonth = lotteryPerLimitMonth;
    }

    public BigDecimal getLotteryPerLimitMonthBonus() {
        return lotteryPerLimitMonthBonus;
    }

    public void setLotteryPerLimitMonthBonus(BigDecimal lotteryPerLimitMonthBonus) {
        this.lotteryPerLimitMonthBonus = lotteryPerLimitMonthBonus;
    }

    public BigDecimal getShopCost() {
        return shopCost;
    }

    public void setShopCost(BigDecimal shopCost) {
        this.shopCost = shopCost;
    }

    public BigDecimal getShopCostPer() {
        return shopCostPer;
    }

    public void setShopCostPer(BigDecimal shopCostPer) {
        this.shopCostPer = shopCostPer;
    }

    public Integer getShopCostLimit() {
        return shopCostLimit;
    }

    public void setShopCostLimit(Integer shopCostLimit) {
        this.shopCostLimit = shopCostLimit;
    }

    public Integer getShopCostPerLimit() {
        return shopCostPerLimit;
    }

    public void setShopCostPerLimit(Integer shopCostPerLimit) {
        this.shopCostPerLimit = shopCostPerLimit;
    }

    public Integer getShopCostPerLimitMonth() {
        return shopCostPerLimitMonth;
    }

    public void setShopCostPerLimitMonth(Integer shopCostPerLimitMonth) {
        this.shopCostPerLimitMonth = shopCostPerLimitMonth;
    }

    public BigDecimal getShopCostPerLimitMonthBonus() {
        return shopCostPerLimitMonthBonus;
    }

    public void setShopCostPerLimitMonthBonus(BigDecimal shopCostPerLimitMonthBonus) {
        this.shopCostPerLimitMonthBonus = shopCostPerLimitMonthBonus;
    }
}
