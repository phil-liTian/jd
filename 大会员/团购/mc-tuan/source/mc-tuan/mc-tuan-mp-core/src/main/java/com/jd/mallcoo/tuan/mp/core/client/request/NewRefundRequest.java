package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.core.client.dto.SharingReturn;
import com.jd.mallcoo.tuan.mp.core.client.dto.SubsidyReturnEntity;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.ArrayList;
import java.util.List;

/**
 * 新的退款订单请求参数
 */
public class NewRefundRequest extends RefundRequest {

    @Schema(description = "分账退回业务单号")
    @JsonProperty("SharingReturnNo")
    private String sharingReturnNo;

    @Schema(description = "需要进行分账退回数据")
    @JsonProperty("SharingReturnData")
    private List<SharingReturn> sharingReturnData;

    @Schema(description = "补差回退数据")
    @JsonProperty("SubsidyReturnEntity")
    private SubsidyReturnEntity subsidyReturnEntity;

    /**
     * 构造函数
     */
    public NewRefundRequest() {
        this.sharingReturnData = new ArrayList<>();
        this.subsidyReturnEntity = new SubsidyReturnEntity();
    }

    public String getSharingReturnNo() {
        return sharingReturnNo;
    }

    public void setSharingReturnNo(String sharingReturnNo) {
        this.sharingReturnNo = sharingReturnNo;
    }

    public List<SharingReturn> getSharingReturnData() {
        return sharingReturnData;
    }

    public void setSharingReturnData(List<SharingReturn> sharingReturnData) {
        this.sharingReturnData = sharingReturnData;
    }

    public SubsidyReturnEntity getSubsidyReturnEntity() {
        return subsidyReturnEntity;
    }

    public void setSubsidyReturnEntity(SubsidyReturnEntity subsidyReturnEntity) {
        this.subsidyReturnEntity = subsidyReturnEntity;
    }
}