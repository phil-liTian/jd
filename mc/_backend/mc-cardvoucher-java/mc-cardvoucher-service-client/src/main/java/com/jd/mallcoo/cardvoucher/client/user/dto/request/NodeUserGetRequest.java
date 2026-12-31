package com.jd.mallcoo.cardvoucher.client.user.dto.request;


/**
 * 单个用户查询请求（NodeID 形态），对应 user-service 的 UserGetRequest。
 * 用于经出向代理服务查询单个用户详情。
 */
public class NodeUserGetRequest {

    /** 组织节点ID（对应老接口 MallID，经代理反查转换） */
    private Long NodeID;

    /** 手机号 */
    private String Mobile;

    /** 用户ID，透传不转换 */
    private long UID;

    /** 第三方开放平台用户标识 OpenID */
    private String OpenID;

    /** 社交平台类型 */
    private int SNSType;

    /** 是否仅查询用户（不含扩展信息） */
    private boolean IsQueryOnlyUser;

    public Long getNodeID() {
        return NodeID;
    }

    public void setNodeID(Long NodeID) {
        this.NodeID = NodeID;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String Mobile) {
        this.Mobile = Mobile;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public String getOpenID() {
        return OpenID;
    }

    public void setOpenID(String OpenID) {
        this.OpenID = OpenID;
    }

    public int getSNSType() {
        return SNSType;
    }

    public void setSNSType(int SNSType) {
        this.SNSType = SNSType;
    }

    public boolean getIsQueryOnlyUser() {
        return IsQueryOnlyUser;
    }

    public void setIsQueryOnlyUser(boolean IsQueryOnlyUser) {
        this.IsQueryOnlyUser = IsQueryOnlyUser;
    }
}