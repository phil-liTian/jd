package com.jd.mallcoo.open.api.web.client.user.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class OpenByMallCardTypeIDRequest {
    @JsonProperty("MallID")
    private Long mallId;

    @JsonProperty("Mobile")
    private String mobile;

    @JsonProperty("OpenID")
    private String openId;

    @JsonProperty("MemberCardConfigID")
    private Long memberCardConfigId;

    @JsonProperty("CardNo")
    private String cardNo;

    @JsonProperty("DataSource")
    private Integer dataSource;

    @JsonProperty("UserInfo")
    private String userInfo;

    @JsonProperty("BusinessSourceID")
    private Integer businessSourceId;

    @JsonProperty("BusinessSourceData")
    private String businessSourceData;

    @JsonProperty("AppID")
    private String appId;
}