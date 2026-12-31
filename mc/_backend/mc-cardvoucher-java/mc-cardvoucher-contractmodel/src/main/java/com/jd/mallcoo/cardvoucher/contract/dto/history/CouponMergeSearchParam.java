package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券信息
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CouponMergeSearchParam extends BaseParam {

    /**
     * 旧用户ID
     */
    @JsonProperty("oldUserID")
    @Schema(description = "旧用户ID")
    private Long oldUserID;

    /**
     * 新用户ID
     */
    @JsonProperty("newUserID")
    @Schema(description = "新用户ID")
    private Long newUserID;

    /**
     * 姓名
     */
    @JsonProperty("userName")
    @Schema(description = "姓名")
    private String userName;

    /**
     * 昵称
     */
    @JsonProperty("nickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 卡号
     */
    @JsonProperty("cardNo")
    @Schema(description = "卡号")
    private String cardNo;

    /**
     * 手机号
     */
    @JsonProperty("mobile")
    @Schema(description = "手机号")
    private String mobile;
}
