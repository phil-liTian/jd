package com.jd.mallcoo.cardvoucher.client.org.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 节点信息
 */
public class NodeInfoModel {

    /**
     * 组织id
     */
    @JsonProperty(value = "id")
    private long NodeID;

    /**
     * 组织名称
     */
    @JsonProperty(value = "name")
    private String NodeName;

    /**
     * 1.集团，2.项目组,3.项目,4.商户
     */
    @JsonProperty(value = "type")
    private int NodeType;

    /**
     * 父级ID
     */
    @JsonProperty(value = "parentId")
    private Long ParentID;

    /**
     * 业务系统ID（关联集团或项目的业务系统ID）
     */
    @JsonProperty(value = "businessId")
    private Long BusinessID;

    public long getNodeID() {
        return this.NodeID;
    }

    public void setNodeID(long nodeID) {
        this.NodeID = nodeID;
    }

    public String getNodeName() {
        return this.NodeName;
    }

    public void setNodeName(String nodeName) {
        this.NodeName = nodeName;
    }

    public int getNodeType() {
        return this.NodeType;
    }

    public void setNodeType(int nodeType) {
        this.NodeType = nodeType;
    }

    public Long getParentID() {
        return this.ParentID;
    }

    public void setParentID(Long parentID) {
        this.ParentID = parentID;
    }

    public Long getBusinessID() {
        return this.BusinessID;
    }

    public void setBusinessID(Long businessID) {
        this.BusinessID = businessID;
    }
}
