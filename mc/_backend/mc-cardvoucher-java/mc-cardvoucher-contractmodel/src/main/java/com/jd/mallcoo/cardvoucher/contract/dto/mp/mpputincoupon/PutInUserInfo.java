package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 投放对象信息
 */
@Data
@Schema(description = "投放对象信息")
public class PutInUserInfo {

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 手机号
     */
    @JsonProperty("UserPhone")
    @Schema(description = "手机号")
    private String userPhone;

    /**
     * 会员卡号
     */
    @JsonProperty("UserCard")
    @Schema(description = "会员卡号")
    private String userCard;
}
