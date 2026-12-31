package com.jd.mallcoo.cardvoucher.client.user.dto.request;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 获取认证状态请求
 */
@Tag(name = "获取认证状态请求")
public class GetAuthStatusByOauthIDRequest {

    @Schema(description = "商场ID", required = true)
    private long MallID;

   @Schema(description = "OAuth ID", required = true)
    private String OauthID;

   @Schema(description = "用户ID", required = true)
    private long UserID;

   @Schema(description = "SNS类型（SNSType枚举）", required = true)
    private int SNSType;

    public GetAuthStatusByOauthIDRequest() {
        this.SNSType = 3; // 默认为WeiXin
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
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
