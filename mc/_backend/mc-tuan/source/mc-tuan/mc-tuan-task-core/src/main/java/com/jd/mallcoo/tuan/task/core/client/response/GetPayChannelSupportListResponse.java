package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.SupportPayChannelEntity;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

public class GetPayChannelSupportListResponse {

    @Schema(description = "支付渠道列表")
    @JsonProperty("PayChannelList")
    private List<SupportPayChannelEntity> payChannelList;

    public List<SupportPayChannelEntity> getPayChannelList() {
        return payChannelList;
    }

    public void setPayChannelList(List<SupportPayChannelEntity> payChannelList) {
        this.payChannelList = payChannelList;
    }
}
