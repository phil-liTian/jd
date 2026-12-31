package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * [券合并接口]参数
 */
@Data
@Schema(description = "券合并接口参数")
public class MergeParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必传】
     */
    @Schema(description = "商场ID【必传】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 旧用户ID【必传】
     */
    @Schema(description = "旧用户ID【必传】")
    @JsonProperty("OldUserID")
    private Long oldUserID;

    /**
     * 新用户ID【必传】
     */
    @Schema(description = "新用户ID【必传】")
    @JsonProperty("NewUserID")
    private Long newUserID;

    /**
     * 姓名【选填】
     */
    @Schema(description = "姓名【选填】")
    @JsonProperty("UserName")
    private String userName;

    /**
     * 昵称【必传】
     */
    @Schema(description = "昵称【必传】")
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 卡号【选填】
     */
    @Schema(description = "卡号【选填】")
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 手机号【必传】
     */
    @Schema(description = "手机号【必传】")
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 变更渠道【必传】
     */
    @Schema(description = "变更渠道【必传】")
    @JsonProperty("ChangeChannel")
    private Integer changeChannel;

    /**
     * 变更平台【必传】
     */
    @Schema(description = "变更平台【必传】")
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;

    /**
     * 变更人ID【选填】
     */
    @Schema(description = "变更人ID【选填】")
    @JsonProperty("ChangePeopleID")
    private Long changePeopleID;

    /**
     * 变更人【选填】
     */
    @Schema(description = "变更人【选填】")
    @JsonProperty("ChangePeople")
    private String changePeople;
}
