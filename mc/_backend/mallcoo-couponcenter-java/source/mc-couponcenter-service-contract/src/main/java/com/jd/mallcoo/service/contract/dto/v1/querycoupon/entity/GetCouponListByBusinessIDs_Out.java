package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 根据事务ID集合获取对应的卡券集合 实体
 */
@ApiModel("根据事务ID集合获取对应的卡券集合 实体")
public class GetCouponListByBusinessIDs_Out {

    @ApiModelProperty(value = "券ID", required = false, notes = "废弃，改成使用CouponID")
    private long CVIID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CouponRuleID;

    @ApiModelProperty(value = "券模板编号", required = false)
    private String CouponRuleNo;

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "券类型", required = false, notes = "CardVoucherType")
    private int Type;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false, notes = "UseCouponState")
    private int UseState;

    @ApiModelProperty(value = "卡券状态", required = false, notes = "State")
    private int State;

    @ApiModelProperty(value = "券码展示类型（二维码、条形码、……）", required = false, notes = "CouponShowType")
    private int ShowType;

    @ApiModelProperty(value = "卡券展示码（相对地址，需要自己加上 “m-t.mallcoo.cn/a/home/service/”（示例） 拼接后使用）", required = false)
    private String CodeUrl;

    @ApiModelProperty(value = "券有效期描述", required = false)
    private String ValidityPeriodDesc;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    public long getCVIID() {
        return CVIID;
    }

    public void setCVIID(long CVIID) {
        this.CVIID = CVIID;
    }

    public long getCouponRuleID() {
        return CouponRuleID;
    }

    public void setCouponRuleID(long couponRuleID) {
        CouponRuleID = couponRuleID;
    }

    public String getCouponRuleNo() {
        return CouponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        CouponRuleNo = couponRuleNo;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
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

    public int getShowType() {
        return ShowType;
    }

    public void setShowType(int showType) {
        ShowType = showType;
    }

    public String getCodeUrl() {
        return CodeUrl;
    }

    public void setCodeUrl(String codeUrl) {
        CodeUrl = codeUrl;
    }

    public String getValidityPeriodDesc() {
        return ValidityPeriodDesc;
    }

    public void setValidityPeriodDesc(String validityPeriodDesc) {
        ValidityPeriodDesc = validityPeriodDesc;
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
}
