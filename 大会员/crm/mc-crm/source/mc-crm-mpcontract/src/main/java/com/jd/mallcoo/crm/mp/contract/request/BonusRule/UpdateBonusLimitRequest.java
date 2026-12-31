package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * 编辑积分上限规则配置接口入参
 *
 * @author gelian
 * @date 2020/9/7 11:40
 */
@ApiModel(value = "编辑积分上限规则配置接口入参")
public class UpdateBonusLimitRequest {

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    public BigDecimal BonusSum;

    public Integer BonusSumLimit;

    public BigDecimal Cost;

    public BigDecimal CostPer;

    public Integer CostLimit;

    public Integer CostPerLimit;

    public Integer CostPerLimitMonth;

    public BigDecimal CostPerLimitMonthBonus;

    public BigDecimal Manual;

    public BigDecimal ManualPer;

    public Integer ManualLimit;

    public Integer ManualPerLimit;

    public Integer ManualPerLimitMonth;

    public BigDecimal ManualPerLimitMonthBonus;

    public BigDecimal NewUser;

    public BigDecimal NewUserPer;

    public Integer NewUserLimit;

    public Integer NewUserPerLimit;

    public Integer NewUserPerLimitMonth;

    public BigDecimal NewUserPerLimitMonthBonus;

    public BigDecimal SignIn;

    public BigDecimal SignInPer;

    public Integer SignInLimit;

    public Integer SignInPerLimit;

    public Integer SignInPerLimitMonth;

    public BigDecimal SignInPerLimitMonthBonus;

    public BigDecimal PersonInfo;

    public BigDecimal PersonInfoPer;

    public Integer PersonInfoLimit;

    public Integer PersonInfoPerLimit;

    public Integer PersonInfoPerLimitMonth;

    public BigDecimal PersonInfoPerLimitMonthBonus;

    public BigDecimal Lottery;

    public BigDecimal LotteryPer;

    public Integer LotteryLimit;

    public Integer LotteryPerLimit;

    public Integer LotteryPerLimitMonth;

    public BigDecimal LotteryPerLimitMonthBonus;

    public BigDecimal ShopCost;

    public BigDecimal ShopCostPer;

    public Integer ShopCostLimit;

    public Integer ShopCostPerLimit;

    public Integer ShopCostPerLimitMonth;

    public BigDecimal ShopCostPerLimitMonthBonus;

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

    public Integer getBonusSumLimit() {
        return BonusSumLimit;
    }

    public void setBonusSumLimit(Integer bonusSumLimit) {
        BonusSumLimit = bonusSumLimit;
    }

    public Integer getCostLimit() {
        return CostLimit;
    }

    public void setCostLimit(Integer costLimit) {
        CostLimit = costLimit;
    }

    public Integer getCostPerLimit() {
        return CostPerLimit;
    }

    public void setCostPerLimit(Integer costPerLimit) {
        CostPerLimit = costPerLimit;
    }

    public Integer getManualLimit() {
        return ManualLimit;
    }

    public void setManualLimit(Integer manualLimit) {
        ManualLimit = manualLimit;
    }

    public Integer getManualPerLimit() {
        return ManualPerLimit;
    }

    public void setManualPerLimit(Integer manualPerLimit) {
        ManualPerLimit = manualPerLimit;
    }

    public Integer getManualPerLimitMonth() {
        return ManualPerLimitMonth;
    }

    public void setManualPerLimitMonth(Integer manualPerLimitMonth) {
        ManualPerLimitMonth = manualPerLimitMonth;
    }

    public Integer getNewUserLimit() {
        return NewUserLimit;
    }

    public void setNewUserLimit(Integer newUserLimit) {
        NewUserLimit = newUserLimit;
    }

    public Integer getNewUserPerLimit() {
        return NewUserPerLimit;
    }

    public void setNewUserPerLimit(Integer newUserPerLimit) {
        NewUserPerLimit = newUserPerLimit;
    }

