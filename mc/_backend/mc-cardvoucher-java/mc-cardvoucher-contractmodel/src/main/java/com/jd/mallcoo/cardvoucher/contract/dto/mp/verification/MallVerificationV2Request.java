package com.jd.mallcoo.cardvoucher.contract.dto.mp.verification;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 后台券核销入参（V2）
 */
@Data
@Schema(description = "后台券核销入参（V2）")
public class MallVerificationV2Request {

    @Schema(description = "核销方组织架构节点ID", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("NodeID")
    private Long nodeId;

    @Schema(description = "核销方组织架构节点类型", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("NodeType")
    private Integer nodeType;

    @Schema(description = "核销方组织架构节点名称", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("NodeName")
    private String nodeName;

    @Schema(description = "核销券码列表", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("VCodeList")
    private List<String> vcodeList;
}
