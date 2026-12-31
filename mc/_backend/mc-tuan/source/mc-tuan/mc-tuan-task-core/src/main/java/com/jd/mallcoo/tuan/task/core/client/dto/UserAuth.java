package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 用户信息
 */
@Data
public class UserAuth {
    /**
     * 用户userId
     */
    @JsonProperty("UserId")
    @Schema(description = "用户userId")
    private Long userId;

    /**
     * 用户uuid
     */
    @JsonProperty("Uuid")
    @Schema(description = "用户uuid")
    private String uuid;

    /**
     * 用户手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "用户手机号码")
    private String mobile;

    /**
     * C端用户企微UserId
     */
    @JsonProperty("QyWechatUserId")
    @Schema(description = "C端用户企微UserId")
    private String qyWechatUserId;

    /**
     * C端用户企微对应的客户经理Id
     */
    @JsonProperty("QyWechatCorpUserId")
    @Schema(description = "C端用户企微对应的客户经理Id")
    private String qyWechatCorpUserId;

    /**
     * 平台Id，如果需要使用其他的平台Id发送信息，可以使用平台Id，1：微信公众号，2：微信小程序，3：支付宝，4、支付宝小程序
     */
    @JsonProperty("Source")
    @Schema(description = "平台Id，如果需要使用其他的平台Id发送信息，可以使用平台Id，1：微信公众号，2：微信小程序，3：支付宝，4、支付宝小程序")
    private Integer source;

    /**
     * 平台中的userId，如微信公众号OpenId
     */
    @JsonProperty("SourceUserId")
    @Schema(description = "平台中的userId，如微信公众号OpenId")
    private String sourceUserId;

    /**
     * 用户类型，默认是顾客，1：顾客，2：商户，3：商场
     */
    @JsonProperty("UserType")
    @Schema(description = "用户类型，默认是顾客，1：顾客，2：商户，3：商场")
    private Integer userType;
}
