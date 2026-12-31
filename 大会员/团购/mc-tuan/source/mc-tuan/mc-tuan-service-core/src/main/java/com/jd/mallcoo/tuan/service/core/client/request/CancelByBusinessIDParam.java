package com.jd.mallcoo.tuan.service.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 券作废入参
 */
public class CancelByBusinessIDParam {

    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "用户ID【选填（填则查询此用户下的，不填则不分用户）】")
    @JsonProperty("UID")
    private long uid;

    @Schema(description = "事务ID【必填】")
    @JsonProperty("BussinessID")
    private String businessId;

    @Schema(description = "变更渠道【必填】")
    @JsonProperty("ChangeChannel")
    private Integer changeChannel;

    @Schema(description = "变更人ID【必填】")
    @JsonProperty("ChangePeopleID")
    private long changePeopleId;

    @Schema(description = "变更人【必填】")
    @JsonProperty("ChangePeople")
    private String changePeople;

    @Schema(description = "变更平台【必填】")
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;

    @Schema(description = "是否必须全部成功（如果此字段等于true，则有一张券撤销失败则全部券都将撤销失败）【必填】默认是：true")
    @JsonProperty("IsAllSuccess")
    private boolean isAllSuccess = true;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUid() {
        return uid;
    }

    public void setUid(long uid) {
        this.uid = uid;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public Integer getChangeChannel() {
        return changeChannel;
    }

    public void setChangeChannel(Integer changeChannel) {
        this.changeChannel = changeChannel;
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

    public Integer getChangePlatform() {
        return changePlatform;
    }

    public void setChangePlatform(Integer changePlatform) {
        this.changePlatform = changePlatform;
    }

    public boolean isAllSuccess() {
        return isAllSuccess;
    }

    public void setAllSuccess(boolean isAllSuccess) {
        this.isAllSuccess = isAllSuccess;
    }
}
