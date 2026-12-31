package com.jd.mallcoo.open.api.web.model.customization.park;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

import java.util.List;

/**
 * 车辆进出场参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class EntryAndExitParam {

    /**
     * 车场编号
     */
    @JsonProperty("ParkCode")
    private String parkCode;

    /**
     * 进出场明细列表
     */
    @JsonProperty("EntryAndExits")
    private List<EntryAndExitModel> entryAndExits;
}
