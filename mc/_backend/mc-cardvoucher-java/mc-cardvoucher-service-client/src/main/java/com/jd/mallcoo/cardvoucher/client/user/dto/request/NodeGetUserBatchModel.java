package com.jd.mallcoo.cardvoucher.client.user.dto.request;

/**
 * 批量用户查询的单条查询项（NodeID 形态），对应 user-service 的 GetUserBatchModel。
 * 每条描述一个查询条件，与返回字典的 key 通过 RefID 对应。
 */
public class NodeGetUserBatchModel {

    /** 查询参数类型（按何种字段查询，如手机号/UID/卡号等） */
    private int ParaType;

    /** 查询参数值 */
    private String ParaValue;

    /** 引用ID，作为返回字典的 key，用于把结果与该查询项对应 */
    private String RefID;

    /** 组织节点ID（对应老接口 MallID，经代理反查转换） */
    private Long NodeID;

    public NodeGetUserBatchModel() {
    }

    public int getParaType() {
        return ParaType;
    }

    public void setParaType(int ParaType) {
        this.ParaType = ParaType;
    }

    public String getParaValue() {
        return ParaValue;
    }

    public void setParaValue(String ParaValue) {
        this.ParaValue = ParaValue;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String RefID) {
        this.RefID = RefID;
    }

    public Long getNodeID() {
        return NodeID;
    }

    public void setNodeID(Long NodeID) {
        this.NodeID = NodeID;
    }
}