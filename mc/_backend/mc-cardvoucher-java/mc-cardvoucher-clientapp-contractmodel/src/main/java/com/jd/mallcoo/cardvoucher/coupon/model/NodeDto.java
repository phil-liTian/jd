package com.jd.mallcoo.cardvoucher.coupon.model;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 组织架构节点
 */
@Tag(name = "组织架构节点")
public class NodeDto {

    @Schema(description = "节点类型", required = false)
    private Integer NodeType;

    @Schema(description = "节点ID", required = false)
    private Long NodeID;

    @Schema(description = "节点名", required = false)
    private String NodeName;

    @Schema(description = "节点名称描述（拼接多级节点名用于页面显示，如：项目节点名/项目子节点名）", required = false)
    private String NodeNameDesc;

    public Integer getNodeType() {
        return NodeType;
    }

    public void setNodeType(Integer nodeType) {
        NodeType = nodeType;
    }

    public Long getNodeID() {
        return NodeID;
    }

    public void setNodeID(Long nodeID) {
        NodeID = nodeID;
    }

    public String getNodeName() {
        return NodeName;
    }

    public void setNodeName(String nodeName) {
        NodeName = nodeName;
    }

    public String getNodeNameDesc() {
        return NodeNameDesc;
    }

    public void setNodeNameDesc(String nodeNameDesc) {
        NodeNameDesc = nodeNameDesc;
    }
}
