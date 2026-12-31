package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.util.Date;

/**
 * 异常放行记录
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AbnormalReleaseModel {

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 放行时间
     */
    @JsonProperty("ReleaseTime")
    private Date releaseTime;

    /**
     * 原因
     */
    @JsonProperty("Reason")
    private String reason;

    /**
     * 操作员
     */
    @JsonProperty("Operator")
    private String operator;
}
