package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 检查用户绑定车辆参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CheckUserBindCarParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;
}
