package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 邀请成功
 */
@Data
@Schema(description = "邀请成功")
public class InvitSuccessRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    @Schema(description = "商场id")
    private Long mallID;

    /**
     * 用户UID
     */
    @JsonProperty("UID")
    @Schema(description = "用户UID")
    private Long uID;

    /**
     * 卡号 （会员卡卡号）
     */
    @JsonProperty("CardNo")
    @Schema(description = "卡号")
    private String cardNo;

    /**
     * 开卡时间
     */
    @JsonProperty("ApplyTime")
    @Schema(description = "开卡时间")
    private String applyTime;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 外部关联编号
     */
    @JsonProperty("RefID")
    @Schema(description = "外部关联编号")
    private String refID;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    @Schema(description = "姓名")
    private String userName;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private String createTime;

    /**
     * 邀请人UID
     */
    @JsonProperty("InvitedUID")
    @Schema(description = "邀请人UID")
    private Long invitedUID;

    /**
     * 开卡来源商场ID
     */
    @JsonProperty("SourceMallID")
    @Schema(description = "开卡来源商场ID")
    private Long sourceMallID;

    /**
     * 开卡来源商场名称
     */
    @JsonProperty("SourceMallName")
    @Schema(description = "开卡来源商场名称")
    private String sourceMallName;

    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID + ",inviteid:" + invitedUID;
    }
}