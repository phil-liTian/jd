package com.jd.mallcoo.cardvoucher.client.open.dto.request;


import java.util.List;

/**
 * 开放平台通知入队请求（NodeID 形态），对应开放平台的 AddNotifyRequest。
 * 供 coupon2 侧走出向代理时使用：仅把组织节点字段 mallIdList 换成 NodeID 集合，其余字段原样保留。
 */
public class NodeAddNotifyRequest {

    /**
     * 通知 code
     */
    private String notifyCode;

    /**
     * 组织节点ID集合（对应老接口 mallIdList，经代理逐项反查转换为 MallID）
     */
    private List<Long> nodeIDList;

    /**
     * 业务数据（json字符串）
     */
    private String bizData;

    /**
     * 来源系统
     */
    private String sourceSystem;

    /**
     * 优先级，0-低 1-高。标志该笔通知是否走快速通道
     */
    private int priority;

    public String getNotifyCode() {
        return notifyCode;
    }

    public void setNotifyCode(String notifyCode) {
        this.notifyCode = notifyCode;
    }

    public List<Long> getNodeIDList() {
        return nodeIDList;
    }

    public void setNodeIDList(List<Long> nodeIDList) {
        this.nodeIDList = nodeIDList;
    }

    public String getBizData() {
        return bizData;
    }

    public void setBizData(String bizData) {
        this.bizData = bizData;
    }

    public String getSourceSystem() {
        return sourceSystem;
    }

    public void setSourceSystem(String sourceSystem) {
        this.sourceSystem = sourceSystem;
    }

    public int getPriority() {
        return priority;
    }

    public void setPriority(int priority) {
        this.priority = priority;
    }
}
