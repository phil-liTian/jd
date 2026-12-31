package com.jd.mallcoo.tuan.service.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class UserBatchCModel {

    /**
     * MallID
     */
    @JsonProperty("MallID")
    @Schema(description = "MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 头像
     */
    @JsonProperty("Avatar")
    @Schema(description = "头像")
    private String avatar;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    @Schema(description = "卡号")
    private String cardNo;

    /**
     * 支付宝用户ID
     */
    @JsonProperty("AliPayUID")
    @Schema(description = "支付宝用户ID")
    private String aliPayUID;

    /**
     * 微信OauthID
     */
    @JsonProperty("WXOauthID")
    @Schema(description = "微信OauthID")
    private String wXOauthID;

    /**
     * 新美大UID
     */
    @JsonProperty("MeiTuanUID")
    @Schema(description = "新美大UID")
    private String meiTuanUID;

    /**
     * 会员卡类型ID
     */
    @JsonProperty("CardTypeID")
    @Schema(description = "会员卡类型ID")
    private Long cardTypeID;

    /**
     * 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
     */
    @JsonProperty("RefID")
    @Schema(description = "外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）")
    private String refID;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    @Schema(description = "姓名")
    private String userName;

    /**
     * AppID
     */
    @JsonProperty("AppID")
    @Schema(description = "AppID")
    private String appID;

    /**
     * 企业微信OauthID
     */
    @JsonProperty("EnterpriseWeChatOauthID")
    @Schema(description = "企业微信OauthID")
    private String enterpriseWeChatOauthID;
}
