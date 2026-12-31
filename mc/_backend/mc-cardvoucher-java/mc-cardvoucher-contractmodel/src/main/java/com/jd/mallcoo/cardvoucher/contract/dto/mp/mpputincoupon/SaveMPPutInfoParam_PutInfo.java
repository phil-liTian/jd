package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 投放对象
 */
@Data
@Schema(description = "投放对象")
public class SaveMPPutInfoParam_PutInfo implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 手机号
     */
    @JsonProperty("PhoneNumber")
    @Schema(description = "手机号")
    private String phoneNumber;

    /**
     * 会员卡号
     */
    @JsonProperty("MenberCard")
    @Schema(description = "会员卡号")
    private String menberCard;
}
