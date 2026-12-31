package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class MallCardGetRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 卡号
     */
    @JsonProperty("CardNO")
    @Schema(description = "卡号")
    private String cardNO;

    /**
     * 手机
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机")
    private String mobile;

    /**
     * 是否获取实时积分
     */
    @JsonProperty("ISRealBonus")
    @Schema(description = "是否获取实时积分")
    private Boolean isRealBonus;

    /**
     * 是否获取会员卡升降级信息
     */
    @JsonProperty("IsCardDegree")
    @Schema(description = "是否获取会员卡升降级信息")
    private Boolean isCardDegree;

    /**
     * 是否只返回第三方CRM数据
     */
    @JsonProperty("IsOnlyThirdCRM")
    @Schema(description = "是否只返回第三方CRM数据")
    private Boolean isOnlyThirdCRM;

    /**
     * 是否返回动态二维码
     */
    @JsonProperty("IsDynamicCode")
    @Schema(description = "是否返回动态二维码")
    private Boolean isDynamicCode;

    /**
     * 是否不同步会员信息
     */
    @JsonProperty("IsNotSyncMemberInfo")
    @Schema(description = "是否不同步会员信息")
    private Boolean isNotSyncMemberInfo;

    public MallCardGetRequest() {
        isDynamicCode = true;
    }
}
