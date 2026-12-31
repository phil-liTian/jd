package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.Location;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 用户指定券的使用距离校验 接口入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CheckUseDistParam extends LappBaseParam {

    /**
     * 券码集合【与CouponIDList二选一】（如果第三方券码且使用第三方设备或平台进行核销，则券码会查不到数据）
     */
    @JsonProperty("VCodeList")
    @Schema(description = "券码集合【与CouponIDList二选一】（如果第三方券码且使用第三方设备或平台进行核销，则券码会查不到数据）")
    private List<String> vcodeList;

    /**
     * 券ID集合【与VCodeList二选一】
     */
    @JsonProperty("CouponIDList")
    @Schema(description = "券ID集合【与VCodeList二选一】")
    private List<Long> couponIDList;

    /**
     * 用户位置
     */
    @JsonProperty("Loc")
    @Schema(description = "用户位置")
    private Location loc;
}
