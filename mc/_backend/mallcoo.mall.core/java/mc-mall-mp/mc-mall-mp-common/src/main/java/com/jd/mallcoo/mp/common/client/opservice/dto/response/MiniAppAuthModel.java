package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 小程序授权模型
 * 对应 C#: MiniAppAuthModel
 */
@Data
@Accessors(chain = true)
public class MiniAppAuthModel {

    @JsonProperty("MallIDs")
    private List<Long> mallIDs;

    @JsonProperty("ISVAppID")
    private String iSVAppID;

    @JsonProperty("Authorizer_Appid")
    private String authorizerAppid;

    @JsonProperty("Authorizer_Access_Token")
    private String authorizerAccessToken;

    @JsonProperty("Authorizer_Refresh_Token")
    private String authorizerRefreshToken;

    @JsonProperty("ExpiresIn")
    private Long expiresIn;

    @JsonProperty("Authorizer_Access_TokenUpdateTime")
    private LocalDateTime authorizerAccessTokenUpdateTime;

    @JsonProperty("Requestdomain")
    private List<String> requestDomain;

    @JsonProperty("WsrequestDomain")
    private List<String> wsRequestDomain;

    @JsonProperty("UploadDomain")
    private List<String> uploadDomain;

    @JsonProperty("DownloadDomain")
    private List<String> downloadDomain;

    @JsonProperty("WebviewDomain")
    private List<String> webviewDomain;

    @JsonProperty("Remark")
    private String remark;
}