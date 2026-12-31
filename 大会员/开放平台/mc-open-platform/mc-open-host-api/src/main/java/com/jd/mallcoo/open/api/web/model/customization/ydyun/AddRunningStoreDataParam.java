package com.jd.mallcoo.open.api.web.model.customization.ydyun;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 添加跑步仓数据参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AddRunningStoreDataParam {

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    private String startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    private String endTime;

    /**
     * 跑步时长(秒)
     */
    @JsonProperty("Duration")
    private Integer duration;

    /**
     * 跑步距离(米)
     */
    @JsonProperty("Distance")
    private Double distance;

    /**
     * 消耗卡路里(kcal)
     */
    @JsonProperty("Calories")
    private Double calories;

    /**
     * 步数
     */
    @JsonProperty("Steps")
    private Integer steps;

    /**
     * 平均速度(km/h)
     */
    @JsonProperty("Speed")
    private Double speed;

    /**
     * 设备ID
     */
    @JsonProperty("DeviceID")
    private String deviceID;
}