    public Integer getNewUserPerLimitMonth() {
        return NewUserPerLimitMonth;
    }

    public void setNewUserPerLimitMonth(Integer newUserPerLimitMonth) {
        NewUserPerLimitMonth = newUserPerLimitMonth;
    }

    public Integer getSignInLimit() {
        return SignInLimit;
    }

    public void setSignInLimit(Integer signInLimit) {
        SignInLimit = signInLimit;
    }

    public Integer getSignInPerLimit() {
        return SignInPerLimit;
    }

    public void setSignInPerLimit(Integer signInPerLimit) {
        SignInPerLimit = signInPerLimit;
    }

    public Integer getSignInPerLimitMonth() {
        return SignInPerLimitMonth;
    }

    public void setSignInPerLimitMonth(Integer signInPerLimitMonth) {
        SignInPerLimitMonth = signInPerLimitMonth;
    }

    public Integer getPersonInfoLimit() {
        return PersonInfoLimit;
    }

    public void setPersonInfoLimit(Integer personInfoLimit) {
        PersonInfoLimit = personInfoLimit;
    }

    public Integer getPersonInfoPerLimit() {
        return PersonInfoPerLimit;
    }

    public void setPersonInfoPerLimit(Integer personInfoPerLimit) {
        PersonInfoPerLimit = personInfoPerLimit;
    }

    public Integer getPersonInfoPerLimitMonth() {
        return PersonInfoPerLimitMonth;
    }

    public void setPersonInfoPerLimitMonth(Integer personInfoPerLimitMonth) {
        PersonInfoPerLimitMonth = personInfoPerLimitMonth;
    }

    public Integer getLotteryLimit() {
        return LotteryLimit;
    }

    public void setLotteryLimit(Integer lotteryLimit) {
        LotteryLimit = lotteryLimit;
    }

    public Integer getLotteryPerLimit() {
        return LotteryPerLimit;
    }

    public void setLotteryPerLimit(Integer lotteryPerLimit) {
        LotteryPerLimit = lotteryPerLimit;
    }

    public Integer getLotteryPerLimitMonth() {
        return LotteryPerLimitMonth;
    }

    public void setLotteryPerLimitMonth(Integer lotteryPerLimitMonth) {
        LotteryPerLimitMonth = lotteryPerLimitMonth;
    }

    public BigDecimal getShopCost() {
        return ShopCost;
    }

    public void setShopCost(BigDecimal shopCost) {
        ShopCost = shopCost;
    }

    public Integer getShopCostLimit() {
        return ShopCostLimit;
    }

    public void setShopCostLimit(Integer shopCostLimit) {
        ShopCostLimit = shopCostLimit;
    }

    public Integer getShopCostPerLimit() {
        return ShopCostPerLimit;
    }

    public void setShopCostPerLimit(Integer shopCostPerLimit) {
        ShopCostPerLimit = shopCostPerLimit;
    }

    public Integer getShopCostPerLimitMonth() {
        return ShopCostPerLimitMonth;
    }

    public void setShopCostPerLimitMonth(Integer shopCostPerLimitMonth) {
        ShopCostPerLimitMonth = shopCostPerLimitMonth;
    }

    public BigDecimal getShopCostPer() {
        return ShopCostPer;
    }

    public void setShopCostPer(BigDecimal shopCostPer) {
        ShopCostPer = shopCostPer;
    }

    public BigDecimal getShopCostPerLimitMonthBonus() {
        return ShopCostPerLimitMonthBonus;
    }

    public void setShopCostPerLimitMonthBonus(BigDecimal shopCostPerLimitMonthBonus) {
        ShopCostPerLimitMonthBonus = shopCostPerLimitMonthBonus;
    }

    public BigDecimal getBonusSum() {
        return BonusSum;
    }

    public void setBonusSum(BigDecimal bonusSum) {
        BonusSum = bonusSum;
    }

    public BigDecimal getCost() {
        return Cost;
    }

    public void setCost(BigDecimal cost) {
        Cost = cost;
    }

