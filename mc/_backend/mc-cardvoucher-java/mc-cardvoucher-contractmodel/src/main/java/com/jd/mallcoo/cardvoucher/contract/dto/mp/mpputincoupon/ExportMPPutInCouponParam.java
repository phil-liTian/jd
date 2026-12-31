package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导出后台发券数据接口参数
 */
@Data
public class ExportMPPutInCouponParam {

    /**
     * 后台发券模板ID
     */
    @JsonProperty("MPPICRID")
    @Schema(description = "后台发券模板ID")
    private Long mppicrid;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 用户卡号
     */
    @JsonProperty("UserCard")
    @Schema(description = "用户卡号")
    private String userCard;

    /**
     * 用户手机号
     */
    @JsonProperty("UserPhone")
    @Schema(description = "用户手机号")
    private String userPhone;

    /**
     * 异常用户
     */
    @JsonProperty("IsException")
    @Schema(description = "异常用户")
    private Boolean isException;

    /**
     * 发券状态
     */
    @JsonProperty("SendStatus")
    @Schema(description = "发券状态")
    private Boolean sendStatus;
}
