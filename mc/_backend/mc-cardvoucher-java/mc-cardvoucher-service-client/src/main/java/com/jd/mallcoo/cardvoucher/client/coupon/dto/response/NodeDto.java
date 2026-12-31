package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 组织架构节点
 */
public class NodeDto {

    /**
     * 节点ID
     */
    @JsonProperty("NodeID")
    private Long nodeId;

    /**
     * 节点名称
     */
    @JsonProperty("NodeName")
    private String nodeName;

    /**
     * 节点类型
     */
    @JsonProperty("NodeType")
    private Integer nodeType;

    /**
     * 节点名称描述（拼接多级节点名用于页面显示，如：项目节点名/项目子节点名）
     */
    @JsonProperty("nodeNameDesc")
    private String nodeNameDesc;

    public Long getNodeId() {
        return nodeId;
    }

    public void setNodeId(Long nodeId) {
        this.nodeId = nodeId;
    }

    public String getNodeName() {
        return nodeName;
    }

    public void setNodeName(String nodeName) {
        this.nodeName = nodeName;
    }

    public Integer getNodeType() {
        return nodeType;
    }

    public void setNodeType(Integer nodeType) {
        this.nodeType = nodeType;
    }

    public String getNodeNameDesc() {
        return nodeNameDesc;
    }

    public void setNodeNameDesc(String nodeNameDesc) {
        this.nodeNameDesc = nodeNameDesc;
    }
}
