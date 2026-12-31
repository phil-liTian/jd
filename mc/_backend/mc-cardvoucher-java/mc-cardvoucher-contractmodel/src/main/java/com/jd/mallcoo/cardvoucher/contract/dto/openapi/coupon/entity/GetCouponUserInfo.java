package com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 用户信息实体-[多券领取接口]
 */
@Data
@Schema(description = "用户信息实体-[多券领取接口]")
public class GetCouponUserInfo implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 事务ID【非必传】
     */
    @Schema(description = "事务ID【非必传】")
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 追踪ID【必填】【不可重复】
     */
    @Schema(description = "追踪ID【必填】【不可重复】")
    @JsonProperty("TraceID")
    private String traceID;

    /**
     * 投放ID【必填】
     */
    @Schema(description = "投放ID【必填】")
    @JsonProperty("PICMID")
    private String picmid;

    /**
     * 用户ID【必填】
     */
    @Schema(description = "用户ID【必填】")
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 用户姓名【选填】
     */
    @Schema(description = "用户姓名【选填】")
    @JsonProperty("UserName")
    private String userName;

    /**
     * 昵称【选填】
     */
    @Schema(description = "昵称【选填】")
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 会员卡号【选填】
     */
    @Schema(description = "会员卡号【选填】")
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 手机号码【选填】
     */
    @Schema(description = "手机号码【选填】")
    @JsonProperty("Mobile")
    private String mobile;
}
