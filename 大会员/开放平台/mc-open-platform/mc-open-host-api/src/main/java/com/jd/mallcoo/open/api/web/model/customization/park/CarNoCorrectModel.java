package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.util.Date;

/**
 * 车牌修正记录
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CarNoCorrectModel {

    /**
     * 原车牌号
     */
    @JsonProperty("OldPlateNo")
    private String oldPlateNo;

    /**
     * 新车牌号
     */
    @JsonProperty("NewPlateNo")
    private String newPlateNo;

    /**
     * 修正时间
     */
    @JsonProperty("CorrectTime")
    private Date correctTime;

    /**
     * 操作员
     */
    @JsonProperty("Operator")
    private String operator;
}
