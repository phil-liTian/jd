package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 应用授权模型
 * 对应 C#: AppAuthDTO / AppAuthModel
 */
@Data
@Accessors(chain = true)
public class AppAuthModel {

    @JsonProperty("ID")
    private Long id;

    @JsonProperty("MallInfos")
    private List<MallInfo> mallInfos;

    @JsonProperty("ISVAccount")
    private String iSVAccount;

    @JsonProperty("AppTypes")
    private List<Integer> appTypes;

    @JsonProperty("AliMallID")
    private String aliMallID;

    @JsonProperty("AliMallName")
    private String aliMallName;

    @JsonProperty("AuthPID")
    private String authPID;

    @JsonProperty("AuthAppID")
    private String authAppId;

    @JsonProperty("AppType")
    private Integer appType;

    @JsonProperty("AppName")
    private String appName;

    @JsonProperty("AuthStatus")
    private Integer authStatus;

    @JsonProperty("AuthInfo")
    private String authInfo;

    /**
     * 商场信息内部类
     */
    @Data
    @Accessors(chain = true)
    public static class MallInfo {

        @JsonProperty("MallID")
        private Long mallID;

        @JsonProperty("AlipayMallID")
        private String alipayMallID;

        @JsonProperty("AlipayMallName")
        private String alipayMallName;
    }
}