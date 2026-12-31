package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 券基本信息entity
 */
@ApiModel("券基本信息entity")
public class GetInfoGroupCoupon_Out {

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "事务ID【三级渠道ID】", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "服务器时间", required = false)
    private LocalDateTime ServerTime;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "券有效期描述", required = false)
    private String ValidityPeriod;

    @ApiModelProperty(value = "接近过期的描述", required = false)
    private String ValidityPeriodNear;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false, notes = "UseCouponState")
    private int UseState;

    @ApiModelProperty(value = "状态", required = false, notes = "State")
    private int State;

    @ApiModelProperty(value = "跳转按钮", required = false)
    private JumpButtonDto JumpButton;

    @ApiModelProperty(value = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "可用时段描述", required = false)
    private String PartTimeDesc;

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
    }

    public LocalDateTime getServerTime() {
        return ServerTime;
    }

    public void setServerTime(LocalDateTime serverTime) {
        ServerTime = serverTime;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        EnableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return OverdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        OverdueTime = overdueTime;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        OperatorTime = operatorTime;
    }

    public String getValidityPeriod() {
        return ValidityPeriod;
    }

    public void setValidityPeriod(String validityPeriod) {
        ValidityPeriod = validityPeriod;
    }

    public String getValidityPeriodNear() {
        return ValidityPeriodNear;
    }

    public void setValidityPeriodNear(String validityPeriodNear) {
        ValidityPeriodNear = validityPeriodNear;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public int getState() {
        return State;
    }

    public void setState(int state) {
        State = state;
    }

    public JumpButtonDto getJumpButton() {
        return JumpButton;
    }

    public void setJumpButton(JumpButtonDto jumpButton) {
        JumpButton = jumpButton;
    }

    public List<Integer> getPartTimeList() {
        return PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        PartTimeList = partTimeList;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
    }

    public String getPartTimeDesc() {
        return PartTimeDesc;
    }

    public void setPartTimeDesc(String partTimeDesc) {
        PartTimeDesc = partTimeDesc;
    }
}
