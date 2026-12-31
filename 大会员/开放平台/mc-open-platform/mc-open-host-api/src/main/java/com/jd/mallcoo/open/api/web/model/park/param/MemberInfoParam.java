package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 会员信息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MemberInfoParam {

    /**
     * 车场编号
     */
    @JsonProperty("ParkCode")
    private String parkCode;

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;
}
