package com.jd.mallcoo.tuan.service.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 券冻结/解冻 接口入参
 */
public class FreezeAndThawParam {

    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "用户ID【选填（填则查询此用户下的，不填则不分用户）】")
    @JsonProperty("UserID")
    private long userId;

    @Schema(description = "事务ID【二者选其一】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）")
    @JsonProperty("BussinessID")
    private String bussinessId;

    @Schema(description = "券ID【二者选其一】（此字段优先级最高，一旦有值则只使用此字段并且忽略【事物ID】字段，请谨慎操作）")
    @JsonProperty("CouponID")
    private long couponId;

    @Schema(description = "是否冻结【必填】（true：冻结 false：解冻[恢复正常]）")
    @JsonProperty("IsFreeze")
    private boolean isFreeze;

    @Schema(description = "变更渠道【必填】")
    @JsonProperty("ChangeChannel")
    private Integer changeChannel;

    @Schema(description = "变更平台【必填】")
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;

    @Schema(description = "变更人ID【必填】（如果是系统操作这里填写【1】）")
    @JsonProperty("ChangePeopleID")
    private long changePeopleId;

    @Schema(description = "变更人【必填】（如果是系统操作这里填写【团购系统、券系统...】）")
    @JsonProperty("ChangePeople")
    private String changePeople;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getBussinessId() {
        return bussinessId;
    }

    public void setBussinessId(String bussinessId) {
        this.bussinessId = bussinessId;
    }

    public long getCouponId() {
        return couponId;
    }

    public void setCouponId(long couponId) {
        this.couponId = couponId;
    }

    public boolean getIsFreeze() {
        return isFreeze;
    }

    public void setIsFreeze(boolean isFreeze) {
        this.isFreeze = isFreeze;
    }

    public Integer getChangeChannel() {
        return changeChannel;
    }

    public void setChangeChannel(Integer changeChannel) {
        this.changeChannel = changeChannel;
    }

    public Integer getChangePlatform() {
        return changePlatform;
    }

    public void setChangePlatform(Integer changePlatform) {
        this.changePlatform = changePlatform;
    }

    public long getChangePeopleId() {
        return changePeopleId;
    }

    public void setChangePeopleId(long changePeopleId) {
        this.changePeopleId = changePeopleId;
    }

    public String getChangePeople() {
        return changePeople;
    }

    public void setChangePeople(String changePeople) {
        this.changePeople = changePeople;
    }
}