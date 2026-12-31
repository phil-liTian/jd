package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 冻结库存之后返回数据
 */
@Data
public class RefFrozenStockModel {

    /**
     * 冻结表ID
     */
    @JsonProperty("ID")
    @Schema(description = "冻结表ID")
    private Long id;

    /**
     * 微信带参二维码唯一ID
     */
    @JsonProperty("QrID")
    @Schema(description = "微信带参二维码唯一ID")
    private String qrID;

    /**
     * 微信带参二维码内容
     */
    @JsonProperty("QrString")
    @Schema(description = "微信带参二维码内容")
    private String qrString;

    /**
     * 长效二维码有效期
     */
    @JsonProperty("QrCodeValidity")
    @Schema(description = "长效二维码有效期")
    private LocalDateTime qrCodeValidity;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 选择的券记录
     */
    @JsonProperty("CouponRecordList")
    @Schema(description = "选择的券记录")
    private List<SelCouponRecord> couponRecordList;

    public RefFrozenStockModel() {
        this.couponRecordList = new ArrayList<>();
    }
}
