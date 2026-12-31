package com.jd.mallcoo.cardvoucher.client.messagecenter2.response;

/**
 * 发送消息响应（NodeID 形态），对应消息中心 2.0 的 SendMessageResponse。
 * 代理把 user 侧回参 MallID 反查还原为 NodeID 后返回 coupon2。
 */
public class NodeSendMessageResponse {

    /** 组织节点ID（对应老接口 MallID，经代理反查转换） */
    private Long nodeID;

    public Long getNodeID() {
        return this.nodeID;
    }

    public void setNodeID(Long nodeID) {
        this.nodeID = nodeID;
    }
}
