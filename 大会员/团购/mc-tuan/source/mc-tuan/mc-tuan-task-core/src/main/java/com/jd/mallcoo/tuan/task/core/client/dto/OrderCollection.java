package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 订单信息
 */
@Data
public class OrderCollection {
    /**
     * 唯一订单Id，用于幂等性，通过BusinessId在消息中心聚合成同一条发送记录
     */
    @JsonProperty("BusinessId")
    @Schema(description = "唯一订单Id，用于幂等性，通过BusinessId在消息中心聚合成同一条发送记录")
    private String businessId;

    /**
     * 授权Id，如果指定授权Id，在发送订阅消息的时候，可以指定特定授权
     */
    @JsonProperty("AuthApplyId")
    @Schema(description = "授权Id，如果指定授权Id，在发送订阅消息的时候，可以指定特定授权")
    private String authApplyId;

    /**
     * 关联Id
     */
    @JsonProperty("RelationId")
    @Schema(description = "关联Id")
    private String relationId;

    /**
     * 业务渠道单号，此单号可以在消息中心作为查询条件，比如可以存业务的id等
     */
    @JsonProperty("BusinessNo")
    @Schema(description = "业务渠道单号，此单号可以在消息中心作为查询条件，比如可以存业务的id等")
    private String businessNo;

    /**
     * 批量发送的时候使用，表示总需要发送人数
     */
    @JsonProperty("TotalUserCount")
    @Schema(description = "批量发送的时候使用，表示总需要发送人数")
    private Integer totalUserCount;

    /**
     * 批量发送的时候使用，表示总批次数
     */
    @JsonProperty("TotalBatchCount")
    @Schema(description = "批量发送的时候使用，表示总批次数")
    private Integer totalBatchCount;

    /**
     * 批次编号，用来区分每一次发送记录，推荐例如BusinessId+index
     */
    @JsonProperty("BatchId")
    @Schema(description = "批次编号，用来区分每一次发送记录，推荐例如BusinessId+index")
    private String batchId;
}
