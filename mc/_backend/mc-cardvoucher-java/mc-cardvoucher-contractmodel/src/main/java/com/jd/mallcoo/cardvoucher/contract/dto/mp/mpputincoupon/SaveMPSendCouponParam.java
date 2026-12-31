package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 保存后台发券
 */
@Data
@Schema(description = "保存后台发券")
public class SaveMPSendCouponParam {

    /**
     * 后台发券模板ID
     */
    @JsonProperty("MPPICRID")
    @Schema(description = "后台发券模板ID")
    private Long mppicrid;

    /**
     * 标题
     */
    @JsonProperty("Title")
    @Schema(description = "标题")
    private String title;

    /**
     * 投放对象信息
     */
    @JsonProperty("UserInfoList")
    @Schema(description = "投放对象信息")
    private List<PutInUserInfo> userInfoList;

    /**
     * 券投放信息
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "券投放信息")
    private List<PutInCouponInfo> couponInfoList;
}
