package com.jd.mallcoo.mp.common.client.message.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "订单集合")
public class OrderCollection {

    @JsonProperty("BusinessId")
    @Schema(description = "唯一订单Id，用于幂等性，通过BusinessId在消息中心聚合成同一条发送记录")
    private String businessId;

    @JsonProperty("AuthApplyId")
    @Schema(description = "授权Id，如果指定授权Id，在发送订阅消息的时候，可以指定特定授权")
    private String authApplyId;

    @JsonProperty("RelationId")
    @Schema(description = "关联Id")
    private String relationId;

    @JsonProperty("BusinessNo")
    @Schema(description = "业务渠道单号，此单号可以在消息中心作为查询条件，比如可以存业务的id等")
    private String businessNo;

    @JsonProperty("TotalUserCount")
    @Schema(description = "批量发送的时候使用，表示总需要发送人数")
    private Integer totalUserCount;

    @JsonProperty("TotalBatchCount")
    @Schema(description = "批量发送的时候使用，表示总批次数")
    private Integer totalBatchCount;

    @JsonProperty("BatchId")
    @Schema(description = "批次编号，用来区分每一次发送记录，推荐例如BusinessId+index")
    private String batchId;

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getAuthApplyId() {
        return authApplyId;
    }

    public void setAuthApplyId(String authApplyId) {
        this.authApplyId = authApplyId;
    }

    public String getRelationId() {
        return relationId;
    }

    public void setRelationId(String relationId) {
        this.relationId = relationId;
    }

    public String getBusinessNo() {
        return businessNo;
    }

    public void setBusinessNo(String businessNo) {
        this.businessNo = businessNo;
    }

    public Integer getTotalUserCount() {
        return totalUserCount;
    }

    public void setTotalUserCount(Integer totalUserCount) {
        this.totalUserCount = totalUserCount;
    }

    public Integer getTotalBatchCount() {
        return totalBatchCount;
    }

    public void setTotalBatchCount(Integer totalBatchCount) {
        this.totalBatchCount = totalBatchCount;
    }

    public String getBatchId() {
        return batchId;
    }

    public void setBatchId(String batchId) {
        this.batchId = batchId;
    }
}
