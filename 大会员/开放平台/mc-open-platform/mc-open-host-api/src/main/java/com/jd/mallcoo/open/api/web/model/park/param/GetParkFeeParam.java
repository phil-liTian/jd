package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 缴费查询参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetParkFeeParam {

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 小票号
     */
    @JsonProperty("Barcode")
    private String barcode;

    /**
     * 商场ID (可选)
     */
    @JsonProperty("MallID")
    private Long mallID;
}
