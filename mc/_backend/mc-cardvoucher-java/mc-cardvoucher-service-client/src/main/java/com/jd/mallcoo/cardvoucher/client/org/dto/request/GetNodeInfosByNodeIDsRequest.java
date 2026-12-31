package com.jd.mallcoo.cardvoucher.client.org.dto.request;

import java.util.List;

/**
 * 根据节点ID集合获取节点基础信息集合 请求
 */
public class GetNodeInfosByNodeIDsRequest {
    private List<Long> NodeIDList;

    public List<Long> getNodeIDList() {
        return this.NodeIDList;
    }

    public void setNodeIDList(List<Long> nodeIDList) {
        this.NodeIDList = nodeIDList;
    }
}
