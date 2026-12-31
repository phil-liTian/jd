package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 获取投放的券模板基本信息列表 入参
 */
public class GetRuleByPutIDsParam {

    @Schema(description = "集团ID【集团业务必填，否则请勿传入】")
    @JsonProperty("GroupID")
    private long groupId;

    @Schema(description = "商场ID【商场业务必填，集团业务请勿传入】")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "投放ID集合【必填】")
    @JsonProperty("PICMIDList")
    private List<Long> picmIdList;

    @Schema(description = "用户ID【选填，传入要领券的用户ID，接口会返回该用户在相关限制下的已领取数量】")
    @JsonProperty("UserID")
    private long userId;

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public List<Long> getPicmIdList() {
        return picmIdList;
    }

    public void setPicmIdList(List<Long> picmIdList) {
        this.picmIdList = picmIdList;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}