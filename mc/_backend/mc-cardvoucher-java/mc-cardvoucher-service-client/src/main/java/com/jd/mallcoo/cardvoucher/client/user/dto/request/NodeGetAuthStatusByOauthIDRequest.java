package com.jd.mallcoo.cardvoucher.client.user.dto.request;


/**
 * 获取认证状态请求（NodeID 形态），对应 user-service 的 GetAuthStatusByOauthIDRequest。
 * 用于经出向代理服务查询认证状态。
 */
public class NodeGetAuthStatusByOauthIDRequest {

    /** 组织节点ID（对应老接口 MallID，经代理反查转换） */
    private Long NodeID;

    /** OAuth ID */
    private String OauthID;

    /** 用户ID，透传不转换 */
    private long UserID;

    /** SNS类型（SNSType枚举） */
    private int SNSType;

    public NodeGetAuthStatusByOauthIDRequest() {
        this.SNSType = 3; // 默认为WeiXin
    }

    public Long getNodeID() {
        return NodeID;
    }

    public void setNodeID(Long NodeID) {
        this.NodeID = NodeID;
    }

    public String getOauthID() {
        return OauthID;
    }

    public void setOauthID(String OauthID) {
        this.OauthID = OauthID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public int getSNSType() {
        return SNSType;
    }

    public void setSNSType(int SNSType) {
        this.SNSType = SNSType;
    }
}
