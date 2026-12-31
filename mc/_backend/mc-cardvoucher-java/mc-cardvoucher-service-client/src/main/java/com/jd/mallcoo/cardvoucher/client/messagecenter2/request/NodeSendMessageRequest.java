package com.jd.mallcoo.cardvoucher.client.messagecenter2.request;


import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.ExtConfig;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.OrderCollection;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.UserAuth;

import java.util.Map;

/**
 * 发送消息请求（NodeID 形态），对应消息中心 2.0 的 SendMessageRequest。
 * 供 coupon2 侧走出向代理时使用：仅把组织节点字段 mallId 换成 NodeID，其余字段原样保留。
 */
public class NodeSendMessageRequest {

    /** 业务模块 */
    private String module;

    /** 事件 */
    private String event;

    /** 组织节点ID（对应老接口 MallID，经代理反查转换） */
    private Long nodeID;

    /** 订单归集信息 */
    private OrderCollection order;

    /** 消息参数 */
    private Map<String, String> parameters;

    /** 用户鉴权信息（userId 为用户ID，透传不转换） */
    private UserAuth userAuth;

    /** 扩展配置 */
    private ExtConfig extConfig;

    public String getModule() {
        return this.module;
    }

    public void setModule(String module) {
        this.module = module;
    }

    public String getEvent() {
        return this.event;
    }

    public void setEvent(String event) {
        this.event = event;
    }

    public Long getNodeID() {
        return this.nodeID;
    }

    public void setNodeID(Long nodeID) {
        this.nodeID = nodeID;
    }

    public OrderCollection getOrder() {
        return this.order;
    }

    public void setOrder(OrderCollection order) {
        this.order = order;
    }

    public Map<String, String> getParameters() {
        return this.parameters;
    }

    public void setParameters(Map<String, String> parameters) {
        this.parameters = parameters;
    }

    public UserAuth getUserAuth() {
        return this.userAuth;
    }

    public void setUserAuth(UserAuth userAuth) {
        this.userAuth = userAuth;
    }

    public ExtConfig getExtConfig() {
        return this.extConfig;
    }

    public void setExtConfig(ExtConfig extConfig) {
        this.extConfig = extConfig;
    }
}
