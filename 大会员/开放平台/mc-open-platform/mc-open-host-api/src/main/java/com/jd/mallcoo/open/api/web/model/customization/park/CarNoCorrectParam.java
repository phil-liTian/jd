package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.util.List;

/**
 * 车牌号修正参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CarNoCorrectParam {

    /**
     * 车场编号
     */
    @JsonProperty("ParkCode")
    private String parkCode;

    /**
     * 车牌修正记录列表
     */
    @JsonProperty("CarNoCorrects")
    private List<CarNoCorrectModel> carNoCorrects;
}
