package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.util.List;

/**
 * 异常放行参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AbnormalReleaseParam {

    /**
     * 车场编号
     */
    @JsonProperty("ParkCode")
    private String parkCode;

    /**
     * 异常放行记录列表
     */
    @JsonProperty("AbnormalReleases")
    private List<AbnormalReleaseModel> abnormalReleases;
}
