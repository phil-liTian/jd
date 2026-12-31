package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 根据事务ID集合获取对应的卡券集合 实体
 */
public class GetCouponListByBusinessIDsOut {

    @Schema(description = "券ID")
    @Deprecated
    @JsonProperty("CVIID")
    private long cviid;

    @Schema(description = "券模板ID")
    @JsonProperty("CouponRuleID")
    private long couponRuleId;

    @Schema(description = "券模板编号")
    @JsonProperty("CouponRuleNo")
    private String couponRuleNo;

    @Schema(description = "券ID")
    @JsonProperty("CouponID")
    private long couponId;

    @Schema(description = "券名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "券码")
    @JsonProperty("VCode")
    private String vCode;

    @Schema(description = "券类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "使用状态（单券状态）")
    @JsonProperty("UseState")
    private Integer useState;

    @Schema(description = "卡券状态")
    @JsonProperty("State")
    private Integer state;

    @Schema(description = "券码展示类型（二维码、条形码、……）")
    @JsonProperty("ShowType")
    private Integer showType;

    @Schema(description = "卡券展示码（相对地址，需要自己加上 \"m-t.mallcoo.cn/a/home/service/\"（示例） 拼接后使用）")
    @JsonProperty("CodeUrl")
    private String codeUrl;

    @Schema(description = "券有效期描述")
    @JsonProperty("ValidityPeriodDesc")
    private String validityPeriodDesc;

    @Schema(description = "启用时间")
    @JsonProperty("EnableTime")
    private LocalDateTime enableTime;

    @Schema(description = "过期时间")
    @JsonProperty("OverdueTime")
    private LocalDateTime overdueTime;

    public long getCviid() {
        return cviid;
    }

    public void setCviid(long cviid) {
        this.cviid = cviid;
    }

    public long getCouponRuleId() {
        return couponRuleId;
    }

    public void setCouponRuleId(long couponRuleId) {
        this.couponRuleId = couponRuleId;
    }

    public String getCouponRuleNo() {
        return couponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        this.couponRuleNo = couponRuleNo;
    }

    public long getCouponId() {
        return couponId;
    }

    public void setCouponId(long couponId) {
        this.couponId = couponId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getUseState() {
        return useState;
    }

    public void setUseState(Integer useState) {
        this.useState = useState;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public Integer getShowType() {
        return showType;
    }

    public void setShowType(Integer showType) {
        this.showType = showType;
    }

    public String getCodeUrl() {
        return codeUrl;
    }

    public void setCodeUrl(String codeUrl) {
        this.codeUrl = codeUrl;
    }

    public String getValidityPeriodDesc() {
        return validityPeriodDesc;
    }

    public void setValidityPeriodDesc(String validityPeriodDesc) {
        this.validityPeriodDesc = validityPeriodDesc;
    }

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.overdueTime = overdueTime;
    }
}