package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 检查Vcode，返回对象实体
 */
@ApiModel("检查Vcode，返回对象实体")
public class CouponInfo_CheckVCode {

    @ApiModelProperty(value = "卡券ID", required = false)
    private long ID;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "验证码", required = false)
    private String VCode;

    @ApiModelProperty(value = "用户昵称", required = false)
    private String NickName;

    @ApiModelProperty(value = "核销人", required = false)
    private String OperatorName;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "当前是否可用", required = false)
    private boolean CurrentState;

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState枚举）", required = false)
    private int UseState;

    @ApiModelProperty(value = "领取状态（ReceiveState枚举）", required = false)
    private int ReceiveState;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "状态（State枚举）", required = false)
    private int State;

    @ApiModelProperty(value = "单张补贴【元】", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "是否支持优惠金额补差", required = false)
    private boolean IsCompensation;

    @ApiModelProperty(value = "是否开启按补贴比例配置补差", required = false)
    private boolean IsCompenScale;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "抵用金额(元)【停车券】", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)【停车券】", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "用户手机号", required = false)
    private String Mobile;

    @ApiModelProperty(value = "用户UID", required = false)
    private long UserID;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String NickName) {
        this.NickName = NickName;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String OperatorName) {
        this.OperatorName = OperatorName;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime OperatorTime) {
        this.OperatorTime = OperatorTime;
    }

    public boolean getCurrentState() {
        return CurrentState;
    }

    public void setCurrentState(boolean CurrentState) {
        this.CurrentState = CurrentState;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int UseState) {
        this.UseState = UseState;
    }

    public int getReceiveState() {
        return ReceiveState;
    }

    public void setReceiveState(int ReceiveState) {
        this.ReceiveState = ReceiveState;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime EnableTime) {
        this.EnableTime = EnableTime;
    }

    public LocalDateTime getOverdueTime() {
        return OverdueTime;
    }

    public void setOverdueTime(LocalDateTime OverdueTime) {
        this.OverdueTime = OverdueTime;
    }

    public int getState() {
        return State;
    }

    public void setState(int State) {
        this.State = State;
    }

    public double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(double Subsidy) {
        this.Subsidy = Subsidy;
    }

    public boolean getIsCompensation() {
        return IsCompensation;
    }

    public void setIsCompensation(boolean IsCompensation) {
        this.IsCompensation = IsCompensation;
    }

    public boolean getIsCompenScale() {
        return IsCompenScale;
    }

    public void setIsCompenScale(boolean IsCompenScale) {
        this.IsCompenScale = IsCompenScale;
    }

    public Double getReduceMoney() {
        return ReduceMoney;
    }

    public void setReduceMoney(Double ReduceMoney) {
        this.ReduceMoney = ReduceMoney;
    }

    public Double getDeductible() {
        return Deductible;
    }

    public void setDeductible(Double Deductible) {
        this.Deductible = Deductible;
    }

    public Double getDiscountAmount() {
        return DiscountAmount;
    }

    public void setDiscountAmount(Double DiscountAmount) {
        this.DiscountAmount = DiscountAmount;
    }

    public double getInsteadMoney() {
        return InsteadMoney;
    }

    public void setInsteadMoney(double InsteadMoney) {
        this.InsteadMoney = InsteadMoney;
    }

    public long getInsteadTime() {
        return InsteadTime;
    }

    public void setInsteadTime(long InsteadTime) {
        this.InsteadTime = InsteadTime;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String Mobile) {
        this.Mobile = Mobile;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public CouponInfo_CheckVCode() {
    }
}
