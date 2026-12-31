package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 找车参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetCarLocationParam {

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 商场ID (可选)
     */
    @JsonProperty("MallID")
    private Long mallID;
}