    public BigDecimal getCostPer() {
        return CostPer;
    }

    public void setCostPer(BigDecimal costPer) {
        CostPer = costPer;
    }

    public Integer getCostPerLimitMonth() {
        return CostPerLimitMonth;
    }

    public void setCostPerLimitMonth(Integer costPerLimitMonth) {
        CostPerLimitMonth = costPerLimitMonth;
    }

    public BigDecimal getCostPerLimitMonthBonus() {
        return CostPerLimitMonthBonus;
    }

    public void setCostPerLimitMonthBonus(BigDecimal costPerLimitMonthBonus) {
        CostPerLimitMonthBonus = costPerLimitMonthBonus;
    }

    public BigDecimal getManualPerLimitMonthBonus() {
        return ManualPerLimitMonthBonus;
    }

    public void setManualPerLimitMonthBonus(BigDecimal manualPerLimitMonthBonus) {
        ManualPerLimitMonthBonus = manualPerLimitMonthBonus;
    }

    public BigDecimal getManualPer() {
        return ManualPer;
    }

    public void setManualPer(BigDecimal manualPer) {
        ManualPer = manualPer;
    }

    public BigDecimal getManual() {
        return Manual;
    }

    public void setManual(BigDecimal manual) {
        Manual = manual;
    }

    public BigDecimal getSignIn() {
        return SignIn;
    }

    public void setSignIn(BigDecimal signIn) {
        SignIn = signIn;
    }

    public BigDecimal getSignInPer() {
        return SignInPer;
    }

    public void setSignInPer(BigDecimal signInPer) {
        SignInPer = signInPer;
    }

    public BigDecimal getSignInPerLimitMonthBonus() {
        return SignInPerLimitMonthBonus;
    }

    public void setSignInPerLimitMonthBonus(BigDecimal signInPerLimitMonthBonus) {
        SignInPerLimitMonthBonus = signInPerLimitMonthBonus;
    }

    public BigDecimal getNewUser() {
        return NewUser;
    }

    public void setNewUser(BigDecimal newUser) {
        NewUser = newUser;
    }

    public BigDecimal getNewUserPer() {
        return NewUserPer;
    }

    public void setNewUserPer(BigDecimal newUserPer) {
        NewUserPer = newUserPer;
    }

    public BigDecimal getNewUserPerLimitMonthBonus() {
        return NewUserPerLimitMonthBonus;
    }

    public void setNewUserPerLimitMonthBonus(BigDecimal newUserPerLimitMonthBonus) {
        NewUserPerLimitMonthBonus = newUserPerLimitMonthBonus;
    }

    public BigDecimal getPersonInfoPer() {
        return PersonInfoPer;
    }

    public void setPersonInfoPer(BigDecimal personInfoPer) {
        PersonInfoPer = personInfoPer;
    }

    public BigDecimal getPersonInfo() {
        return PersonInfo;
    }

    public void setPersonInfo(BigDecimal personInfo) {
        PersonInfo = personInfo;
    }

    public BigDecimal getPersonInfoPerLimitMonthBonus() {
        return PersonInfoPerLimitMonthBonus;
    }

    public void setPersonInfoPerLimitMonthBonus(BigDecimal personInfoPerLimitMonthBonus) {
        PersonInfoPerLimitMonthBonus = personInfoPerLimitMonthBonus;
    }

    public BigDecimal getLottery() {
        return Lottery;
    }

    public void setLottery(BigDecimal lottery) {
        Lottery = lottery;
    }

    public BigDecimal getLotteryPer() {
        return LotteryPer;
    }

    public void setLotteryPer(BigDecimal lotteryPer) {
        LotteryPer = lotteryPer;
    }

    public BigDecimal getLotteryPerLimitMonthBonus() {
        return LotteryPerLimitMonthBonus;
    }

    public void setLotteryPerLimitMonthBonus(BigDecimal lotteryPerLimitMonthBonus) {
        LotteryPerLimitMonthBonus = lotteryPerLimitMonthBonus;
    }
}
