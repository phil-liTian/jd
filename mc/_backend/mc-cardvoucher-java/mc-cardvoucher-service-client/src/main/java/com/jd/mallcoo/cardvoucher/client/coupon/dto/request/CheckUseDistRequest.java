package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.Location;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class CheckUseDistRequest {

    /**
     * 商场ID【必传】
     */
    @Schema(description = "商场ID【必传】")
    private Long mallID;

    /**
     * 券码集合【与CouponIDList二选一】（如果第三方券码且使用第三方设备或平台进行核销，则券码会查不到数据）
     */
    @Schema(description = "券码集合【与CouponIDList二选一】（如果第三方券码且使用第三方设备或平台进行核销，则券码会查不到数据）")
    private List<String> vcodeList;

    /**
     * 券ID集合【与VCodeList二选一】
     */
    @Schema(description = "券ID集合【与VCodeList二选一】")
    private List<Long> couponIDList;

    /**
     * 用户位置
     */
    @Schema(description = "用户位置")
    private Location loc;

    @Schema(description = "用户ID【必填】")
    private long userID ;
}
