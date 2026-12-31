package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 组织架构节点
 */
@Data
@Schema(description="组织架构节点")
public class NodeDto {

    @Schema(description = "节点ID", required = false)
    private Long nodeId;

    @Schema(description = "节点名称", required = false)
    private String nodeName;

    @Schema(description = "节点类型", required = false)
    private Integer nodeType;
}
